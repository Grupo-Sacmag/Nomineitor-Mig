using NOMINA_2025;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nomina_2026_NET8
{
    public partial class FormConsultaPersonalBD : Form
    {
        private ResultadoConsultaPersonalBD _resultado;
        internal EmpleadoPendienteBD EmpleadoSeleccionado { get; private set; }
        public DateTime FechaLaboralConfirmada { get; private set; }

        public FormConsultaPersonalBD()
        {
            InitializeComponent();
        }

        internal void CargarResultados(ResultadoConsultaPersonalBD resultado)
        {
            _resultado = resultado ?? throw new ArgumentNullException(nameof(resultado));

            EmpleadoSeleccionado = null;

            lblResumen.Text = $"Empleados disponibles: {_resultado.Empleados.Count} | " + $"Observaciones: {_resultado.Observaciones.Count}";
            lblAviso.Text = "Confirme la fecha de ingreso laboral con los archivos .dno o la información de RH. La fecha de BD es únicamente una referencia.";

            dtpAlta.MinDate = new DateTime(1940, 1, 1);
            dtpAlta.MaxDate = DateTime.Today.AddDays(45);
            dtpAlta.Value = DateTime.Today;
            dtpAlta.Checked = false;

            dgvPersonalBD.Rows.Clear();

            foreach (var item in _resultado.Empleados)
            {
                var registro = item.Registro;

                int fila = dgvPersonalBD.Rows.Add(registro.idEmpleado, item.NombreCompleto.Trim(), registro.rfc, registro.cfdi?.curp, item.FechaReferenciaBD?.ToString("dd/MM/yyyy") ?? "—",
                    string.IsNullOrWhiteSpace(registro.cfdi?.correo_empresarial) ? "Pendiente" : registro.cfdi.correo_empresarial);
                dgvPersonalBD.Rows[fila].Tag = item;
            }

            dgvPersonalBD.ClearSelection();
            dgvPersonalBD.CurrentCell = null;

            btnObservaciones.Enabled = _resultado.Observaciones.Count > 0;
            btnPreparar.Enabled = false;

            dtpAlta.Checked = false;

            ActiveControl = dgvPersonalBD;
        }

        private void dgvPersonalBD_SelectionChanged(object sender, EventArgs e)
        {
            if (_resultado == null)
                return;

            // No reutilizar la fecha confirmada de otro empleado.
            dtpAlta.Value = DateTime.Today;
            dtpAlta.Checked = false;

            ActualizarEstadoSeleccion();
        }

        private void dtpAlta_ValueChanged(object sender, EventArgs e)
        {
            ActualizarEstadoSeleccion();
        }

        private void ActualizarEstadoSeleccion()
        {
            btnPreparar.Enabled = dgvPersonalBD.SelectedRows.Count == 1 && dgvPersonalBD.SelectedRows[0].Tag is EmpleadoPendienteBD && dtpAlta.Checked;
        }

        private void btnObservaciones_Click(object sender, EventArgs e)
        {
            if (_resultado == null || _resultado.Observaciones.Count == 0)
            {
                return;
            }

            FormPrincipal.MostrarDetalleDesplazable(this, "Observaciones de la consulta", $"Observaciones: {_resultado.Observaciones.Count}", _resultado.Observaciones);
        }

        private void btnPreparar_Click(object sender, EventArgs e)
        {
            if (dgvPersonalBD.SelectedRows.Count != 1 || dgvPersonalBD.SelectedRows[0].Tag is not EmpleadoPendienteBD pendiente)
            {
                return;
            }

            if (!dtpAlta.Checked)
            {
                MessageBox.Show(this, "Debe confirmar la fecha de ingreso laboral.", "Fecha pendiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                dtpAlta.Focus();
                return;
            }

            EmpleadoSeleccionado = pendiente;
            FechaLaboralConfirmada = dtpAlta.Value.Date;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
