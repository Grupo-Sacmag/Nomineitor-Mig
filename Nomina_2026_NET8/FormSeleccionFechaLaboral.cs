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
    public partial class FormSeleccionFechaLaboral : Form
    {
        public DateTime FechaSeleccionada => dtpFecha.Value.Date;

        public FormSeleccionFechaLaboral()
        {
            InitializeComponent();
        }

        public void ConfigurarFecha(string titulo, string indicacion, DateTime fechaInicial, DateTime fechaMinima, DateTime fechaMaxima)
        {
            fechaMinima = fechaMinima.Date;
            fechaMaxima = fechaMaxima.Date;

            if (fechaMinima > fechaMaxima || fechaMinima < DateTimePicker.MinimumDateTime || fechaMaxima > DateTimePicker.MaximumDateTime)
            {
                throw new ArgumentException("El rango de fechas es inválido.");
            }

            Text = titulo;
            lblIndicacion.Text = indicacion;

            dtpFecha.MinDate = DateTimePicker.MinimumDateTime;
            dtpFecha.MaxDate = DateTimePicker.MaximumDateTime;
            dtpFecha.MinDate = fechaMinima;
            dtpFecha.MaxDate = fechaMaxima;

            DateTime fecha = fechaInicial.Date;

            if (fecha < fechaMinima)
                fecha = fechaMinima;

            if (fecha > fechaMaxima)
                fecha = fechaMaxima;

            dtpFecha.Value = fecha;
            ActiveControl = dtpFecha;
        }
    }
}
