// BDSyncService.cs — VERSION LIMPIA para .NET 8
using System.IO;
using Microsoft.Data.SqlClient;   // 🔧 cambiado de System.Data.SqlClient
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace Nomina_2026_NET8
{
    public class SyncResult
    {
        public int Nuevos { get; set; }
        public int Actualizados { get; set; }
        public int SinCambios { get; set; }
        public int PendientesAlta { get; set; }
        public List<string> PersonalPendiente { get; } = new();
        public List<string> Discrepancias { get; set; } = new();
        public bool HuboCambios => Nuevos > 0 || Actualizados > 0;

        public bool TieneDiscrepancias => Discrepancias.Count > 0;
        public string Resumen => $"Nuevos incorporados: {Nuevos}\n" + $"Actualizados: {Actualizados}\n" + $"Sin cambios: {SinCambios}\n" + $"Pendientes de incorporar: {PendientesAlta}";
    }

    internal class EmpleadoPendienteBD
    {
        public RuepEmpleado Registro { get; set; }
        public DateTime? FechaReferenciaBD { get; set; }
        public string NombreCompleto => $"{Registro.apellido_paterno} " + $"{Registro.apellido_materno} " + $"{Registro.nombre}";
    }

    internal class ResultadoConsultaPersonalBD
    {
        public List<EmpleadoPendienteBD> Empleados { get; } = new();
        public List<string> Observaciones { get; } = new();
    }

    public static class BDSyncService
    {
        // 🔧 Cadena de conexión leída desde Settings (no hardcodeada)
        // En appsettings o Properties.Settings.Default.ConnectionString
        private static string ConnStr => Properties.Settings.Default.ConnectionString;

        private const string SQL_SELECT = @"SELECT id, idNomina, rfc, curp, nombre, apellidoP, apellidoM, tipoVialidad, nombreDeVialidad, numeroExterior, numeroInterior, nombreColonia,
            nombreLocalidad, nombreMunicipio, entidadFederativa, cp, entreCalle, yCalle, ladaTel, numeroTel, correoElectronico, actividadEconomica, regimen, estadoDomicilio, estadoContDomicilio,
            fecha, link FROM dbo.datosSat WHERE empresa = @empresa ORDER BY idNomina, id";

        private static readonly Dictionary<string, int> ClavesEmpresa =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "SACMAG",      1 },
                { "CORDINA",     2 },
                { "SUPERVISA",   3 },
                { "CONTROL",     4 },
                { "SUPTER",      5 },
                { "SUPT",        5 },
                { "CONSULTE",    6 },
                { "INGENIAL",    7 },
                { "GEOAMBIENTE", 8 },
                { "EPESA",       9 },
            };        

        // ── API pública ───────────────────────────────────────────────────

        public static IReadOnlyList<string> ObtenerTodasLasClaves() => ClavesEmpresa.Keys.OrderBy(k => k).ToList().AsReadOnly();

        public static string ResolverClaveEmpresa(string nombreCompleto)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto)) return null;

            string norm = nombreCompleto.Trim().ToUpperInvariant();

            if (ClavesEmpresa.ContainsKey(norm)) return norm;

            return ClavesEmpresa.Keys.Where(k => norm.Contains(k.ToUpperInvariant())).OrderByDescending(k => k.Length).ThenBy(k => ClavesEmpresa[k]).FirstOrDefault();
        }

        public static bool TestConexion(out string error)
        {
            error = null;
            try
            {
                using var con = new SqlConnection(ConnStr);
                con.Open();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static SyncResult SincronizarRUEP(string rutaRUEP)
        {
            JObject original = CryptoService.LoadEncrypted<JObject>(rutaRUEP);

            if (original == null)
            {
                throw new InvalidDataException("No fue posible leer RUEP.dat.");
            }

            RuepRoot root = original.ToObject<RuepRoot>();
            RuepService.ValidarIdentificadores(root);

            JObject documentoNuevo = (JObject)original.DeepClone();

            if (string.IsNullOrWhiteSpace(root.clave_empresa))
            {
                string clave = ResolverClaveEmpresa(root.nombre);

                if (string.IsNullOrWhiteSpace(clave))
                {
                    throw new InvalidOperationException($"No se pudo identificar la empresa: {root.nombre}.");
                }

                root.clave_empresa = clave;
                documentoNuevo["clave_empresa"] = clave;
            }

            // Verificar que la clave de BD corresponde a la empresa registrada en RUEP.
            if (!ClavesEmpresa.TryGetValue(root.clave_empresa.Trim(), out int idEmpresaBD) || idEmpresaBD != root.idEmpresa)
            {
                throw new InvalidOperationException("La clave de BD no corresponde a la empresa registrada en RUEP.dat. No se realizó la sincronización.");
            }

            // GEOAMBIENTE no participa en la sincronización.
            if (string.Equals(root.clave_empresa, "GEOAMBIENTE", StringComparison.OrdinalIgnoreCase))
            {
                GuardarDocumentoSincronizado(rutaRUEP, original, documentoNuevo);
                return new SyncResult();
            }

            DataTable dt = ConsultarBD(root.clave_empresa);
            SyncResult resultado = new SyncResult();

            if (dt.Rows.Count > 0)
            {
                resultado = SincronizarPorRFC(root, dt, documentoNuevo);
            }

            RuepService.ValidarIdentificadores(documentoNuevo.ToObject<RuepRoot>());

            GuardarDocumentoSincronizado(rutaRUEP, original, documentoNuevo);

            return resultado;
        }

        private static void GuardarDocumentoSincronizado(string rutaRUEP, JObject original, JObject documentoNuevo)
        {
            if (JToken.DeepEquals(original, documentoNuevo))
                return;

            RuepArchivo.Guardar(rutaRUEP, original, documentoNuevo, sincronizacion: true);
        }

        public static List<string> VerificarDuplicadoEnBD(string claveEmpresa, string rfc, string curp)
        {
            var conflictos = new List<string>();
            if (string.IsNullOrWhiteSpace(claveEmpresa)) return conflictos;

            const string SQL = "SELECT nombre, apellidoP, apellidoM, rfc, curp FROM datosSat WHERE empresa=@empresa AND (@rfc <> '' AND rfc=@rfc OR @curp <> '' AND curp=@curp)";

            try
            {
                using var con = new SqlConnection(ConnStr);
                con.Open();
                using var cmd = new SqlCommand(SQL, con);
                cmd.Parameters.AddWithValue("@empresa", claveEmpresa);
                cmd.Parameters.AddWithValue("@rfc", rfc ?? "");
                cmd.Parameters.AddWithValue("@curp", curp ?? "");

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string nombre = $"{reader["apellidoP"]} {reader["apellidoM"]} " + $"{reader["nombre"]}".Trim();
                    string rfcBD = reader["rfc"].ToString().Trim();
                    string curpBD = reader["curp"].ToString().Trim();

                    if (!string.IsNullOrWhiteSpace(rfc) && string.Equals(rfcBD, rfc, StringComparison.OrdinalIgnoreCase))
                        conflictos.Add($"RFC '{rfc}' ya está registrado → {nombre}");

                    if (!string.IsNullOrWhiteSpace(curp) && string.Equals(curpBD, curp, StringComparison.OrdinalIgnoreCase))
                        conflictos.Add($"CURP '{curp}' ya está registrada → {nombre}");
                }
            }
            catch (Exception ex) when (ex is SqlException || ex is TimeoutException)
            {
                // Solo silenciamos errores de red/timeout, no bugs de SQL
            }

            return conflictos;
        }

        // ── Helpers privados ──────────────────────────────────────────────      

        private static DataTable ConsultarBD(string empresa)
        {
            var dt = new DataTable();
            using var con = new SqlConnection(ConnStr);
            con.Open();
            using var cmd = new SqlCommand(SQL_SELECT, con);
            cmd.Parameters.AddWithValue("@empresa", empresa);
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }        

        internal static ResultadoConsultaPersonalBD ConsultarNuevosEmpleados(string claveEmpresa, int idEmpresa, IReadOnlyCollection<EmpleadoCompleto> personalLocal)
        {
            var resultado = new ResultadoConsultaPersonalBD();

            claveEmpresa = (claveEmpresa ?? "").Trim();

            if (!ClavesEmpresa.TryGetValue(claveEmpresa, out int empresaEsperada) || empresaEsperada != idEmpresa)
            {
                throw new InvalidOperationException("La clave de BD no corresponde a la empresa.");
            }

            // Conservar la exclusión existente.
            if (claveEmpresa.Equals("GEOAMBIENTE", StringComparison.OrdinalIgnoreCase))
            {
                return resultado;
            }

            // Únicamente SELECT.
            DataTable tabla = ConsultarBD(claveEmpresa);

            var filas = tabla.Rows.Cast<DataRow>().ToList();
            var idsLocales = personalLocal.Select(e => e.Id).ToHashSet();

            // Detectar identificadores repetidos en BD.
            var rfcRepetidos = filas.Select(f => NormalizarRFC(ObtenerDatoBD(f, "rfc"))).Where(v => v.Length > 0).GroupBy(v => v).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
            var curpRepetidas = filas.Select(f => NormalizarIdentidad(ObtenerDatoBD(f, "curp"))).Where(v => v.Length > 0).GroupBy(v => v).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();

            string ahora = DateTime.Now.ToString("dd/MM/yyyy");

            foreach (var grupo in filas.GroupBy(f => (int)f["idNomina"]).OrderBy(g => g.Key))
            {
                int id = grupo.Key;

                if (id <= 0)
                {
                    resultado.Observaciones.Add($"ID {id}: identificador de nómina inválido.");
                    continue;
                }

                // No recuperar empleados que ya existen.
                if (idsLocales.Contains(id))
                    continue;

                if (grupo.Count() != 1)
                {
                    resultado.Observaciones.Add($"ID {id}: existen varios registros con el mismo ID de nómina en BD.");
                    continue;
                }

                DataRow fila = grupo.Single();
                RuepEmpleado registro = CrearDesdeDB(id, fila, ahora);

                if (string.IsNullOrWhiteSpace(registro.nombre))
                {
                    resultado.Observaciones.Add($"ID {id}: no tiene nombre registrado.");
                    continue;
                }

                string rfc = NormalizarRFC(registro.rfc);
                string curp = NormalizarIdentidad(registro.cfdi?.curp);

                if (rfcRepetidos.Contains(rfc) || curpRepetidas.Contains(curp))
                {
                    resultado.Observaciones.Add($"ID {id}: existe un RFC o CURP repetido en BD.");
                    continue;
                }

                var candidato = new EmpleadoCompleto
                {
                    Id = id,
                    RFC = registro.rfc ?? "",
                    CURP = registro.cfdi?.curp ?? "",
                    NSS = registro.imss ?? ""
                };

                var duplicados = RuepService.BuscarDuplicadosIdentidad(personalLocal, candidato);

                if (duplicados.Count > 0)
                {
                    resultado.Observaciones.Add($"ID {id}: no se puede incorporar.\n" + string.Join(Environment.NewLine, duplicados));
                    continue;
                }

                DateTime? fechaReferencia = fila.Table.Columns.Contains("fecha") && fila["fecha"] is DateTime fechaBD ? fechaBD.Date : null;

                resultado.Empleados.Add(new EmpleadoPendienteBD
                {
                    Registro = registro,
                    FechaReferenciaBD = fechaReferencia
                });
            }

            return resultado;
        }

        private static string ObtenerDatoBD(DataRow fila, string columna)
        {
            if (fila == null || !fila.Table.Columns.Contains(columna) || fila[columna] == DBNull.Value)
            {
                return "";
            }

            string valor = fila[columna].ToString()?.Trim() ?? "";

            if (valor.Equals("N/A", StringComparison.OrdinalIgnoreCase))
            {
                return "";
            }

            return valor;
        }

        private static bool DatosCompatibles(string local, string remoto)
        {
            local = (local ?? "").Trim();
            remoto = (remoto ?? "").Trim();

            return local.Length == 0 || remoto.Length == 0 || string.Equals(local, remoto, StringComparison.OrdinalIgnoreCase);
        }

        private static bool ActualizarCampos(RuepEmpleado emp, DataRow fila, string ahora, SyncResult result, string claveEmpresa)
        {
            string BD(string columna) => ObtenerDatoBD(fila, columna);

            JObject estadoAnterior = JObject.FromObject(emp);
            emp.cfdi ??= new RuepCFDI();
            emp.datos_personales ??= new RuepDatosPersonales();

            string nombreEmpleado = $"{emp.apellido_paterno} {emp.apellido_materno} {emp.nombre}";            

            // ─────────────────────────────────────────────
            // DATOS DE IDENTIDAD
            // ─────────────────────────────────────────────

            emp.rfc = ResolverCampo(emp.rfc, BD("rfc"), result.Discrepancias, nombreEmpleado, "RFC");
            emp.nombre = ResolverCampo(emp.nombre, BD("nombre"), result.Discrepancias, nombreEmpleado, "Nombre");
            emp.apellido_paterno = ResolverCampo(emp.apellido_paterno, BD("apellidoP"), result.Discrepancias, nombreEmpleado, "Apellido Paterno");
            emp.apellido_materno = ResolverCampo(emp.apellido_materno, BD("apellidoM"), result.Discrepancias, nombreEmpleado, "Apellido Materno");
            string curpBD = BD("curp");

            if (!string.IsNullOrWhiteSpace(curpBD))
            {
                string curpRuep = emp.cfdi.curp ?? "";

                if (curpRuep.Length < curpBD.Length && curpBD.StartsWith(curpRuep, StringComparison.OrdinalIgnoreCase))
                {
                    emp.cfdi.curp = curpBD;
                }
                else
                {
                    emp.cfdi.curp = ResolverCampo(emp.cfdi.curp, curpBD, result.Discrepancias, nombreEmpleado, "CURP");
                }
            }

            // ─────────────────────────────────────────────
            // DOMICILIO
            // ─────────────────────────────────────────────

            string tipoBD = BD("tipoVialidad");
            string nvialBD = BD("nombreDeVialidad");
            string dirBD = string.Join(" ", new[] { tipoBD, nvialBD }.Where(s => !string.IsNullOrWhiteSpace(s)));

            bool domicilioCompatible = DatosCompatibles(emp.cfdi.direccion, dirBD) && DatosCompatibles(emp.cfdi.tipo_vialidad, tipoBD) && DatosCompatibles(emp.cfdi.nombre_vialidad, nvialBD);

            if (domicilioCompatible)
            {
                emp.cfdi.tipo_vialidad = ResolverCampo(emp.cfdi.tipo_vialidad, tipoBD, result.Discrepancias, nombreEmpleado, "Tipo de vialidad");
                emp.cfdi.nombre_vialidad = ResolverCampo(emp.cfdi.nombre_vialidad, nvialBD, result.Discrepancias, nombreEmpleado, "Nombre de vialidad");

                string direccionCompleta = string.Join(" ", new[] { emp.cfdi.tipo_vialidad, emp.cfdi.nombre_vialidad }.Where(s => !string.IsNullOrWhiteSpace(s)));

                emp.cfdi.direccion = ResolverCampo(emp.cfdi.direccion, direccionCompleta, result.Discrepancias, nombreEmpleado, "Dirección");
            }
            else
            {
                result.Discrepancias.Add($"ID {emp.idEmpleado}: diferencia en la vialidad.\n" + $"RUEP: {emp.cfdi.direccion}\n" + $"BD: {dirBD}\n Se conservó la información local.");
            }
            emp.cfdi.no_exterior = ResolverCampo(emp.cfdi.no_exterior, BD("numeroExterior"), result.Discrepancias, nombreEmpleado, "Número Exterior");
            emp.cfdi.no_interior = ResolverCampo(emp.cfdi.no_interior, BD("numeroInterior"), result.Discrepancias, nombreEmpleado, "Número Interior");
            emp.cfdi.colonia = ResolverCampo(emp.cfdi.colonia, BD("nombreColonia"), result.Discrepancias, nombreEmpleado, "Colonia");
            emp.cfdi.estado = ResolverCampo(emp.cfdi.estado, BD("entidadFederativa"), result.Discrepancias, nombreEmpleado, "Estado");
            emp.cfdi.ciudad = ResolverCampo(emp.cfdi.ciudad, BD("nombreLocalidad"), result.Discrepancias, nombreEmpleado, "Localidad");
            emp.cfdi.delegacion = ResolverCampo(emp.cfdi.delegacion, BD("nombreMunicipio"), result.Discrepancias, nombreEmpleado, "Municipio");
            emp.cfdi.cp = ResolverCampo(emp.cfdi.cp, BD("cp"), result.Discrepancias, nombreEmpleado, "Código Postal");

            string entre = BD("entreCalle");
            string yc = BD("yCalle");
            string referenciasBD = string.Join(" / ", new[] { entre, yc }.Where(s => !string.IsNullOrWhiteSpace(s)));

            if (!string.IsNullOrWhiteSpace(referenciasBD))
            {
                emp.cfdi.referencias = ResolverCampo(emp.cfdi.referencias, referenciasBD, result.Discrepancias, nombreEmpleado, "Referencias");
            }
            emp.cfdi.estado_domicilio = ResolverCampo(emp.cfdi.estado_domicilio, BD("estadoDomicilio"), result.Discrepancias, nombreEmpleado, "Estado Domicilio");
            emp.cfdi.estado_cont_domicilio = ResolverCampo(emp.cfdi.estado_cont_domicilio, BD("estadoContDomicilio"), result.Discrepancias, nombreEmpleado, "Estado Contribuyente");

            // ─────────────────────────────────────────────
            // CONTACTO
            // ─────────────────────────────────────────────

            string correo = BD("correoElectronico");

            if (!string.IsNullOrWhiteSpace(correo))
            {
                string correoActual = emp.cfdi.correo_empresarial?.Trim() ?? "";

                bool sugerenciaCompatible = correoActual.EndsWith("@") && correo.StartsWith(correoActual, StringComparison.OrdinalIgnoreCase);
                bool formatoValido = System.Text.RegularExpressions.Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

                if (sugerenciaCompatible && formatoValido)
                {
                    emp.cfdi.correo_empresarial = correo;
                }
                else
                {
                    emp.cfdi.correo_empresarial = ResolverCampo(emp.cfdi.correo_empresarial, correo, result.Discrepancias, nombreEmpleado, "Correo empresarial");
                }

                if (!formatoValido)
                {
                    result.Discrepancias.Add($"ID {emp.idEmpleado}: el correo empresarial procedente de BD presenta un formato posiblemente incorrecto.");
                }
            }

            emp.datos_personales.lada = ResolverCampo(emp.datos_personales.lada, BD("ladaTel"), result.Discrepancias, nombreEmpleado, "LADA");
            emp.datos_personales.telefono_movil = ResolverCampo(emp.datos_personales.telefono_movil, BD("numeroTel"), result.Discrepancias, nombreEmpleado, "Teléfono");

            // ─────────────────────────────────────────────
            // SAT / FISCALES
            // ─────────────────────────────────────────────

            emp.datos_personales.actividad_economica = ResolverCampo(emp.datos_personales.actividad_economica, BD("actividadEconomica"), result.Discrepancias, nombreEmpleado, "Actividad Económica");
            emp.datos_personales.regimen_fiscal = ResolverCampo(emp.datos_personales.regimen_fiscal, BD("regimen"), result.Discrepancias, nombreEmpleado, "Régimen Fiscal");
            emp.cfdi.link_sat = ResolverCampo(emp.cfdi.link_sat, BD("link"), result.Discrepancias, nombreEmpleado, "Link SAT");

            // ─────────────────────────────────────────────
            // DETECCIÓN DE CAMBIOS
            // ─────────────────────────────────────────────

            bool cambio = !JToken.DeepEquals(estadoAnterior, JObject.FromObject(emp));

            if (cambio)
            {
                emp.fecha_ultima_mod = ahora;
                emp.modificado_por = "Sincronización BD";
            }

            return cambio;
        }

        private static RuepEmpleado CrearDesdeDB(int id, DataRow fila, string ahora)
        {
            string BD(string columna) => ObtenerDatoBD(fila, columna);

            string correo = BD("correoElectronico");
            string tipoBD = BD("tipoVialidad");
            string nvialBD = BD("nombreDeVialidad");
            string dirBD = string.Join(" ", new[] { tipoBD, nvialBD }.Where(s => !string.IsNullOrWhiteSpace(s)));                       

            return new RuepEmpleado
            {
                idEmpleado = id,
                nombre = BD("nombre"),
                apellido_paterno = BD("apellidoP"),
                apellido_materno = BD("apellidoM"),
                rfc = BD("rfc"),
                imss = "",
                fecha_alta = "",
                fecha_baja = "",
                ingresos = new RuepIngresos(),
                cfdi = new RuepCFDI
                {
                    curp = BD("curp"),
                    direccion = dirBD,
                    tipo_vialidad = tipoBD,
                    nombre_vialidad = nvialBD,
                    ciudad = BD("nombreLocalidad"),
                    no_exterior = BD("numeroExterior"),
                    no_interior = BD("numeroInterior"),
                    colonia = BD("nombreColonia"),
                    estado = BD("entidadFederativa"),
                    delegacion = BD("nombreMunicipio"),
                    cp = BD("cp"),
                    correo_empresarial = correo,
                    correo_personal = "",
                    estado_domicilio = BD("estadoDomicilio"),
                    estado_cont_domicilio = BD("estadoContDomicilio"),
                    referencias = string.Join(" / ", new[] { BD("entreCalle"), BD("yCalle") }.Where(s => !string.IsNullOrWhiteSpace(s))),
                    link_sat = BD("link"),
                    correo_empresa_predeterminado = false,
                },
                datos_personales = new RuepDatosPersonales
                {
                    lada = BD("ladaTel"),
                    telefono_movil = BD("numeroTel"),
                    actividad_economica = BD("actividadEconomica"),
                    regimen_fiscal = BD("regimen"),
                },
                fecha_ultima_mod = ahora,
                modificado_por = "Sincronización BD",
            };
        }

        private static string NormalizarIdentidad(string valor)
        {
            return RuepService.NormalizarIdentificador(valor);
        }

        private static string NormalizarRFC(string valor)
        {
            return RuepService.NormalizarRFCIdentificador(valor);
        }

        private static bool CoincideIdentidad(string valor1, string valor2)
        {
            return !string.IsNullOrWhiteSpace(valor1) && !string.IsNullOrWhiteSpace(valor2) && string.Equals(valor1, valor2, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IdentidadCompatible(RuepEmpleado empleado, DataRow fila)
        {
            string rfcRuep = NormalizarRFC(empleado.rfc);
            string curpRuep = NormalizarIdentidad(empleado.cfdi?.curp);
            string rfcBD = NormalizarRFC(fila["rfc"]?.ToString());
            string curpBD = NormalizarIdentidad(fila["curp"]?.ToString());
            bool coincideRFC = CoincideIdentidad(rfcRuep, rfcBD);
            bool coincideCURP = CoincideIdentidad(curpRuep, curpBD);
            bool conflictoRFC = rfcRuep.Length > 0 && rfcBD.Length > 0 && !coincideRFC;
            bool curpIncompletaCompatible = coincideRFC && curpRuep.Length > 0 && curpRuep.Length < curpBD.Length && curpBD.StartsWith(curpRuep, StringComparison.OrdinalIgnoreCase);
            bool conflictoCURP = curpRuep.Length > 0 && curpBD.Length > 0 && !coincideCURP && !curpIncompletaCompatible;

            return !conflictoRFC && !conflictoCURP && (coincideRFC || coincideCURP);
        }

        private static Dictionary<string, HashSet<int>> CrearIndiceIdentidad(IEnumerable<(int Id, string Clave)> registros)
        {
            var indice = new Dictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase);

            foreach (var registro in registros)
            {
                RegistrarIdentidad(indice, registro.Clave, registro.Id);
            }

            return indice;
        }

        private static void RegistrarIdentidad(Dictionary<string, HashSet<int>> indice, string clave, int id)
        {
            if (string.IsNullOrWhiteSpace(clave))
                return;

            if (!indice.TryGetValue(clave, out var ids))
            {
                ids = new HashSet<int>();
                indice[clave] = ids;
            }

            ids.Add(id);
        }

        private static bool IdentidadPerteneceAOtroId(Dictionary<string, HashSet<int>> indice, string clave, int id)
        {
            if (string.IsNullOrWhiteSpace(clave))
                return false;

            return indice.TryGetValue(clave, out var ids) && (ids.Count > 1 || !ids.Contains(id));
        }

        private static void ActualizarIndiceIdentidad(Dictionary<string, HashSet<int>> indice, string claveAnterior, string claveNueva, int id)
        {
            if (string.Equals(claveAnterior, claveNueva, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(claveAnterior) && indice.TryGetValue(claveAnterior, out var ids))
            {
                ids.Remove(id);

                if (ids.Count == 0)
                    indice.Remove(claveAnterior);
            }

            RegistrarIdentidad(indice, claveNueva, id);
        }

        private static SyncResult SincronizarPorRFC(RuepRoot root, DataTable dt, JObject documento)
        {
            RuepService.ValidarIdentificadores(root);

            var result = new SyncResult
            {
                SinCambios = root.personal.Count
            };

            string ahora = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            if (documento["personal"] is not JArray personalJson)
            {
                throw new InvalidDataException("RUEP.dat no contiene el arreglo personal.");
            }

            var empleadosPorId = root.personal.ToDictionary(e => e.idEmpleado);
            var registrosJson = personalJson.OfType<JObject>().ToDictionary(e => (int)e["idEmpleado"]);
            var filasValidas = new List<(int Id, DataRow Fila)>();

            // Validar IDs procedentes de SQL Server.
            foreach (DataRow fila in dt.Rows)
            {
                if (!int.TryParse(fila["idNomina"]?.ToString(), out int id) || id <= 0)
                {
                    result.Discrepancias.Add("Existe un registro en BD con ID de nómina inválido.");
                    continue;
                }
                filasValidas.Add((id, fila));
            }

            // Índices de identidad de SQL Server.
            var indiceRFCBD = CrearIndiceIdentidad(filasValidas.Select(x => (x.Id, NormalizarRFC(x.Fila["rfc"]?.ToString()))));
            var indiceCURPBD = CrearIndiceIdentidad(filasValidas.Select(x => (x.Id, NormalizarIdentidad(x.Fila["curp"]?.ToString()) )));

            // Índices de identidad de RUEP.
            var indiceRFCRuep = CrearIndiceIdentidad(root.personal.Select(e => (e.idEmpleado, NormalizarRFC(e.rfc))));
            var indiceCURPRuep = CrearIndiceIdentidad(root.personal.Select(e => (e.idEmpleado, NormalizarIdentidad(e.cfdi?.curp))));
            var grupos = filasValidas.GroupBy(x => x.Id).OrderBy(g => g.Key);

            foreach (var grupo in grupos)
            {
                int id = grupo.Key;

                // Nunca elegir arbitrariamente un duplicado.
                if (grupo.Count() != 1)
                {
                    result.Discrepancias.Add($"ID {id}: existen {grupo.Count()} registros en BD.");
                    continue;
                }

                DataRow fila = grupo.Single().Fila;

                string rfcBD = NormalizarRFC(fila["rfc"]?.ToString());
                string curpBD = NormalizarIdentidad(fila["curp"]?.ToString());

                // Revisar identidades asignadas a otros IDs en BD.
                bool identidadDuplicadaBD = IdentidadPerteneceAOtroId(indiceRFCBD, rfcBD, id) || IdentidadPerteneceAOtroId(indiceCURPBD, curpBD, id);

                if (identidadDuplicadaBD)
                {
                    result.Discrepancias.Add($"ID {id}: RFC o CURP asociado a otro ID en BD.");
                    continue;
                }

                // Revisar identidades asignadas a otros IDs en RUEP.
                bool identidadDuplicadaRuep = IdentidadPerteneceAOtroId(indiceRFCRuep, rfcBD, id) || IdentidadPerteneceAOtroId(indiceCURPRuep, curpBD, id);

                if (identidadDuplicadaRuep)
                {
                    result.Discrepancias.Add(
                        $"ID {id}: RFC o CURP asociado a otro empleado en RUEP.");

                    continue;
                }

                // =========================================
                // EMPLEADO EXISTENTE
                // =========================================

                if (empleadosPorId.TryGetValue(id, out RuepEmpleado empleado))
                {
                    if (!IdentidadCompatible(empleado, fila))
                    {
                        result.Discrepancias.Add($"ID {id}: la identidad de BD no coincide con RUEP.");

                        continue;
                    }

                    JObject antes = JObject.FromObject(empleado);

                    string rfcAnterior = NormalizarRFC(empleado.rfc);
                    string curpAnterior = NormalizarIdentidad(empleado.cfdi?.curp);

                    ActualizarCampos(empleado, fila, ahora, result, root.clave_empresa);
                    ActualizarIndiceIdentidad(indiceRFCRuep, rfcAnterior, NormalizarRFC(empleado.rfc), id);
                    ActualizarIndiceIdentidad(indiceCURPRuep, curpAnterior, NormalizarIdentidad(empleado.cfdi?.curp), id);

                    JObject despues = JObject.FromObject(empleado);

                    if (!JToken.DeepEquals(antes, despues))
                    {
                        empleado.fecha_ultima_mod = ahora;
                        empleado.modificado_por = "Sincronización BD";

                        despues = JObject.FromObject(empleado);

                        RuepService.AplicarDiferencias(antes, despues, registrosJson[id]);

                        result.Actualizados++;
                        result.SinCambios--;
                    }

                    continue;
                }

                string nombreBD = string.Join(" ", new[] { ObtenerDatoBD(fila, "apellidoP"), ObtenerDatoBD(fila, "apellidoM"), ObtenerDatoBD(fila, "nombre") }.Where(s => !string.IsNullOrWhiteSpace(s)));
                string fechaReferencia = fila.Table.Columns.Contains("fecha") && fila["fecha"] is DateTime fechaBD ? fechaBD.ToString("dd/MM/yyyy") : "No disponible";

                if (string.IsNullOrWhiteSpace(ObtenerDatoBD(fila, "nombre")))
                {
                    result.Discrepancias.Add($"ID {id}: empleado sin nombre registrado.");
                    continue;
                }

                result.PendientesAlta++;
                result.PersonalPendiente.Add($"ID {id} - {nombreBD}");
            }

            RuepService.ValidarIdentificadores(root);

            return result;
        }        

        private static string ResolverCampo(string ruepVal, string bdVal, List<string> discrepancias, string empleado, string campo)
        {
            string local = (ruepVal ?? "").Trim();
            string remoto = (bdVal ?? "").Trim();

            // BD no aporta información.
            if (string.IsNullOrWhiteSpace(remoto) || remoto.Equals("N/A", StringComparison.OrdinalIgnoreCase))
            {
                return ruepVal;
            }

            // Completar únicamente información pendiente.
            if (string.IsNullOrWhiteSpace(local))
                return remoto;

            // Conservar la información local.
            if (!string.Equals(local, remoto, StringComparison.OrdinalIgnoreCase))
            {
                discrepancias.Add($"{empleado} | {campo}\n" + $"RUEP: {local}\n" + $"BD: {remoto}");
            }
            return ruepVal;
        }


        // ── Utilidades ────────────────────────────────────────────────────
        private static string SnapShot(RuepEmpleado e) => string.Concat(e.rfc, e.nombre, e.apellido_paterno, e.apellido_materno, e.fecha_alta, e.cfdi?.curp,
            e.cfdi?.direccion, e.cfdi?.no_exterior, e.cfdi?.colonia, e.cfdi?.estado, e.cfdi?.delegacion, e.cfdi?.cp, e.cfdi?.estado_domicilio, e.cfdi?.estado_cont_domicilio,
            e.cfdi?.referencias, e.cfdi?.correo_empresarial, e.cfdi?.correo_personal, e.cfdi?.link_sat, e.datos_personales?.lada, e.datos_personales?.telefono_movil,
            e.datos_personales?.actividad_economica, e.datos_personales?.regimen_fiscal);
    }
}