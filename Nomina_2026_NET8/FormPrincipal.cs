using DocumentFormat.OpenXml.CustomProperties;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Nomina_2026_NET8;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.ComponentModel;

namespace NOMINA_2025
{
    public partial class FormPrincipal : Form
    {
        // ── Estado ────────────────────────────────────────────────────────
        public int anioEmpresa;
        public decimal salarioMinimo;
        private TreeNode _nodoSeleccionadoAnterior;
        public static string EmpresaNombre { get; set; }
        private string _filtroActual;
        private bool _ruepLeidoCorrectamente;
        private bool _procesandoRuep;
        private bool _seleccionandoRuta;
        private bool _contextoPendiente;
        private bool _rutaNoDisponible;
        private bool _watcherReinicioPendiente;
        private ToolTip _ayudaPrincipal;
        private System.Windows.Forms.Label _lblEstadoPrincipal;
        private FileSystemWatcher _watcherDirectorio;
        private System.Windows.Forms.Timer _timerRefreshArchivos;

        [Flags]
        public enum CapacidadesDirectorio { Ninguna = 0, Empresa = 1, Personal = 2, Nomina = 4, AcumuladosJSON = 8, AcumuladosNOM = 16 }

        private static readonly Dictionary<string, int> MesesOrden = new(StringComparer.OrdinalIgnoreCase)
        {
            ["ENE"] = 1,
            ["FEB"] = 2,
            ["MAR"] = 3,
            ["ABR"] = 4,
            ["MAY"] = 5,
            ["JUN"] = 6,
            ["JUL"] = 7,
            ["AGO"] = 8,
            ["SEP"] = 9,
            ["OCT"] = 10,
            ["NOV"] = 11,
            ["DIC"] = 12
        };

        public FormPrincipal()
        {
            InitializeComponent();
            
            // Homologar las claves de los iconos.
            imageListTree.Images.SetKeyName(0, "FOLDER");
            imageListTree.Images.SetKeyName(1, "FOLDERABIERTO");

            AplicarPermisos(CapacidadesDirectorio.Ninguna);
            ConfigurarMenusPrincipal();

            // Inicializar timer antes de que IniciarWatcherDirectorio lo use
            _timerRefreshArchivos = new System.Windows.Forms.Timer
            { Interval = 600 };
            _timerRefreshArchivos.Tick += (s, e) => { _timerRefreshArchivos.Stop(); RefrescarArchivosSilencioso(); };

            // Filtro por defecto
            string filtroGuardado = Nomina_2026_NET8.Properties.Settings.Default.MostrarFiltroArchivos;
            _filtroActual = string.Equals(filtroGuardado, "*.NOM", StringComparison.OrdinalIgnoreCase) ? "*.NOM" : "*.JSON";

            ConfigurarIndicadorEstado();
            RefrescarUnidades();
        }

        private void ConfigurarMenusPrincipal()
        {
            // Acceso mediante Alt.
            tsPersonal.ShortcutKeys = Keys.None;
            tsNomina.ShortcutKeys = Keys.None;

            tsPersonal.Text = "&Personal";
            tsNomina.Text = "&Nómina";
            tsConfiguracion.Text = "&Configuración";
            tsMostrar.Text = "&Mostrar";
            tsAcumulado.Text = "&Acumulado";

            // Conservar atajos existentes.
            tsCRUDPersonal.ShortcutKeys = Keys.F1;
            tsmIniciarCaptura.ShortcutKeys = Keys.F5;
            tsDatosDeLaEmpresa.ShortcutKeys = Keys.Alt | Keys.E;
            tsMostrarTarifasImpuestos.ShortcutKeys = Keys.Alt | Keys.T;

            // Homologar textos.
            tsCRUDPersonal.Text = "Agregar o editar personal";
            tsmIniciarCaptura.Text = "Iniciar captura";
            tsDatosDeLaEmpresa.Text = "Datos de la empresa";
            tsMostrarTarifasImpuestos.Text = "Tablas de impuestos";

            tsFiltrarArchivos.Text = "Filtrar archivos";

            tsMostrarJSON.Text = "Archivos JSON (C#)";
            tsMostrarNOM.Text = "Archivos NOM (VB6)";

            AcumJSON.Text = "Acumulados JSON";
            AcumNOM.Text = "Acumulados NOM";

            tsMostrarJSON.CheckOnClick = false;
            tsMostrarNOM.CheckOnClick = false;

            // Actualización manual.
            var opcionActualizar = new ToolStripMenuItem
            {
                Name = "tsActualizarDirectorio",
                Text = "&Actualizar directorio",
                ShortcutKeys = Keys.Control | Keys.R
            };

            opcionActualizar.Click += (sender, e) => ActualizarDirectorioActual();

            tsMostrar.DropDownItems.Add(new ToolStripSeparator());
            tsMostrar.DropDownItems.Add(opcionActualizar);

            // Buscar una ruta mediante teclado.
            var opcionBuscar = new ToolStripMenuItem
            {
                Name = "tsBuscarDirectorio",
                Text = "&Buscar directorio",
                ShortcutKeys = Keys.Control | Keys.L
            };

            opcionBuscar.Click += (sender, e) =>
            {
                txtBuscarRutaDirectorio.Focus();
                txtBuscarRutaDirectorio.SelectAll();
            };

            tsMostrar.DropDownItems.Add(opcionBuscar);

            // Impresiones reservadas.
            tsmImpresion.Enabled = false;
            tsmImpresionNomina.Enabled = false;
        }

        private void ConfigurarIndicadorEstado()
        {
            // Espacio inferior disponible.
            int izquierda = panelDatosEmpresa.Left;
            int superior = Math.Max(panelDatosEmpresa.Bottom, listBoxArchivos.Bottom) + 2;

            _lblEstadoPrincipal = new System.Windows.Forms.Label
                {
                    Name = "lblEstadoPrincipal",
                    Location = new Point(izquierda, superior),
                    Size = new Size(listBoxArchivos.Right - izquierda, 16),

                    Font = label5.Font,
                    AutoSize = false,
                    AutoEllipsis = true,
                    TabStop = false,

                    TextAlign = ContentAlignment.MiddleLeft,
                    Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                    ForeColor = SystemColors.ControlText,
                    Text = "Seleccione un directorio de trabajo."
                };

            Controls.Add(_lblEstadoPrincipal);

            _lblEstadoPrincipal.BringToFront();

            // Ayudas contextuales.
            _ayudaPrincipal = new ToolTip(components)
            {
                InitialDelay = 400,
                ReshowDelay = 100,
                AutoPopDelay = 10000,
                ShowAlways = true
            };

            _ayudaPrincipal.SetToolTip(txtBuscarRutaDirectorio, "Escribe o pega la ruta completa.");
            _ayudaPrincipal.SetToolTip(listBoxArchivos, "Doble clic o Enter para abrir la nómina.");

            ActualizarPresentacionPrincipal();
        }

