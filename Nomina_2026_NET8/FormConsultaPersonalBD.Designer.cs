namespace Nomina_2026_NET8
{
    partial class FormConsultaPersonalBD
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
            lblResumen = new Label();
            lblFecha = new Label();
            lblAviso = new Label();
            dgvPersonalBD = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colRFC = new DataGridViewTextBoxColumn();
            colCURP = new DataGridViewTextBoxColumn();
            colFechaBD = new DataGridViewTextBoxColumn();
            colCorreo = new DataGridViewTextBoxColumn();
            dtpAlta = new DateTimePicker();
            btnObservaciones = new Button();
            btnPreparar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPersonalBD).BeginInit();
            SuspendLayout();
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(12, 9);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(140, 15);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Empleados disponibles: 0";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 349);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(144, 15);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha laboral confirmada:";
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.Location = new Point(12, 369);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(246, 15);
            lblAviso.TabIndex = 2;
            lblAviso.Text = "La fecha de BD es únicamente una referencia.";
            // 
            // dgvPersonalBD
            // 
            dgvPersonalBD.AllowUserToAddRows = false;
            dgvPersonalBD.AllowUserToDeleteRows = false;
            dgvPersonalBD.AllowUserToResizeRows = false;
            dgvPersonalBD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersonalBD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonalBD.Columns.AddRange(new DataGridViewColumn[] { colID, colNombre, colRFC, colCURP, colFechaBD, colCorreo });
            dgvPersonalBD.Location = new Point(12, 27);
            dgvPersonalBD.MultiSelect = false;
            dgvPersonalBD.Name = "dgvPersonalBD";
            dgvPersonalBD.ReadOnly = true;
            dgvPersonalBD.RowHeadersVisible = false;
            dgvPersonalBD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonalBD.Size = new Size(860, 310);
            dgvPersonalBD.TabIndex = 0;
            dgvPersonalBD.SelectionChanged += dgvPersonalBD_SelectionChanged;
            // 
            // colID
            // 
            colID.FillWeight = 35F;
            colID.HeaderText = "ID";
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colNombre
            // 
            colNombre.FillWeight = 180F;
            colNombre.HeaderText = "Nombre Completo";
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            // 
            // colRFC
            // 
            colRFC.HeaderText = "RFC";
            colRFC.Name = "colRFC";
            colRFC.ReadOnly = true;
            // 
            // colCURP
            // 
            colCURP.FillWeight = 120F;
            colCURP.HeaderText = "CURP";
            colCURP.Name = "colCURP";
            colCURP.ReadOnly = true;
            // 
            // colFechaBD
            // 
            colFechaBD.FillWeight = 85F;
            colFechaBD.HeaderText = "Fecha en BD";
            colFechaBD.Name = "colFechaBD";
            colFechaBD.ReadOnly = true;
            // 
            // colCorreo
            // 
            colCorreo.FillWeight = 130F;
            colCorreo.HeaderText = "Correo Empresarial";
            colCorreo.Name = "colCorreo";
            colCorreo.ReadOnly = true;
            // 
            // dtpAlta
            // 
            dtpAlta.Checked = false;
            dtpAlta.CustomFormat = "dd/MM/yyyy";
            dtpAlta.Format = DateTimePickerFormat.Custom;
            dtpAlta.Location = new Point(162, 343);
            dtpAlta.Name = "dtpAlta";
            dtpAlta.ShowCheckBox = true;
            dtpAlta.Size = new Size(124, 23);
            dtpAlta.TabIndex = 1;
            dtpAlta.ValueChanged += dtpAlta_ValueChanged;
            // 
            // btnObservaciones
            // 
            btnObservaciones.Location = new Point(12, 396);
            btnObservaciones.Name = "btnObservaciones";
            btnObservaciones.Size = new Size(75, 23);
            btnObservaciones.TabIndex = 2;
            btnObservaciones.Text = "Ver observaciones";
            btnObservaciones.UseVisualStyleBackColor = true;
            btnObservaciones.Click += btnObservaciones_Click;
            // 
            // btnPreparar
            // 
            btnPreparar.Location = new Point(644, 396);
            btnPreparar.Name = "btnPreparar";
            btnPreparar.Size = new Size(147, 23);
            btnPreparar.TabIndex = 3;
            btnPreparar.Text = "Preparar incorporación";
            btnPreparar.UseVisualStyleBackColor = true;
            btnPreparar.Click += btnPreparar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(797, 396);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cerrar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FormConsultaPersonalBD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 431);
            Controls.Add(btnCancelar);
            Controls.Add(btnPreparar);
            Controls.Add(btnObservaciones);
            Controls.Add(dtpAlta);
            Controls.Add(dgvPersonalBD);
            Controls.Add(lblAviso);
            Controls.Add(lblFecha);
            Controls.Add(lblResumen);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormConsultaPersonalBD";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tConsulta de nuevos empleados — BD";
            ((System.ComponentModel.ISupportInitialize)dgvPersonalBD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResumen;
        private Label lblFecha;
        private Label lblAviso;
        private DataGridView dgvPersonalBD;
        private DateTimePicker dtpAlta;
        private Button btnObservaciones;
        private Button btnPreparar;
        private Button btnCancelar;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colRFC;
        private DataGridViewTextBoxColumn colCURP;
        private DataGridViewTextBoxColumn colFechaBD;
        private DataGridViewTextBoxColumn colCorreo;
    }
}