namespace Nomina_2026_NET8
{
    partial class FormDetalleInformacion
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
            txtDetalle = new TextBox();
            btnCerrar = new Button();
            SuspendLayout();
            // 
            // lblResumen
            // 
            lblResumen.Location = new Point(12, 9);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(640, 55);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Información encontrada";
            // 
            // txtDetalle
            // 
            txtDetalle.BackColor = SystemColors.Window;
            txtDetalle.Location = new Point(12, 67);
            txtDetalle.Multiline = true;
            txtDetalle.Name = "txtDetalle";
            txtDetalle.ReadOnly = true;
            txtDetalle.ScrollBars = ScrollBars.Vertical;
            txtDetalle.Size = new Size(640, 345);
            txtDetalle.TabIndex = 0;
            // 
            // btnCerrar
            // 
            btnCerrar.DialogResult = DialogResult.OK;
            btnCerrar.Location = new Point(577, 418);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // FormDetalleInformacion
            // 
            AcceptButton = btnCerrar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCerrar;
            ClientSize = new Size(664, 453);
            Controls.Add(btnCerrar);
            Controls.Add(txtDetalle);
            Controls.Add(lblResumen);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDetalleInformacion";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Detalle de información";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResumen;
        private TextBox txtDetalle;
        private Button btnCerrar;
    }
}