        private void ActualizarPresentacionPrincipal()
        {
            if (_lblEstadoPrincipal == null)
                return;

            // Contabilizar únicamente archivos.
            int cantidad = listBoxArchivos.Items.Cast<object>().Count(item => !EsFilaSeparador(item));

            string formato = string.Equals(_filtroActual, "*.JSON", StringComparison.OrdinalIgnoreCase) ? "JSON" : "NOM";

            label5.Text = $"Archivos {formato} ({cantidad})";

            // Mostrar información completa.
            _ayudaPrincipal?.SetToolTip(lblRutaDirectorio, lblRutaDirectorio.Text);
            _ayudaPrincipal?.SetToolTip(lblEmpresa, lblEmpresa.Text);

            string ruta = lblRutaDirectorio.Text;

            string mensaje;
            Color color = SystemColors.ControlText;

            if (_procesandoRuep)
            {
                mensaje = "Procesando RUEP.dat...";
                color = Color.DarkBlue;
            }
            else if (_rutaNoDisponible)
            {
                mensaje = "Directorio no disponible. Ctrl + R para reintentar.";
                color = Color.Firebrick;
            }
            else if (string.IsNullOrWhiteSpace(ruta) || ruta == "-")
            {
                mensaje = "Seleccione un directorio de trabajo.";
            }
            else if (_ruepLeidoCorrectamente)
            {
                mensaje = "RUEP V9 disponible.";
                color = Color.DarkGreen;
            }
            else if (lblEmpresa.Text == "Error al leer RUEP.dat")
            {
                mensaje = "No fue posible interpretar RUEP.dat.";
                color = Color.Firebrick;
            }
            else if (tsDatosDeLaEmpresa.Enabled)
            {
                mensaje = "Archivos base disponibles. RUEP.dat pendiente de generar.";
                color = Color.DarkGoldenrod;
            }
            else
            {
                mensaje = "Directorio sin información de empresa disponible.";
            }

            _lblEstadoPrincipal.Text = mensaje;
            _lblEstadoPrincipal.ForeColor = color;

            _ayudaPrincipal?.SetToolTip(_lblEstadoPrincipal, mensaje);
        }

        // ── Load / Shown ──────────────────────────────────────────────────
        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            // Sincronizar checks del menú con el filtro guardado
            tsMostrarJSON.Checked = _filtroActual == "*.JSON";
            tsMostrarNOM.Checked = _filtroActual != "*.JSON";

            // Verificar que existan las tablas fiscales
            VerificarTablasTarifa();
        }

        private void FormPrincipal_Shown(object sender, EventArgs e)
        {
            string rutaGuardada = Nomina_2026_NET8.Properties.Settings.Default.RutaSeleccionada;

            if (string.IsNullOrWhiteSpace(rutaGuardada))
            {
                ActualizarPresentacionPrincipal();
                return;
            }

            try
            {
                // Intentar recuperar la ruta exacta.
                if (Directory.Exists(rutaGuardada) && SeleccionarYExpandirRuta(rutaGuardada))
                {
                    return;
                }

                string raiz = Path.GetPathRoot(rutaGuardada);

                // Conservar rutas de red o unidades desconectadas.
                if (rutaGuardada.StartsWith(@"\\") || string.IsNullOrWhiteSpace(raiz) || !Directory.Exists(raiz))
                {
                    MarcarRutaNoDisponible(rutaGuardada);
                    return;
                }

                // Recuperar el directorio local accesible más cercano.
                string rutaValida = ObtenerRutaValidaMasCercana(rutaGuardada);

                if (rutaValida != null && SeleccionarYExpandirRuta(rutaValida))
                {
                    MessageBox.Show($"El directorio guardado ya no está disponible:\n" + $"{rutaGuardada}\n\n" + $"Se seleccionó el directorio accesible más cercano:\n" + $"{rutaValida}", "Directorio no encontrado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MarcarRutaNoDisponible(rutaGuardada);
            }
            catch (Exception ex)
            {
                MarcarRutaNoDisponible(rutaGuardada);
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            // No cerrar durante la generación o sincronización.
            if (_procesandoRuep)
            {
                e.Cancel = true;
                return;
            }
        }

        // ── Eventos de ComboBox de unidades ───────────────────────────────
        private void cbUnidades_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string drive = cbUnidades.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(drive))
                NavegaAUnidad(drive);
        }

        // ── Eventos de TreeView ───────────────────────────────────────────
        private void treeViewDirectorios_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag == null)
                return;

            if (_nodoSeleccionadoAnterior != null && _nodoSeleccionadoAnterior != e.Node)
            {
                string icono = _nodoSeleccionadoAnterior.IsExpanded ? "FOLDERABIERTO" : "FOLDER";

                _nodoSeleccionadoAnterior.ImageKey = icono;
                _nodoSeleccionadoAnterior.SelectedImageKey = icono;
            }

            e.Node.ImageKey = "FOLDERABIERTO";
            e.Node.SelectedImageKey = "FOLDERABIERTO";

            _nodoSeleccionadoAnterior = e.Node;

            if (_seleccionandoRuta || _procesandoRuep)
                return;

            string ruta = e.Node.Tag.ToString();

            SincronizarUnidadSeleccionada(ruta);

            if (!Directory.Exists(ruta))
            {
                MarcarRutaNoDisponible(ruta);
                return;
            }

            txtBuscarRutaDirectorio.Clear();

