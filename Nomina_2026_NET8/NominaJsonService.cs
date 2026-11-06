// NominaJsonService.cs — lógica extraída del Form
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Nomina_2026_NET8
{
    // Servicio para leer archivos de nómina cifrados (.json).
    // Extraído de FormAcumulados para que FormCaptura también pueda usarlo sin depender del Form.
    public static class NominaJsonService
    {
        // Lee y descifra un archivo .json de nómina. Lanza excepción si el HMAC es inválido o el formato es incorrecto.
        public static List<NominaJSON> Cargar(string rutaArchivo)
        {
            string raw = File.ReadAllText(rutaArchivo, Encoding.UTF8).Trim().Trim('\uFEFF', '\u200B');

            var paquete = JsonConvert.DeserializeObject<EncryptedJsonPackage>(raw) ?? throw new InvalidDataException("Paquete inválido.");

            if (string.IsNullOrWhiteSpace(paquete.Data))
                throw new InvalidDataException("Data vacío.");
            if (string.IsNullOrWhiteSpace(paquete.Hmac))
                throw new InvalidDataException("Hmac vacío.");

            byte[] ivPlusCipher = Convert.FromBase64String(paquete.Data);
            byte[] hmacBytes = Convert.FromBase64String(paquete.Hmac);

            if (!CryptoService.ValidateHmac(ivPlusCipher, hmacBytes))
                throw new InvalidDataException("HMAC inválido: archivo posiblemente alterado.");

            string jsonPlano = CryptoService.Decrypt(ivPlusCipher);

            return JsonConvert.DeserializeObject<List<NominaJSON>>(jsonPlano) ?? throw new InvalidDataException("No se pudo interpretar el JSON plano.");
        }

        public static void GuardarV3(string rutaArchivo, NominaDocumentoV3 documento)
        {
            ValidarDocumentoV3(documento);

            // No reemplazar silenciosamente una nómina existente.
            if (File.Exists(rutaArchivo))
            {
                throw new IOException("Ya existe una nómina en la ruta indicada.");
            }

            string jsonPlano = JsonConvert.SerializeObject(documento, Formatting.None);
            byte[] cifrado = CryptoService.EncryptNominaV3(jsonPlano, out byte[] nonce, out byte[] tag);

            var paquete = new PaqueteNominaV3
            {
                Version = 3,
                Algoritmo = "AES-256-GCM",
                Nonce = Convert.ToBase64String(nonce),
                Data = Convert.ToBase64String(cifrado),
                Tag = Convert.ToBase64String(tag)
            };

            string rutaCompleta = Path.GetFullPath(rutaArchivo);
            string carpeta = Path.GetDirectoryName(rutaCompleta) ?? throw new InvalidOperationException("Ruta de guardado inválida.");
            Directory.CreateDirectory(carpeta);
            string temporal = Path.Combine(carpeta, "." + Path.GetFileName(rutaCompleta) + "." + Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                File.WriteAllText(temporal, JsonConvert.SerializeObject(paquete, Formatting.Indented), new UTF8Encoding(false));

                // El movimiento ocurre dentro del mismo directorio. No sobrescribe archivos.
                File.Move(temporal, rutaCompleta);
            }
            finally
            {
                if (File.Exists(temporal))
                    File.Delete(temporal);
            }
        }

        public static NominaDocumentoV3 CargarV3(string rutaArchivo)
        {
            string raw = File.ReadAllText(rutaArchivo, Encoding.UTF8).Trim().Trim('\uFEFF');
            var paquete = JsonConvert.DeserializeObject<PaqueteNominaV3>(raw) ?? throw new InvalidDataException("El paquete de nómina es inválido.");

            if (paquete.Version != 3 || paquete.Algoritmo != "AES-256-GCM")
            {
                throw new InvalidDataException("Versión o algoritmo de nómina no compatible.");
            }

            byte[] nonce = Convert.FromBase64String(paquete.Nonce);
            byte[] cifrado = Convert.FromBase64String(paquete.Data);
            byte[] tag = Convert.FromBase64String(paquete.Tag);

            // Si el archivo fue alterado o la clave no corresponde, el descifrado autenticado falla.
            string jsonPlano = CryptoService.DecryptNominaV3(cifrado, nonce, tag);
            var documento = JsonConvert.DeserializeObject<NominaDocumentoV3>(jsonPlano) ?? throw new InvalidDataException("No se pudo interpretar la nómina V3.");
            ValidarDocumentoV3(documento);

            return documento;
        }
        private static void ValidarDocumentoV3(NominaDocumentoV3 documento)
        {
            if (documento == null || documento.Version != 3 || documento.IdArchivo == Guid.Empty || documento.Empleados == null || documento.Empleados.Count == 0)
            {
                throw new InvalidDataException("El documento de nómina V3 está incompleto.");
            }

            // =============================================
            // METADATOS OBLIGATORIOS
            // =============================================

            if (string.IsNullOrWhiteSpace(documento.NombreArchivo) || Path.GetFileName(documento.NombreArchivo) != documento.NombreArchivo)
            {
                throw new InvalidDataException("El documento no tiene un nombre de archivo válido.");
            }

            if (documento.FechaCreacionUtc == default)
            {
                throw new InvalidDataException("El documento no contiene su fecha de creación.");
            }

            if (string.IsNullOrWhiteSpace(documento.UsuarioOrigen) || string.IsNullOrWhiteSpace(documento.EquipoOrigen))
            {
                throw new InvalidDataException("Faltan datos de procedencia del archivo.");
            }

            if (documento.Anio <= 0 || documento.Mes < 1 || documento.Mes > 12)
            {
                throw new InvalidDataException("El periodo de la nómina no es válido.");
            }

            var ids = new HashSet<int>();

            foreach (var empleado in documento.Empleados)
            {
                if (string.IsNullOrWhiteSpace(empleado.Nombre))
                {
                    throw new InvalidDataException($"El empleado {empleado.IdEmpleado} no tiene nombre completo.");
                }

                if (empleado == null || empleado.IdEmpleado <= 0 || !ids.Add(empleado.IdEmpleado))
                {
                    throw new InvalidDataException("La nómina contiene un ID inválido o duplicado.");
                }

                if (empleado.Conceptos == null || empleado.Exenciones == null || empleado.Deducciones == null)
                {
                    throw new InvalidDataException($"Faltan conceptos del empleado {empleado.IdEmpleado}.");
                }

                decimal bruto = empleado.Conceptos.Values.Sum();
                decimal exento = empleado.Exenciones.Values.Sum();
                decimal deducciones = empleado.Deducciones.Values.Sum();
                bool Difiere(decimal a, decimal b) => Math.Abs(a - b) > 0.01m;

                if (Difiere(bruto, empleado.TotalIngresos))
                {
                    throw new InvalidDataException($"Los ingresos del empleado " + $"{empleado.IdEmpleado} no coinciden con sus conceptos.");
                }

                if (Difiere(exento, empleado.TotalExento))
                {
                    throw new InvalidDataException($"La percepción exenta del empleado " + $"{empleado.IdEmpleado} no coincide con su desglose.");
                }

                foreach (var partida in empleado.Exenciones)
                {
                    if (partida.Value < 0m || !empleado.Conceptos.TryGetValue(partida.Key, out decimal importeBruto) || partida.Value > importeBruto)
                    {
                        throw new InvalidDataException($"La exención '{partida.Key}' " + $"del empleado {empleado.IdEmpleado} no corresponde a un concepto bruto válido.");
                    }
                }

                if (Difiere(empleado.TotalIngresos - empleado.TotalExento, empleado.IngresoGravableInicial))
                {
                    throw new InvalidDataException($"La base gravable inicial del empleado " + $"{empleado.IdEmpleado} es inconsistente.");
                }

                if (Difiere(deducciones, empleado.TotalDeducciones))
                {
                    throw new InvalidDataException($"Las deducciones del empleado " + $"{empleado.IdEmpleado} no coinciden.");
                }

                if (Difiere(empleado.TotalIngresos - empleado.TotalDeducciones, empleado.Neto))
                {
                    throw new InvalidDataException($"El Neto del empleado " + $"{empleado.IdEmpleado} no coincide.");
                }
            }
        }
    }
}