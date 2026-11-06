using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System;

namespace NOMINA_2025
{
    internal enum TipoNominaCaptura { Ordinaria, Liquidacion, Finiquito, Aguinaldo, PTU, Bono, Otra }

    internal static class PerfilColumnasNomina
    {
        // VB6: MARCA_SEPARACION_2026 (se guarda en .hstri). Currency = Int64 / 10,000.
        public const long MarcaSeparacion2026 = 20261010L;
        public const long MarcaSeparacion2026Raw = MarcaSeparacion2026 * 10000L;

        private static readonly Regex _reNormal = new Regex(@"^(ENE|FEB|MAR|ABR|MAY|JUN|JUL|AGO|SEP|OCT|NOV|DIC)[12]\d{4}$");

        public static string Normalizar(string texto)
        {
            string d = (texto ?? "").Trim().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (char c in d)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            return sb.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
        }

        // PROVISIONAL: equivale a ClasificarTipoNomina de VB6 (aún no la he visto).
        public static TipoNominaCaptura Clasificar(string texto)
        {
            string n = Normalizar(texto);
            if (n.Length == 0 || _reNormal.IsMatch(n)) return TipoNominaCaptura.Ordinaria;
            if (n.Contains("LIQ")) return TipoNominaCaptura.Liquidacion;
            if (n.Contains("FINI")) return TipoNominaCaptura.Finiquito;
            if (n.Contains("AGUI")) return TipoNominaCaptura.Aguinaldo;
            if (n.Contains("PTU")) return TipoNominaCaptura.PTU;
            if (n.Contains("BONO") || n.Contains("PREMIO")) return TipoNominaCaptura.Bono;
            return TipoNominaCaptura.Otra;
        }

        public static bool EsSeparacion(TipoNominaCaptura t) => t == TipoNominaCaptura.Liquidacion || t == TipoNominaCaptura.Finiquito;

        // Encabezados por columna del grid para Liquidación / Finiquito.
        public static Dictionary<string, string> EncabezadosSeparacion(TipoNominaCaptura tipo, bool legacy)
        {
            if (legacy)
                return new Dictionary<string, string>
                {
                    ["hsNorm"] = "Compensaciones",
                    ["hsDobles"] = "P. Antigüedad",
                    ["hsTriples"] = "Indemnizaciones",
                    ["OF"] = "Sueldo Vacaciones"
                };

            bool fini = tipo == TipoNominaCaptura.Finiquito;
            return new Dictionary<string, string>
            {
                ["hsNorm"] = fini ? "Sdo. Vacaciones" : "Compensaciones",
                ["hsDobles"] = "Aguinaldo",
                ["hsTriples"] = "P. Antigüedad",
                ["OF"] = fini ? "Bono" : "Indemnización",
                ["PVacac"] = "P. Vacacional"
            };
        }

