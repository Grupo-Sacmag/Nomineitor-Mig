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
    public partial class FormDetalleInformacion : Form
    {
        public FormDetalleInformacion()
        {
            InitializeComponent();
        }

        public void CargarInformacion(string titulo, string encabezado, IEnumerable<string> detalles)
        {
            Text = titulo;
            lblResumen.Text = encabezado;

            txtDetalle.Text = string.Join(Environment.NewLine + Environment.NewLine, detalles ?? Array.Empty<string>());
            txtDetalle.SelectionStart = 0;
            txtDetalle.SelectionLength = 0;
            txtDetalle.ScrollToCaret();

            ActiveControl = btnCerrar;
        }
    }
}
