using Nomina_2026_NET8;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Drawing;
using System.Threading.Tasks;

namespace NOMINA_2025
{
    public partial class FormEDICIONCENTRALPERSONAL : Form
    {
        private bool _consultandoBD;
        private RuepEmpleado _altaDesdeBD;

        // ── Márgenes de fecha ─────────────────────────────────────────────
        private static readonly TimeSpan MARGEN_FECHA_INGRESO = TimeSpan.FromDays(45);
        private static readonly TimeSpan MARGEN_FECHA_BAJA = TimeSpan.FromDays(45);

        // ── Estado ────────────────────────────────────────────────────────
        private List<EmpleadoCompleto> _empleados;
        private List<EmpleadoCompleto> _empleadosFiltrados;
        private Dictionary<Label, Control> _mapaCampos;
        private RuepService _personalService;
        private Dictionary<Control, string> _originalValues = new();
        private DateTime _fechaIngresoOriginalEdicion;
        private int? _idEmpleadoAntesDeCaptura;
        private bool _correoEmpresaPreferidoOriginal;

        private const int DECIMALES_CAPTURA_INGRESO = 2;
        private const decimal MAXIMO_INGRESO_CAPTURA = 922337203685477.58m;
        private bool _corrigiendoIngreso;
        private readonly Dictionary<TextBox, string> _ultimoTextoIngreso = new();

        private bool _mostrarConBaja = false;
        private bool _mostrarSinBaja = true;
        private EstadoUI _estadoActual;

        public string RutaRUEP { get; set; }
        public bool HuboCambios { get; private set; }

        // ── Flags de control ─────────────────────────────────────────────
        private bool _autogenerando = false;

        private string _prefijoRFCAutogenerado = "";
        private string _prefijoCURPAutogenerado = "";

        private bool _recalculando = false;
        private bool _cambiandoCorreo = false;
        private string _correoEmpresaSugerido = "";
        private bool _modoCapturaBaja = false;
        private bool _fechaBajaPendienteConfirmacion = false;

        // UMA desde RUEP — no hardcodeada
        private decimal UmaDiaria => _personalService?.DatosEmpresa?.uma_por_dia ?? 117.31m;

        // ── Calculadores ──────────────────────────────────────────────────
        private TablasTarifaRoot _tablasISR;
        private CalculadoraISR _calcISR;

        // ── Constantes para cálculos ──────────────────────────────────────
        private const int DECIMALES_CURRENCY_VB6 = 4;

        private bool _restaurandoVistaEmpleado = false;

        private enum EstadoUI { Lectura, VerCFDI, Edicion }

        private enum OrdenPersonal { Original, NombreAscendente, NombreDescendente, IdAscendente, IdDescendente, MasAntiguos, MasRecientes }

        private OrdenPersonal _ordenPersonal =
            OrdenPersonal.Original;

        public FormEDICIONCENTRALPERSONAL()
        {
            InitializeComponent();

            // Identificadores y datos de contacto sin máscara rígida.
            foreach (var campo in new[] { mskdRFC, mskdCURP, mskdNSS, mskdTelFijo, mskdTelMovil, mskdBANAMEX })
            {
                campo.Mask = "";
                campo.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            }

            mskdtxtNoExterior.Mask = "";
            mskdtxtNoInterior.Mask = "";

            // Validar longitudes al guardar, sin truncar datos.
            txtCP.MaxLength = 0;
            txtTelEmpr.MaxLength = 0;
            txtExt.MaxLength = 0;
        }