        public static Dictionary<string, decimal> ObtenerConceptosParaJson(TipoNominaCaptura tipo, string motivo, Func<string, decimal> leerColumna)
        {
            if (leerColumna == null)
                throw new ArgumentNullException(nameof(leerColumna));

            var conceptos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var columnasMapeadas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            void Agregar(string columna, string concepto)
            {
                columnasMapeadas.Add(columna);
                decimal importe = leerColumna(columna);

                // Omitir conceptos que no tuvieron movimiento.
                if (importe == 0m)
                    return;

                // Nunca permitir que dos columnas distintas
                // representen el mismo concepto económico.
                if (!conceptos.TryAdd(concepto, importe))
                {
                    throw new InvalidOperationException($"El concepto '{concepto}' aparece duplicado.");
                }
            }

            // La columna Salario mantiene su propia identidad.
            Agregar("Salario", "SALARIO");

            switch (tipo)
            {
                case TipoNominaCaptura.PTU:
                    Agregar("Otras", "PTU");
                    break;

                case TipoNominaCaptura.Aguinaldo:
                    Agregar("Otras", "AGUINALDO");
                    break;

                case TipoNominaCaptura.Bono:
                    Agregar("OF", "BONO");
                    break;

                case TipoNominaCaptura.Finiquito:
                    Agregar("hsNorm", "SUELDO_VACACIONES");
                    Agregar("hsDobles", "AGUINALDO");
                    Agregar("hsTriples", "PRIMA_ANTIGUEDAD");
                    Agregar("OF", "BONO");
                    Agregar("PVacac", "PRIMA_VACACIONAL");
                    Agregar("Otras", "OTRAS");
                    break;

                case TipoNominaCaptura.Liquidacion:
                    Agregar("hsNorm", "COMPENSACIONES");
                    Agregar("hsDobles", "AGUINALDO");
                    Agregar("hsTriples", "PRIMA_ANTIGUEDAD");
                    Agregar("OF", "INDEMNIZACION");
                    Agregar("PVacac", "PRIMA_VACACIONAL");
                    Agregar("Otras", "OTRAS");
                    break;

                case TipoNominaCaptura.Otra:
                    string motivoNormalizado = Normalizar(motivo);

                    if (motivoNormalizado.Contains("VACAC"))
                    {
                        Agregar("Otras", "PRIMA_VACACIONAL");
                    }
                    else
                    {
                        // Conservar la identidad del motivo especial.
                        string nombre = NombreArchivoMotivo(motivo);
                        string clave = string.IsNullOrWhiteSpace(nombre) ? "OTRAS" : "OTRO_" + nombre;
                        Agregar("Otras", clave);
                    }
                    break;

                default:
                    // Nómina ordinaria: conservar los conceptos identificados por sus columnas actuales.
                    Agregar("hsNorm", "HORAS_NORMALES");
                    Agregar("hsDobles", "HORAS_DOBLES");
                    Agregar("hsTriples", "HORAS_TRIPLES");
                    Agregar("OF", "OF");
                    Agregar("PVacac", "PRIMA_VACACIONAL");
                    Agregar("Otras", "OTRAS");
                    break;
            }

            // No permitir que una columna con importe quede fuera del mapeo sin informar al contador.
            string[] columnasEconomicas = { "Salario", "hsNorm", "hsDobles", "hsTriples", "OF", "PVacac", "Otras" };

            foreach (string columna in columnasEconomicas)
            {
                if (!columnasMapeadas.Contains(columna) && leerColumna(columna) != 0m)
                {
                    throw new InvalidOperationException($"La columna '{columna}' contiene un importe " + $"que no corresponde al tipo de nómina '{tipo}'.");
                }
            }

            // Los conceptos de finiquitos y liquidaciones tendrán identificadores propios en el JSON.
            if (EsSeparacion(tipo))
            {
                string prefijo = tipo == TipoNominaCaptura.Finiquito ? "FINIQUITO_" : "LIQUIDACION_";
                var conceptosIdentificados = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                foreach (var concepto in conceptos)
                {
                    conceptosIdentificados.Add(prefijo + concepto.Key, concepto.Value);
                }

                return conceptosIdentificados;
            }

            // Para PTU, aguinaldo, bono y nómina ordinaria se conservan las claves económicas existentes.
            return conceptos;
        }


        public static Dictionary<string, decimal> ObtenerExencionesParaJson(TipoNominaCaptura tipo, string motivo, Func<string, decimal> leerColumna, IReadOnlyDictionary<string, decimal> conceptos)
        {
            if (leerColumna == null)
                throw new ArgumentNullException(nameof(leerColumna));

            if (conceptos == null)
                throw new ArgumentNullException(nameof(conceptos));

            var exenciones = new Dictionary<string, decimal>(
                StringComparer.OrdinalIgnoreCase);

            decimal totalExento = leerColumna("PercExenta");

            if (totalExento < 0m)
                throw new InvalidOperationException("La percepción exenta no puede ser negativa.");

            void Agregar(string columna, string concepto)
            {
                decimal exenta = leerColumna(columna);

                if (exenta == 0m)
                    return;

                if (exenta < 0m)
                    throw new InvalidOperationException($"La exenta de '{concepto}' es negativa.");

                if (!conceptos.TryGetValue(concepto, out decimal bruto))
                {
                    throw new InvalidOperationException($"El concepto '{concepto}' no tiene un importe bruto registrado.");
                }

                if (exenta > bruto)
                    throw new InvalidOperationException($"La exenta de '{concepto}' supera su importe bruto.");

                exenciones.Add(concepto, exenta);
            }

            if (EsSeparacion(tipo))
            {
                string prefijo = tipo == TipoNominaCaptura.Finiquito ? "FINIQUITO_" : "LIQUIDACION_";

                Agregar("ExAguinaldo", prefijo + "AGUINALDO");
                Agregar("ExPrimaVacacional", prefijo + "PRIMA_VACACIONAL");
                Agregar("ExPrimaAntiguedad", prefijo + "PRIMA_ANTIGUEDAD");

                if (tipo == TipoNominaCaptura.Liquidacion)
                {
                    Agregar("ExIndemnizacion", prefijo + "INDEMNIZACION");
                }
                else if (leerColumna("ExIndemnizacion") != 0m)
                {
                    throw new InvalidOperationException("Un finiquito no puede contener una exención de indemnización en esta columna.");
                }
            }
            else if (totalExento > 0m)
            {
                string concepto;

                switch (tipo)
                {
                    case TipoNominaCaptura.PTU:
                        concepto = "PTU";
                        break;

                    case TipoNominaCaptura.Aguinaldo:
                        concepto = "AGUINALDO";
                        break;

                    case TipoNominaCaptura.Ordinaria:
                        concepto = "PRIMA_VACACIONAL";
                        break;

                    case TipoNominaCaptura.Otra
                        when Normalizar(motivo).Contains("VACAC"):
                        concepto = "PRIMA_VACACIONAL";
                        break;

                    default:
                        throw new InvalidOperationException("La percepción exenta necesita un concepto de origen identificado.");
                }

                if (!conceptos.TryGetValue(
                    concepto, out decimal bruto))
                {
                    throw new InvalidOperationException($"No existe el concepto bruto '{concepto}' para asociar la exención.");
                }

                if (totalExento > bruto)
                    throw new InvalidOperationException($"La percepción exenta supera el bruto " + $"del concepto '{concepto}'.");

                exenciones.Add(concepto, totalExento);
            }

            decimal sumaExenta = 0m;

            foreach (decimal importe in exenciones.Values)
                sumaExenta += importe;

            if (Math.Abs(sumaExenta - totalExento) > 0.01m)
            {
                throw new InvalidOperationException("La suma de exenciones por concepto no coincide con Percepción Exenta.");
            }

            return exenciones;
        }


