using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Nomina_2026_NET8;
using System.Globalization;

namespace Nomina_2026_NET8
{
    public partial class FormAjusteAntiguedad : Form
    {
        private const int MAXIMO_DIAS = 3652058;
        private int _idPeriodo;
        private bool _cargando;
        private Func<DateTime, int?> _calcularDias;

        public RuepAntiguedadReconocida Ajuste { get; private set; }

        public FormAjusteAntiguedad()
        {
            InitializeComponent();
        }

        public void CargarDatos(int idEmpleado, string nombre, int idPeriodo, DateTime inicioPeriodo, int diasEfectivos, int diasReconocidos, bool automatico, Func<DateTime, int?> calcularDias)
        {
            _cargando = true;

            try
            {
                Ajuste = null;
                _idPeriodo = idPeriodo;
                _calcularDias = calcularDias;

                lblEmpleado.Text = $"Empleado No. {idEmpleado}: {nombre}";
                lblEfectiva.Text = $"Antigüedad efectiva: {diasEfectivos} días";

                dtpCorte.MaxDate = DateTime.Today;
                dtpCorte.MinDate = inicioPeriodo.Date;
                dtpCorte.Value = DateTime.Today;

                chkAutomatico.Checked = automatico;

                txtDias.Text = diasReconocidos.ToString(CultureInfo.InvariantCulture);
                txtMotivo.Clear();

                ActualizarModo();
            }
            finally
            {
                _cargando = false;
            }
        }

        private void ActualizarModo()
        {
            dtpCorte.Enabled = !chkAutomatico.Checked;
            txtDias.Enabled = !chkAutomatico.Checked;
        }

        private void chkAutomatico_CheckedChanged(object sender, EventArgs e)
        {
            if (!_cargando)
                ActualizarModo();
        }

        private void dtpCorte_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando || chkAutomatico.Checked)
                return;

            int? dias = _calcularDias?.Invoke(dtpCorte.Value.Date);

            txtDias.Text = dias.HasValue ? dias.Value.ToString(CultureInfo.InvariantCulture) : "";
        }

        private void txtDias_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar < '0' || e.KeyChar > '9')
                e.Handled = true;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            bool automatico = chkAutomatico.Checked;

            int dias = 0;

            if (!automatico && (!int.TryParse(txtDias.Text, NumberStyles.None, CultureInfo.InvariantCulture, out dias) || dias < 0 || dias > MAXIMO_DIAS))
            {
                MessageBox.Show(this, "Ingrese una cantidad válida de días.", "Antigüedad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDias.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show(this, "Indique el motivo del ajuste.", "Antigüedad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotivo.Focus();
                return;
            }

            DateTime fechaCorte = automatico ? DateTime.Today : dtpCorte.Value.Date;

            Ajuste = new RuepAntiguedadReconocida
            {
                modo = automatico ? "AUTOMATICA" : "MANUAL",
                idPeriodo = _idPeriodo,
                fecha_corte = fechaCorte.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                dias_reconocidos = automatico ? null : dias,
                motivo = txtMotivo.Text.Trim(),
                fecha_modificacion = DateTimeOffset.Now.ToString("o"),
                modificado_por = Environment.UserName
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