        private void FormEDICIONCENTRALPERSONAL_Load(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Now.Date;
            InicializarMapaCampos();
            chckbCorreoEmpresa.Enabled = false;
            chckbCorreoPersonal.Enabled = false;

            if (string.IsNullOrEmpty(RutaRUEP) || !System.IO.File.Exists(RutaRUEP))
            {
                MessageBox.Show("No se encontró el archivo RUEP.dat en el directorio seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            dtpFechaIngreso.MinDate = new DateTime(1940, 1, 1);
            dtpFechaIngreso.MaxDate = DateTime.Today.AddYears(1);
            dtpFechaIngreso.Value = hoy;
            dtpFechaBaja.Value = hoy;

            lblAntiguedadDelEmpleado.Text = "0 días";

            MostrarCampoFechaBaja(false, false);
            ConfigurarRangoFechaBaja();
            _modoCapturaBaja = false;

            try
            {
                _personalService = new RuepService(RutaRUEP);
                InicializarCalculadores();
                _empleados = _personalService.ObtenerTodos();
                _empleadosFiltrados = new List<EmpleadoCompleto>(_empleados);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No fue posible cargar el expediente de personal.\n\n" + ex.Message, "Error de lectura RUEP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            HabilitarCamposPersonales(true);
            InicializarDgvEditPersonal();
            CambiarEstadoUI(EstadoUI.Lectura);

            AplicarToUpperRecursivo(this);
            AplicarCursorInicioRecursivo(this);

            tsMostrarSinBaja.Checked = true;
            tsMostrarConBaja.Checked = false;
            tsMostrarAmbos.Checked = false;

            AplicarFiltros();
            AplicarRestriccionesCampos();
            ConfigurarTabIndex();
            ActualizarEstadoBotonBaja();
            ActualizarEstadoBotonReingreso();
        }

        private async Task ConsultarNuevosEmpleadosBD()
        {
            if (_consultandoBD || _estadoActual != EstadoUI.Lectura || _personalService?.DatosEmpresa == null)
            {
                return;
            }

            var empresa = _personalService.DatosEmpresa;
            string clave = empresa.clave_empresa ?? "";

            if (string.IsNullOrWhiteSpace(clave))
            {
                MessageBox.Show(this, "La empresa no tiene una clave de BD configurada.", "Consulta de personal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clave.Equals("GEOAMBIENTE", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Esta empresa no utiliza la sincronización con BD.", "Consulta de personal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Copia de los datos necesarios para comparar identidades.
            var personalLocal = _empleados.Select(e => new EmpleadoCompleto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                ApellidoP = e.ApellidoP,
                ApellidoM = e.ApellidoM,
                RFC = e.RFC,
                CURP = e.CURP,
                NSS = e.NSS
            }).ToList();

            int idEmpresa = empresa.idEmpresa;

            ResultadoConsultaPersonalBD resultado = null;

            _consultandoBD = true;

            tsConsultarNuevosBD.Text = "Consultando BD...";
            tsConsultarNuevosBD.Enabled = false;

            UseWaitCursor = true;
            Enabled = false;

            try
            {
                resultado = await Task.Run(() => BDSyncService.ConsultarNuevosEmpleados(clave, idEmpresa, personalLocal));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No fue posible consultar los nuevos empleados.\n\n" + ex.Message, "Consulta de personal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _consultandoBD = false;

                Enabled = true;
                UseWaitCursor = false;

                tsConsultarNuevosBD.Text = "Consultar nuevos empleados";

                ActualizarEstadoConsultaBD();
            }

            if (resultado != null)
            {
                MostrarConsultaNuevosBD(resultado);
            }
        }

        private EmpleadoCompleto CrearModeloAltaBD(RuepEmpleado registro, DateTime fechaAlta)
        {
            var cfdi = registro.cfdi;
            var datos = registro.datos_personales;

            return new EmpleadoCompleto
            {
                Id = registro.idEmpleado,
                Nombre = registro.nombre ?? "",
                ApellidoP = registro.apellido_paterno ?? "",
                ApellidoM = registro.apellido_materno ?? "",

                RFC = registro.rfc ?? "",
                CURP = cfdi?.curp ?? "",
                NSS = registro.imss ?? "",

                FechaAlta = fechaAlta.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                FechaBaja = "",
                EstatusLaboral = "ACTIVO",

                SalarioDiario = 0m,
                Viaticos = 0m,
                Otras = 0m,
                SalarioIntegrado = 0m,

                Direccion = cfdi?.direccion ?? "",
                TipoVialidad = cfdi?.tipo_vialidad ?? "",
                Colonia = cfdi?.colonia ?? "",
                Ciudad = cfdi?.ciudad ?? "",
                Municipio = cfdi?.delegacion ?? "",
                Estado = cfdi?.estado ?? "",
                CP = cfdi?.cp ?? "",

                NoExterior = cfdi?.no_exterior ?? "",
                NoInterior = cfdi?.no_interior ?? "",
                Referencias = cfdi?.referencias ?? "",

                EstadoDomicilio = cfdi?.estado_domicilio ?? "",
                EstadoContDomicilio = cfdi?.estado_cont_domicilio ?? "",
                EmailEmpresa = cfdi?.correo_empresarial ?? "",
                Email = cfdi?.correo_personal ?? "",
                CorreoEmpresaPredeterminado = cfdi?.correo_empresa_predeterminado ?? false,

                LADA = datos?.lada ?? "",
                TelefonoMovil = datos?.telefono_movil ?? "",
                TelefonoFijo = datos?.telefono_fijo ?? "",

                ActividadEconomica = datos?.actividad_economica ?? "",
                RegimenFiscal = datos?.regimen_fiscal ?? "",
                LinkSAT = cfdi?.link_sat ?? "",
                RiesgoIMSS = _personalService.DatosEmpresa.cfdi_nomina?.riesgo_imss ?? ""
            };
        }

        private void PrepararIncorporacionBD(RuepEmpleado registro, DateTime fechaAlta)
        {
            if (registro == null || _estadoActual != EstadoUI.Lectura)
            {
                return;
            }

            if (registro.idEmpleado <= 0 || _empleados.Any(e => e.Id == registro.idEmpleado))
            {
                MessageBox.Show(this, "El identificador del empleado ya no está disponible.", "Incorporación de personal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _idEmpleadoAntesDeCaptura = ObtenerEmpleadoActual()?.Id;
            _restaurandoVistaEmpleado = true;

            try
            {
                ConfigurarRangoHistorico();
                LimpiarFormulario();

                _altaDesdeBD = registro;

                EmpleadoCompleto modelo = CrearModeloAltaBD(registro, fechaAlta);

                CargarEmpleadoEnControles(modelo);

                // Conservar la LADA recibida como texto.
                mskdtxtLADATel.Text = modelo.LADA;
                dtpFechaIngreso.MaxDate = DateTime.Today.AddDays(45);

                _modoCapturaBaja = false;
                _fechaBajaPendienteConfirmacion = false;

                MostrarCampoFechaBaja(false, false);

                CambiarEstadoUI(EstadoUI.Edicion);

                btnReingresoEmpleado.Visible = false;
                btnReingresoEmpleado.Enabled = false;

                CaptureOriginalValues();
            }
            finally
            {
                _restaurandoVistaEmpleado = false;
            }

            ActualizarAntiguedadEmpleado();
            ActualizarEstadoBotonBaja();

            RecalcularSDIeISR();

            txtIngresoDiarioNormal.Focus();
        }

        private void MostrarConsultaNuevosBD(ResultadoConsultaPersonalBD resultado)
        {
            if (resultado == null)
                return;

            using var ventana = new FormConsultaPersonalBD();

            ventana.CargarResultados(resultado);

            if (ventana.ShowDialog(this) != DialogResult.OK || ventana.EmpleadoSeleccionado == null)
            {
                return;
            }

            PrepararIncorporacionBD(ventana.EmpleadoSeleccionado.Registro, ventana.FechaLaboralConfirmada);
        }

        private void ActualizarEstadoConsultaBD()
        {
            tsConsultarNuevosBD.Enabled = !_consultandoBD && _estadoActual == EstadoUI.Lectura && _personalService?.DatosEmpresa != null;
        }

        // ── Eventos de botones ────────────────────────────────────────────
        private void btnReingresoEmpleado_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIDActual.Text, out int id))
            {
                MessageBox.Show("Seleccione un empleado válido para reingresar.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var emp = _empleados.FirstOrDefault(x => x.Id == id);

            if (emp == null)
            {
                MessageBox.Show("No se encontró el empleado seleccionado.", "Empleado no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!EmpleadoTieneBaja(emp))
            {
                MessageBox.Show("Este empleado no tiene baja registrada, por lo tanto no aplica reingreso.", "Reingreso no aplicable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // =====================================================
            // PASO 9 - PROTEGER CAMBIOS PENDIENTES
            // =====================================================
            // No permitir realizar un reingreso mientras existan
            // modificaciones de otros campos sin guardar.
            // El movimiento laboral debe realizarse por separado.
            // =====================================================

            if (HayCambiosPendientes())
            {
                MessageBox.Show("Existen modificaciones pendientes en el expediente.\n\nAntes de realizar el reingreso, guarda o cancela la edición actual.\n\nDespués podrás registrar el movimiento laboral.",
                    "Cambios pendientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            // =====================================================
            // DATOS DEL EMPLEADO
            // =====================================================

            string nombreCompleto = $"{emp.ApellidoP} {emp.ApellidoM} {emp.Nombre}".Trim();

            // =====================================================
            // SELECCIONAR FECHA DE REINGRESO
            // =====================================================

            DialogResult fechaRespuesta = MessageBox.Show($"Se realizará el reingreso del siguiente empleado:\n\n" + $"ID: {emp.Id}\n" + $"Nombre: {nombreCompleto}\n\n" +
                $"Fecha de alta original: {emp.FechaAlta}\n" + $"Fecha de baja vigente: {FechaBajaVigente(emp)}\n\n¿Deseas usar la fecha de hoy como fecha de reingreso?\n\n" +
                "Sí = usar fecha de hoy\nNo = seleccionar una fecha específica\nCancelar = no realizar reingreso", "Reingresar empleado", MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

            if (fechaRespuesta == DialogResult.Cancel)
                return;

            DateTime fechaReingreso;

            if (fechaRespuesta == DialogResult.Yes)
            {
                fechaReingreso = DateTime.Today;
            }
            else
            {
                DateTime? fechaSeleccionada = PedirFechaReingreso(DateTime.Today);

                if (!fechaSeleccionada.HasValue)
                    return;

                fechaReingreso = fechaSeleccionada.Value.Date;
            }

            if (!TryLeerFechaLaboral(FechaAltaPeriodoVigente(emp), out DateTime altaAnterior) || !TryLeerFechaLaboral(FechaBajaVigente(emp), out DateTime bajaAnterior) || bajaAnterior.Date < altaAnterior.Date)
            {
                MessageBox.Show("El último periodo laboral contiene fechas incorrectas o incompletas.", "Reingreso no aplicable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (fechaReingreso.Date <= bajaAnterior.Date)
            {
                MessageBox.Show("La fecha de reingreso debe ser posterior a la última fecha de baja.\n\n " + $"Última baja: {bajaAnterior:dd/MM/yyyy}", "Fecha de reingreso incorrecta",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // =====================================================
            // PREGUNTAR SI SE RESPETA LA ANTIGÜEDAD
            // =====================================================

            DialogResult antiguedadRespuesta = MessageBox.Show("¿Deseas conservar la antigüedad reconocida del empleado?\n\nSí = conservar los periodos reconocidos anteriormente.\n" +
                "No = iniciar el reconocimiento desde el nuevo reingreso.\nCancelar = no realizar el reingreso.", "Antigüedad del reingreso", MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

            if (antiguedadRespuesta == DialogResult.Cancel)
                return;

            bool respetaAntiguedad = antiguedadRespuesta == DialogResult.Yes;

            // =====================================================
            // CONFIRMACIÓN FINAL
            // =====================================================

            DialogResult confirmar = MessageBox.Show($"Confirma el reingreso:\n\n" + $"Empleado: {nombreCompleto}\n" + $"Fecha de reingreso: {fechaReingreso:dd/MM/yyyy}\n" +
                $"Respeta antigüedad: {(respetaAntiguedad ? "Sí" : "No")}\n\nLa fecha de alta original y la fecha de baja original se conservarán.", "Confirmar reingreso",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (confirmar != DialogResult.OK)
                return;

            // =====================================================
            // REGISTRAR EL REINGRESO EN RUEP V9
            // =====================================================

            ReingresarEmpleado(emp, fechaReingreso, respetaAntiguedad);
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (_estadoActual != EstadoUI.Edicion)
                return;

            RestaurarLabels();

            // Identificar el expediente.
            if (!int.TryParse(txtIDActual.Text, out int id) || id <= 0)
            {
                MessageBox.Show("ID de empleado inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool esNuevo = !_empleados.Any(x => x.Id == id);

            if (_altaDesdeBD != null && (!esNuevo || _altaDesdeBD.idEmpleado != id))
            {
                MessageBox.Show(this, "El expediente ya no corresponde al empleado seleccionado desde BD.", "Incorporación de personal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Conservar la confirmación de baja pendiente.
            if (_fechaBajaPendienteConfirmacion && !_modoCapturaBaja)
            {
                MessageBox.Show("Todavía falta confirmar la fecha de baja.\n\nPresiona nuevamente el botón Dar de Baja para confirmar el movimiento, o pulsa Cancelar.", "Baja pendiente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // No guardar si no existen modificaciones.
            if (!esNuevo && !HayCambiosPendientes())
            {
                CambiarEstadoUI(EstadoUI.Lectura);
                _idEmpleadoAntesDeCaptura = null;
                return;
            }

            // Validaciones obligatorias.
            if (!ValidarFormulario(esNuevo))
                return;

            // Impedir identificadores duplicados.
            var duplicados = ValidarDuplicados(id, esNuevo);

            if (duplicados.Count > 0)
            {
                MessageBox.Show("No es posible guardar el registro. Se encontraron identificadores duplicados:\n\n• " + string.Join("\n• ", duplicados) + "\n\nCorrija los datos antes de continuar.",
                    "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Advertencias informativas.
            var advertencias = ObtenerAdvertenciasCaptura(esNuevo);

            string mensaje;
            string titulo;
            MessageBoxIcon icono;

            if (advertencias.Count > 0)
            {
                mensaje = "Se encontraron datos posiblemente incorrectos o incompletos:\n\n• " + string.Join("\n• ", advertencias) + "\n\n¿Desea guardar el registro de todas formas?";
                titulo = "Verificar datos del empleado";
                icono = MessageBoxIcon.Warning;
            }
            else
            {
                mensaje = "¿Deseas guardar los cambios realizados?";
                titulo = "Confirmación";
                icono = MessageBoxIcon.Question;
            }

            DialogResult respuesta = MessageBox.Show(mensaje, titulo, MessageBoxButtons.OKCancel, icono, MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.OK)
                return;

            // ── Persistir cambios ──────────────────────────
            var emp = _empleados.FirstOrDefault(x => x.Id == id);

            if (emp == null)
            {
                emp = _altaDesdeBD == null ? new EmpleadoCompleto { Id = id } : CrearModeloAltaBD(_altaDesdeBD, dtpFechaIngreso.Value.Date);
                _empleados.Add(emp);
            }

            try
            {
                AplicarCambiosAlEmpleado(emp, esNuevo);

                // El único destino del guardado es RUEP.dat.
                _personalService.GuardarCambios(_altaDesdeBD);
                HuboCambios = true;
            }
            catch (Exception ex)
            {
                // Restaurar el estado desde el archivo.
                // Evita mantener un alta fallida en memoria.
                try
                {
                    _personalService = new RuepService(RutaRUEP);
                    _empleados = _personalService.ObtenerTodos();
                    _empleadosFiltrados = new List<EmpleadoCompleto>(_empleados);

                    // Si falló un alta nueva, intentar regresar al empleado que estaba seleccionado antes.
                    // Si falló la edición de uno existente, recuperar ese mismo ID desde el archivo.
                    int? idRecuperar = esNuevo ? _idEmpleadoAntesDeCaptura : id;

                    RefrescarExpedienteVisible(idRecuperar);
                }
                catch (Exception recargaEx)
                {
                    MessageBox.Show("No fue posible recuperar el estado del expediente.\n\n" + recargaEx.Message, "Error de recuperación", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Close();
                    return;
                }

                MessageBox.Show("No fue posible guardar los cambios.\n\n" + ex.Message + "\n\nSe ha recargado el expediente desde RUEP.dat.", "Error de guardado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            RestaurarLabels();

            // Volver a mostrar el expediente correspondiente al empleado que acabamos de guardar.
            RefrescarExpedienteVisible(id);

            MessageBox.Show(esNuevo ? "Empleado agregado correctamente." : "Cambios guardados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancelarCambios_Click(object sender, EventArgs e)
        {
            if (_estadoActual != EstadoUI.Edicion)
                return;

            DialogResult respuesta = MessageBox.Show("¿Deseas cancelar la operación actual?\n\nLos cambios no guardados serán descartados.", "Cancelar cambios", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.OK)
                return;

            int? idRestaurar = _idEmpleadoAntesDeCaptura;

            RestaurarLabels();
            ConfigurarRangoHistorico();
            RefrescarExpedienteVisible(idRestaurar);
        }

        private void btnMostrarCFDI_Click(object sender, EventArgs e)
        {
            txtBuscarPersonal.Enabled = false;
            btnBuscarEnDGV.Enabled = false;

            CambiarEstadoUI(_estadoActual == EstadoUI.Lectura ? EstadoUI.VerCFDI : EstadoUI.Lectura);
        }

        private void btnModificarRegistro_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIDActual.Text, out int id) || !_empleados.Any(emp => emp.Id == id))
            {
                MessageBox.Show("Selecciona un empleado existente antes de modificar su expediente.", "Empleado no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _idEmpleadoAntesDeCaptura = id;

            ConfigurarTabIndex();
            HabilitarCamposPersonales(false);
            CambiarEstadoUI(EstadoUI.Edicion);

            // Guardar los valores originales para detectar cambios.
            CaptureOriginalValues();
        }

        private void btnAgregarEmpleado_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Deseas Agregar un nuevo Registro?\n\nLos Campos serán puestos en blanco para su llenado manual.", "Agregar Nuevo Registro",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Recordar el empleado previamente seleccionado.
            _idEmpleadoAntesDeCaptura = null;

            var filaAnterior = dgvEditPersonal.CurrentRow;

            if (filaAnterior != null && int.TryParse(filaAnterior.Cells["IdArchivo"].Value?.ToString(), out int idAnterior))
            {
                _idEmpleadoAntesDeCaptura = idAnterior;
            }

            LimpiarFormulario();
            ConfigurarRangoNuevoIngreso();
            HabilitarCamposPersonales(false);

            txtIDActual.Text = ObtenerSiguienteId().ToString();

            _modoCapturaBaja = false;
            MostrarCampoFechaBaja(false, false);

            ConfigurarTabIndex();
            CambiarEstadoUI(EstadoUI.Edicion);

            ActualizarAntiguedadEmpleado();

            txtNombre?.Focus();
            CaptureOriginalValues();
            ActualizarEstadoBotonBaja();

            btnReingresoEmpleado.Visible = false;
            btnReingresoEmpleado.Enabled = false;
        }

        private void btnBuscarEnDGV_Click(object sender, EventArgs e) => AplicarFiltros();

        private void btnDarDeBajaEmpleado_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIDActual.Text, out int id))
            {
                MessageBox.Show("Seleccione un empleado válido para dar de baja.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var emp = _empleados.FirstOrDefault(x => x.Id == id);

            if (emp == null)
            {
                MessageBox.Show("No es posible dar de baja un registro nuevo que aún no ha sido guardado.", "Registro no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!EmpleadoEstaActivo(emp))
            {
                MessageBox.Show("Este empleado ya se encuentra dado de baja.", "Empleado ya dado de baja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Segundo clic: confirmar fecha específica previamente seleccionada.
            if (_fechaBajaPendienteConfirmacion)
            {
                DialogResult confirmarFecha = MessageBox.Show($"Se asignará como fecha de baja el día {dtpFechaBaja.Value:dd/MM/yyyy}.\n\n" +
                    "El registro no se borrará, solamente se asignará una fecha de baja para no aparecer en las próximas quincenas.\n\n" + "¿Deseas confirmar esta fecha de baja?",
                    "Confirmar fecha de baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (confirmarFecha != DialogResult.Yes)
                    return;

                PrepararBajaConfirmada(dtpFechaBaja.Value.Date, editable: false);
                return;
            }

            DialogResult respuesta = MessageBox.Show("El registro no se borrará, solamente se asignará una fecha de baja para no aparecer en las próximas quincenas.\n\n" +
                "¿Deseas usar la fecha del día de hoy como fecha de baja?\n\nSí = usar fecha de hoy\nNo = seleccionar una fecha específica\nCancelar = no realizar baja",
                "Dar de baja empleado", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

            if (respuesta == DialogResult.Cancel)
            {
                _modoCapturaBaja = false;
                _fechaBajaPendienteConfirmacion = false;
                ActualizarEstadoBotonBaja();
                return;
            }

            if (respuesta == DialogResult.Yes)
            {
                PrepararBajaConfirmada(DateTime.Today, editable: false);
                return;
            }

            // Fecha específica: todavía NO se confirma baja.
            // El botón permanece visible para confirmar después de elegir fecha.
            _modoCapturaBaja = false;
            _fechaBajaPendienteConfirmacion = true;

            ConfigurarRangoFechaBaja();

            dtpFechaBaja.ShowCheckBox = false;
            dtpFechaBaja.Value = DateTime.Today;

            MostrarCampoFechaBaja(true, true);

            btnDarDeBajaEmpleado.Visible = true;
            btnDarDeBajaEmpleado.Enabled = true;

            dtpFechaBaja.Focus();

            MessageBox.Show("Selecciona la fecha de baja y vuelve a presionar el botón de baja para confirmar.", "Seleccionar fecha de baja", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ── Eventos de grid y búsqueda ────────────────────────────────────
        private void dgvEditPersonal_SelectionChanged(object sender, EventArgs e)
        {
            MostrarExpedienteSeleccionado();
        }

        private void txtBuscarPersonal_TextChanged(object sender, EventArgs e) => AplicarFiltros();

        // ── Eventos de toolbar (ordenamiento / filtros) ───────────────────
        private void tsAscendente_Click(object sender, EventArgs e)
        {
            _ordenPersonal = OrdenPersonal.NombreAscendente;
            AplicarFiltros();
        }


        private void tsDescendente_Click(object sender, EventArgs e)
        {
            _ordenPersonal = OrdenPersonal.NombreDescendente;
            AplicarFiltros();
        }

        private void tsMenorAMayor_Click(object sender, EventArgs e)
        {
            _ordenPersonal = OrdenPersonal.IdAscendente;
            AplicarFiltros();
        }

        private void tsMayorAMenor_Click(object sender, EventArgs e)
        {
            _ordenPersonal = OrdenPersonal.IdDescendente;
            AplicarFiltros();
        }

        private void tsMasAntiguos_Click(object sender, EventArgs e)
        {
            _ordenPersonal = OrdenPersonal.MasAntiguos;
            AplicarFiltros();
        }

        private void tsMasRecientes_Click(object sender, EventArgs e)
        {
            _ordenPersonal = OrdenPersonal.MasRecientes;
            AplicarFiltros();
        }

        private void tsMostrarConBaja_Click(object sender, EventArgs e)
        {
            _mostrarConBaja = true; _mostrarSinBaja = false;
            tsMostrarConBaja.Checked = true;
            tsMostrarSinBaja.Checked = tsMostrarAmbos.Checked = false;
            AplicarFiltros();
        }

        private void tsMostrarSinBaja_Click(object sender, EventArgs e)
        {
            _mostrarConBaja = false; _mostrarSinBaja = true;
            tsMostrarSinBaja.Checked = true;
            tsMostrarConBaja.Checked = tsMostrarAmbos.Checked = false;
            AplicarFiltros();
        }

        private void tsMostrarAmbos_Click(object sender, EventArgs e)
        {
            _mostrarConBaja = _mostrarSinBaja = true;
            tsMostrarAmbos.Checked = true;
            tsMostrarConBaja.Checked = tsMostrarSinBaja.Checked = false;
            AplicarFiltros();
        }

        // ── Eventos de cambio de texto ────────────────────────────────────
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            ConvertirMayusculas(sender, e);
            AutoGenerarClaves();
            AutoGenerarEmailEmpresa();
        }

        private void txtApellidoPaterno_TextChanged(object sender, EventArgs e)
        {
            ConvertirMayusculas(sender, e);
            AutoGenerarClaves();
            AutoGenerarEmailEmpresa();
        }

        private void txtApellidoMaterno_TextChanged(object sender, EventArgs e)
        {
            ConvertirMayusculas(sender, e);
            AutoGenerarClaves();
        }

        private void ChckbCorreo_CheckedChanged(object sender, EventArgs e)
        {
            if (_cambiandoCorreo) return;
            _cambiandoCorreo = true;

            if (sender == chckbCorreoEmpresa && chckbCorreoEmpresa.Checked)
                chckbCorreoPersonal.Checked = false;
            else if (sender == chckbCorreoPersonal && chckbCorreoPersonal.Checked)
                chckbCorreoEmpresa.Checked = false;

            if (!chckbCorreoEmpresa.Checked && !chckbCorreoPersonal.Checked)
                chckbCorreoEmpresa.Checked = true;

            _cambiandoCorreo = false;
        }

        // ── Métodos privados principales ──────────────────────────────────
        // Formatea un ingreso diario igual que VB6: sin decimales si es entero, con los decimales que tenga si no lo es. Sin relleno de ceros.
        // Ejemplos: 450 → "450", 450.23 → "450.23", 1266.67 → "1266.67"

        private static decimal RedondearCurrencyVB6(decimal valor)
        {
            return Math.Round(valor, DECIMALES_CURRENCY_VB6, MidpointRounding.AwayFromZero);
        }

        private static string NormalizarNumeroDecimal(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return "";

            string s = texto.Trim().Replace("$", "").Replace(" ", "");

            int lastDot = s.LastIndexOf('.');
            int lastComma = s.LastIndexOf(',');

            if (lastDot >= 0 && lastComma >= 0)
            {
                // Si trae ambos, el último separador se toma como decimal.
                s = lastComma > lastDot ? s.Replace(".", "").Replace(',', '.') : s.Replace(",", "");
            }
            else if (lastComma >= 0 && lastDot < 0)
            {
                // Solo coma: tratarla como decimal.
                s = s.Replace(",", ".");
            }
            else
            {
                // Solo punto o ninguno.
                s = s.Replace(",", "");
            }

            return s;
        }

        private static bool TryParseCurrencyVB6(string texto, out decimal valor)
        {
            valor = 0m;

            string normalizado = NormalizarNumeroDecimal(texto);

            if (string.IsNullOrWhiteSpace(normalizado))
                return true;

            if (!decimal.TryParse(normalizado, NumberStyles.Number | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out valor))
            {
                return false;
            }

            valor = RedondearCurrencyVB6(valor);
            return true;
        }

        private static decimal ParseCurrencyVB6(string texto)
        {
            return TryParseCurrencyVB6(texto, out decimal valor) ? valor : 0m;
        }

        // Para campos editables: muestra hasta 4 decimales, sin rellenar ceros.
        private static string FormatearIngreso(decimal valor)
        {
            valor = RedondearCurrencyVB6(valor);

            if (valor == 0m)
                return "";

            return valor.ToString("0.####", CultureInfo.InvariantCulture);
        }

        private void MostrarFechaLaboral(DateTimePicker control, string valor)
        {
            control.MinDate = new DateTime(1753, 1, 1);
            control.MaxDate = new DateTime(9998, 12, 31);

            if (TryLeerFechaLaboral(valor, out DateTime fecha) && fecha >= control.MinDate && fecha <= control.MaxDate)
            {
                control.CustomFormat = "dd/MM/yyyy";
                control.Value = fecha;
            }
            else
            {
                control.Value = DateTime.Today;

                // No mostrar una fecha que no pertenece al empleado.
                control.CustomFormat = "'Sin fecha'";
            }
        }

        // Centraliza la carga de un empleado en los controles del Form. Elimina la duplicación entre dgvEditPersonal_SelectionChanged y otras partes del Form.
        private void CargarEmpleadoEnControles(EmpleadoCompleto emp)
        {
            txtIDActual.Text = emp.Id.ToString();
            txtNombre.Text = emp.Nombre;
            txtApellidoPaterno.Text = emp.ApellidoP;
            txtApellidoMaterno.Text = emp.ApellidoM;
            mskdRFC.Text = emp.RFC;
            mskdCURP.Text = emp.CURP;
            mskdNSS.Text = emp.NSS;

            ConfigurarRangoHistorico();
            MostrarFechaLaboral(dtpFechaIngreso, emp.FechaAlta);

            ActualizarVisibilidadFechaBaja();
            ActualizarAntiguedadEmpleado();

            txtIngresoDiarioNormal.Text = FormatearIngreso(emp.SalarioDiario);
            txtViaticosDiarios.Text = FormatearIngreso(emp.Viaticos);
            txtOtrosDiarios.Text = FormatearIngreso(emp.Otras);

            txtCP.Text = emp.CP ?? "";
            txtEstado.Text = emp.Estado ?? "";
            txtMunicipio.Text = emp.Municipio ?? "";
            txtColonia.Text = emp.Colonia ?? "";

            // Recuperar la dirección completa desde RUEP V9.
            txtDireccionCompleta.Text = emp.Direccion ?? "";
            txtCorreoElectronicoPersonal.Text = emp.Email ?? "";
            txtEmailEmpresa.Text = emp.EmailEmpresa ?? "";
            mskdBANAMEX.Text = emp.Banamex ?? "";
            txtReferencias.Text = emp.Referencias ?? "";
            mskdtxtNoExterior.Text = emp.NoExterior ?? "";
            mskdtxtNoInterior.Text = emp.NoInterior ?? "";
            mskdTelFijo.Text = emp.TelefonoFijo ?? "";
            mskdTelMovil.Text = emp.TelefonoMovil ?? "";
            mskdtxtLADATel.Text = (emp.LADA ?? "").Replace("+", "");
            txtTelEmpr.Text = emp.TelefonoEmpresa ?? "";
            txtExt.Text = emp.Extension ?? "";
            txtActividadEcon.Text = emp.ActividadEconomica ?? "";
            txtRegimen.Text = emp.RegimenFiscal ?? "";

            // ── Ciudad / Departamento / Puesto / Riesgo IMSS / Link SAT ──────
            // Ya existían en EmpleadoCompleto pero no estaban conectados a controles.
            txtCiudad.Text = emp.Ciudad ?? "";
            txtDepartamento.Text = emp.Departamento ?? "";
            txtPuesto.Text = emp.Puesto ?? "";
            txtRiesgoIMSS.Text = emp.RiesgoIMSS ?? "";
            linklblSAT.Tag = emp.LinkSAT ?? "";

            bool enlaceDisponible = TryObtenerEnlaceSAT(out _);

            linklblSAT.Text = enlaceDisponible ? "Enlace de datos (SAT)" : "Enlace SAT no disponible";
            linklblSAT.Enabled = enlaceDisponible;
            linklblSAT.LinkVisited = false;
            linklblSAT.Tag = emp.LinkSAT ?? "";

            chckbCorreoEmpresa.Checked = emp.CorreoEmpresaPredeterminado;
            chckbCorreoPersonal.Checked = !emp.CorreoEmpresaPredeterminado;

            lblFechaUltimaMod.Text = string.IsNullOrWhiteSpace(emp.FechaUltimaMod) ? "Sin modificaciones registradas" : $"{emp.FechaUltimaMod}  —  {emp.ModificadoPor}";

            // Mantener la presentación actual del ISR estimadoy las rutinas de cálculo existentes.
            RecalcularSDIeISR();

            // Mostrar el SDI que realmente está guardado en RUEP V9, sin sustituirlo por el valor recalculado durante la selección.
            txtSalarioDiarioIntegrado.Text = emp.SalarioIntegrado.ToString("N2");
        }

        private bool TryObtenerEnlaceSAT(out Uri enlace)
        {
            string url = linklblSAT.Tag?.ToString()?.Trim() ?? "";
            return Uri.TryCreate(url, UriKind.Absolute, out enlace) && (enlace.Scheme == Uri.UriSchemeHttps || enlace.Scheme == Uri.UriSchemeHttp);
        }

        private void ActualizarCampoSiCambio(bool esNuevo, Control control, Action<string> asignar)
        {
            // En registros existentes, conservar el dato original si el usuario no cambió el control.
            if (!esNuevo && !ValorCambio(control))
                return;

            string valor;

            if (control == mskdtxtNoExterior || control == mskdtxtNoInterior)
            {
                valor = (control.Text ?? "").Trim();
            }
            else
            {
                valor = GetControlValue(control);
            }

            asignar(valor);
        }

        // Aplica los valores de los controles al objeto EmpleadoCompleto. Extraído de btnGuardarCambios para mayor claridad.
        private void AplicarCambiosAlEmpleado(EmpleadoCompleto emp, bool esNuevo)
        {
            string fechaAltaAnterior = emp.FechaAlta ?? "";
            string fechaAltaNueva = esNuevo ? dtpFechaIngreso.Value.ToString("dd/MM/yyyy") : fechaAltaAnterior;

            ActualizarCampoSiCambio(esNuevo, txtNombre, v => emp.Nombre = v);
            ActualizarCampoSiCambio(esNuevo, txtApellidoPaterno, v => emp.ApellidoP = v);
            ActualizarCampoSiCambio(esNuevo, txtApellidoMaterno, v => emp.ApellidoM = v);
            ActualizarCampoSiCambio(esNuevo, mskdRFC, v => emp.RFC = v);
            ActualizarCampoSiCambio(esNuevo, mskdCURP, v => emp.CURP = v);
            ActualizarCampoSiCambio(esNuevo, mskdNSS, v => emp.NSS = v);

            // El alta original de un empleado existente no debe alterarse mediante edición general.
            if (esNuevo)
            {
                emp.FechaAlta = fechaAltaNueva;
            }
            else if (!string.Equals(fechaAltaAnterior, fechaAltaNueva, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("La fecha de alta original no puede modificarse. Utiliza el procedimiento de reingreso cuando corresponda.");
            }

            if (esNuevo)
            {
                emp.EsReingreso = false;
                emp.FechaReingresoAlta = "";
                emp.FechaReingresoBaja = "";
                emp.RespetaAntiguedad = true;
                emp.EstatusLaboral = "ACTIVO";
            }

            if (_modoCapturaBaja)
            {
                string fechaBaja = dtpFechaBaja.Value.ToString("dd/MM/yyyy");

                if (emp.EsReingreso)
                {
                    emp.FechaReingresoBaja = fechaBaja;
                    emp.EstatusLaboral = "REINGRESO_BAJA";
                }
                else
                {
                    emp.FechaBaja = fechaBaja;
                    emp.EstatusLaboral = "BAJA";
                }
            }
            else if (string.IsNullOrWhiteSpace(emp.EstatusLaboral))
            {
                emp.EstatusLaboral = string.IsNullOrWhiteSpace(emp.FechaBaja) ? "ACTIVO" : "BAJA";
            }

            // Conservar los ingresos originales.
            decimal salarioAnterior = emp.SalarioDiario;
            decimal viaticosAnteriores = emp.Viaticos;
            decimal otrosAnteriores = emp.Otras;

            decimal salario = salarioAnterior;
            decimal viaticos = viaticosAnteriores;
            decimal otros = otrosAnteriores;

            // Actualizar únicamente importes modificados.
            if (esNuevo || ValorCambio(txtIngresoDiarioNormal))
            {
                salario = ParseCurrencyVB6(txtIngresoDiarioNormal.Text);
            }

            if (esNuevo || ValorCambio(txtViaticosDiarios))
            {
                viaticos = ParseCurrencyVB6(txtViaticosDiarios.Text);
            }

            if (esNuevo || ValorCambio(txtOtrosDiarios))
            {
                otros = ParseCurrencyVB6(txtOtrosDiarios.Text);
            }

            bool fechaIngresoCambio = !string.Equals(fechaAltaAnterior, fechaAltaNueva, StringComparison.Ordinal);

            // Detectar cambios numéricos reales.
            bool datosBaseSDICambiaron = esNuevo || fechaIngresoCambio || salario != salarioAnterior || viaticos != viaticosAnteriores || otros != otrosAnteriores;

            emp.SalarioDiario = salario;
            emp.Viaticos = viaticos;
            emp.Otras = otros;

            if (datosBaseSDICambiaron)
            {
                decimal totalDiario = RedondearCurrencyVB6(salario + viaticos + otros);

                int anioFiscal = _personalService?.DatosEmpresa?.ano_fiscal ?? DateTime.Today.Year;

                // VB6 Form alta:
                // antiguedad = empresa.ao - anoIngreso
                // If antiguedad < 1 Then antiguedad = 1
                DateTime fechaBase;

                if (esNuevo)
                {
                    fechaBase = dtpFechaIngreso.Value.Date;
                }
                else if (!TryLeerFechaLaboral(FechaBaseAntiguedad(emp), out fechaBase))
                {
                    throw new InvalidOperationException("No existe una fecha válida para determinar la antigüedad del empleado.");
                }

                int antiguedadAlta = ConstantesNomina.AntiguedadAltaEmpleadoVB6(fechaBase, anioFiscal);
                decimal factor = ConstantesNomina.FactorSDIPorAnioBase(antiguedadAlta);

                // VB6:
                // Text12.Text = Format((totalIngr * facto), z1$)
                decimal sdi = Math.Round(totalDiario * factor, 2, MidpointRounding.AwayFromZero);
                decimal tope = Math.Round(25m * UmaDiaria, 2, MidpointRounding.AwayFromZero);

                emp.SalarioIntegrado = Math.Min(sdi, tope);
                emp.ISR = 0m;

                if (_calcISR != null)
                {
                    try
                    {
                        var resultado = _calcISR.CalcularSegundaQuincena(totalDiario * 30m);
                        emp.ISR = Math.Max(resultado.ImpuestoCalculado, 0m);
                    }
                    catch
                    {
                        emp.ISR = 0m;
                    }
                }

                txtSalarioDiarioIntegrado.Text = emp.SalarioIntegrado.ToString("N2");
                txtISRMensual.Text = emp.ISR.ToString("N2");
            }


            // ================================================
            // DOMICILIO
            // ================================================
            ActualizarCampoSiCambio(esNuevo, txtCP, v => emp.CP = v);
            ActualizarCampoSiCambio(esNuevo, txtEstado, v => emp.Estado = v);
            ActualizarCampoSiCambio(esNuevo, txtMunicipio, v => emp.Municipio = v);
            ActualizarCampoSiCambio(esNuevo, txtCiudad, v => emp.Ciudad = v);
            ActualizarCampoSiCambio(esNuevo, txtColonia, v => emp.Colonia = v);
            if (esNuevo || ValorCambio(txtDireccionCompleta))
            {
                string direccionNueva = GetControlValue(txtDireccionCompleta);

                if (!string.Equals(emp.Direccion ?? "", direccionNueva, StringComparison.Ordinal))
                {
                    emp.Direccion = direccionNueva;

                    // Los componentes anteriores ya no son confiables.
                    emp.TipoVialidad = "";
                }
            }
            ActualizarCampoSiCambio(esNuevo, txtReferencias, v => emp.Referencias = v);
            ActualizarCampoSiCambio(esNuevo, mskdtxtNoExterior, v => emp.NoExterior = v);
            ActualizarCampoSiCambio(esNuevo, mskdtxtNoInterior, v => emp.NoInterior = v);

            // ================================================
            // CONTACTO PERSONAL
            // ================================================
            ActualizarCampoSiCambio(esNuevo, txtCorreoElectronicoPersonal, v => emp.Email = v);
            ActualizarCampoSiCambio(esNuevo, mskdTelFijo, v => emp.TelefonoFijo = v);
            ActualizarCampoSiCambio(esNuevo, mskdTelMovil, v => emp.TelefonoMovil = v);
            ActualizarCampoSiCambio(esNuevo, mskdtxtLADATel, v => emp.LADA = v);

            // ================================================
            // CONTACTO EMPRESARIAL
            // ================================================
            ActualizarCampoSiCambio(esNuevo, txtEmailEmpresa, v => emp.EmailEmpresa = v);
            ActualizarCampoSiCambio(esNuevo, txtTelEmpr, v => emp.TelefonoEmpresa = v);
            ActualizarCampoSiCambio(esNuevo, txtExt, v => emp.Extension = v);

            // ================================================
            // DATOS FISCALES Y LABORALES
            // ================================================
            ActualizarCampoSiCambio(esNuevo, txtActividadEcon, v => emp.ActividadEconomica = v);
            ActualizarCampoSiCambio(esNuevo, txtRegimen, v => emp.RegimenFiscal = v);
            ActualizarCampoSiCambio(esNuevo, txtDepartamento, v => emp.Departamento = v);
            ActualizarCampoSiCambio(esNuevo, txtPuesto, v => emp.Puesto = v);

            // RiesgoIMSS y LinkSAT no se reasignan.
            // Se conservan los valores actuales del expediente.

            // ================================================
            // BANAMEX
            // ================================================
            ActualizarCampoSiCambio(esNuevo, mskdBANAMEX, v => emp.Banamex = v);

            // ================================================
            // CORREO PREDETERMINADO
            // ================================================
            if (esNuevo || chckbCorreoEmpresa.Checked != _correoEmpresaPreferidoOriginal)
            {
                emp.CorreoEmpresaPredeterminado = chckbCorreoEmpresa.Checked;
            }

            emp.FechaUltimaMod = DateTime.Now.ToString("dd/MM/yyyy");
            emp.ModificadoPor = Environment.UserName;
        }

        // Unifica RecalcularSalarios + RecalcularYMostrar en un solo método
        private void RecalcularSDIeISR()
        {
            if (_recalculando) return;
            _recalculando = true;

            try
            {
                decimal salario = ParseCurrencyVB6(txtIngresoDiarioNormal.Text);
                decimal viaticos = ParseCurrencyVB6(txtViaticosDiarios.Text);
                decimal otras = ParseCurrencyVB6(txtOtrosDiarios.Text);
                decimal totalDiario = RedondearCurrencyVB6(salario + viaticos + otras);

                int anioFiscal = _personalService?.DatosEmpresa?.ano_fiscal ?? DateTime.Today.Year;
                if (!TryObtenerFechaBaseCalculo(out DateTime fechaBase))
                {
                    txtISRMensual.Text = "—";
                    return;
                }

                int antiguedadAlta = ConstantesNomina.AntiguedadAltaEmpleadoVB6(fechaBase, anioFiscal);

                decimal factor = ConstantesNomina.FactorSDIPorAnioBase(antiguedadAlta);
                decimal sdi = Math.Round(totalDiario * factor, 2, MidpointRounding.AwayFromZero);
                decimal tope = Math.Round(25m * UmaDiaria, 2, MidpointRounding.AwayFromZero);
                decimal integrado = Math.Min(sdi, tope);

                txtSalarioDiarioIntegrado.Text = integrado.ToString("N2");
                txtISRMensual.Text = "0.00";

                if (_calcISR != null)
                {
                    try
                    {
                        var resultado = _calcISR.CalcularSegundaQuincena(totalDiario * 30m);
                        decimal isrMensual = resultado.ImpuestoCalculado;
                        txtISRMensual.Text = isrMensual > 0m ? isrMensual.ToString("N2") : "0.00";
                    }
                    catch (InvalidOperationException)
                    {
                        txtISRMensual.Text = "0.00";
                    }
                }
            }
            finally
            {
                _recalculando = false;
            }
        }

        // Handler que conecta los TextBox de ingreso al recálculo
        private void RecalcularSalarios(object sender, EventArgs e)
        {
            if (_restaurandoVistaEmpleado || _estadoActual != EstadoUI.Edicion)
            {
                return;
            }

            RecalcularSDIeISR();
        }

        private void InicializarCalculadores()
        {
            try
            {
                _tablasISR = TarifasRepository.Obtener();
                _calcISR = new CalculadoraISR(_tablasISR);
            }
            catch (Exception ex)
            {
                _tablasISR = null;
                _calcISR = null;
                System.Diagnostics.Debug.WriteLine("[Calculadores] " + ex.Message);
            }
        }

        // ── Grid de empleados ─────────────────────────────────────────────

        private void InicializarDgvEditPersonal()
        {
            dgvEditPersonal.SuspendLayout();
            dgvEditPersonal.ReadOnly = true;
            dgvEditPersonal.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEditPersonal.MultiSelect = false;
            dgvEditPersonal.RowHeadersVisible = false;
            dgvEditPersonal.AutoGenerateColumns = false;
            dgvEditPersonal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn col in dgvEditPersonal.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.Resizable = DataGridViewTriState.True;
            }

            if (dgvEditPersonal.Columns.Contains("IdArchivo"))
                dgvEditPersonal.Columns["IdArchivo"].Visible = false;

            dgvEditPersonal.ResumeLayout();
        }

        private void CargarDgvDesdeLista(List<EmpleadoCompleto> lista)
        {
            if (_estadoActual == EstadoUI.Edicion)
                return;

            int? idPreferido = null;

            if (int.TryParse(txtIDActual.Text, out int id))
            {
                idPreferido = id;
            }

            bool restaurandoAnterior = _restaurandoVistaEmpleado;

            _restaurandoVistaEmpleado = true;

            dgvEditPersonal.SuspendLayout();

            try
            {
                dgvEditPersonal.Rows.Clear();

                foreach (var emp in lista)
                {
                    dgvEditPersonal.Rows.Add(emp.Id, emp.Id, $"{emp.ApellidoP} {emp.ApellidoM} {emp.Nombre}", emp.RFC, emp.CURP, emp.NSS);
                }

                var empleadoSeleccionado = lista.FirstOrDefault(e => e.Id == idPreferido) ?? lista.FirstOrDefault();

                if (empleadoSeleccionado != null)
                {
                    SeleccionarEmpleadoEnGrid(empleadoSeleccionado.Id);
                }
                else
                {
                    dgvEditPersonal.ClearSelection();
                    dgvEditPersonal.CurrentCell = null;
                }
            }
            finally
            {
                dgvEditPersonal.ResumeLayout();
                _restaurandoVistaEmpleado = restaurandoAnterior;
            }

            if (!_restaurandoVistaEmpleado)
            {
                MostrarExpedienteSeleccionado();
            }
        }

        private void MostrarExpedienteSeleccionado()
        {
            if (_restaurandoVistaEmpleado || _estadoActual == EstadoUI.Edicion || _empleados == null)
            {
                return;
            }

            _restaurandoVistaEmpleado = true;

            try
            {
                EmpleadoCompleto empleado = null;

                if (dgvEditPersonal.SelectedRows.Count > 0)
                {
                    var fila = dgvEditPersonal.SelectedRows[0];

                    if (int.TryParse(fila.Cells["IdArchivo"].Value?.ToString(), out int id))
                    {
                        empleado = _empleados.FirstOrDefault(e => e.Id == id);
                    }
                }

                _modoCapturaBaja = false;
                _fechaBajaPendienteConfirmacion = false;

                RestaurarLabels();

                if (empleado != null)
                {
                    CargarEmpleadoEnControles(empleado);
                }
                else
                {
                    LimpiarFormulario();
                    lblAntiguedadDelEmpleado.Text = "—";
                }

                HabilitarCamposPersonales(true);
                CaptureOriginalValues();
            }
            finally
            {
                _restaurandoVistaEmpleado = false;
            }

            ActualizarAccionesExpediente();

            ActualizarEstadoBotonBaja();
            ActualizarEstadoBotonReingreso();
        }

        private void ActualizarAccionesExpediente()
        {
            if (_estadoActual == EstadoUI.Edicion)
                return;

            bool hayEmpleado = _empleados != null && int.TryParse(txtIDActual.Text, out int id) && _empleados.Any(e => e.Id == id);

            btnModificarRegistro.Enabled = hayEmpleado;
            btnMostrarCFDI.Enabled = hayEmpleado || _estadoActual == EstadoUI.VerCFDI;
            btnAgregarEmpleado.Enabled = _empleados != null;

            if (!hayEmpleado)
            {
                labelFechaIngreso.Visible = false;
                dtpFechaIngreso.Visible = false;

                MostrarCampoFechaBaja(false, false);

                // MostrarCampoFechaBaja vuelve a mostrar el alta.
                labelFechaIngreso.Visible = false;
                dtpFechaIngreso.Visible = false;

                lblAntiguedadDelEmpleado.Text = "—";
            }
        }

        private void SeleccionarEmpleadoEnGrid(int id)
        {
            foreach (DataGridViewRow fila in dgvEditPersonal.Rows)
            {
                if (!int.TryParse(fila.Cells["IdArchivo"].Value?.ToString(), out int idFila))
                {
                    continue;
                }

                if (idFila != id)
                    continue;

                dgvEditPersonal.ClearSelection();

                // Mantener CurrentRow y SelectedRows apuntando al mismo empleado.
                dgvEditPersonal.CurrentCell = fila.Cells["NumeroEmpleado"];
                fila.Selected = true;

                return;
            }

            // Si el ID no está visible en el listado, no conservar una selección equivocada.
            dgvEditPersonal.ClearSelection();
            dgvEditPersonal.CurrentCell = null;
        }

        private void RefrescarExpedienteVisible(int? idPreferido)
        {
            _altaDesdeBD = null;
            _restaurandoVistaEmpleado = true;

            try
            {
                // Descartar movimientos que solamente estaban preparados en la interfaz.
                _modoCapturaBaja = false;
                _fechaBajaPendienteConfirmacion = false;

                CambiarEstadoUI(EstadoUI.Lectura);

                // Reconstruir el listado con los datos actualmente cargados en RuepService.
                AplicarFiltros();

                EmpleadoCompleto empleadoPreferido = null;

                if (idPreferido.HasValue)
                {
                    empleadoPreferido = _empleados.FirstOrDefault(emp => emp.Id == idPreferido.Value);
                }

                // Un empleado puede dejar de coincidir con el filtro después de una baja o reingreso.
                // En ese caso, mostrar ambos estados para conservar visible el expediente actualizado.
                if (empleadoPreferido != null && EmpleadoValidoParaMostrar(empleadoPreferido) && !_empleadosFiltrados.Any(emp => emp.Id == empleadoPreferido.Id))
                {
                    _mostrarConBaja = true;
                    _mostrarSinBaja = true;

                    tsMostrarConBaja.Checked = false;
                    tsMostrarSinBaja.Checked = false;
                    tsMostrarAmbos.Checked = true;
                    tsSinIngresoDiario.Checked = false;
                    txtBuscarPersonal.Clear();

                    AplicarFiltros();
                }

                EmpleadoCompleto empleadoVisible = null;

                if (empleadoPreferido != null)
                {
                    empleadoVisible = _empleadosFiltrados.FirstOrDefault(emp => emp.Id == empleadoPreferido.Id);
                }

                // Si se canceló un alta o el registro ya no existe, mostrar el primer empleado disponible.
                empleadoVisible ??= _empleadosFiltrados.FirstOrDefault();

                if (empleadoVisible != null)
                {
                    SeleccionarEmpleadoEnGrid(empleadoVisible.Id);

                    // Cargar explícitamente el empleado correcto.
                    CargarEmpleadoEnControles(empleadoVisible);
                }
                else
                {
                    // No dejar datos del empleado anterior cuando la lista está vacía.
                    dgvEditPersonal.ClearSelection();
                    dgvEditPersonal.CurrentCell = null;

                    LimpiarFormulario();
                    txtIDActual.Text = "";

                    HabilitarCamposPersonales(true);
                }

                // Registrar únicamente el estado que efectivamente quedó visible.
                CaptureOriginalValues();

                _idEmpleadoAntesDeCaptura = null;
            }
            finally
            {
                _restaurandoVistaEmpleado = false;
            }

            ActualizarEstadoBotonBaja();
            ActualizarEstadoBotonReingreso();
            ActualizarAccionesExpediente();
        }

        // ── Estado de la UI ───────────────────────────────────────────────

        private void CambiarEstadoUI(EstadoUI nuevoEstado)
        {
            _estadoActual = nuevoEstado;

            switch (nuevoEstado)
            {
                case EstadoUI.Lectura:
                    _modoCapturaBaja = false;
                    HabilitarCamposPersonales(true);
                    dgvEditPersonal.Visible = true;
                    panelCFDICompleto.Visible = false;
                    btnMostrarCFDI.Visible = true;
                    btnModificarRegistro.Visible = true;
                    btnGuardarCambios.Visible = false;
                    btnCancelarCambios.Visible = false;
                    txtBuscarPersonal.Enabled = true;
                    btnBuscarEnDGV.Enabled = true;
                    btnAgregarEmpleado.Enabled = true;
                    tsFiltrar.Enabled = true;
                    btnMostrarCFDI.Text = "Ver CFDI Completo";
                    break;

                case EstadoUI.VerCFDI:
                    _modoCapturaBaja = false;
                    HabilitarCamposPersonales(true);
                    dgvEditPersonal.Visible = false;
                    panelCFDICompleto.Visible = true;
                    btnMostrarCFDI.Visible = true;
                    btnModificarRegistro.Visible = true;
                    btnGuardarCambios.Visible = false;
                    btnCancelarCambios.Visible = false;
                    tsFiltrar.Enabled = false;
                    btnMostrarCFDI.Text = "Ocultar CFDI";
                    break;

                case EstadoUI.Edicion:
                    HabilitarCamposPersonales(false);
                    dgvEditPersonal.Visible = false;
                    panelCFDICompleto.Visible = true;
                    btnMostrarCFDI.Visible = false;
                    btnModificarRegistro.Visible = false;
                    btnGuardarCambios.Visible = true;
                    btnCancelarCambios.Visible = true;
                    txtBuscarPersonal.Enabled = false;
                    btnBuscarEnDGV.Enabled = false;
                    btnAgregarEmpleado.Enabled = false;
                    tsFiltrar.Enabled = false;
                    break;
            }

            // Lógica de fecha baja extraída — ya no se repite en los 3 casos
            ActualizarVisibilidadFechaBaja();
            ActualizarEstadoBotonBaja();
            ActualizarEstadoBotonReingreso();
            ActualizarAccionesExpediente();
            ActualizarEstadoConsultaBD();
        }

        /// Extraído de CambiarEstadoUI — eliminaba 90 líneas duplicadas.
        private void ActualizarVisibilidadFechaBaja()
        {
            if (_modoCapturaBaja || _fechaBajaPendienteConfirmacion)
            {
                return;
            }

            var empleado = ObtenerEmpleadoActual();

            bool tieneBaja = empleado != null && EmpleadoTieneBaja(empleado);

            MostrarCampoFechaBaja(tieneBaja, false);

            dtpFechaBaja.ShowCheckBox = false;

            if (tieneBaja)
            {
                MostrarFechaLaboral(dtpFechaBaja, FechaBajaVigente(empleado));
            }
            else
            {
                dtpFechaBaja.Checked = false;
            }
        }

        private void ActualizarEstadoBotonBaja()
        {
            if (btnDarDeBajaEmpleado == null)
                return;

            if (_estadoActual != EstadoUI.Edicion)
            {
                btnDarDeBajaEmpleado.Visible = false;
                btnDarDeBajaEmpleado.Enabled = false;
                return;
            }

            if (_modoCapturaBaja)
            {
                // Baja ya preparada. Debe obligar a Guardar o Cancelar.
                btnDarDeBajaEmpleado.Visible = false;
                btnDarDeBajaEmpleado.Enabled = false;
                return;
            }

            if (_fechaBajaPendienteConfirmacion)
            {
                // Se eligió fecha específica, pero falta confirmar.
                btnDarDeBajaEmpleado.Visible = true;
                btnDarDeBajaEmpleado.Enabled = true;
                return;
            }

            if (!int.TryParse(txtIDActual.Text, out int id))
            {
                btnDarDeBajaEmpleado.Visible = false;
                btnDarDeBajaEmpleado.Enabled = false;
                return;
            }

            var emp = _empleados.FirstOrDefault(x => x.Id == id);
            bool puedeDarBaja = emp != null && EmpleadoEstaActivo(emp);

            btnDarDeBajaEmpleado.Visible = puedeDarBaja;
            btnDarDeBajaEmpleado.Enabled = puedeDarBaja;
        }

        private void ActualizarEstadoBotonReingreso()
        {
            if (btnReingresoEmpleado == null)
                return;

            if (_estadoActual != EstadoUI.Edicion)
            {
                btnReingresoEmpleado.Visible = false;
                btnReingresoEmpleado.Enabled = false;
                return;
            }

            if (_modoCapturaBaja || _fechaBajaPendienteConfirmacion)
            {
                btnReingresoEmpleado.Visible = false;
                btnReingresoEmpleado.Enabled = false;
                return;
            }

            if (!int.TryParse(txtIDActual.Text, out int id))
            {
                btnReingresoEmpleado.Visible = false;
                btnReingresoEmpleado.Enabled = false;
                return;
            }

            var emp = _empleados.FirstOrDefault(x => x.Id == id);

            bool puedeReingresar =
                emp != null &&
                EmpleadoTieneBaja(emp);

            btnReingresoEmpleado.Visible = puedeReingresar;
            btnReingresoEmpleado.Enabled = puedeReingresar;
        }

        private void HabilitarCamposPersonales(bool soloLectura)
        {
            // La fecha de alta original solo puede capturarse cuando se está creando un empleado nuevo.
            // Los reingresos utilizan su propio procedimiento y no deben modificar la primera fecha de alta.
            bool esAltaNueva = int.TryParse(txtIDActual.Text, out int idActual) && _empleados != null && !_empleados.Any(emp => emp.Id == idActual);
            dtpFechaIngreso.Enabled = !soloLectura && esAltaNueva;
            txtNombre.ReadOnly = soloLectura;
            txtApellidoPaterno.ReadOnly = soloLectura;
            txtApellidoMaterno.ReadOnly = soloLectura;
            mskdRFC.ReadOnly = soloLectura;
            mskdCURP.ReadOnly = soloLectura;
            mskdNSS.ReadOnly = soloLectura;
            txtIngresoDiarioNormal.ReadOnly = soloLectura;
            txtViaticosDiarios.ReadOnly = soloLectura;
            txtOtrosDiarios.ReadOnly = soloLectura;
            txtSalarioDiarioIntegrado.ReadOnly = true;  // siempre calculado
            txtISRMensual.ReadOnly = true;  // siempre calculado
            txtReferencias.ReadOnly = soloLectura;
            mskdtxtNoExterior.ReadOnly = soloLectura;
            mskdtxtNoInterior.ReadOnly = soloLectura;
            txtCP.ReadOnly = soloLectura;
            txtEstado.ReadOnly = soloLectura;
            txtMunicipio.ReadOnly = soloLectura;
            txtColonia.ReadOnly = soloLectura;
            txtDireccionCompleta.ReadOnly = soloLectura;
            txtCorreoElectronicoPersonal.ReadOnly = soloLectura;
            mskdTelFijo.ReadOnly = soloLectura;
            mskdTelMovil.ReadOnly = soloLectura;
            mskdtxtLADATel.ReadOnly = soloLectura;
            txtEmailEmpresa.ReadOnly = soloLectura;
            txtTelEmpr.ReadOnly = soloLectura;
            txtExt.ReadOnly = soloLectura;
            txtActividadEcon.ReadOnly = soloLectura;
            txtRegimen.ReadOnly = soloLectura;
            mskdBANAMEX.ReadOnly = soloLectura;

            // ── Ciudad / Departamento / Puesto / Riesgo IMSS ──────────────
            txtCiudad.ReadOnly = soloLectura;
            txtDepartamento.ReadOnly = soloLectura;
            txtPuesto.ReadOnly = soloLectura;
            // El riesgo IMSS proviene de la configuración empresarial. Se muestra, pero no se modifica desde el empleado.
            txtRiesgoIMSS.ReadOnly = true;
            linklblSAT.Enabled = TryObtenerEnlaceSAT(out _);

            bool hayRegistro = !string.IsNullOrWhiteSpace(txtIDActual.Text);
            chckbCorreoEmpresa.Enabled = !soloLectura && hayRegistro;
            chckbCorreoPersonal.Enabled = !soloLectura && hayRegistro;
        }

        // ── Filtros de personal ───────────────────────────────────────────

        private void AplicarFiltros()
        {
            if (_empleados == null || _estadoActual == EstadoUI.Edicion)
            {
                return;
            }

            IEnumerable<EmpleadoCompleto> query = _empleados.Where(EmpleadoValidoParaMostrar);

            int empleadosSinIngreso = _empleados.Count(emp => EmpleadoValidoParaMostrar(emp) && EmpleadoEstaActivo(emp) && emp.SalarioDiario <= 0m);
            tsSinIngresoDiario.Text = $"Sin ingreso diario normal ({empleadosSinIngreso})";

            // Filtrar por estado laboral.
            if (_mostrarConBaja ^ _mostrarSinBaja)
            {
                bool buscarConBaja = _mostrarConBaja;

                query = query.Where(e => buscarConBaja ? EmpleadoTieneBaja(e) : EmpleadoEstaActivo(e));
            }

            // Filtrar empleados sin ingreso diario.
            if (tsSinIngresoDiario.Checked)
            {
                query = query.Where(emp => EmpleadoEstaActivo(emp) && emp.SalarioDiario <= 0m);
            }

            // Aplicar búsqueda.
            string texto = txtBuscarPersonal.Text.Trim();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                query = query.Where(e => CoincideBusquedaEmpleado(e, texto));
            }

            // Conservar el orden seleccionado.
            _empleadosFiltrados = AplicarOrdenPersonal(query).ToList();
            CargarDgvDesdeLista(_empleadosFiltrados);
        }

        private IEnumerable<EmpleadoCompleto> AplicarOrdenPersonal(IEnumerable<EmpleadoCompleto> empleados)
        {
            switch (_ordenPersonal)
            {
                case OrdenPersonal.NombreAscendente:
                    return empleados.OrderBy(e => e.ApellidoP).ThenBy(e => e.ApellidoM).ThenBy(e => e.Nombre).ThenBy(e => e.Id);

                case OrdenPersonal.NombreDescendente:
                    return empleados.OrderByDescending(e => e.ApellidoP).ThenByDescending(e => e.ApellidoM).ThenByDescending(e => e.Nombre).ThenBy(e => e.Id);

                case OrdenPersonal.IdAscendente:
                    return empleados.OrderBy(e => e.Id);

                case OrdenPersonal.IdDescendente:
                    return empleados.OrderByDescending(e => e.Id);

                case OrdenPersonal.MasAntiguos:
                    return empleados.OrderBy(e => ObtenerFechaAltaParaOrden(e) ?? DateTime.MaxValue).ThenBy(e => e.ApellidoP).ThenBy(e => e.ApellidoM).ThenBy(e => e.Nombre);

                case OrdenPersonal.MasRecientes:
                    return empleados.OrderByDescending(e => ObtenerFechaAltaParaOrden(e) ?? DateTime.MinValue).ThenBy(e => e.ApellidoP).ThenBy(e => e.ApellidoM).ThenBy(e => e.Nombre);

                default:
                    return empleados;
            }
        }

        private static DateTime? ObtenerFechaAltaParaOrden(EmpleadoCompleto emp)
        {
            if (emp == null || string.IsNullOrWhiteSpace(emp.FechaAlta))
                return null;

            if (DateTime.TryParseExact(emp.FechaAlta.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaAlta))
            {
                return fechaAlta;
            }

            return null;
        }

        private static bool EmpleadoEstaActivo(EmpleadoCompleto emp)
        {
            if (emp == null)
                return false;

            string estatus = (emp.EstatusLaboral ?? "").Trim().ToUpperInvariant();

            if (estatus == "ACTIVO" || estatus == "REINGRESO_ACTIVO")
                return true;

            if (estatus == "BAJA" || estatus == "REINGRESO_BAJA")
                return false;

            // Compatibilidad con RUEP antiguos.
            return string.IsNullOrWhiteSpace(emp.FechaBaja);
        }

        private static bool EmpleadoTieneBaja(EmpleadoCompleto emp)
        {
            return !EmpleadoEstaActivo(emp);
        }

        private static string FechaBajaVigente(EmpleadoCompleto emp)
        {
            if (emp == null)
                return "";

            if (emp.EsReingreso)
                return emp.FechaReingresoBaja ?? "";

            return emp.FechaBaja ?? "";
        }

        private EmpleadoCompleto ObtenerEmpleadoActual()
        {
            if (_empleados == null || !int.TryParse(txtIDActual.Text, out int id))
            {
                return null;
            }

            return _empleados.FirstOrDefault(e => e.Id == id);
        }

        private static bool TryLeerFechaLaboral(string valor, out DateTime fecha)
        {
            return DateTime.TryParseExact((valor ?? "").Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha);
        }

        private static string FechaAltaPeriodoVigente(EmpleadoCompleto empleado)
        {
            if (empleado == null)
                return "";

            return empleado.EsReingreso ? empleado.FechaReingresoAlta ?? "" : empleado.FechaAlta ?? "";
        }

        private static string FechaBaseAntiguedad(EmpleadoCompleto empleado)
        {
            if (empleado == null)
                return "";

            if (empleado.EsReingreso && !empleado.RespetaAntiguedad)
            {
                return empleado.FechaReingresoAlta ?? "";
            }

            return empleado.FechaAlta ?? "";
        }

        private bool TryCalcularAntiguedadEfectiva(EmpleadoCompleto empleado, DateTime fechaCorte, out int diasTrabajados, out string detalle)
        {
            diasTrabajados = 0;
            detalle = "";

            if (empleado == null)
                return false;

            var registro = _personalService?.DatosEmpresa?.personal?.FirstOrDefault(e => e.idEmpleado == empleado.Id);

            if (registro?.historial_laboral == null || registro.historial_laboral.Count == 0)
            {
                detalle = "No existe historial laboral disponible.";
                return false;
            }

            var periodos = registro.historial_laboral;

            if (periodos.Any(p => p == null))
            {
                detalle = "Existe un periodo laboral inválido.";
                return false;
            }

            var lineas = new List<string>();

            DateTime? bajaAnterior = null;

            int idAnterior = 0;
            int totalDias = 0;

            fechaCorte = fechaCorte.Date;

            for (int i = 0; i < periodos.Count; i++)
            {
                var periodo = periodos[i];

                if (periodo.idPeriodo <= idAnterior || !TryLeerFechaLaboral(periodo.fecha_alta, out DateTime alta))
                {
                    detalle = "El historial contiene periodos inválidos.";
                    return false;
                }

                alta = alta.Date;

                // Impedir periodos superpuestos.
                if (i > 0 && (!bajaAnterior.HasValue || alta <= bajaAnterior.Value))
                {
                    detalle = "Existen periodos laborales superpuestos.";
                    return false;
                }

                DateTime? baja = null;

                if (!string.IsNullOrWhiteSpace(periodo.fecha_baja))
                {
                    if (!TryLeerFechaLaboral(periodo.fecha_baja, out DateTime fechaBaja) || fechaBaja.Date < alta)
                    {
                        detalle = "Existe una fecha de baja inválida.";
                        return false;
                    }

                    baja = fechaBaja.Date;
                }

                // Considerar una baja preparada, aún sin guardar.
                if (i == periodos.Count - 1 && _modoCapturaBaja && !baja.HasValue)
                {
                    baja = dtpFechaBaja.Value.Date;

                    if (baja.Value < alta)
                    {
                        detalle = "La baja preparada es inválida.";
                        return false;
                    }
                }

                idAnterior = periodo.idPeriodo;
                bajaAnterior = baja;

                // No acumular periodos futuros.
                if (alta > fechaCorte)
                    continue;

                DateTime fin = baja.HasValue && baja.Value < fechaCorte ? baja.Value : fechaCorte;

                // Contar ambas fechas del periodo.
                int dias = (fin - alta).Days + 1;

                totalDias += dias;
                lineas.Add($"Periodo {periodo.idPeriodo}: " + $"{alta:dd/MM/yyyy} - {fin:dd/MM/yyyy}" + $" ({dias} días)");
            }

            diasTrabajados = totalDias;
            detalle = string.Join(Environment.NewLine, lineas);

            return true;
        }

        private bool TryCalcularAntiguedadReconocida(EmpleadoCompleto empleado, DateTime fechaCorte, out int diasReconocidos, out string modo)
        {
            diasReconocidos = 0;
            modo = "AUTOMATICA";
            fechaCorte = fechaCorte.Date;

            if (!TryCalcularAntiguedadEfectiva(empleado, fechaCorte, out int diasEfectivos, out _))
            {
                return false;
            }

            var registro = _personalService?.DatosEmpresa?.personal?.FirstOrDefault(e => e.idEmpleado == empleado.Id);
            var periodos = registro?.historial_laboral;

            if (periodos == null || periodos.Count == 0)
                return false;

            // Localizar el último reinicio de antigüedad vigente a la fecha consultada.
            int idUltimoReinicio = periodos[0].idPeriodo;

            DateTime? fechaUltimoReinicio = null;

            foreach (var periodo in periodos.Skip(1))
            {
                if (!TryLeerFechaLaboral(periodo.fecha_alta, out DateTime alta))
                {
                    return false;
                }

                if (alta.Date > fechaCorte)
                    continue;

                if (periodo.respeta_antiguedad == false)
                {
                    idUltimoReinicio = periodo.idPeriodo;
                    fechaUltimoReinicio = alta.Date;
                }
            }

            // =============================================
            // RECONOCIMIENTO MANUAL
            // =============================================

            var ajuste = empleado.AntiguedadReconocida;

            if (ajuste?.modo == "MANUAL")
            {
                var periodoAjustado = periodos.FirstOrDefault(p => p.idPeriodo == ajuste.idPeriodo);

                if (periodoAjustado == null || !TryLeerFechaLaboral(periodoAjustado.fecha_alta, out DateTime altaAjuste) || !TryLeerFechaLaboral(ajuste.fecha_corte,
                    out DateTime corteManual) || corteManual.Date < altaAjuste.Date || !ajuste.dias_reconocidos.HasValue || ajuste.dias_reconocidos.Value < 0 || ajuste.dias_reconocidos.Value > 3652058)
                {
                    return false;
                }

                bool ajusteVigente = ajuste.idPeriodo >= idUltimoReinicio && corteManual.Date <= fechaCorte;

                if (ajusteVigente)
                {
                    if (!TryCalcularAntiguedadEfectiva(empleado, corteManual, out int diasAlAjuste, out _))
                    {
                        return false;
                    }

                    int diasPosteriores = diasEfectivos - diasAlAjuste;

                    if (diasPosteriores < 0)
                        return false;

                    diasReconocidos = checked(ajuste.dias_reconocidos.Value + diasPosteriores);
                    modo = "MANUAL";

                    return true;
                }
            }

            // =============================================
            // RECONOCIMIENTO AUTOMÁTICO
            // =============================================

            if (fechaUltimoReinicio.HasValue && fechaUltimoReinicio.Value > DateTime.MinValue.Date)
            {
                DateTime corteAnterior = fechaUltimoReinicio.Value.AddDays(-1);

                if (!TryCalcularAntiguedadEfectiva(empleado, corteAnterior, out int diasAnteriores, out _))
                {
                    return false;
                }

                diasReconocidos = diasEfectivos - diasAnteriores;
                return diasReconocidos >= 0;
            }
            
            diasReconocidos = diasEfectivos;
            return true;
        }

        private bool TryObtenerFechaBaseCalculo(out DateTime fecha)
        {
            var empleado = ObtenerEmpleadoActual();

            if (empleado != null)
            {
                return TryLeerFechaLaboral(FechaBaseAntiguedad(empleado), out fecha);
            }

            fecha = dtpFechaIngreso.Value.Date;

            return _estadoActual == EstadoUI.Edicion && int.TryParse(txtIDActual.Text, out int id) && id > 0;
        }

        private bool EmpleadoValidoParaMostrar(EmpleadoCompleto e)
        {
            return e != null && e.Id > 0 && !string.IsNullOrWhiteSpace(e.Nombre);
        }

        // ── Validaciones ──────────────────────────────────────────────────

        private bool ValidarFormulario(bool esNuevo)
        {
            var errores = new List<string>();
            var camposError = new List<string>();

            // Identificación mínima del expediente.
            if ((esNuevo || ValorCambio(txtNombre)) && string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errores.Add("Debe ingresar el nombre del empleado.");
                camposError.Add(ObtenerNombreCampo(txtNombre));
            }

            // Validar únicamente ingresos nuevos o modificados.
            foreach (var campo in new[] { txtIngresoDiarioNormal, txtViaticosDiarios, txtOtrosDiarios })
            {
                if (!esNuevo && !ValorCambio(campo))
                    continue;

                if (!TryParseIngresoCaptura(campo.Text, out _))
                {
                    string nombre = ObtenerNombreCampo(campo);
                    errores.Add($"{nombre}: ingrese un importe válido con un máximo de dos decimales.");
                    camposError.Add(nombre);
                }
            }

            bool requiereCalculoIngresos = esNuevo || ValorCambio(txtIngresoDiarioNormal) || ValorCambio(txtViaticosDiarios) || ValorCambio(txtOtrosDiarios);

            if (requiereCalculoIngresos && !TryObtenerFechaBaseCalculo(out _))
            {
                errores.Add("No existe una fecha de alta válida para calcular el salario integrado.");
            }

            if (errores.Count == 0)
                return true;

            MostrarErroresEnLabels(camposError);
            MessageBox.Show("No es posible guardar el registro:\n\n• " + string.Join("\n• ", errores), "Datos incorrectos", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return false;
        }

        private List<string> ObtenerAdvertenciasCaptura(bool esNuevo)
        {
            var advertencias = new List<string>();
            var camposAdvertencia = new List<string>();

            void Revisar(Control campo, string nombre, Func<string, bool> validar, string formatoEsperado, bool avisarSiVacio = false)
            {
                if (!esNuevo && !ValorCambio(campo))
                    return;

                string valor = GetControlValue(campo);

                if (EsVacioOGuion(valor))
                {
                    if (avisarSiVacio)
                    {
                        advertencias.Add($"{nombre}: no capturado.");
                        camposAdvertencia.Add(ObtenerNombreCampo(campo));
                    }
                    return;
                }

                if (!validar(valor))
                {
                    advertencias.Add($"{nombre}: {formatoEsperado}");
                    camposAdvertencia.Add(ObtenerNombreCampo(campo));
                }
            }

            // Identificadores.
            Revisar(mskdRFC, "RFC", ValidarRFC, "formato incorrecto o incompleto. Se esperan 13 caracteres.", true);
            Revisar(mskdCURP, "CURP", ValidarCURP, "formato incorrecto o incompleto. Se esperan 18 caracteres.", true);
            Revisar(mskdNSS, "NSS", v => Regex.IsMatch(v, @"^[0-9]{11}$"), "se esperan 11 dígitos.", true);

            // Domicilio.
            Revisar(txtCP, "Código postal", v => Regex.IsMatch(v, @"^[0-9]{5}$"), "se esperan 5 dígitos.", true);

            // Teléfonos.
            Revisar(mskdTelMovil, "Teléfono móvil personal", ValidarTelefono, "se esperan 10 dígitos.");
            Revisar(mskdTelFijo, "Teléfono fijo personal", ValidarTelefono, "se esperan 10 dígitos.");
            Revisar(txtTelEmpr, "Teléfono de empresa", ValidarTelefono, "se esperan 10 dígitos.");
            Revisar(txtExt, "Extensión", v => Regex.IsMatch(v, @"^[0-9]{1,5}$"), "se esperan de 1 a 5 dígitos.");

            // Correos.
            Revisar(txtCorreoElectronicoPersonal, "Correo personal", ValidarEmail, "formato de correo electrónico incorrecto.");
            if (esNuevo || ValorCambio(txtEmailEmpresa))
            {
                string correo = GetControlValue(txtEmailEmpresa);

                if (string.IsNullOrWhiteSpace(correo))
                {
                    advertencias.Add("Correo empresarial: pendiente de capturar.");
                    camposAdvertencia.Add(ObtenerNombreCampo(txtEmailEmpresa));
                }
                else if (correo.EndsWith("@"))
                {
                    advertencias.Add("Correo empresarial: falta completar el dominio.");
                    camposAdvertencia.Add(ObtenerNombreCampo(txtEmailEmpresa));
                }
                else if (!ValidarEmail(correo))
                {
                    advertencias.Add("Correo empresarial: formato posiblemente incorrecto.");
                    camposAdvertencia.Add(ObtenerNombreCampo(txtEmailEmpresa));
                }
            }

            // Tarjeta bancaria.
            Revisar(mskdBANAMEX, "Tarjeta Banamex", ValidarNumTarjeta, "se esperan 16 dígitos.");

            // Ingreso diario pendiente o igual a cero.
            if ((esNuevo || ValorCambio(txtIngresoDiarioNormal)) && TryParseIngresoCaptura(txtIngresoDiarioNormal.Text, out decimal ingreso) && ingreso == 0m)
            {
                advertencias.Add("Ingreso diario normal: pendiente de capturar o igual a cero.");
                camposAdvertencia.Add(ObtenerNombreCampo(txtIngresoDiarioNormal));
            }

            if ((esNuevo || ValorCambio(txtIngresoDiarioNormal)) && string.IsNullOrWhiteSpace(txtIngresoDiarioNormal.Text))
            {
                advertencias.Add("Ingreso diario normal: no capturado. Se almacenará como cero.");
                camposAdvertencia.Add(ObtenerNombreCampo(txtIngresoDiarioNormal));
            }

            MostrarAdvertenciasEnLabels(camposAdvertencia.Distinct().ToList());

            return advertencias;
        }

        private List<string> ValidarDuplicados(int id, bool esNuevo)
        {
            EmpleadoCompleto anterior = esNuevo ? null : _empleados.FirstOrDefault(e => e.Id == id);

            // Representar exactamente los datos que se guardarán.
            var candidato = new EmpleadoCompleto
            {
                Id = id,
                RFC = esNuevo || ValorCambio(mskdRFC) ? GetControlValue(mskdRFC) : anterior?.RFC,
                CURP = esNuevo || ValorCambio(mskdCURP) ? GetControlValue(mskdCURP) : anterior?.CURP,
                NSS = esNuevo || ValorCambio(mskdNSS) ? GetControlValue(mskdNSS) : anterior?.NSS
            };

            return RuepService.BuscarDuplicadosIdentidad(_empleados, candidato, anterior);
        }

        // ── Labels de error y advertencia ────────────────────────────────

        private void InicializarMapaCampos()
        {
            _mapaCampos = new Dictionary<Label, Control>
            {
                { lblNombres,             txtNombre },
                { lblApellidoPaterno,     txtApellidoPaterno },
                { lblApellidoMaterno,     txtApellidoMaterno },
                { lblRFC,                 mskdRFC },
                { lblCURP,                mskdCURP },
                { lblNSS,                 mskdNSS },
                { lblIngresoDiarioNormal, txtIngresoDiarioNormal },
                { lblViaticosDiarios,     txtViaticosDiarios },
                { lblOtrosDiariosFijos,   txtOtrosDiarios },
                { lblSalarioDiarioIntegrado, txtSalarioDiarioIntegrado },
                { lblMunicipio,           txtMunicipio },
                { lblNoExterior,          mskdtxtNoExterior },
                { lblNoInterior,          mskdtxtNoInterior },
                { lblColonia,             txtColonia },
                { lblCP,                  txtCP },
                { lblReferencias,         txtReferencias },
                { lblTelefonoMovilPersonal, mskdTelMovil },
                { lblTelefonoFijoPersonal,  mskdTelFijo },
                { lblTelefonoEmpresa,     txtTelEmpr },
                { lblExtensionEmpresa,    txtExt },
                { lblLADA,                mskdtxtLADATel },
                { lblActividadEconomica,  txtActividadEcon },
                { lblRegimen,             txtRegimen },
                { lblEmailPersonal,       txtCorreoElectronicoPersonal },
                { lblEmailEmpresa,        txtEmailEmpresa },
                { lblBanamex,             mskdBANAMEX },
            };

            foreach (var ctrl in _mapaCampos.Values)
            {
                ctrl.TextChanged -= Control_TextChanged_QuitarError;
                ctrl.TextChanged += Control_TextChanged_QuitarError;
            }
        }

        // Separados: errores (rojo) vs advertencias (naranja)
        private void MostrarErroresEnLabels(List<string> campos) => MarcarLabels(campos, Color.Red);
        private void MostrarAdvertenciasEnLabels(List<string> campos) => MarcarLabels(campos, Color.DarkOrange);

        private void MarcarLabels(List<string> campos, Color color)
        {
            foreach (var campo in campos)
            {
                var pair = _mapaCampos.FirstOrDefault(kv => kv.Key.Text.Replace("* ", "").Trim().Equals(campo, StringComparison.OrdinalIgnoreCase));

                if (!pair.Equals(default(KeyValuePair<Label, Control>)))
                {
                    pair.Key.Text = "* " + pair.Key.Text.Replace("* ", "");
                    pair.Key.ForeColor = color;
                }
            }
        }

        private void RestaurarLabels()
        {
            foreach (var lbl in _mapaCampos.Keys)
            {
                lbl.ForeColor = SystemColors.ControlText;
                lbl.Text = lbl.Text.Replace("* ", "");
            }
        }

        private void Control_TextChanged_QuitarError(object sender, EventArgs e)
        {
            var ctrl = sender as Control;
            if (ctrl == null) return;

            var pair = _mapaCampos.FirstOrDefault(kv => kv.Value == ctrl);
            if (!pair.Equals(default(KeyValuePair<Label, Control>)))
            {
                pair.Key.ForeColor = SystemColors.ControlText;
                pair.Key.Text = pair.Key.Text.Replace("* ", "");
            }
        }

        // ── Snapshot para detección de cambios ────────────────────────────

        private void CaptureOriginalValues()
        {
            _originalValues.Clear();

            // Guardar valores originales del mapa principal.
            foreach (var kv in _mapaCampos)
            {
                _originalValues[kv.Value] = (kv.Value.Text ?? "").Trim();
            }

            // Controles adicionales que participan en el guardado y que no están incluidos en _mapaCampos.
            Control[] adicionales =
            {
                txtEstado,
                txtDireccionCompleta,
                txtCiudad,
                txtDepartamento,
                txtPuesto
            };

            foreach (Control control in adicionales)
            {
                _originalValues[control] = (control.Text ?? "").Trim();
            }

            _originalValues[txtIDActual] = (txtIDActual.Text ?? "").Trim();

            // Guardar el estado original de la preferencia de correo empresarial.
            _correoEmpresaPreferidoOriginal = chckbCorreoEmpresa.Checked;

            // Guardar la fecha de ingreso que se muestra antes de iniciar la modificación.
            _fechaIngresoOriginalEdicion = dtpFechaIngreso.Value.Date;

            foreach (var campo in new[] { txtIngresoDiarioNormal, txtViaticosDiarios, txtOtrosDiarios })
            {
                _ultimoTextoIngreso[campo] = campo.Text;
            }
        }

        private bool HayCambiosPendientes()
        {
            if (_estadoActual != EstadoUI.Edicion)
                return false;

            // Movimientos laborales preparados y no guardados.
            if (_modoCapturaBaja || _fechaBajaPendienteConfirmacion)
                return true;

            // Comparar los controles con la captura original.
            foreach (var campo in _originalValues)
            {
                Control control = campo.Key;

                // No considerar campos informativos o calculados.
                if (control == txtIDActual || control == txtSalarioDiarioIntegrado || control == txtISRMensual)
                {
                    continue;
                }

                string original = campo.Value ?? "";
                string actual = (control.Text ?? "").Trim();

                if (!string.Equals(original, actual, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            // Fecha original de ingreso mostrada.
            if (dtpFechaIngreso.Value.Date != _fechaIngresoOriginalEdicion)
            {
                return true;
            }

            // Preferencia de correo electrónico.
            if (chckbCorreoEmpresa.Checked != _correoEmpresaPreferidoOriginal)
            {
                return true;
            }

            return false;
        }

        // Helper para comparar valor actual vs original
        private bool ValorCambio(Control c) => !string.Equals(_originalValues.ContainsKey(c) ? (_originalValues[c] ?? "") : "", (c.Text ?? "").Trim(), StringComparison.Ordinal);

        // ── Autogeneración de claves ──────────────────────────────────────

        private void AutoGenerarClaves()
        {
            // Conservar los datos procedentes de BD.
            if (_altaDesdeBD != null)
                return;

            if (_estadoActual != EstadoUI.Edicion || _restaurandoVistaEmpleado || _autogenerando || _empleados == null)
            {
                return;
            }

            if (!int.TryParse(txtIDActual.Text, out int idActual))
            {
                return;
            }

            // Solo generar durante un alta nueva.
            if (_empleados.Any(emp => emp.Id == idActual))
                return;

            _autogenerando = true;

            try
            {
                string prefijo = GenerarRFCBasico(txtNombre.Text, txtApellidoPaterno.Text, txtApellidoMaterno.Text);

                ActualizarPrefijo(mskdRFC, prefijo, ref _prefijoRFCAutogenerado);
                ActualizarPrefijo(mskdCURP, prefijo, ref _prefijoCURPAutogenerado);
            }
            finally
            {
                _autogenerando = false;
            }
        }

        private void AutoGenerarEmailEmpresa()
        {
            // Conservar los datos procedentes de BD.
            if (_altaDesdeBD != null)
                return;

            if (_estadoActual != EstadoUI.Edicion || _restaurandoVistaEmpleado || _empleados == null)
            {
                return;
            }

            if (!int.TryParse(txtIDActual.Text, out int id))
                return;

            // Solo sugerir correos durante un alta manual.
            if (_empleados.Any(x => x.Id == id))
                return;

            string primerNombre = LimpiarTextoEmail(txtNombre.Text.Trim().Split(' ').FirstOrDefault() ?? "");
            string apellido = LimpiarTextoEmail(txtApellidoPaterno.Text.Trim().Split(' ').FirstOrDefault() ?? "");
            string actual = txtEmailEmpresa.Text.Trim();

            bool contieneSugerencia = !string.IsNullOrEmpty(_correoEmpresaSugerido) && string.Equals(actual, _correoEmpresaSugerido, StringComparison.OrdinalIgnoreCase);

            // Respetar correos escritos manualmente.
            if (actual.Length > 0 && !contieneSugerencia)
            {
                _correoEmpresaSugerido = "";
                return;
            }

            if (string.IsNullOrWhiteSpace(primerNombre) || string.IsNullOrWhiteSpace(apellido))
            {
                if (contieneSugerencia)
                    txtEmailEmpresa.Clear();

                _correoEmpresaSugerido = "";
                return;
            }

            string sugerencia = $"{primerNombre}.{apellido}@";

            if (actual == sugerencia)
                return;

            _correoEmpresaSugerido = sugerencia;

            txtEmailEmpresa.Text = sugerencia;
            txtEmailEmpresa.SelectionStart = txtEmailEmpresa.TextLength;
            txtEmailEmpresa.SelectionLength = 0;
        }

        private static string GenerarRFCBasico(string nombre, string apP, string apM)
        {
            nombre = LimpiarTexto(nombre ?? "");
            apP = LimpiarTexto(apP ?? "");
            apM = LimpiarTexto(apM ?? "");

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apP) || string.IsNullOrWhiteSpace(apM))
            {
                return "";
            }

            string[] nombres = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (nombres.Length == 0)
                return "";

            string nombreUsado = nombres[0];

            // Considerar nombres compuestos comunes.
            if (nombres.Length > 1 && (nombreUsado == "JOSE" || nombreUsado == "MARIA"))
            {
                nombreUsado = nombres[1];
            }

            string prefijo = $"{apP[0]}" + $"{ObtenerVocalInterna(apP)}" + $"{apM[0]}" + $"{nombreUsado[0]}";

            // Generar solamente una sugerencia alfabética.
            return Regex.IsMatch(prefijo, @"^[A-Z]{4}$") ? prefijo : "";
        }

        private static string ObtenerVocalInterna(string texto)
        {
            foreach (char c in texto.Skip(1))
                if ("AEIOU".Contains(c)) return c.ToString();
            return "X";
        }

        private static string LimpiarTexto(string texto) => texto.ToUpper().Trim().Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U");

        private static string LimpiarTextoEmail(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return "";
            return Regex.Replace(texto.ToLower().Trim().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u").Replace("ü", "u").Replace("ñ", "n"), @"[^a-z0-9]", "");
        }

        private void ActualizarPrefijo(MaskedTextBox campo, string nuevoPrefijo, ref string prefijoAnterior)
        {
            string actual = (campo.Text ?? "").Trim();

            bool campoVacio = string.IsNullOrWhiteSpace(actual);
            bool contieneSoloPrefijoAutomatico = !string.IsNullOrWhiteSpace(prefijoAnterior) && string.Equals(actual, prefijoAnterior, StringComparison.OrdinalIgnoreCase);

            // No sustituir información escrita por el usuario.
            if (!campoVacio && !contieneSoloPrefijoAutomatico)
            {
                prefijoAnterior = "";
                return;
            }

            // Limpiar una sugerencia que ya no puede calcularse.
            if (nuevoPrefijo.Length != 4)
            {
                if (contieneSoloPrefijoAutomatico)
                {
                    campo.Text = "";
                }

                prefijoAnterior = "";
                return;
            }

            campo.Text = nuevoPrefijo;
            prefijoAnterior = nuevoPrefijo;
        }

        // ── Helpers de formulario ─────────────────────────────────────────

        private void LimpiarFormulario()
        {
            _altaDesdeBD = null;
            _prefijoRFCAutogenerado = "";
            _prefijoCURPAutogenerado = "";

            // ── Datos generales ───────────────────────────────────────────────
            txtIDActual.Text = "";
            txtNombre.Text = "";
            txtApellidoPaterno.Text = "";
            txtApellidoMaterno.Text = "";

            mskdRFC.Text = "";
            mskdCURP.Text = "";
            mskdNSS.Text = "";

            // ── Fechas ────────────────────────────────────────────────────────
            dtpFechaIngreso.Value = DateTime.Today;
            dtpFechaBaja.Value = DateTime.Today;
            dtpFechaBaja.Checked = false;

            _modoCapturaBaja = false;

            _fechaBajaPendienteConfirmacion = false;

            // Nuevo empleado: solo mostrar Fecha de Alta en la posición baja.
            MostrarCampoFechaBaja(false, false);
            ActualizarAntiguedadEmpleado();

            // ── Ingresos ──────────────────────────────────────────────────────
            txtIngresoDiarioNormal.Text = "";
            txtViaticosDiarios.Text = "";
            txtOtrosDiarios.Text = "";
            txtSalarioDiarioIntegrado.Text = "0.00";
            txtISRMensual.Text = "0.00";

            // ── Domicilio ─────────────────────────────────────────────────────
            txtCP.Text = "";
            txtEstado.Text = "";
            txtMunicipio.Text = "";
            txtColonia.Text = "";
            txtDireccionCompleta.Text = "";
            txtReferencias.Text = "";

            mskdtxtNoExterior.Text = "";
            mskdtxtNoInterior.Text = "";

            // ── Contacto personal ─────────────────────────────────────────────
            txtCorreoElectronicoPersonal.Text = "";
            mskdTelFijo.Text = "";
            mskdTelMovil.Text = "";
            mskdtxtLADATel.Text = "";

            // ── Contacto empresa ──────────────────────────────────────────────
            txtEmailEmpresa.Text = "";
            txtTelEmpr.Text = "";
            txtExt.Text = "";

            // ── Fiscales ──────────────────────────────────────────────────────
            txtActividadEcon.Text = "";
            txtRegimen.Text = "";

            // ── Banco ─────────────────────────────────────────────────────────
            mskdBANAMEX.Text = "";

            // ── Ciudad / Departamento / Puesto / Riesgo IMSS / Link SAT ──────
            txtCiudad.Text = "";
            txtDepartamento.Text = "";
            txtPuesto.Text = "";
            txtRiesgoIMSS.Text = "";
            linklblSAT.Text = "Enlace SAT no disponible";
            linklblSAT.Tag = "";
            linklblSAT.Enabled = false;
            linklblSAT.LinkVisited = false;

            // ── Preferencias / estado visual ──────────────────────────────────
            chckbCorreoEmpresa.Checked = true;
            chckbCorreoPersonal.Checked = false;

            lblFechaUltimaMod.Text = "Sin modificaciones registradas";
            _correoEmpresaSugerido = "";

            RestaurarLabels();
        }

        private int ObtenerSiguienteId() => _empleados.Count == 0 ? 1 : _empleados.Max(e => e.Id) + 1;

        private void MostrarCampoFechaBaja(bool visible, bool editable = false)
        {
            if (labelFechaIngreso == null || dtpFechaIngreso == null || lblFechaBaja == null || dtpFechaBaja == null)
                return;

            labelFechaIngreso.Visible = true;
            dtpFechaIngreso.Visible = true;

            if (visible)
            {
                lblFechaBaja.Visible = true;
                dtpFechaBaja.Visible = true;
                dtpFechaBaja.Enabled = editable;
            }
            else
            {
                lblFechaBaja.Visible = false;
                dtpFechaBaja.Visible = false;
                dtpFechaBaja.Enabled = false;
            }
        }

        private void ConfigurarRangoFechaBaja()
        {
            dtpFechaBaja.CustomFormat = "dd/MM/yyyy";

            DateTime hoy = DateTime.Today;
            dtpFechaBaja.MinDate = hoy - MARGEN_FECHA_BAJA;
            dtpFechaBaja.MaxDate = hoy + MARGEN_FECHA_BAJA;
            dtpFechaBaja.Value = hoy;
        }

        private void ConfigurarRangoNuevoIngreso()
        {
            dtpFechaIngreso.CustomFormat = "dd/MM/yyyy";

            DateTime hoy = DateTime.Today;
            dtpFechaIngreso.MinDate = hoy - MARGEN_FECHA_INGRESO;
            dtpFechaIngreso.MaxDate = hoy + MARGEN_FECHA_INGRESO;
            dtpFechaIngreso.Value = hoy;
        }

        private void ConfigurarRangoHistorico()
        {
            dtpFechaIngreso.MinDate = new DateTime(1940, 1, 1);
            dtpFechaIngreso.MaxDate = DateTime.Today.AddYears(5);
        }

        // ── Restricciones de campos ───────────────────────────────────────
        private void AplicarRestriccionesCampos()
        {
            void OnKeyPress(Control c, KeyPressEventHandler h)
            {
                if (c == null) return;

                c.KeyPress -= h;
                c.KeyPress += h;
            }

            void OnTextChanged(Control c, EventHandler h)
            {
                if (c == null) return;

                c.TextChanged -= h;
                c.TextChanged += h;
            }

            void OnLeave(Control c, EventHandler h)
            {
                if (c == null) return;

                c.Leave -= h;
                c.Leave += h;
            }

            // No bloquear identificadores ni datos de contacto.
            txtCP.KeyPress -= SoloNumeros_KeyPress;

            mskdRFC.KeyPress -= SoloAlfaNum_KeyPress;
            mskdCURP.KeyPress -= SoloAlfaNum_KeyPress;

            txtTelEmpr.KeyPress -= SoloNumerosConMax_KeyPress;
            txtExt.KeyPress -= SoloNumerosConMax_KeyPress;

            mskdRFC.Leave -= ValidarRFCAlSalir;
            mskdCURP.Leave -= ValidarCURPAlSalir;

            foreach (var campo in new[]
            {
                mskdNSS,
                mskdTelFijo,
                mskdTelMovil,
                mskdBANAMEX
            })
            {
                campo.Leave -= ValidarMaskedAlSalir;
            }

            txtCorreoElectronicoPersonal.Leave -= ValidarEmailAlSalir;
            txtEmailEmpresa.Leave -= ValidarEmailAlSalir;

            // Conservar restricciones ajenas a esta intervención.
            OnKeyPress(mskdtxtLADATel, SoloNumeros_KeyPress);

            foreach (var c in new Control[] { txtNombre, txtApellidoPaterno, txtApellidoMaterno, txtRegimen })
            {
                OnKeyPress(c, SoloLetras_KeyPress);
            }

            foreach (var c in new Control[] { txtEstado, txtMunicipio, txtColonia, txtReferencias, txtActividadEcon })
            {
                OnKeyPress(c, SoloAlfaNumEspacio_KeyPress);
            }

            // Validación estricta de importes.
            foreach (var campo in new[] { txtIngresoDiarioNormal, txtViaticosDiarios, txtOtrosDiarios })
            {
                _ultimoTextoIngreso[campo] = campo.Text;

                OnKeyPress(campo, ValidarCampoDecimal);

                campo.TextChanged -= RecalcularSalarios;

                OnTextChanged(campo, ValidarCambioIngreso);
            }

            txtSalarioDiarioIntegrado.ReadOnly = true;
            txtISRMensual.ReadOnly = true;

            // Conservar el cálculo por fecha de ingreso.
            dtpFechaIngreso.ValueChanged -= RecalcularSalarios;
            dtpFechaIngreso.ValueChanged += RecalcularSalarios;

            dtpFechaIngreso.ValueChanged -= dtpFechaIngreso_ValueChanged_ActualizarAntiguedad;
            dtpFechaIngreso.ValueChanged += dtpFechaIngreso_ValueChanged_ActualizarAntiguedad;
        }

        private void dtpFechaIngreso_ValueChanged_ActualizarAntiguedad(object sender, EventArgs e)
        {
            ActualizarAntiguedadEmpleado();
        }

        // ── Validaciones de campos individuales ───────────────────────────

        private void ValidarMaskedAlSalir(object sender, EventArgs e)
        {
            // La validación ya no interrumpe la captura.
            // Los errores se concentran al presionar Guardar.
            if (_estadoActual != EstadoUI.Edicion) return;
            if (!(sender is MaskedTextBox mb)) return;

            string valor = (mb.Text ?? "").Replace(" ", "").Replace("_", "").Trim();

            if (string.IsNullOrWhiteSpace(valor))
                return;

            // No mostrar MessageBox ni regresar el foco.
        }

        private void ValidarRFCAlSalir(object sender, EventArgs e)
        {
            // La validación del RFC se realiza al guardar.
            if (_estadoActual != EstadoUI.Edicion) return;
        }

        private void ValidarCURPAlSalir(object sender, EventArgs e)
        {
            // La validación de la CURP se realiza al guardar.
            if (_estadoActual != EstadoUI.Edicion) return;
        }

        private void ValidarEmailAlSalir(object sender, EventArgs e)
        {
            // La validación del correo se realiza al guardar.
            if (_estadoActual != EstadoUI.Edicion) return;
        }

        private string ObtenerNombreCampo(Control ctrl)
        {
            var par = _mapaCampos.FirstOrDefault(kv => kv.Value == ctrl);
            return !par.Equals(default(KeyValuePair<Label, Control>)) ? par.Key.Text.Replace("* ", "").Trim() : ctrl.Name;
        }

        // ── Helpers de validación ─────────────────────────────────────────

        private static bool ValidarRFC(string rfc)
        {
            return Regex.IsMatch((rfc ?? "").Trim().ToUpperInvariant(), @"^[A-ZÑ&]{4}[0-9]{6}[A-Z0-9]{3}$");
        }

        private static bool ValidarCURP(string curp)
        {
            return Regex.IsMatch((curp ?? "").Trim().ToUpperInvariant(), @"^[A-Z]{4}[0-9]{6}[A-Z]{6}[A-Z0-9][0-9]$");
        }

        private static bool ValidarTelefono(string telefono)
        {
            return Regex.IsMatch(telefono ?? "", @"^[0-9]{10}$");
        }

        private static bool ValidarNumTarjeta(string tarjeta)
        {
            return Regex.IsMatch(tarjeta ?? "", @"^[0-9]{16}$");
        }

        private static bool ValidarEmail(string email)
        {
            return Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
        private static bool EsVacioOGuion(string valor) => string.IsNullOrWhiteSpace(valor) || valor.Trim() == "-";
        private string GetControlValue(Control ctrl)
        {
            if (ctrl == null)
                return string.Empty;

            string valor = (ctrl.Text ?? "").Trim();

            if (ctrl == mskdRFC || ctrl == mskdCURP)
            {
                return valor.ToUpperInvariant();
            }

            if (ctrl is MaskedTextBox mb && !string.IsNullOrEmpty(mb.Mask))
            {
                return valor.Replace(" ", "").Replace("_", "").Trim();
            }

            return valor;
        }

        private bool CoincideBusquedaEmpleado(EmpleadoCompleto emp, string busqueda)
        {
            if (emp == null) return false;

            string textoNormalizado = NormalizarBusqueda(busqueda);

            if (string.IsNullOrWhiteSpace(textoNormalizado))
                return true;

            string[] palabras = textoNormalizado.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (palabras.Length == 0)
                return true;

            string bolsa = NormalizarBusqueda(string.Join(" ", new[]
            {
                emp.Id.ToString(),
                emp.Nombre,
                emp.ApellidoP,
                emp.ApellidoM,
                $"{emp.Nombre} {emp.ApellidoP} {emp.ApellidoM}",
                $"{emp.ApellidoP} {emp.ApellidoM} {emp.Nombre}",
                emp.RFC,
                emp.CURP,
                emp.NSS,
                emp.FechaAlta,
                emp.FechaBaja,
                emp.Banamex,
                emp.Email,
                emp.EmailEmpresa,
                emp.Departamento,
                emp.Puesto
            }));

            return palabras.All(p => bolsa.Contains(p));
        }

        private static string NormalizarBusqueda(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return "";

            string normalizado = texto.Trim().ToUpperInvariant();

            normalizado = normalizado.Normalize(NormalizationForm.FormD);

            normalizado = new string(normalizado.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());

            normalizado = normalizado.Normalize(NormalizationForm.FormC);

            normalizado = Regex.Replace(normalizado, @"\s+", " ");

            return normalizado.Trim();
        }

        // ── Handlers de teclado ───────────────────────────────────────────

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (!char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void SoloNumerosConMax_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (!char.IsDigit(e.KeyChar)) { e.Handled = true; return; }

            var tb = sender as System.Windows.Forms.TextBox;
            if (tb == null) return;
            if (tb.Tag is int max && tb.SelectionLength == 0 && tb.Text.Length >= max)
                e.Handled = true;
        }

        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsLetter(e.KeyChar) || e.KeyChar == ' ' || e.KeyChar == '-' || e.KeyChar == '\'' || e.KeyChar == '’')
            {
                return;
            }

            e.Handled = true;
        }

        private void SoloAlfaNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (!char.IsLetterOrDigit(e.KeyChar)) e.Handled = true;
        }

        private void SoloAlfaNumEspacio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private static bool EsTextoIngresoPermitido(string texto)
        {
            texto ??= "";

            string patron =
                @"^[0-9]*(\.[0-9]{0," +
                DECIMALES_CAPTURA_INGRESO +
                "})?$";

            if (!Regex.IsMatch(texto, patron))
                return false;

            // Estados intermedios durante la escritura.
            if (texto == "" || texto == ".")
                return true;

            return decimal.TryParse(
                texto,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal importe)
                && importe <= MAXIMO_INGRESO_CAPTURA;
        }

        private static bool TryParseIngresoCaptura(string texto, out decimal valor)
        {
            valor = 0m;
            texto ??= "";

            if (texto.Length == 0)
                return true;

            if (!EsTextoIngresoPermitido(texto) || texto == "." || texto.EndsWith("."))
            {
                return false;
            }

            return decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor);
        }

        private void ValidarCampoDecimal(object sender, KeyPressEventArgs e)
        {
            if (sender is not TextBox txt)
                return;

            if (char.IsControl(e.KeyChar))
                return;

            // Evaluar el resultado real de la escritura.
            string textoNuevo = txt.Text.Remove(txt.SelectionStart, txt.SelectionLength).Insert(txt.SelectionStart, e.KeyChar.ToString());
            e.Handled = !EsTextoIngresoPermitido(textoNuevo);
        }

        private void ValidarCambioIngreso(object sender, EventArgs e)
        {
            if (sender is not TextBox txt || _corrigiendoIngreso)
            {
                return;
            }

            string textoActual = txt.Text ?? "";

            // Respetar valores históricos durante la carga.
            if (_restaurandoVistaEmpleado || _estadoActual != EstadoUI.Edicion || txt.ReadOnly)
            {
                _ultimoTextoIngreso[txt] = textoActual;
                return;
            }

            bool esOriginal = _originalValues.TryGetValue(txt, out string original) && string.Equals(textoActual, original, StringComparison.Ordinal);

            if (EsTextoIngresoPermitido(textoActual) || esOriginal)
            {
                _ultimoTextoIngreso[txt] = textoActual;
                RecalcularSalarios(sender, e);
                return;
            }

            // Rechazar texto incorrecto pegado o escrito.
            string anterior = _ultimoTextoIngreso.TryGetValue(txt, out string ultimo) ? ultimo : "";

            int posicion = txt.SelectionStart;

            _corrigiendoIngreso = true;

            try
            {
                txt.Text = anterior;
                txt.SelectionStart = Math.Min(posicion, txt.TextLength);
            }
            finally
            {
                _corrigiendoIngreso = false;
            }
        }

        private void ConvertirMayusculas(object sender, EventArgs e)
        {
            if (_estadoActual != EstadoUI.Edicion || _restaurandoVistaEmpleado)
            {
                return;
            }

            if (sender is not TextBox txt || txt.ReadOnly)
            {
                return;
            }

            int posicion = txt.SelectionStart;

            string mayusculas = txt.Text.ToUpperInvariant();

            if (txt.Text != mayusculas)
            {
                txt.Text = mayusculas;
                txt.SelectionStart = Math.Min(posicion, txt.Text.Length);
            }
        }

        // ── Helpers de cursor y ToUpper ───────────────────────────────────

        private void Control_MouseUp_CursorInicio(object sender, MouseEventArgs e)
        {
            if (sender is System.Windows.Forms.TextBoxBase txt && string.IsNullOrWhiteSpace((txt.Text ?? "").Replace("_", "")))
            {
                txt.SelectionStart = 0;
                txt.SelectionLength = 0;
            }
        }

        private void AplicarCursorInicioRecursivo(Control control)
        {
            if (control is System.Windows.Forms.TextBoxBase)
            {
                control.MouseUp -= Control_MouseUp_CursorInicio;
                control.MouseUp += Control_MouseUp_CursorInicio;
            }
            foreach (Control child in control.Controls)
                AplicarCursorInicioRecursivo(child);
        }

        private void TextBox_Leave_ToUpper(object sender, EventArgs e)
        {
            if (_estadoActual != EstadoUI.Edicion || _restaurandoVistaEmpleado)
            {
                return;
            }

            if (sender is not TextBox txt || txt.ReadOnly)
            {
                return;
            }

            // No modificar campos que permanecen intactos.
            if (!ValorCambio(txt))
                return;

            // Conservar los correos electrónicos.
            if (txt == txtCorreoElectronicoPersonal || txt == txtEmailEmpresa)
            {
                return;
            }

            txt.Text = txt.Text.ToUpperInvariant().Trim();
        }

        private void AplicarToUpperRecursivo(Control control)
        {
            if (control is System.Windows.Forms.TextBox txt)
            {
                // Excluir campos numéricos de la conversión a mayúsculas
                if (txt != txtIngresoDiarioNormal && txt != txtViaticosDiarios && txt != txtOtrosDiarios)
                    txt.Leave += TextBox_Leave_ToUpper;
            }
            foreach (Control child in control.Controls)
                AplicarToUpperRecursivo(child);
        }

        // ── TabIndex ──────────────────────────────────────────────────────
        private void ConfigurarTabIndex()
        {
            var orden = new Control[]
            {
                txtNombre, txtApellidoPaterno, txtApellidoMaterno, mskdCURP, mskdRFC, mskdBANAMEX, txtEstado, txtMunicipio, txtCP, txtColonia, mskdtxtNoExterior,
                mskdtxtNoInterior, txtReferencias, txtCorreoElectronicoPersonal, mskdTelFijo, mskdTelMovil, mskdtxtLADATel, mskdNSS, txtEmailEmpresa, txtTelEmpr,
                txtExt, txtActividadEcon, txtRegimen, txtIngresoDiarioNormal, txtViaticosDiarios, txtOtrosDiarios
            };

            int idx = 0;
            foreach (var c in orden)
            {
                if (c == null) continue;
                c.TabStop = true;
                c.TabIndex = idx++;
            }

            if (btnMostrarCFDI != null) btnMostrarCFDI.TabIndex = idx++;
            if (btnModificarRegistro != null) btnModificarRegistro.TabIndex = idx++;
            if (btnAgregarEmpleado != null) btnAgregarEmpleado.TabIndex = idx++;
            if (txtBuscarPersonal != null) txtBuscarPersonal.TabIndex = idx++;
            if (btnBuscarEnDGV != null) btnBuscarEnDGV.TabIndex = idx++;
            if (dgvEditPersonal != null) dgvEditPersonal.TabIndex = idx++;
        }

        private Control[] ObtenerOrdenCaptura()
        {
            return new Control[]
            {
                // Identificación.
                txtNombre,
                txtApellidoPaterno,
                txtApellidoMaterno,
                mskdCURP,
                mskdRFC,
                mskdNSS,
                mskdBANAMEX,

                // Fechas laborales.
                dtpFechaIngreso,
                dtpFechaBaja,

                // Ingresos.
                txtIngresoDiarioNormal,
                txtViaticosDiarios,
                txtOtrosDiarios,
                txtSalarioDiarioIntegrado,
                txtISRMensual,

                // Domicilio.
                txtEstado,
                txtMunicipio,
                txtCP,
                txtColonia,
                txtCiudad,
                txtDireccionCompleta,
                mskdtxtNoExterior,
                mskdtxtNoInterior,
                txtReferencias,
                txtDepartamento,

                // Contacto personal.
                txtCorreoElectronicoPersonal,
                mskdtxtLADATel,
                mskdTelFijo,
                mskdTelMovil,
                chckbCorreoPersonal,

                // Contacto empresarial.
                txtEmailEmpresa,
                txtTelEmpr,
                txtExt,
                chckbCorreoEmpresa,

                // Información fiscal.
                txtActividadEcon,
                txtRegimen,
                txtPuesto,
                linklblSAT,

                // Operaciones.
                btnDarDeBajaEmpleado,
                btnReingresoEmpleado,
                btnGuardarCambios,
                btnCancelarCambios
            };
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            bool tabAdelante = keyData == Keys.Tab;
            bool tabAtras = keyData == (Keys.Shift | Keys.Tab);

            if (_estadoActual != EstadoUI.Edicion || (!tabAdelante && !tabAtras))
            {
                return base.ProcessDialogKey(keyData);
            }

            var campos = ObtenerOrdenCaptura().Where(c => c != null && c.Visible && c.Enabled && c.CanFocus && !(c is TextBoxBase txt && txt.ReadOnly)).ToList();

            if (campos.Count == 0)
                return base.ProcessDialogKey(keyData);

            int indiceActual = campos.FindIndex(c => c.ContainsFocus);
            int siguiente;

            if (indiceActual < 0)
            {
                siguiente = tabAdelante ? 0 : campos.Count - 1;
            }
            else
            {
                siguiente = tabAdelante ? (indiceActual + 1) % campos.Count : (indiceActual - 1 + campos.Count) % campos.Count;
            }

            Control destino = campos[siguiente];

            if (!destino.Focus())
                return base.ProcessDialogKey(keyData);

            PosicionarCursorCaptura(destino);

            return true;
        }

        private void PosicionarCursorCaptura(Control control)
        {
            if (control != mskdRFC && control != mskdCURP && control != txtEmailEmpresa)
            {
                return;
            }

            if (control is not TextBoxBase campo || campo.ReadOnly)
            {
                return;
            }

            campo.SelectionStart = campo.Text.Length;
            campo.SelectionLength = 0;
        }

        private static string FormatearDiasAcumulados(int dias)
        {
            if (dias <= 0)
                return "0 días";

            // Equivalencia aproximada para presentación.
            int anios = dias / 365;
            int restantes = dias % 365;

            int meses = restantes / 30;
            int diasRestantes = restantes % 30;

            var partes = new List<string>();

            if (anios > 0)
                partes.Add($"{anios} a");

            if (meses > 0)
                partes.Add($"{meses} m");

            if (diasRestantes > 0)
                partes.Add($"{diasRestantes} d");

            return string.Join(", ", partes);
        }

        private void ActualizarAntiguedadEmpleado()
        {
            if (lblAntiguedadDelEmpleado == null)
                return;

            var empleado = ObtenerEmpleadoActual();

            if (empleado == null)
            {
                bool altaNueva = _estadoActual == EstadoUI.Edicion && int.TryParse(txtIDActual.Text, out int id) && id > 0;

                if (!altaNueva)
                {
                    lblAntiguedadDelEmpleado.Text = "—";
                    return;
                }

                DateTime alta = dtpFechaIngreso.Value.Date;

                int dias = alta <= DateTime.Today ? (DateTime.Today - alta).Days + 1 : 0;

                lblAntiguedadDelEmpleado.Text = FormatearDiasAcumulados(dias);

                return;
            }

            if (!TryCalcularAntiguedadEfectiva(empleado, DateTime.Today, out int diasAcumulados, out _))
            {
                lblAntiguedadDelEmpleado.Text = "Por revisar";
                return;
            }

            lblAntiguedadDelEmpleado.Text = FormatearDiasAcumulados(diasAcumulados);
        }

        private static string FormatearAntiguedad(DateTime fechaAlta, DateTime fechaCorte)
        {
            fechaAlta = fechaAlta.Date;
            fechaCorte = fechaCorte.Date;

            if (fechaAlta > fechaCorte)
                return "Ingreso futuro";

            int anios = fechaCorte.Year - fechaAlta.Year;

            if (fechaAlta.AddYears(anios) > fechaCorte)
                anios--;

            DateTime fechaBase = fechaAlta.AddYears(anios);

            int meses = 0;

            while (fechaBase.AddMonths(meses + 1) <= fechaCorte)
                meses++;

            DateTime fechaBaseMeses = fechaBase.AddMonths(meses);
            int dias = (fechaCorte - fechaBaseMeses).Days;

            var partes = new List<string>();

            if (anios > 0)
                partes.Add(anios == 1 ? "1 año" : $"{anios} años");

            if (meses > 0)
                partes.Add(meses == 1 ? "1 mes" : $"{meses} meses");

            if (partes.Count == 0)
            {
                if (dias <= 0)
                    return "0 días";

                return dias == 1 ? "1 día" : $"{dias} días";
            }

            return string.Join(", ", partes) + ".";
        }

        private void AjustarAntiguedadReconocida()
        {
            var empleado = ObtenerEmpleadoActual();

            if (empleado == null || _estadoActual != EstadoUI.Lectura || _consultandoBD)
            {
                return;
            }

            var registro = _personalService.DatosEmpresa.personal.FirstOrDefault(e => e.idEmpleado == empleado.Id);
            var ultimoPeriodo = registro?.historial_laboral?.LastOrDefault();

            if (ultimoPeriodo == null || !TryLeerFechaLaboral(ultimoPeriodo.fecha_alta, out DateTime inicioPeriodo) || inicioPeriodo > DateTime.Today || inicioPeriodo < DateTimePicker.MinimumDateTime)
            {
                MessageBox.Show(this, "No existe un periodo laboral aplicable.", "Antigüedad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryCalcularAntiguedadEfectiva(empleado, DateTime.Today, out int diasEfectivos, out _))
            {
                MessageBox.Show(this, "Debe revisar el historial laboral antes de ajustar la antigüedad.", "Antigüedad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool reconocimientoValido = TryCalcularAntiguedadReconocida(empleado, DateTime.Today, out int reconocidos, out string modo);

            using var ventana = new FormAjusteAntiguedad();

            ventana.CargarDatos(empleado.Id, $"{empleado.Nombre} " + $"{empleado.ApellidoP} " + $"{empleado.ApellidoM}", ultimoPeriodo.idPeriodo, inicioPeriodo, diasEfectivos,
                reconocimientoValido ? reconocidos : diasEfectivos, modo != "MANUAL", fecha =>
                {
                    bool valido = TryCalcularAntiguedadReconocida(empleado, fecha, out int dias, out _);
                    return valido ? (int?)dias : null;
                });

            if (ventana.ShowDialog(this) != DialogResult.OK || ventana.Ajuste == null)
            {
                return;
            }

            GuardarAjusteAntiguedad(empleado, ventana.Ajuste);
        }

        private void GuardarAjusteAntiguedad(EmpleadoCompleto empleado, RuepAntiguedadReconocida ajuste)
        {
            if (empleado == null || ajuste == null)
                return;

            int idEmpleado = empleado.Id;

            try
            {
                empleado.AntiguedadReconocida = ajuste;
                empleado.FechaUltimaMod = DateTime.Now.ToString("dd/MM/yyyy");
                empleado.ModificadoPor = Environment.UserName;

                _personalService.GuardarCambios();
            }
            catch (Exception ex)
            {
                try
                {
                    // Recuperar el estado real del archivo.
                    _personalService = new RuepService(RutaRUEP);
                    _empleados = _personalService.ObtenerTodos();
                    _empleadosFiltrados = new List<EmpleadoCompleto>(_empleados);

                    RefrescarExpedienteVisible(idEmpleado);
                }
                catch (Exception exRecarga)
                {
                    MessageBox.Show("No fue posible recuperar el expediente.\n\n" + exRecarga.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                MessageBox.Show("No fue posible confirmar el ajuste.\n\n" + ex.Message + "\n\nSe recuperó la información almacenada.", "Antigüedad", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            HuboCambios = true;

            RefrescarExpedienteVisible(idEmpleado);
            MessageBox.Show("Antigüedad reconocida actualizada correctamente.", "Antigüedad", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void MostrarDetalleAntiguedad()
        {
            var empleado = ObtenerEmpleadoActual();

            if (empleado == null)
                return;

            DateTime corte = DateTime.Today;

            if (!TryCalcularAntiguedadEfectiva(empleado, corte, out int diasEfectivos, out string detalle))
            {
                MessageBox.Show(detalle, "Historial laboral", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool reconocimientoValido = TryCalcularAntiguedadReconocida(empleado, corte, out int reconocidos, out string modo);

            string mensaje = $"Empleado: {empleado.Id}\n" + $"{empleado.ApellidoP} " + $"{empleado.ApellidoM} " + $"{empleado.Nombre}\n\n" +
                "La antigüedad efectiva considera los periodos laborales registrados, excluyendo interrupciones.\n\n" + detalle + $"\n\nAntigüedad efectiva: {diasEfectivos} días." +
                $"\nEquivalencia: {FormatearDiasAcumulados(diasEfectivos)}";

            if (reconocimientoValido)
            {
                mensaje += $"\n\nAntigüedad reconocida: {reconocidos} días." + $"\nEquivalencia: {FormatearDiasAcumulados(reconocidos)}" + $"\nModo: {modo}";
            }
            else
            {
                mensaje += "\n\nAntigüedad reconocida: pendiente de revisión.";
            }

            if (modo == "MANUAL")
            {
                mensaje += $"\nMotivo: {empleado.AntiguedadReconocida.motivo}";
            }

            mensaje += $"\n\nFecha de corte: {corte:dd/MM/yyyy}";

            MessageBox.Show(mensaje, "Antigüedad del empleado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ValidarFechaBajaEmpleado(EmpleadoCompleto empleado, DateTime fechaBaja)
        {
            if (empleado == null || !EmpleadoEstaActivo(empleado))
            {
                MessageBox.Show("No existe un periodo laboral activo.", "Baja no aplicable", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;
            }

            if (!TryLeerFechaLaboral(FechaAltaPeriodoVigente(empleado), out DateTime fechaAlta))
            {
                MessageBox.Show("El empleado no tiene una fecha válida de inicio del periodo laboral vigente.", "Fecha de alta incorrecta", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;
            }

            if (fechaBaja.Date < fechaAlta.Date)
            {
                MessageBox.Show("La fecha de baja no puede ser anterior al inicio del periodo laboral vigente.\n\n" + $"Fecha de alta: {fechaAlta:dd/MM/yyyy}",
                    "Fecha de baja incorrecta", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private void PrepararBajaConfirmada(DateTime fechaBaja, bool editable)
        {
            var empleado = ObtenerEmpleadoActual();

            if (!ValidarFechaBajaEmpleado(empleado, fechaBaja))
                return;

            _modoCapturaBaja = true;
            _fechaBajaPendienteConfirmacion = false;

            ConfigurarRangoFechaBaja();

            dtpFechaBaja.ShowCheckBox = false;
            dtpFechaBaja.Value = fechaBaja.Date;

            MostrarCampoFechaBaja(true, editable);

            btnDarDeBajaEmpleado.Visible = false;
            btnDarDeBajaEmpleado.Enabled = false;

            ActualizarEstadoBotonReingreso();
            ActualizarAntiguedadEmpleado();

            MessageBox.Show($"La fecha de baja {fechaBaja:dd/MM/yyyy} quedó preparada.\n\nPresiona Guardar para aplicar la baja o Cancelar para descartarla.", "Baja preparada",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ReingresarEmpleado(EmpleadoCompleto emp, DateTime fechaReingreso, bool respetaAntiguedad)
        {
            if (emp == null)
                return;

            if (EmpleadoEstaActivo(emp))
            {
                MessageBox.Show("El empleado ya se encuentra activo.", "Reingreso no aplicable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Conservamos SIEMPRE:
            // emp.FechaAlta  = primera alta
            // emp.FechaBaja  = primera baja
            emp.EsReingreso = true;
            emp.FechaReingresoAlta = fechaReingreso.ToString("dd/MM/yyyy");
            emp.FechaReingresoBaja = "";
            emp.RespetaAntiguedad = respetaAntiguedad;
            emp.EstatusLaboral = "REINGRESO_ACTIVO";

            emp.FechaUltimaMod = DateTime.Now.ToString("dd/MM/yyyy");
            emp.ModificadoPor = Environment.UserName;

            try
            {
                _personalService.GuardarCambios();
            }
            catch (Exception ex)
            {
                try
                {
                    // Recuperar el expediente desde el archivo y mostrar el estado realmente almacenado.
                    _personalService = new RuepService(RutaRUEP);
                    _empleados = _personalService.ObtenerTodos();
                    _empleadosFiltrados = new List<EmpleadoCompleto>(_empleados);

                    RefrescarExpedienteVisible(emp.Id);
                }
                catch (Exception exRecarga)
                {
                    MessageBox.Show("Ocurrió un error durante el reingreso y no fue posible recuperar el expediente.\n\nError original:\n" + ex.Message + "\n\nError de recuperación:\n" + exRecarga.Message,
                        "Error de reingreso", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Close();
                    return;
                }

                MessageBox.Show("No fue posible completar normalmente el reingreso.\n\n" + ex.Message + "\n\nSe ha vuelto a leer RUEP.dat para mostrar el estado que realmente quedó almacenado. " +
                    "Verifica el historial antes de intentar nuevamente.", "Reingreso no confirmado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            HuboCambios = true;

            // Reconstruir el listado y mantener visible al empleado, aunque cambie de estado laboral.
            RefrescarExpedienteVisible(emp.Id);

            string mensaje = respetaAntiguedad ? "El empleado fue reingresado conservando su antigüedad reconocida." : "El empleado fue reingresado iniciando su reconocimiento de antigüedad desde el nuevo periodo.";
            mensaje += "\n\nSe recomienda verificar el ingreso diario y el salario diario integrado del empleado.";

            MessageBox.Show(mensaje, "Reingreso registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private DateTime? PedirFechaReingreso(DateTime fechaInicial)
        {
            DateTime hoy = DateTime.Today;
            DateTime fechaMinima = hoy - MARGEN_FECHA_INGRESO;
            DateTime fechaMaxima = hoy + MARGEN_FECHA_INGRESO;

            if (fechaInicial.Date < fechaMinima || fechaInicial.Date > fechaMaxima)
            {
                fechaInicial = hoy;
            }

            using var ventana = new FormSeleccionFechaLaboral();

            ventana.ConfigurarFecha("Fecha de reingreso", "Selecciona la fecha de reingreso:", fechaInicial, fechaMinima, fechaMaxima);

            return ventana.ShowDialog(this) == DialogResult.OK ? ventana.FechaSeleccionada : null;
        }

        private void FormEDICIONCENTRALPERSONAL_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_consultandoBD)
            {
                e.Cancel = true;
                return;
            }

            if (e.CloseReason == CloseReason.WindowsShutDown)
                return;

            if (!HayCambiosPendientes())
                return;

            DialogResult respuesta = MessageBox.Show("Existen cambios sin guardar.\n\nSi cierras esta ventana, se descartarán las modificaciones pendientes.\n\n¿Deseas cerrar sin guardar?",
                "Cambios pendientes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                e.Cancel = true;
        }

        private void cmsAntiguedad_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var empleado = ObtenerEmpleadoActual();

            bool disponible = empleado != null && _estadoActual == EstadoUI.Lectura && !_consultandoBD;

            tsConsultarAntiguedad.Enabled = disponible;
            tsAjustarAntiguedad.Enabled = disponible;
        }

        private void tsConsultarAntiguedad_Click(object sender, EventArgs e)
        {
            MostrarDetalleAntiguedad();
        }

        private void tsAjustarAntiguedad_Click(object sender, EventArgs e)
        {
            AjustarAntiguedadReconocida();
        }

        private async void tsConsultarNuevosBD_Click(object sender, EventArgs e)
        {
            await ConsultarNuevosEmpleadosBD();
        }

        private void tsSinIngresoDiario_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void linklblSAT_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!TryObtenerEnlaceSAT(out Uri enlace))
                return;

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = enlace.AbsoluteUri, UseShellExecute = true });
                linklblSAT.LinkVisited = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No fue posible abrir el enlace del SAT.\n\n" + ex.Message, "Enlace SAT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}