        // Nombre de archivo sin acentos ni espacios (evita "LIQUIDACIÓN.json").
        private static readonly string[] _mesesAbrev = { "ENE", "FEB", "MAR", "ABR", "MAY", "JUN", "JUL", "AGO", "SEP", "OCT", "NOV", "DIC" };

        // Columnas de captura visibles por tipo. Si quieres mostrar u ocultar alguna, se ajusta SOLO aquí.
        public static HashSet<string> ColumnasConcepto(TipoNominaCaptura tipo)
        {
            switch (tipo)
            {
                case TipoNominaCaptura.Aguinaldo:
                case TipoNominaCaptura.PTU:
                case TipoNominaCaptura.Otra:
                    return new HashSet<string> { "Otras", "PercExenta" };
                case TipoNominaCaptura.Bono:
                    return new HashSet<string> { "OF", "PercExenta" };
                default: // Ordinaria, Liquidación, Finiquito
                    return new HashSet<string> { "DiasTrabajados", "Salario", "hsNorm", "hsDobles", "hsTriples", "OF", "PVacac", "Otras", "PercExenta" };
            }
        }

        // Concepto estándar para el nombre de archivo (solo letras; BONO coincide con la palabra clave de VB6).
        public static string NombreArchivoMotivo(string motivo)
        {
            switch (Clasificar(motivo))
            {
                case TipoNominaCaptura.Liquidacion: return "LIQUIDACION";
                case TipoNominaCaptura.Finiquito: return "FINIQUITO";
                case TipoNominaCaptura.Aguinaldo: return "AGUINALDO";
                case TipoNominaCaptura.PTU: return "PTU";
                case TipoNominaCaptura.Bono: return "BONO";
                default:
                    string n = Normalizar(motivo);
                    if (n.Contains("VACAC")) return "PRIMAVACACIONAL";
                    return Regex.Replace(n, "[^A-Z]+", "");
            }
        }

        // NN + CONCEPTO + MES + AAAA  →  01FINIQUITOOCT2026 (NN = siguiente consecutivo libre)
        public static string SiguienteNombreEspecial(string rutaTrabajo, string concepto, int mes, int anio)
        {
            string sufijo = $"{concepto}{_mesesAbrev[Math.Clamp(mes, 1, 12) - 1]}{anio}";
            int max = 0;

            if (!string.IsNullOrWhiteSpace(rutaTrabajo) && Directory.Exists(rutaTrabajo))
            {
                var re = new Regex(@"^(\d{2,})" + Regex.Escape(sufijo) + "$", RegexOptions.IgnoreCase);
                foreach (string f in Directory.EnumerateFiles(rutaTrabajo, "*" + sufijo + ".json"))
                {
                    var m = re.Match(Path.GetFileNameWithoutExtension(f));
                    if (m.Success && int.TryParse(m.Groups[1].Value, out int n) && n > max) max = n;
                }
            }
            return $"{max + 1:00}{sufijo}";
        }
    }
}