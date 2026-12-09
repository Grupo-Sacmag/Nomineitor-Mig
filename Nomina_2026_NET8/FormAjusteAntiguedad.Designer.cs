namespace Nomina_2026_NET8
{
    partial class FormAjusteAntiguedad
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblEmpleado = new Label();
            lblEfectiva = new Label();
            lblFecha = new Label();
            lblDias = new Label();
            lblMotivo = new Label();
            chkAutomatico = new CheckBox();
            dtpCorte = new DateTimePicker();
            txtDias = new TextBox();
            txtMotivo = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoEllipsis = true;
            lblEmpleado.Location = new Point(12, 18);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(100, 23);
            lblEmpleado.TabIndex = 0;
            lblEmpleado.Text = "Empleado:";
            // 
            // lblEfectiva
            // 
            lblEfectiva.AutoSize = true;
            lblEfectiva.Location = new Point(12, 43);
            lblEfectiva.Name = "lblEfectiva";
            lblEfectiva.Size = new Size(116, 15);
            lblEfectiva.TabIndex = 1;
            lblEfectiva.Text = "Antigüedad efectiva:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(92, 111);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(87, 15);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha de corte:";
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(79, 149);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(100, 15);
            lblDias.TabIndex = 3;
            lblDias.Text = "Días reconocidos:";
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(12, 184);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(101, 15);
            lblMotivo.TabIndex = 4;
            lblMotivo.Text = "Motivo del ajuste:";
            // 
            // chkAutomatico
            // 
            chkAutomatico.AutoSize = true;
            chkAutomatico.Location = new Point(12, 70);
            chkAutomatico.Name = "chkAutomatico";
            chkAutomatico.Size = new Size(167, 19);
            chkAutomatico.TabIndex = 0;
            chkAutomatico.Text = "Utilizar cálculo automático";
            chkAutomatico.UseVisualStyleBackColor = true;
            chkAutomatico.CheckedChanged += chkAutomatico_CheckedChanged;
            // 
            // dtpCorte
            // 
            dtpCorte.CustomFormat = "dd/MM/yyyy";
            dtpCorte.Format = DateTimePickerFormat.Custom;
            dtpCorte.Location = new Point(185, 103);
            dtpCorte.Name = "dtpCorte";
            dtpCorte.Size = new Size(117, 23);
            dtpCorte.TabIndex = 1;
            dtpCorte.ValueChanged += dtpCorte_ValueChanged;
            // 
            // txtDias
            // 
            txtDias.Location = new Point(185, 141);
            txtDias.MaxLength = 7;
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(117, 23);
            txtDias.TabIndex = 2;
            txtDias.TextAlign = HorizontalAlignment.Right;
            txtDias.KeyPress += txtDias_KeyPress;
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(12, 202);
            txtMotivo.Multiline = true;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.ScrollBars = ScrollBars.Vertical;
            txtMotivo.Size = new Size(400, 48);
            txtMotivo.TabIndex = 3;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(256, 256);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Guardar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(337, 256);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FormAjusteAntiguedad
            // 
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(424, 291);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(txtMotivo);
            Controls.Add(txtDias);
            Controls.Add(dtpCorte);
            Controls.Add(chkAutomatico);
            Controls.Add(lblMotivo);
            Controls.Add(lblDias);
            Controls.Add(lblFecha);
            Controls.Add(lblEfectiva);
            Controls.Add(lblEmpleado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAjusteAntiguedad";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ajustar antigüedad reconocida";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmpleado;
        private Label lblEfectiva;
        private Label lblFecha;
        private Label lblDias;
        private Label lblMotivo;
        private CheckBox chkAutomatico;
        private DateTimePicker dtpCorte;
        private TextBox txtDias;
        private TextBox txtMotivo;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}