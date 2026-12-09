using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nomina_2026_NET8
{
    public partial class FormEmpresaUnificado : Form
    {
        // Servicio único — no se recrea en cada operación
        private RuepService _service;

        private bool _modoEdicion;

        private readonly Dictionary<TextBoxBase, string> _valoresOriginales = new();

        // Regex compartido para RFC (empresa y representante)
        private static readonly Regex RegexRFC = new(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", RegexOptions.Compiled);
        private static readonly Regex RegexCURP = new(@"^[A-Z]{4}\d{6}[HM][A-Z]{5}[A-Z0-9]\d$", RegexOptions.Compiled);
        private static readonly CultureInfo FormatoPesos = new("es-MX");

        public string RutaArchivoEmpresa { get; set; }


        public FormEmpresaUnificado()
        {
            InitializeComponent();

            ConfigurarControlesEmpresa();

            SalirModoEdicion();
        }

        private void ConfigurarControlesEmpresa()
        {
            // Aprovechar el panel existente.
            lblEmpresa.AutoSize = false;
            lblEmpresa.Dock = DockStyle.Fill;
            lblEmpresa.AutoEllipsis = true;
            lblEmpresa.TextAlign =
                ContentAlignment.MiddleCenter;

            // Formato real de almacenamiento.
            label1.Text = "(dd / mm / aaaa)";

            // Identificadores en mayúsculas.
            txtRFCEmpresa.CharacterCasing =
                CharacterCasing.Upper;

            txtRFCRepresentante.CharacterCasing =
                CharacterCasing.Upper;

            txtCURPRrepresentante.CharacterCasing =
                CharacterCasing.Upper;

            // Restricciones de escritura.
            mskdtxtAnio.KeyPress += IntegerOnly_KeyPress;

            txtSalarioMinimoVigente.KeyPress +=
                DecimalOrCurrency_KeyPress;

            txtUMA.KeyPress += Decimal_KeyPress;

            txtRFCEmpresa.KeyPress += RfcCurp_KeyPress;
            txtRFCRepresentante.KeyPress += RfcCurp_KeyPress;
            txtCURPRrepresentante.KeyPress += RfcCurp_KeyPress;

            txtAPaterno.KeyPress += LettersOnly_KeyPress;
            txtAMaterno.KeyPress += LettersOnly_KeyPress;
            txtNombre.KeyPress += LettersOnly_KeyPress;

            txtSucursal.KeyPress += DigitsOnly_KeyPress;
            txtNoCuenta.KeyPress += DigitsOnly_KeyPress;
            txtCliente.KeyPress += DigitsOnly_KeyPress;
        }

        private void FormEmpresaUnificado_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RutaArchivoEmpresa) || !System.IO.File.Exists(RutaArchivoEmpresa))
            {
                MessageBox.Show("No se encontró el archivo RUEP.dat.", "Datos de la empresa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            try
            {
                CargarEmpresaDesdeRuep();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos de la empresa:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void CargarEmpresaDesdeRuep()
        {
            var servicio = new RuepService(RutaArchivoEmpresa);
            var empresa = servicio.ObtenerEmpresa();

            if (empresa == null || empresa.datos_fiscales == null)
            {
                throw new InvalidOperationException("RUEP.dat no contiene los datos de empresa esperados.");
            }

            CargarDatosEnControles(empresa);
            _service = servicio;
            SalirModoEdicion();
        }

        private void ActualizarCampoTexto(TextBoxBase campo, Action<string> asignar, bool mayusculas = false)
        {
            if (!CampoModificado(campo))
                return;

            string valor = campo.Text.Trim();

            if (mayusculas)
            {
                valor = valor.ToUpperInvariant();
            }

            asignar(valor);
        }

        // ── Eventos de botones ────────────────────────────────────────────
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!_modoEdicion || _service == null || !btnGuardar.Enabled)
            {
                return;
            }

            // No guardar si no se modificó nada.
            if (!HayCambiosPendientes())
            {
                SalirModoEdicion();
                return;
            }

            if (!ValidarCampos())
                return;

            bool guardadoIniciado = false;

            try
            {
                var empresa = _service.ObtenerEmpresa();

                if (empresa == null || empresa.datos_fiscales == null)
                {
                    throw new InvalidOperationException("No se encontraron los datos fiscales de la empresa.");
                }

                // Preparar los cambios sin modificar el modelo original.
                int anio = empresa.ano_fiscal;

                decimal salario = empresa.salario_minimo;
                decimal uma = empresa.uma_por_dia;

                var fiscales = JsonConvert.DeserializeObject<DatosFiscales>(JsonConvert.SerializeObject(empresa.datos_fiscales));

                if (fiscales == null)
                {
                    throw new InvalidOperationException("No fue posible preparar los datos fiscales.");
                }

                // =========================================
                // DATOS GENERALES
                // =========================================

                if (CampoModificado(mskdtxtAnio))
                {
                    anio = int.Parse(mskdtxtAnio.Text.Trim());
                }

                if (CampoModificado(txtSalarioMinimoVigente))
                {
                    salario = ParseDecimalInput(txtSalarioMinimoVigente.Text);
                }

                if (CampoModificado(txtUMA))
                {
                    uma = ParseDecimalInput(txtUMA.Text);
                }

                // =========================================
                // DATOS FISCALES
                // =========================================

                ActualizarCampoTexto(txtRFCEmpresa, valor => fiscales.rfc = valor, mayusculas: true);
                ActualizarCampoTexto(txtRegistroPatronal, valor => fiscales.registro_patronal = valor);
                ActualizarCampoTexto(txtDireccion, valor => fiscales.direccion = valor);

                // =========================================
                // REPRESENTANTE LEGAL
                // =========================================

                var representante = fiscales.representante_legal;

                bool modificaRepresentante = new TextBoxBase[]
                {
                    txtAPaterno,
                    txtAMaterno,
                    txtNombre,
                    txtRFCRepresentante,
                    txtCURPRrepresentante
                }.Any(CampoModificado);

                if (modificaRepresentante && representante == null)
                {
                    throw new InvalidOperationException("El RUEP no contiene la estructura del representante legal.");
                }

                if (representante != null)
                {
                    ActualizarCampoTexto(txtAPaterno, valor => representante.apellido_paterno = valor);
                    ActualizarCampoTexto(txtAMaterno, valor => representante.apellido_materno = valor);
                    ActualizarCampoTexto(txtNombre, valor => representante.nombre = valor);
                    ActualizarCampoTexto(txtRFCRepresentante, valor => representante.rfc = valor, mayusculas: true);
                    ActualizarCampoTexto(txtCURPRrepresentante, valor => representante.curp = valor, mayusculas: true);
                }

                // =========================================
                // BANAMEX
                // =========================================

                var banco = fiscales.banamex;

                bool modificaBanco = new TextBoxBase[]
                {
                    txtSucursal,
                    txtNoCuenta,
                    txtCliente
                }.Any(CampoModificado);

                if (modificaBanco && banco == null)
                {
                    throw new InvalidOperationException("El RUEP no contiene la estructura de datos bancarios.");
                }

                if (banco != null)
                {
                    ActualizarCampoTexto(txtSucursal, valor => banco.sucursal = valor);
                    ActualizarCampoTexto(txtNoCuenta, valor => banco.cuenta = valor);
                    ActualizarCampoTexto(txtCliente, valor => banco.cliente = valor);
                }

                // =========================================
                // COMPROBAR CAMBIOS REALES
                // =========================================

                bool cambioFiscal = !Newtonsoft.Json.Linq.JToken.DeepEquals(Newtonsoft.Json.Linq.JObject.FromObject(empresa.datos_fiscales), Newtonsoft.Json.Linq.JObject.FromObject(fiscales));
                bool hayCambiosReales = anio != empresa.ano_fiscal || salario != empresa.salario_minimo || uma != empresa.uma_por_dia || cambioFiscal;

                if (!hayCambiosReales)
                {
                    CargarDatosEnControles(empresa);
                    SalirModoEdicion();
                    return;
                }

                // =========================================
                // APLICAR Y GUARDAR
                // =========================================

                empresa.ano_fiscal = anio;
                empresa.salario_minimo = salario;
                empresa.uma_por_dia = uma;

                if (cambioFiscal)
                {
                    empresa.datos_fiscales = fiscales;
                }

                empresa.fecha_actualizacion = DateTime.Now.ToString("dd/MM/yyyy");
                empresa.modificado_por = Environment.UserName;
                guardadoIniciado = true;

                _service.GuardarCambios();

                // Recuperar el modelo actualizado.
                CargarDatosEnControles(_service.ObtenerEmpresa());
                SalirModoEdicion();

                MessageBox.Show("Datos guardados correctamente en RUEP.dat.", "Datos de la empresa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string mensaje = "Error al guardar los datos de la empresa:\n\n" + ex.Message;

                if (guardadoIniciado)
                {
                    btnGuardar.Enabled = false;
                    mensaje += "\n\nAntes de intentar guardar nuevamente, cancele la edición y vuelva a cargar los datos de RUEP.dat.";
                }

                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (_service == null || _modoEdicion)
                return;

            if (MessageBox.Show("¿Desea modificar los datos?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                EntrarModoEdicion();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (!_modoEdicion)
                return;

            if (HayCambiosPendientes())
            {
                if (MessageBox.Show("¿Desea cancelar los cambios realizados?", "Cancelar cambios", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }
            }

            try
            {
                CargarEmpresaDesdeRuep();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No fue posible recuperar la información.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Métodos privados ──────────────────────────────────────────────        
        private TextBoxBase[] ObtenerCamposEditables()
        {
            return new TextBoxBase[]
            {
                mskdtxtAnio,
                txtSalarioMinimoVigente,
                txtUMA,
                txtRegistroPatronal,
                txtRFCEmpresa,
                txtDireccion,
                txtAPaterno,
                txtAMaterno,
                txtNombre,
                txtRFCRepresentante,
                txtCURPRrepresentante,
                txtSucursal,
                txtNoCuenta,
                txtCliente
            };
        }

        private void RegistrarValoresOriginales()
        {
            _valoresOriginales.Clear();

            foreach (var campo in ObtenerCamposEditables())
            {
                _valoresOriginales[campo] = campo.Text;
            }
        }

        private bool CampoModificado(TextBoxBase campo)
        {
            return _valoresOriginales.TryGetValue(campo, out string original) && !string.Equals(original, campo.Text, StringComparison.Ordinal);
        }

        private bool HayCambiosPendientes()
        {
            return ObtenerCamposEditables().Any(CampoModificado);
        }

        private void CargarDatosEnControles(RuepRoot e)
        {
            lblEmpresa.Text = e.nombre ?? string.Empty;
            mskdtxtAnio.Text = e.ano_fiscal.ToString(CultureInfo.InvariantCulture);

            const string formatoImporte = "0.00##########################";

            txtSalarioMinimoVigente.Text = "$" + e.salario_minimo.ToString(formatoImporte, FormatoPesos);
            txtUMA.Text = e.uma_por_dia.ToString(formatoImporte, FormatoPesos);
            lblFechaMod.Text = e.fecha_actualizacion ?? string.Empty;

            var fiscales = e.datos_fiscales;
            var representante = fiscales?.representante_legal;
            var banco = fiscales?.banamex;

            // Datos fiscales.
            txtRegistroPatronal.Text = fiscales?.registro_patronal ?? string.Empty;
            txtRFCEmpresa.Text = fiscales?.rfc ?? string.Empty;
            txtDireccion.Text = fiscales?.direccion ?? string.Empty;

            // Representante legal.
            txtAPaterno.Text = representante?.apellido_paterno ?? string.Empty;
            txtAMaterno.Text = representante?.apellido_materno ?? string.Empty;
            txtNombre.Text = representante?.nombre ?? string.Empty;
            txtRFCRepresentante.Text = representante?.rfc ?? string.Empty;
            txtCURPRrepresentante.Text = representante?.curp ?? string.Empty;

            // Datos bancarios.
            txtSucursal.Text = banco?.sucursal ?? string.Empty;
            txtNoCuenta.Text = banco?.cuenta ?? string.Empty;
            txtCliente.Text = banco?.cliente ?? string.Empty;

            RegistrarValoresOriginales();
        }

        // Reemplaza CambiarModoEdicion(bool) con dos métodos con nombre claro
        private void EntrarModoEdicion()
        {
            _modoEdicion = true;

            btnGuardar.Visible = true;
            btnGuardar.Enabled = true;

            btnCancelar.Visible = true;
            btnModificar.Visible = false;

            EstablecerReadOnly(false);

            mskdtxtAnio.Focus();
            mskdtxtAnio.SelectAll();
        }

        private void SalirModoEdicion()
        {
            _modoEdicion = false;

            btnGuardar.Visible = false;
            btnGuardar.Enabled = true;

            btnCancelar.Visible = false;
            btnModificar.Visible = true;

            EstablecerReadOnly(true);
        }

        private void EstablecerReadOnly(bool soloLectura)
        {
            foreach (var campo in ObtenerCamposEditables())
            {
                campo.ReadOnly = soloLectura;
            }
        }

        private bool MostrarErrorCampo(TextBoxBase campo, string mensaje)
        {
            MessageBox.Show(mensaje, "Datos de la empresa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            campo.Focus();
            campo.SelectAll();

            return false;
        }

        private bool ValidarCampos()
        {
            // Año fiscal.
            if (CampoModificado(mskdtxtAnio))
            {
                if (!int.TryParse(mskdtxtAnio.Text.Trim(), out int anio) || anio < 1900 || anio > DateTime.Now.Year)
                {
                    return MostrarErrorCampo(mskdtxtAnio, $"El año debe estar entre 1900 y " + $"{DateTime.Now.Year}.");
                }
            }

            // Salario mínimo.
            if (CampoModificado(txtSalarioMinimoVigente))
            {
                if (!TryParseDecimalInput(txtSalarioMinimoVigente.Text, out decimal salario) || salario <= 0m)
                {
                    return MostrarErrorCampo(txtSalarioMinimoVigente, "El salario mínimo debe ser un importe positivo con un máximo de dos decimales.");
                }
            }

            // UMA.
            if (CampoModificado(txtUMA))
            {
                if (!TryParseDecimalInput(txtUMA.Text, out decimal uma) || uma <= 0m)
                {
                    return MostrarErrorCampo(txtUMA, "La UMA debe ser un importe positivo con un máximo de dos decimales.");
                }
            }

            // Registro patronal.
            if (CampoModificado(txtRegistroPatronal))
            {
                string registro = txtRegistroPatronal.Text.Trim();

                if (string.IsNullOrWhiteSpace(registro) || registro.Length > 32 || registro.Any(char.IsControl))
                {
                    return MostrarErrorCampo(txtRegistroPatronal, "Debe ingresar un registro patronal válido de hasta 32 caracteres.");
                }
            }

            // RFC empresa.
            if (CampoModificado(txtRFCEmpresa))
            {
                string rfc = txtRFCEmpresa.Text.Trim().ToUpperInvariant();

                if (!RegexRFC.IsMatch(rfc))
                {
                    return MostrarErrorCampo(txtRFCEmpresa, "RFC de la empresa inválido.");
                }
            }

            // RFC representante.
            if (CampoModificado(txtRFCRepresentante))
            {
                string rfc = txtRFCRepresentante.Text.Trim().ToUpperInvariant();

                if (rfc.Length > 0 && !RegexRFC.IsMatch(rfc))
                {
                    return MostrarErrorCampo(txtRFCRepresentante, "RFC del representante inválido.");
                }
            }

            // CURP representante.
            if (CampoModificado(txtCURPRrepresentante))
            {
                string curp = txtCURPRrepresentante.Text.Trim().ToUpperInvariant();

                if (curp.Length > 0 && !RegexCURP.IsMatch(curp))
                {
                    return MostrarErrorCampo(txtCURPRrepresentante, "CURP del representante inválida.");
                }
            }

            // Nombres y apellidos.
            foreach (var campo in new[]
            {
                txtAPaterno,
                txtAMaterno,
                txtNombre
            })
            {
                if (!CampoModificado(campo))
                    continue;

                if (!Regex.IsMatch(campo.Text.Trim(), @"^[\p{L}\s'-]+$"))
                {
                    return MostrarErrorCampo(campo, "Los nombres y apellidos deben contener letras, espacios, guiones o apóstrofos.");
                }
            }

            // Dirección.
            if (CampoModificado(txtDireccion))
            {
                if (!Regex.IsMatch(txtDireccion.Text, @"^[\w\-\.\#\s,\/\\ºªáéíóúÁÉÍÓÚÑñ]*$"))
                {
                    return MostrarErrorCampo(txtDireccion, "La dirección contiene caracteres no permitidos.");
                }
            }

            // Datos bancarios.
            foreach (var (campo, nombre) in new[]
            {
                (txtSucursal, "Sucursal"),
                (txtNoCuenta, "Número de cuenta"),
                (txtCliente, "Cliente")
            })
            {
                if (!CampoModificado(campo))
                    continue;

                string valor = campo.Text.Trim();

                if (valor.Length > 0 && !Regex.IsMatch(valor, @"^[0-9]+$"))
                {
                    return MostrarErrorCampo(campo, $"{nombre} debe contener solo números.");
                }
            }

            return true;
        }

        // ── Helpers numéricos ─────────────────────────────────────────────
        private static bool TryParseDecimalInput(string input, out decimal value)
        {
            value = 0m;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            string texto = input.Trim();

            if (texto.StartsWith("$"))
            {
                texto = texto.Substring(1).Trim();
            }

            // Formato mexicano con agrupación.
            if (Regex.IsMatch(texto, @"^[0-9]{1,3}(,[0-9]{3})+\.[0-9]{1,2}$"))
            {
                texto = texto.Replace(",", "");
            }
            // Formato europeo con agrupación.
            else if (Regex.IsMatch(texto, @"^[0-9]{1,3}(\.[0-9]{3})+,[0-9]{1,2}$"))
            {
                texto = texto.Replace(".", "").Replace(',', '.');
            }
            // Número sin agrupación.
            else if (Regex.IsMatch(texto, @"^[0-9]+([.,][0-9]{1,2})?$"))
            {
                texto = texto.Replace(',', '.');
            }
            else
            {
                return false;
            }

            return decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
        }

        private static decimal ParseDecimalInput(string input)
        {
            if (!TryParseDecimalInput(input, out decimal valor) ||
                valor <= 0m)
            {
                throw new FormatException(
                    "El importe debe ser un número positivo " +
                    "con un máximo de dos decimales.");
            }

            return valor;
        }

        // ── Handlers de teclado ───────────────────────────────────────────

        private void IntegerOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void DecimalOrCurrency_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar) || e.KeyChar == '.' || e.KeyChar == ',')
            {
                return;
            }

            if (e.KeyChar == '$' && sender is TextBox txt)
            {
                string restante = txt.Text.Remove(txt.SelectionStart, txt.SelectionLength);
                e.Handled = txt.SelectionStart != 0 || restante.Contains('$');
                return;
            }

            e.Handled = true;
        }

        private void Decimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar) || e.KeyChar == '.' || e.KeyChar == ',')
            {
                return;
            }

            e.Handled = true;
        }

        private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void RfcCurp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsLetterOrDigit(e.KeyChar))
            {
                return;
            }

            bool esRFC = sender == txtRFCEmpresa || sender == txtRFCRepresentante;
            if (esRFC && e.KeyChar == '&')
                return;
            e.Handled = true;
        }

        private void LettersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsLetter(e.KeyChar) || char.IsWhiteSpace(e.KeyChar) || e.KeyChar == '-' || e.KeyChar == '\'')
                return;
            e.Handled = true;
        }

        private void FormEmpresaUnificado_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing)
                return;

            if (!_modoEdicion || !HayCambiosPendientes())
                return;

            DialogResult respuesta = MessageBox.Show("Existen cambios sin guardar.\n\n¿Desea salir sin guardarlos?", "Datos de la empresa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}
