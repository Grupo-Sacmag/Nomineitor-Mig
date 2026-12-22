using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Nomina_2026_NET8
{
    internal static class RuepArchivo
    {
        private static readonly JsonSerializerSettings ConfiguracionJSON = new()
        {
            DateParseHandling = DateParseHandling.None,
            FloatParseHandling = FloatParseHandling.Decimal
        };

        internal static JObject Interpretar(string json)
        {
            return JsonConvert.DeserializeObject<JObject>(json, ConfiguracionJSON) ?? throw new InvalidDataException("El documento RUEP está vacío.");
        }

        internal static JObject Leer(string ruta)
        {
            byte[] contenido = File.ReadAllBytes(ruta);
            string json = CryptoService.Decrypt(contenido);
            return Interpretar(json);
        }

        internal static JObject Guardar(string ruta, JObject original, JObject documentoNuevo, bool sincronizacion = false)
        {
            ruta = Path.GetFullPath(ruta);

            if (original == null || documentoNuevo == null)
            {
                throw new ArgumentNullException("Documento RUEP no disponible.");
            }

            // Conservar fechas e importes con una interpretación uniforme.
            JObject esperado = Interpretar(documentoNuevo.ToString(Formatting.None));
            RuepService.ValidarIdentificadores(esperado.ToObject<RuepRoot>());

            string carpeta = Path.GetDirectoryName(ruta)!;
            string carpetaRespaldos = Path.Combine(carpeta, "Respaldos_RUEP");

            Directory.CreateDirectory(carpetaRespaldos);

            string rutaBloqueo = Path.Combine(carpetaRespaldos, ".ruep.lock");

            // Coordinar las escrituras realizadas por Nómina.
            using var bloqueo = AbrirBloqueo(rutaBloqueo);

            JObject discoActual = Leer(ruta);

            if (!JToken.DeepEquals(discoActual, original))
            {
                throw new InvalidOperationException("RUEP.dat fue modificado desde otra sesión. Vuelve a abrir el expediente antes de guardar.");
            }

            if (JToken.DeepEquals(discoActual, esperado))
                return discoActual;

            string identificador = Guid.NewGuid().ToString("N");
            string prefijo = sincronizacion ? "RUEP_SYNC" : "RUEP";
            string respaldo = Path.Combine(carpetaRespaldos, $"{prefijo}_{DateTime.Now:yyyyMMdd_HHmmss_fff}" + $"_{identificador}.dat");
            string temporal = Path.Combine(carpeta, $".{prefijo}_{identificador}.tmp");

            try
            {
                CryptoService.SaveEncrypted(temporal, esperado, indented: true);
                JObject verificado = Leer(temporal);

                if (!JToken.DeepEquals(verificado, esperado))
                {
                    throw new InvalidDataException("El archivo temporal no pasó la validación.");
                }

                // Comprobar nuevamente antes de sustituir.
                if (!JToken.DeepEquals(Leer(ruta), original))
                {
                    throw new InvalidOperationException("RUEP.dat cambió durante el guardado.");
                }

                // Publicar conservando la versión anterior.
                File.Replace(temporal, ruta, respaldo);

                return verificado;
            }
            finally
            {
                if (File.Exists(temporal))
                    File.Delete(temporal);
            }
        }

        private static FileStream AbrirBloqueo(string ruta)
        {
            try
            {
                return new FileStream(ruta, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException ex)
            {
                throw new IOException("No fue posible obtener acceso exclusivo para guardar RUEP.dat. Verifica si existe otra operación en curso.", ex);
            }
        }
    }
}