            AplicarRutaSeleccionada(ruta);
        }

        private void treeViewDirectorios_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            var node = e.Node;
            node.ImageKey = "FOLDERABIERTO";
            node.SelectedImageKey = "FOLDERABIERTO";

            // Detecta dummy con Tag == null (consistente con LoadSubDirectories)
            if (node.Nodes.Count == 0 || node.Nodes.Cast<TreeNode>().Any(n => n.Tag == null))
            {
                LoadSubDirectories(node);
            }
        }
        //Comentario
        private void treeViewDirectorios_AfterCollapse(object sender, TreeViewEventArgs e)
        {
            // Si es el nodo seleccionado actualmente, que se mantenga "abierto"
            if (e.Node == treeViewDirectorios.SelectedNode) return;

            e.Node.ImageKey = "FOLDER";
            e.Node.SelectedImageKey = "FOLDER";
        }

        private void treeViewDirectorios_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (treeViewDirectorios == null || e.Node == null) return;

            if (e.Node == treeViewDirectorios.SelectedNode)
            {
                using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(81, 113, 232));
                e.Graphics.FillRectangle(brush, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, treeViewDirectorios.Font, e.Bounds, System.Drawing.Color.White, TextFormatFlags.GlyphOverhangPadding);
            }
            else
            {
                e.DrawDefault = true;
            }
        }

        private void treeViewDirectorios_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Space)
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;

            if (_procesandoRuep)
                return;

            TreeNode nodo = treeViewDirectorios.SelectedNode;

            if (nodo?.Tag == null)
                return;

            string ruta = nodo.Tag.ToString();

            if (!Directory.Exists(ruta))
            {
                MarcarRutaNoDisponible(ruta);
                return;
            }

            if (!nodo.IsExpanded)
            {
                nodo.Expand();
            }

            AplicarRutaSeleccionada(ruta);
        }

        // ── Eventos de ListBox ────────────────────────────────────────────
        private void listBoxArchivos_DoubleClick(object sender, EventArgs e)
        {
            if (EsFilaSeparador(listBoxArchivos.SelectedItem)) return;
            AbrirArchivoSeleccionado();
        }

        private void listBoxArchivos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            if (_procesandoRuep)
                return;

            if (listBoxArchivos.SelectedItem == null)
                return;

            if (EsFilaSeparador(
                listBoxArchivos.SelectedItem))
            {
                return;
            }

            AbrirArchivoSeleccionado();
        }

        // ── Eventos de búsqueda manual ────────────────────────────────────
        private void btnBuscarDirectorio_Click(object sender, EventArgs e) => BuscarRutaManual();

        private void txtBuscarRutaDirectorio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            if (_procesandoRuep)
                return;

            BuscarRutaManual();
        }

        // ── Eventos de toolbar — Personal ─────────────────────────────────
        private async void tsCRUDPersonal_Click(object sender, EventArgs e)
        {
            await EjecutarConValidacionRuep((rutaTrabajo, rutaRUEP) => AbrirFormEdicionPersonal(rutaRUEP), "No se ha encontrado el archivo RUEP.dat.\n\n" + "¿Desea generarlo ahora?", preguntarContinuarDespuesGenerar: false, sincronizarAntesDeAbrir: true);
        }

        private void tsmImpresion_Click(object sender, EventArgs e)
        {
            //Aquí va la función de imprimir GridView de Form "FormEditarInfoPersonal" (Form 4 en versión VB).
        }

        // ── Eventos de toolbar — Nómina ───────────────────────────────────
        private async void tsmIniciarCaptura_Click(object sender, EventArgs e)
        {
            await EjecutarConValidacionRuep((rutaTrabajo, rutaRUEP) => AbrirFormCaptura(rutaTrabajo, rutaRUEP), "No se ha encontrado el archivo RUEP.dat.\n\n¿Desea generarlo para iniciar la captura de nómina?", preguntarContinuarDespuesGenerar: true);
        }

        private void tsmImpresionNomina_Click(object sender, EventArgs e)
        {
            // Reservado para futura implementación de impresión de nómina
        }

        // ── Eventos de toolbar — Configuración ───────────────────────────
        private async void tsDatosDeLaEmpresa_Click(object sender, EventArgs e)
        {
            await EjecutarConValidacionRuep((rutaTrabajo, rutaRUEP) => AbrirFormEmpresaUnificado(rutaRUEP), "No se ha encontrado el archivo RUEP.dat.\n\n¿Desea generarlo para acceder a los datos de la empresa?");
        }

        private void tsMostrarTarifasImpuestos_Click(object sender, EventArgs e)
        {
            if (_procesandoRuep)
                return;

            try
            {
                if (!File.Exists(TarifasRepository.Ruta))
                    ForzarGeneracionTablas();
                if (!File.Exists(TarifasRepository.Ruta))
                    return;

                using var formTablas = new FormImpuestosTablas();
                formTablas.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No fue posible abrir las tablas de impuestos:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsAcercaDe_Click(object sender, EventArgs e)
        {
            FormVersion frmVersion = new FormVersion();
            frmVersion.ShowDialog();
        }

        // ── Eventos de toolbar — Mostrar ──────────────────────────────────
        private void tsMostrarJSON_Click(object sender, EventArgs e) => CambiarFiltroArchivos("*.JSON");
        private void tsMostrarNOM_Click(object sender, EventArgs e) => CambiarFiltroArchivos("*.NOM");

        // ── Eventos de toolbar — Acumulados ──────────────────────────────
        private void AcumJSON_Click(object sender, EventArgs e)
        {
            string ruta = lblRutaDirectorio.Text;
            if (!Directory.Exists(ruta))
            {
                MessageBox.Show("Debe seleccionar una carpeta válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var f = new FormAcumulados
            {
                RutaOrigen = ruta,
                ModoNOM = false
            };
            f.Show();
        }

        private void AcumNOM_Click(object sender, EventArgs e)
        {
            string ruta = lblRutaDirectorio.Text;
            if (!Directory.Exists(ruta))
            {
                MessageBox.Show("Debe seleccionar una carpeta válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var f = new FormAcumulados
            {
                RutaOrigen = ruta,
                ModoNOM = true
            };
            f.Show();
        }

        // ── Métodos privados — Navegación ─────────────────────────────────
        private void ActualizarContextoEmpresa(string ruta, bool mostrarError = true)
        {
            LimpiarLabels();

            try
            {
                if (string.IsNullOrWhiteSpace(ruta) || ruta == "-")
                {
                    _rutaNoDisponible = false;
                    AplicarPermisos(CapacidadesDirectorio.Ninguna);
                    return;
                }

                if (!Directory.Exists(ruta))
                {
                    MarcarRutaNoDisponible(ruta);
                    return;
                }

                _rutaNoDisponible = false;

                InterpretarYMostrarEmpre(ruta, mostrarError);
                AplicarPermisos(EvaluarDirectorio(ruta));
            }
            finally
            {
                ActualizarPresentacionPrincipal();
            }
        }

        private void MarcarRutaNoDisponible(string ruta)
        {
            _timerRefreshArchivos?.Stop();

            _watcherDirectorio?.Dispose();
            _watcherDirectorio = null;

            _contextoPendiente = false;
            _watcherReinicioPendiente = false;
            _rutaNoDisponible = true;

            lblRutaDirectorio.Text = ruta;

            listBoxArchivos.Items.Clear();

            LimpiarLabels();

            AplicarPermisos(CapacidadesDirectorio.Ninguna);

            ActualizarPresentacionPrincipal();
        }

        private void AplicarRutaSeleccionada(string ruta)
        {
            if (_procesandoRuep || string.IsNullOrWhiteSpace(ruta))
            {
                return;
            }

            if (!Directory.Exists(ruta))
            {
                MarcarRutaNoDisponible(ruta);
                return;
            }

            ruta = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ruta));

            bool mismaRuta = MismaRuta(lblRutaDirectorio.Text, ruta);
            bool estabaNoDisponible = _rutaNoDisponible;

            _rutaNoDisponible = false;
            lblRutaDirectorio.Text = ruta;

            LoadFiles(ruta, conservarSeleccion: mismaRuta && !estabaNoDisponible);
            ActualizarContextoEmpresa(ruta);

            if (!mismaRuta || estabaNoDisponible || _watcherDirectorio == null)
            {
                IniciarWatcherDirectorio(ruta);
            }

            if (!MismaRuta(Nomina_2026_NET8.Properties.Settings.Default.RutaSeleccionada, ruta))
            {
                Nomina_2026_NET8.Properties.Settings.Default.RutaSeleccionada = ruta;
                Nomina_2026_NET8.Properties.Settings.Default.Save();
            }

            ActualizarPresentacionPrincipal();
        }

        private static bool MismaRuta(string ruta1, string ruta2)
        {
            if (string.IsNullOrWhiteSpace(ruta1) || string.IsNullOrWhiteSpace(ruta2))
            {
                return false;
            }

            try
            {
                string a = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ruta1));
                string b = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ruta2));

                return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private void ActualizarDirectorioActual()
        {
            if (_procesandoRuep)
                return;

            RefrescarUnidades();

            string ruta = lblRutaDirectorio.Text;

            if (string.IsNullOrWhiteSpace(ruta) || ruta == "-")
            {
                ActualizarPresentacionPrincipal();
                return;
            }

            try
            {
                if (!Directory.Exists(ruta))
                {
                    MarcarRutaNoDisponible(ruta);
                    MessageBox.Show("El directorio todavía no está disponible.", "Actualizar directorio", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }

                if (!SeleccionarYExpandirRuta(ruta))
                {
                    MessageBox.Show("No fue posible localizar el directorio.", "Actualizar directorio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TreeNode nodo = treeViewDirectorios.SelectedNode;

                if (nodo != null && nodo.IsExpanded)
                {
                    LoadSubDirectories(nodo);
                }

                if (_watcherDirectorio == null)
                {
                    IniciarWatcherDirectorio(ruta);
                }

                ActualizarPresentacionPrincipal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No fue posible actualizar el directorio:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuscarRutaManual()
        {
            if (_procesandoRuep)
                return;

            string ruta = txtBuscarRutaDirectorio.Text.Trim().Trim('"');

            if (string.IsNullOrWhiteSpace(ruta))
            {
                MessageBox.Show("Ingrese una ruta válida.", "Buscar directorio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBuscarRutaDirectorio.Focus();
                return;
            }

            try
            {
                ruta = Environment.ExpandEnvironmentVariables(ruta);

                if (!Path.IsPathFullyQualified(ruta))
                {
                    throw new ArgumentException("Debe ingresar la ruta completa del directorio.");
                }

                ruta = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ruta));

                if (!Directory.Exists(ruta))
                {
                    MessageBox.Show("La ruta no existe o no está disponible.", "Directorio no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                if (!SeleccionarYExpandirRuta(ruta))
                {
                    MessageBox.Show("No fue posible localizar el directorio en el explorador.", "Buscar directorio", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                txtBuscarRutaDirectorio.Clear();
                treeViewDirectorios.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la ruta:\n" + ex.Message, "Buscar directorio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NavegaAUnidad(string drive)
        {
            if (_procesandoRuep || string.IsNullOrWhiteSpace(drive))
            {
                return;
            }

            if (!Directory.Exists(drive) || !SeleccionarYExpandirRuta(drive))
            {
                MessageBox.Show("La unidad seleccionada no está disponible.", "Unidad no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                if (Directory.Exists(lblRutaDirectorio.Text))
                {
                    SincronizarUnidadSeleccionada(lblRutaDirectorio.Text);
                }
                else
                {
                    cbUnidades.SelectedIndex = -1;
                }

                return;
            }

            treeViewDirectorios.SelectedNode?.Expand();
        }

        private bool SeleccionarYExpandirRuta(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !Directory.Exists(ruta))
            {
                return false;
            }

            ruta = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ruta));

            string raiz = Path.GetPathRoot(ruta);

            if (string.IsNullOrWhiteSpace(raiz))
                return false;

            _seleccionandoRuta = true;

            treeViewDirectorios.BeginUpdate();

            try
            {
                TreeNode nodoActual = treeViewDirectorios.Nodes.Cast<TreeNode>().FirstOrDefault(n => MismaRuta(n.Tag?.ToString(), raiz));

                // Agregar unidades o rutas de red disponibles.
                if (nodoActual == null)
                {
                    nodoActual = new TreeNode(raiz)
                    {
                        Tag = raiz,
                        ImageKey = "FOLDER",
                        SelectedImageKey = "FOLDER"
                    };

                    nodoActual.Nodes.Add(new TreeNode("Cargando..."));

                    treeViewDirectorios.Nodes.Add(nodoActual);
                }

                string[] partes = ruta.Substring(raiz.Length).Split(
                    new[]
                    {
                        Path.DirectorySeparatorChar,
                        Path.AltDirectorySeparatorChar
                    }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string parte in partes)
                {
                    string rutaHija = Path.Combine(nodoActual.Tag.ToString(), parte);

                    TreeNode hijo = nodoActual.Nodes.Cast<TreeNode>().FirstOrDefault(n => MismaRuta(n.Tag?.ToString(), rutaHija));

                    if (hijo == null)
                    {
                        LoadSubDirectories(nodoActual);
                        hijo = nodoActual.Nodes.Cast<TreeNode>().FirstOrDefault(n => MismaRuta(n.Tag?.ToString(), rutaHija));
                    }

                    // Permitir una ruta indicada explícitamente.
                    if (hijo == null && Directory.Exists(rutaHija))
                    {
                        hijo = new TreeNode(parte)
                        {
                            Tag = rutaHija,
                            ImageKey = "FOLDER",
                            SelectedImageKey = "FOLDER"
                        };

                        hijo.Nodes.Add(new TreeNode("Cargando..."));

                        nodoActual.Nodes.Add(hijo);
                    }

                    if (hijo == null)
                        return false;

                    nodoActual.Expand();
                    nodoActual = hijo;
                }

                if (!MismaRuta(nodoActual.Tag?.ToString(), ruta))
                    return false;

                treeViewDirectorios.SelectedNode = nodoActual;

                nodoActual.EnsureVisible();

                SincronizarUnidadSeleccionada(ruta);
            }
            finally
            {
                treeViewDirectorios.EndUpdate();
                _seleccionandoRuta = false;
            }

            // Aplicar únicamente la ruta exacta.
            AplicarRutaSeleccionada(ruta);

            return true;
        }

        private void SincronizarUnidadSeleccionada(string ruta)
        {
            string raiz = Path.GetPathRoot(ruta);

            if (string.IsNullOrWhiteSpace(raiz))
                return;

            var unidad = cbUnidades.Items.Cast<object>().FirstOrDefault(x => MismaRuta(x.ToString(), raiz));

            if (unidad == null)
            {
                cbUnidades.Items.Add(raiz);
                unidad = raiz;
            }

            cbUnidades.SelectedItem = unidad;
        }

        // ── Métodos privados — Carga de UI ──────────────────────────────── 
        /// Carga todas las unidades de disco como nodos raíz del TreeView. Lazy loading: cada nodo tiene un dummy (Tag = null) hasta que se expande.
        private void CargarTreeViewDesdeRaiz()
        {
            treeViewDirectorios.Nodes.Clear();

            foreach (var drive in DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable || d.DriveType == DriveType.Network))
            {
                var nodo = new TreeNode(drive.Name)
                {
                    Tag = drive.Name,
                    ImageKey = "FOLDER",
                    SelectedImageKey = "FOLDER"
                };
                // Dummy con Tag = null para lazy load consistente
                nodo.Nodes.Add(new TreeNode("Cargando...") { Tag = null });
                treeViewDirectorios.Nodes.Add(nodo);
            }
        }

        private void RefrescarUnidades()
        {
            string rutaActual = lblRutaDirectorio.Text;
            string raizActual = null;

            try
            {
                if (Path.IsPathFullyQualified(rutaActual))
                    raizActual = Path.GetPathRoot(rutaActual);
            }
            catch
            {
                // No existe una ruta seleccionada válida.
            }

            var unidades = new List<string>();

            try
            {
                unidades = DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable || d.DriveType == DriveType.Network).Select(d => d.Name).OrderBy(d => d).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return;
            }

            // Conservar la unidad actual, incluso si está desconectada.
            if (!string.IsNullOrWhiteSpace(raizActual) && !unidades.Any(u => MismaRuta(u, raizActual)))
            {
                unidades.Add(raizActual);
            }

            cbUnidades.BeginUpdate();

            try
            {
                cbUnidades.Items.Clear();
                cbUnidades.Items.AddRange(unidades.Cast<object>().ToArray());
                cbUnidades.SelectedIndex = -1;

                if (!string.IsNullOrWhiteSpace(raizActual))
                {
                    SincronizarUnidadSeleccionada(rutaActual);
                }
            }
            finally
            {
                cbUnidades.EndUpdate();
            }

            // Agregar nuevas unidades sin reconstruir el árbol.
            foreach (string unidad in unidades)
            {
                bool existe = treeViewDirectorios.Nodes.Cast<TreeNode>().Any(n => MismaRuta(n.Tag?.ToString(),unidad));
                if (existe)
                    continue;

                var nodo = new TreeNode(unidad)
                {
                    Tag = unidad,
                    ImageKey = "FOLDER",
                    SelectedImageKey = "FOLDER"
                };

                nodo.Nodes.Add(new TreeNode("Cargando..."));
                treeViewDirectorios.Nodes.Add(nodo);
            }
        }

        private void LoadSubDirectories(TreeNode node)
        {
            string path = node.Tag?.ToString();

            if (string.IsNullOrWhiteSpace(path))
                return;

            List<string> directorios;

            try
            {
                directorios = Directory.EnumerateDirectories(path).ToList();
            }
            catch
            {
                return;
            }

            var visibles = new List<string>();

            foreach (string dir in directorios)
            {
                try
                {
                    FileAttributes atributos = File.GetAttributes(dir);

                    if (atributos.HasFlag(FileAttributes.Hidden) || atributos.HasFlag(FileAttributes.System))
                    {
                        continue;
                    }

                    visibles.Add(dir);
                }
                catch
                {
                    continue;
                }
            }

            // Eliminar placeholders y directorios desaparecidos.
            for (int i = node.Nodes.Count - 1; i >= 0; i--)
            {
                TreeNode hijo = node.Nodes[i];
                string rutaHija = hijo.Tag?.ToString();

                if (rutaHija == null || !directorios.Any(d => MismaRuta(d, rutaHija)))
                {
                    node.Nodes.RemoveAt(i);
                }
            }

            // Agregar únicamente directorios nuevos.
            foreach (string dir in visibles.OrderBy(d => Path.GetFileName(d), StringComparer.CurrentCultureIgnoreCase))
            {
                bool existe = node.Nodes.Cast<TreeNode>().Any(n => MismaRuta(n.Tag?.ToString(), dir));

                if (existe)
                    continue;

                var hijo = new TreeNode(Path.GetFileName(dir))
                {
                    Tag = dir,
                    ImageKey = "FOLDER",
                    SelectedImageKey = "FOLDER"
                };

                hijo.Nodes.Add(new TreeNode("Cargando..."));
                node.Nodes.Add(hijo);
            }
        }

        private void LoadFiles(string path, bool conservarSeleccion = false, bool silencioso = false)
        {
            string archivoSeleccionado = conservarSeleccion ? listBoxArchivos.SelectedItem?.ToString() : null;
            int indiceSuperior = listBoxArchivos.Items.Count > 0 ? listBoxArchivos.TopIndex : 0;

            listBoxArchivos.BeginUpdate();

            try
            {
                listBoxArchivos.Items.Clear();

                if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
                {
                    return;
                }

                bool verJSON = string.Equals(_filtroActual, "*.JSON", StringComparison.OrdinalIgnoreCase);
                string extension = verJSON ? ".json" : ".nom";
                var nombres = Directory.EnumerateFiles(path).Where(f => string.Equals(Path.GetExtension(f), extension, StringComparison.OrdinalIgnoreCase)).Select(Path.GetFileName).ToList();
                var clasificados = nombres.Select(ClasificarArchivo).ToList();
                var normales = clasificados.Where(a => a.EsNormal).OrderBy(a => a.Anio).ThenBy(a => a.Mes).ThenBy(a => a.Quincena).ToList();
                var especiales = clasificados.Where(a => !a.EsNormal).OrderBy(a => a.Numero).ThenBy(a => a.Concepto, StringComparer.CurrentCultureIgnoreCase).ToList();

                if (normales.Count > 0)
                {
                    listBoxArchivos.Items.AddRange(normales.Select(a => (object)a.NombreArchivo).ToArray());
                }

                if (normales.Count > 0 && especiales.Count > 0)
                {
                    listBoxArchivos.Items.Add(SeparadorEspeciales);
                }

                if (especiales.Count > 0)
                {
                    listBoxArchivos.Items.AddRange(especiales.Select(a => (object)a.NombreArchivo).ToArray());
                }

                // Recuperar selección anterior.
                if (conservarSeleccion && !string.IsNullOrWhiteSpace(archivoSeleccionado))
                {
                    for (int i = 0; i < listBoxArchivos.Items.Count; i++)
                    {
                        if (string.Equals(listBoxArchivos.Items[i].ToString(), archivoSeleccionado, StringComparison.OrdinalIgnoreCase))
                        {
                            listBoxArchivos.SelectedIndex = i;
                            break;
                        }
                    }
                }

                // Recuperar posición del desplazamiento.
                if (conservarSeleccion && listBoxArchivos.Items.Count > 0)
                {
                    listBoxArchivos.TopIndex = Math.Min(indiceSuperior, listBoxArchivos.Items.Count - 1);
                }
            }
            catch (Exception ex)
            {
                if (!silencioso)
                {
                    MessageBox.Show("Error al cargar archivos:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine(
                        ex.Message);
                }
            }
            finally
            {
                listBoxArchivos.EndUpdate();

                ActualizarPresentacionPrincipal();
            }
        }

        private void LimpiarLabels()
        {
            lblEmpresa.Text = string.Empty;
            lblAnio.Text = string.Empty;
            lblSalarioMinimo.Text = string.Empty;
            lblUMA.Text = string.Empty;

            EmpresaNombre = string.Empty;
            anioEmpresa = 0;
            salarioMinimo = 0m;

            _ruepLeidoCorrectamente = false;
        }

        // Solo rama RUEP.dat — rama EMPRESA.dno eliminada (código muerto)
        private void InterpretarYMostrarEmpre(string directoryPath, bool mostrarError = true)
        {
            string rutaRUEP = Path.Combine(directoryPath, "RUEP.dat");

            // ====================================================
            // CASO 1: EXISTE RUEP.DAT
            // Lectura directa del formato RUEP V9
            // ====================================================

            if (File.Exists(rutaRUEP))
            {
                try
                {
                    // Descifrar y leer el JSON sin modificarlo.
                    JObject datos = CryptoService.LoadEncrypted<JObject>(rutaRUEP);

                    if (datos == null)
                        throw new InvalidDataException("No fue posible obtener los datos del RUEP.");

                    // Validar estructura RUEP V9.
                    if (datos["datos_fiscales"] is not JObject || datos["cfdi_nomina"] is not JObject || datos["personal"] is not JArray)
                    {
                        throw new InvalidDataException("El archivo no contiene la estructura esperada de RUEP V9.");
                    }

                    var modeloV9 = datos.ToObject<RuepRoot>();

                    RuepService.ValidarIdentificadores(modeloV9);

                    if (modeloV9.personal.Count == 0)
                    {
                        throw new InvalidDataException("El RUEP no contiene empleados.");
                    }

                    // ====================================================
                    // CAMPOS GENERALES DE EMPRESA - RUEP V9
                    // ====================================================

                    string nombreEmpresa = datos.Value<string>("nombre") ?? "";
                    int? anioFiscal = datos.Value<int?>("anio_fiscal");
                    decimal? salarioMinimoV9 = datos.Value<decimal?>("salario_minimo");
                    decimal? umaPorDiaV9 = datos.Value<decimal?>("uma_por_dia");
                    
                    // Validar campos indispensables.
                    if (string.IsNullOrWhiteSpace(nombreEmpresa) || !anioFiscal.HasValue || anioFiscal.Value <= 0 || !salarioMinimoV9.HasValue || !umaPorDiaV9.HasValue)
                    {
                        throw new InvalidDataException("Faltan datos generales obligatorios en RUEP V9.");
                    }

                    // ====================================================
                    // FORMATO MONETARIO
                    // ====================================================

                    var formato = new System.Globalization.NumberFormatInfo
                    {
                        CurrencySymbol = "$",
                        CurrencyDecimalDigits = 2
                    };

                    // ====================================================
                    // MOSTRAR DATOS EN FORMPRINCIPAL
                    // ====================================================

                    lblEmpresa.Text = nombreEmpresa;
                    lblAnio.Text = anioFiscal.Value.ToString();
                    lblSalarioMinimo.Text = salarioMinimoV9.Value.ToString("C", formato);
                    lblUMA.Text = umaPorDiaV9.Value.ToString("C", formato);

                    // ====================================================
                    // VARIABLES INTERNAS
                    // ====================================================

                    EmpresaNombre = nombreEmpresa;
                    anioEmpresa = anioFiscal.Value;
                    salarioMinimo = salarioMinimoV9.Value;

                    _ruepLeidoCorrectamente = true;
                }
                catch (Exception ex)
                {
                    LimpiarLabels();

                    lblEmpresa.Text = "Error al leer RUEP.dat";

                    if (mostrarError)
                    {
                        MessageBox.Show("No fue posible interpretar RUEP V9.\n\nArchivo:\n" + rutaRUEP + "\n\nDetalle:\n" + ex.Message, "Error de lectura RUEP V9", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine(
                            ex.Message);
                    }
                }

                return;
            }

            // ====================================================
            // CASO 2: NO EXISTE RUEP.DAT
            // Lectura provisional de encabezado VB6
            // ====================================================

            if (ExistenArchivosBaseParaRuep(directoryPath))
            {
                try
                {
                    var encabezado =
                        new RuepGenerator().LeerEncabezadoEmpresa(directoryPath);

                    var formato = new System.Globalization.NumberFormatInfo
                    {
                        CurrencySymbol = "$",
                        CurrencyDecimalDigits = 2
                    };

                    lblEmpresa.Text = encabezado.Nombre;
                    lblAnio.Text = encabezado.AnoFiscal.ToString();

                    lblSalarioMinimo.Text =
                        encabezado.SalarioMinimo.ToString("C", formato);

                    lblUMA.Text =
                        encabezado.Uma.ToString("C", formato);

                    EmpresaNombre = encabezado.Nombre;
                    anioEmpresa = encabezado.AnoFiscal;
                    salarioMinimo = encabezado.SalarioMinimo;
                }
                catch
                {
                    LimpiarLabels();
                }

                return;
            }

            // ====================================================
            // CASO 3: SIN INFORMACIÓN DE EMPRESA
            // ====================================================

            LimpiarLabels();
        }

        // ── Filtro de archivos ────────────────────────────────────────────
        private void CambiarFiltroArchivos(string filtro)
        {
            if (_procesandoRuep)
                return;

            if (filtro != "*.JSON" && filtro != "*.NOM")
            {
                return;
            }

            bool mismoFiltro = string.Equals(_filtroActual, filtro, StringComparison.OrdinalIgnoreCase);

            _filtroActual = filtro;

            tsMostrarJSON.Checked = filtro == "*.JSON";
            tsMostrarNOM.Checked = filtro == "*.NOM";

            if (!mismoFiltro)
            {
                Nomina_2026_NET8.Properties.Settings.Default.MostrarFiltroArchivos = filtro;
                Nomina_2026_NET8.Properties.Settings.Default.Save();
            }

            string ruta = lblRutaDirectorio.Text;

            if (Directory.Exists(ruta))
            {
                LoadFiles(ruta, conservarSeleccion: mismoFiltro);
            }
            else if (!string.IsNullOrWhiteSpace(ruta) && ruta != "-")
            {
                MarcarRutaNoDisponible(ruta);
            }
            else
            {
                listBoxArchivos.Items.Clear();
            }

            ActualizarPresentacionPrincipal();
        }

        // ── Permisos de botones según directorio ──────────────────────────
        private CapacidadesDirectorio EvaluarDirectorio(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !Directory.Exists(ruta))
            {
                return CapacidadesDirectorio.Ninguna;
            }

            string rutaRUEP = Path.Combine(ruta, "RUEP.dat");
            var capacidades = CapacidadesDirectorio.Ninguna;

            // RUEP existente y correctamente interpretado.
            if (File.Exists(rutaRUEP))
            {
                if (!_ruepLeidoCorrectamente)
                    return CapacidadesDirectorio.Ninguna;

                capacidades |= CapacidadesDirectorio.Empresa;
                capacidades |= CapacidadesDirectorio.Personal;
                capacidades |= CapacidadesDirectorio.Nomina;

                return capacidades;
            }

            // Archivos suficientes para generar RUEP.
            if (ExistenArchivosBaseParaRuep(ruta))
            {
                capacidades |= CapacidadesDirectorio.Empresa;
                capacidades |= CapacidadesDirectorio.Personal;
                capacidades |= CapacidadesDirectorio.Nomina;
            }

            return capacidades;
        }

        private void AplicarPermisos(CapacidadesDirectorio caps)
        {
            bool permiteEmpresa = caps.HasFlag(CapacidadesDirectorio.Empresa);
            bool permitePersonal = caps.HasFlag(CapacidadesDirectorio.Personal);
            bool permiteNomina = caps.HasFlag(CapacidadesDirectorio.Nomina);

            tsDatosDeLaEmpresa.Enabled = permiteEmpresa;
            tsCRUDPersonal.Enabled = permitePersonal;
            tsmIniciarCaptura.Enabled = permiteNomina;

            // Impresiones pendientes de implementación.
            tsmImpresion.Enabled = false;
            tsmImpresionNomina.Enabled = false;

            AcumJSON.Enabled = permiteNomina;
            AcumNOM.Enabled = permiteNomina;
        }

        // ── Apertura de archivos ──────────────────────────────────────────

        private void AbrirArchivoSeleccionado()
        {
            if (_procesandoRuep || listBoxArchivos.SelectedItem == null || EsFilaSeparador(listBoxArchivos.SelectedItem))
            {
                return;
            }

            string rutaActual = lblRutaDirectorio.Text;

            if (!Directory.Exists(rutaActual))
            {
                MarcarRutaNoDisponible(rutaActual);
                return;
            }

            string nombreArchivo = listBoxArchivos.SelectedItem.ToString();
            string rutaFull = Path.Combine(lblRutaDirectorio.Text, nombreArchivo);

            bool esJson = nombreArchivo.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
            bool esNom = nombreArchivo.EndsWith(".nom", StringComparison.OrdinalIgnoreCase);

            if (!esJson && !esNom) return;

            if (!File.Exists(rutaFull))
            {
                LoadFiles(rutaActual, conservarSeleccion: true, silencioso: true);
                MessageBox.Show("El archivo seleccionado ya no está disponible.", "Archivo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Visible = false;
                using var form = new FormCaptura
                {
                    RequiereRUEP = false,
                    ModoSoloLectura = true,
                    SalarioMinimo = this.salarioMinimo,
                    AnioEmpresa = this.anioEmpresa,
                    RutaArchivoACargar = rutaFull
                };
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Visible = true;
            }
        }

        // ── Apertura de Forms hijos ───────────────────────────────────────
        private void AbrirFormCaptura(string rutaTrabajo, string rutaRUEP)
        {
            try
            {
                this.Visible = false;

                using var formCaptura = new FormCaptura
                {
                    RutaTrabajo = rutaTrabajo,
                    RutaRUEP = rutaRUEP,
                    AnioEmpresa = anioEmpresa,
                    SalarioMinimo = salarioMinimo
                };

                formCaptura.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la captura de nómina:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Visible = true;
            }
        }

        private void AbrirFormEdicionPersonal(string rutaRUEP)
        {
            try
            {
                this.Visible = false;
                using var form = new FormEDICIONCENTRALPERSONAL
                {
                    RutaRUEP = rutaRUEP
                };

                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la edición de personal:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Visible = true;
                ActualizarContextoEmpresa(Path.GetDirectoryName(rutaRUEP));
            }
        }

        private void AbrirFormEmpresaUnificado(string rutaRUEP)
        {
            using var form = new FormEmpresaUnificado
            {
                RutaArchivoEmpresa = rutaRUEP
            };

            form.ShowDialog(this);

            ActualizarContextoEmpresa(Path.GetDirectoryName(rutaRUEP));
        }

        // ── Validación de RUEP antes de abrir Forms ───────────────────────
        /// Patrón central para validar/generar RUEP.dat antes de ejecutar cualquier acción que lo requiera.
        private async Task EjecutarConValidacionRuep(Action<string, string> accionFinal, string mensajeGeneracion, bool preguntarContinuarDespuesGenerar = false, bool sincronizarAntesDeAbrir = false)
        {
            if (_procesandoRuep)
                return;

            string rutaTrabajo = lblRutaDirectorio.Text;

            if (!Directory.Exists(rutaTrabajo))
            {
                MessageBox.Show("Debe seleccionar un directorio válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string rutaRUEP = Path.Combine(rutaTrabajo, "RUEP.dat");
            bool requiereGeneracion = !File.Exists(rutaRUEP);

            if (requiereGeneracion)
            {
                if (!ExistenArchivosBaseParaRuep(rutaTrabajo))
                {
                    MessageBox.Show("No se encontraron los archivos base necesarios.", "Archivos insuficientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show(mensajeGeneracion, "RUEP.dat no encontrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
            }
            else
            {
                ActualizarContextoEmpresa(rutaTrabajo);

                if (!_ruepLeidoCorrectamente)
                    return;
            }

            SyncResult sync = null;

            string errorGeneracion = null;
            string errorSincronizacion = null;

            try
            {
                _procesandoRuep = true;
                UseWaitCursor = true;
                ActualizarPresentacionPrincipal();
                Enabled = false;

                // Generación fuera del hilo de interfaz.
                if (requiereGeneracion)
                {
                    try
                    {
                        await Task.Run(() => new RuepGenerator().Generar(rutaTrabajo));
                    }
                    catch (Exception ex)
                    {
                        errorGeneracion = ex.Message;
                    }
                }

                // Sincronizar una sola vez.
                if (errorGeneracion == null && (requiereGeneracion || sincronizarAntesDeAbrir))
                {
                    try
                    {
                        sync = await Task.Run(() => BDSyncService.SincronizarRUEP(rutaRUEP));
                    }
                    catch (Exception ex)
                    {
                        errorSincronizacion = ex.Message;
                    }
                }
            }
            finally
            {
                _procesandoRuep = false;

                UseWaitCursor = false;
                Enabled = true;

                ActualizarPresentacionPrincipal();
            }

            ActualizarContextoEmpresa(rutaTrabajo);

            if (errorGeneracion != null)
            {
                MessageBox.Show("Error al generar RUEP.dat:\n\n" + errorGeneracion, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_ruepLeidoCorrectamente)
                return;

            // Un error de BD no invalida un RUEP correcto.
            if (errorSincronizacion != null)
            {
                MessageBox.Show("RUEP.dat está disponible, pero no fue posible completar la sincronización con BD.\n\n" + errorSincronizacion, "Sincronización", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MostrarResultadoSincronizacion(sync);

            if (requiereGeneracion)
            {
                MessageBox.Show("RUEP.dat generado correctamente. Se recomienda verificar los datos del personal antes de continuar.", "RUEP generado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (preguntarContinuarDespuesGenerar && MessageBox.Show("¿Desea continuar?", "Continuar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
            }

            accionFinal(rutaTrabajo, rutaRUEP);
        }

        internal static void MostrarDetalleDesplazable(IWin32Window propietario, string titulo, string encabezado, IEnumerable<string> detalles)
        {
            using var ventana = new FormDetalleInformacion();

            ventana.CargarInformacion(titulo, encabezado, detalles);
            ventana.ShowDialog(propietario);
        }

        private void MostrarResultadoSincronizacion(SyncResult sync)
        {
            if (sync == null)
                return;

            if (!sync.HuboCambios && !sync.TieneDiscrepancias && sync.PendientesAlta == 0)
            {
                return;
            }

            string resumen = "Consulta de información de personal finalizada.\n\n" + $"Empleados actualizados: {sync.Actualizados}\n" + $"Empleados sin cambios: {sync.SinCambios}\n" + $"Empleados pendientes: {sync.PendientesAlta}";

            if (sync.PendientesAlta > 0)
            {
                resumen += "\n\nLos nuevos empleados podrán consultarse desde Edición Central de Personal.";
            }

            if (!sync.TieneDiscrepancias)
            {
                MessageBox.Show(this, resumen, "Sincronización de personal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            resumen += "\n\nObservaciones registradas: " + sync.Discrepancias.Count + "\n\n¿Desea consultar el detalle?";

            DialogResult respuesta = MessageBox.Show(this, resumen, "Sincronización de personal", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);

            if (respuesta == DialogResult.Yes)
            {
                MostrarDetalleDesplazable(this, "Detalle de sincronización", $"Observaciones encontradas: {sync.Discrepancias.Count}", sync.Discrepancias);
            }
        }

        private bool ExistenArchivosBaseParaRuep(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !Directory.Exists(ruta))
                return false;

            string[] requeridos = { "empresa.dno", "Empcomp.dno", "EMP_CFDI.DNO", "personal.dno", "PerOtre.dno", "Perscfdi.dno" };

            return requeridos.All(nombre => File.Exists(Path.Combine(ruta, nombre)));
        }

        // ── Tablas fiscales ───────────────────────────────────────────────
        private void VerificarTablasTarifa()
        {
            if (File.Exists(TarifasRepository.Ruta))
            {
                try { TarifasRepository.Obtener(); }
                catch { ForzarGeneracionTablas(); }
                return;
            }

            ForzarGeneracionTablas();
        }

        private void ForzarGeneracionTablas()
        {
            try
            {
                int anio = anioEmpresa > 0 ? anioEmpresa : DateTime.Now.Year;
                string mensaje = new TablasGenerator().Generar(anio);
                MessageBox.Show(mensaje, "Tablas Fiscales", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar tablas fiscales:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── FileSystemWatcher ─────────────────────────────────────────────
        private void IniciarWatcherDirectorio(string ruta)
        {
            _timerRefreshArchivos.Stop();

            _contextoPendiente = false;
            _watcherReinicioPendiente = false;

            _watcherDirectorio?.Dispose();
            _watcherDirectorio = null;

            if (!Directory.Exists(ruta))
                return;

            try
            {
                var watcher = new FileSystemWatcher(ruta)
                {
                    NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite,
                    Filter = "*.*",
                    IncludeSubdirectories = false,
                    EnableRaisingEvents = false
                };

                _watcherDirectorio = watcher;

                bool AfectaContexto(string nombre)
                {
                    return string.Equals(Path.GetFileName(nombre), "RUEP.dat", StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(nombre), ".dno", StringComparison.OrdinalIgnoreCase);
                }

                void DispararRefresh(object sender, FileSystemEventArgs ev)
                {
                    if (IsDisposed || Disposing || !IsHandleCreated)
                    {
                        return;
                    }

                    bool afectaContexto = AfectaContexto(ev.Name);

                    if (ev is RenamedEventArgs renombrado)
                    {
                        afectaContexto |= AfectaContexto(renombrado.OldName);
                    }

                    // Cambios de contenido ajenos a RUEP y DNO.
                    if (ev.ChangeType == WatcherChangeTypes.Changed && !afectaContexto)
                    {
                        return;
                    }

                    try
                    {
                        BeginInvoke((Action)(() =>
                        {
                            if (_watcherDirectorio != watcher || !MismaRuta(lblRutaDirectorio.Text, ruta))
                            {
                                return;
                            }

                            _contextoPendiente |= afectaContexto;

                            _timerRefreshArchivos.Stop();
                            _timerRefreshArchivos.Start();
                        }));
                    }
                    catch (InvalidOperationException)
                    {
                        // Formulario cerrado.
                    }
                }

                watcher.Created += DispararRefresh;
                watcher.Deleted += DispararRefresh;
                watcher.Renamed += DispararRefresh;
                watcher.Changed += DispararRefresh;

                watcher.Error += (sender, ev) =>
                {
                    if (IsDisposed || Disposing || !IsHandleCreated)
                    {
                        return;
                    }

                    try
                    {
                        BeginInvoke((Action)(() =>
                        {
                            if (_watcherDirectorio != watcher || !MismaRuta(lblRutaDirectorio.Text, ruta))
                            {
                                return;
                            }

                            _watcherReinicioPendiente = true;
                            _contextoPendiente = true;

                            _timerRefreshArchivos.Stop();
                            _timerRefreshArchivos.Start();
                        }));
                    }
                    catch (InvalidOperationException)
                    {
                        // Formulario cerrado.
                    }
                };

                watcher.EnableRaisingEvents = true;
            }
            catch (Exception ex)
            {
                _watcherDirectorio?.Dispose();
                _watcherDirectorio = null;
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private void RefrescarArchivosSilencioso()
        {
            if (_procesandoRuep)
            {
                _timerRefreshArchivos.Start();
                return;
            }

            string ruta = lblRutaDirectorio.Text;

            if (string.IsNullOrWhiteSpace(ruta) || ruta == "-")
            {
                return;
            }

            if (!Directory.Exists(ruta))
            {
                MarcarRutaNoDisponible(ruta);
                return;
            }

            _rutaNoDisponible = false;
            bool reiniciarWatcher = _watcherReinicioPendiente;
            _watcherReinicioPendiente = false;
            LoadFiles(ruta, conservarSeleccion: true, silencioso: true);

            if (_contextoPendiente)
            {
                _contextoPendiente = false;
                ActualizarContextoEmpresa(ruta, mostrarError: false);
            }

            TreeNode nodo = treeViewDirectorios.SelectedNode;

            if (nodo != null && nodo.IsExpanded && MismaRuta(nodo.Tag?.ToString(), ruta))
            {
                treeViewDirectorios.BeginUpdate();

                try
                {
                    LoadSubDirectories(nodo);
                }
                finally
                {
                    treeViewDirectorios.EndUpdate();
                }
            }

            if (reiniciarWatcher && !_rutaNoDisponible)
            {
                IniciarWatcherDirectorio(ruta);
            }

            ActualizarPresentacionPrincipal();
        }

        // ── Cierre ────────────────────────────────────────────────────────
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _watcherDirectorio?.Dispose();
            _timerRefreshArchivos?.Dispose();
            base.OnFormClosed(e);
        }

        private string ObtenerRutaValidaMasCercana(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta)) return null;

            try
            {
                var dir = new DirectoryInfo(ruta);
                while (dir != null)
                {
                    if (dir.Exists) return dir.FullName;
                    dir = dir.Parent;
                }
            }
            catch { /* ruta malformada o inaccesible */ }

            return null;
        }

        // MES(3) + QUINCENA(1) + AÑO(4): ej. SEP22026.NOM, SEP12026.JSON
        private static readonly Regex RegexNominaNormal = new(@"^(?<mes>ENE|FEB|MAR|ABR|MAY|JUN|JUL|AGO|SEP|OCT|NOV|DIC)(?<q>[12])(?<anio>\d{4})\.(NOM|JSON)$", 
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // [NUMERO opcional][CONCEPTO]: ej. 1FINIQUITOS.NOM, 21FINIQUITOS.NOM, 3PTU.NOM
        private static readonly Regex RegexNominaEspecial = new(@"^(?<num>\d+)?(?<concepto>[A-ZÁÉÍÓÚÑ]+)\.(NOM|JSON)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private const string SeparadorEspeciales = "──────────────── ESPECIALES ────────────────";
        private class ArchivoNomina
        {
            public string NombreArchivo;
            public bool EsNormal;
            public int Anio, Mes, Quincena;
            public long Numero;
            public string Concepto;
        }

        private ArchivoNomina ClasificarArchivo(string nombreArchivo)
        {
            var mNormal = RegexNominaNormal.Match(nombreArchivo);
            if (mNormal.Success)
            {
                return new ArchivoNomina
                {
                    NombreArchivo = nombreArchivo,
                    EsNormal = true,
                    Mes = MesesOrden[mNormal.Groups["mes"].Value.ToUpperInvariant()],
                    Quincena = int.Parse(mNormal.Groups["q"].Value),
                    Anio = int.Parse(mNormal.Groups["anio"].Value)
                };
            }

            var mEspecial = RegexNominaEspecial.Match(nombreArchivo);
            long numero = 0;
            string concepto = Path.GetFileNameWithoutExtension(nombreArchivo);

            if (mEspecial.Success)
            {
                if (mEspecial.Groups["num"].Success)
                    long.TryParse(mEspecial.Groups["num"].Value, out numero);
                concepto = mEspecial.Groups["concepto"].Value;
            }

            return new ArchivoNomina { NombreArchivo = nombreArchivo, EsNormal = false, Numero = numero, Concepto = concepto };
        }

        private bool EsFilaSeparador(object item) => string.Equals(item as string, SeparadorEspeciales, StringComparison.Ordinal);

        private void listBoxArchivos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!EsFilaSeparador(listBoxArchivos.SelectedItem)) return;

            int idx = listBoxArchivos.SelectedIndex;
            int siguiente = idx + 1;
            if (siguiente < listBoxArchivos.Items.Count)
                listBoxArchivos.SelectedIndex = siguiente;
            else if (idx - 1 >= 0)
                listBoxArchivos.SelectedIndex = idx - 1;
        }
    }
}