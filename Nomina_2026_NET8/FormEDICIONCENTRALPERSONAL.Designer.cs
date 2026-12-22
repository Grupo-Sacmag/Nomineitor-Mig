namespace NOMINA_2025
{
    partial class FormEDICIONCENTRALPERSONAL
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEDICIONCENTRALPERSONAL));
            lblBuscar = new Label();
            dgvEditPersonal = new DataGridView();
            IdArchivo = new DataGridViewTextBoxColumn();
            NumeroEmpleado = new DataGridViewTextBoxColumn();
            NombreEmpleado = new DataGridViewTextBoxColumn();
            RFCEmpleado = new DataGridViewTextBoxColumn();
            CURPEmpleado = new DataGridViewTextBoxColumn();
            IMSSEmpleado = new DataGridViewTextBoxColumn();
            txtBuscarPersonal = new TextBox();
            gbDatosPersonales = new GroupBox();
            txtRiesgoIMSS = new TextBox();
            label1 = new Label();
            mskdNSS = new MaskedTextBox();
            lblNSS = new Label();
            mskdBANAMEX = new MaskedTextBox();
            mskdCURP = new MaskedTextBox();
            mskdRFC = new MaskedTextBox();
            lblBanamex = new Label();
            txtApellidoMaterno = new TextBox();
            lblCURP = new Label();
            lblRFC = new Label();
            txtApellidoPaterno = new TextBox();
            txtNombre = new TextBox();
            lblNombres = new Label();
            lblApellidoMaterno = new Label();
            lblApellidoPaterno = new Label();
            lblFechaBaja = new Label();
            labelFechaIngreso = new Label();
            txtIDActual = new TextBox();
            lblIDAsignado = new Label();
            gbIngresos = new GroupBox();
            lblAntiguedadDelEmpleado = new Label();
            cmsAntiguedad = new ContextMenuStrip(components);
            tsConsultarAntiguedad = new ToolStripMenuItem();
            tssAntiguedad = new ToolStripSeparator();
            tsAjustarAntiguedad = new ToolStripMenuItem();
            btnReingresoEmpleado = new Button();
            lblAntiguedad = new Label();
            btnDarDeBajaEmpleado = new Button();
            lblUltimaModDePersonal = new Label();
            txtOtrosDiarios = new TextBox();
            lblFechaUltimaMod = new Label();
            txtISRMensual = new TextBox();
            txtViaticosDiarios = new TextBox();
            txtSalarioDiarioIntegrado = new TextBox();
            txtIngresoDiarioNormal = new TextBox();
            btnMostrarCFDI = new Button();
            btnGuardarCambios = new Button();
            btnModificarRegistro = new Button();
            lblImpuestoMensualISR = new Label();
            lblSalarioDiarioIntegrado = new Label();
            lblOtrosDiariosFijos = new Label();
            lblViaticosDiarios = new Label();
            lblIngresoDiarioNormal = new Label();
            btnCancelarCambios = new Button();
            panelCFDICompleto = new Panel();
            gbContactoEmpresa = new GroupBox();
            chckbCorreoEmpresa = new CheckBox();
            txtExt = new TextBox();
            lblExtensionEmpresa = new Label();
            txtTelEmpr = new TextBox();
            lblTelefonoEmpresa = new Label();
            txtEmailEmpresa = new TextBox();
            lblEmailEmpresa = new Label();
            gbFiscales = new GroupBox();
            panel1 = new Panel();
            linklblSAT = new LinkLabel();
            txtPuesto = new TextBox();
            lblPuesto = new Label();
            label2 = new Label();
            txtRegimen = new TextBox();
            lblRegimen = new Label();
            txtActividadEcon = new TextBox();
            lblActividadEconomica = new Label();
            gpContactoPersonal = new GroupBox();
            chckbCorreoPersonal = new CheckBox();
            mskdtxtLADATel = new MaskedTextBox();
            mskdTelFijo = new MaskedTextBox();
            mskdTelMovil = new MaskedTextBox();
            lblLADA = new Label();
            lblTelefonoMovilPersonal = new Label();
            lblTelefonoFijoPersonal = new Label();
            txtCorreoElectronicoPersonal = new TextBox();
            lblEmailPersonal = new Label();
            gbDatosDomiciliarios = new GroupBox();
            txtDireccionCompleta = new TextBox();
            lblDireccionCompleta = new Label();
            lblDepartamento = new Label();
            txtDepartamento = new TextBox();
            lblCiudad = new Label();
            txtCiudad = new TextBox();
            txtColonia = new TextBox();
            txtMunicipio = new TextBox();
            txtEstado = new TextBox();
            txtCP = new TextBox();
            lblEstado = new Label();
            mskdtxtNoInterior = new MaskedTextBox();
            mskdtxtNoExterior = new MaskedTextBox();
            lblReferencias = new Label();
            txtReferencias = new TextBox();
            lblColonia = new Label();
            lblCP = new Label();
            lblNoInterior = new Label();
            lblMunicipio = new Label();
            lblNoExterior = new Label();
            toolStrip1 = new ToolStrip();
            tsFiltrar = new ToolStripDropDownButton();
            tsOrdenarAlfabeticamente = new ToolStripMenuItem();
            tsAscendente = new ToolStripMenuItem();
            tsDescendente = new ToolStripMenuItem();
            tsOrdenarPorID = new ToolStripMenuItem();
            tsMenorAMayor = new ToolStripMenuItem();
            tsMayorAMenor = new ToolStripMenuItem();
            ordenarPorFechaDeIngresoToolStripMenuItem = new ToolStripMenuItem();
            tsMasAntiguos = new ToolStripMenuItem();
            tsMasRecientes = new ToolStripMenuItem();
            tsMostrarPersonal = new ToolStripMenuItem();
            tsMostrarConBaja = new ToolStripMenuItem();
            tsMostrarSinBaja = new ToolStripMenuItem();
            tsMostrarAmbos = new ToolStripMenuItem();
            tsSinIngresoDiario = new ToolStripMenuItem();
            tsConsultarNuevosBD = new ToolStripButton();
            btnAgregarEmpleado = new Button();
            btnBuscarEnDGV = new Button();
            dtpFechaIngreso = new DateTimePicker();
            dtpFechaBaja = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dgvEditPersonal).BeginInit();
            gbDatosPersonales.SuspendLayout();
            gbIngresos.SuspendLayout();
            cmsAntiguedad.SuspendLayout();
            panelCFDICompleto.SuspendLayout();
            gbContactoEmpresa.SuspendLayout();
            gbFiscales.SuspendLayout();
            panel1.SuspendLayout();
            gpContactoPersonal.SuspendLayout();
            gbDatosDomiciliarios.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblBuscar.Location = new Point(16, 32);
            lblBuscar.Margin = new Padding(4, 0, 4, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(71, 18);
            lblBuscar.TabIndex = 6;
            lblBuscar.Text = "Buscar :";
            // 
            // dgvEditPersonal
            // 
            dgvEditPersonal.AllowUserToAddRows = false;
            dgvEditPersonal.AllowUserToDeleteRows = false;
            dgvEditPersonal.AllowUserToResizeColumns = false;
            dgvEditPersonal.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvEditPersonal.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvEditPersonal.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEditPersonal.Columns.AddRange(new DataGridViewColumn[] { IdArchivo, NumeroEmpleado, NombreEmpleado, RFCEmpleado, CURPEmpleado, IMSSEmpleado });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvEditPersonal.DefaultCellStyle = dataGridViewCellStyle2;
            dgvEditPersonal.Location = new Point(13, 63);
            dgvEditPersonal.Name = "dgvEditPersonal";
            dgvEditPersonal.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvEditPersonal.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvEditPersonal.RowHeadersVisible = false;
            dgvEditPersonal.Size = new Size(819, 588);
            dgvEditPersonal.TabIndex = 5;
            dgvEditPersonal.SelectionChanged += dgvEditPersonal_SelectionChanged;
            // 
            // IdArchivo
            // 
            IdArchivo.Frozen = true;
            IdArchivo.HeaderText = "IdArchivo";
            IdArchivo.Name = "IdArchivo";
            IdArchivo.ReadOnly = true;
            IdArchivo.Visible = false;
            // 
            // NumeroEmpleado
            // 
            NumeroEmpleado.Frozen = true;
            NumeroEmpleado.HeaderText = "No.";
            NumeroEmpleado.Name = "NumeroEmpleado";
            NumeroEmpleado.ReadOnly = true;
            NumeroEmpleado.Width = 60;
            // 
            // NombreEmpleado
            // 
            NombreEmpleado.HeaderText = "Nombre";
            NombreEmpleado.Name = "NombreEmpleado";
            NombreEmpleado.ReadOnly = true;
            NombreEmpleado.Width = 290;
            // 
            // RFCEmpleado
            // 
            RFCEmpleado.HeaderText = "RFC";
            RFCEmpleado.Name = "RFCEmpleado";
            RFCEmpleado.ReadOnly = true;
            RFCEmpleado.Width = 145;
            // 
            // CURPEmpleado
            // 
            CURPEmpleado.HeaderText = "CURP";
            CURPEmpleado.Name = "CURPEmpleado";
            CURPEmpleado.ReadOnly = true;
            CURPEmpleado.Width = 165;
            // 
            // IMSSEmpleado
            // 
            IMSSEmpleado.HeaderText = "IMSS";
            IMSSEmpleado.Name = "IMSSEmpleado";
            IMSSEmpleado.ReadOnly = true;
            IMSSEmpleado.Width = 135;
            // 
            // txtBuscarPersonal
            // 
            txtBuscarPersonal.Location = new Point(106, 32);
            txtBuscarPersonal.Margin = new Padding(4, 3, 4, 3);
            txtBuscarPersonal.Name = "txtBuscarPersonal";
            txtBuscarPersonal.Size = new Size(244, 23);
            txtBuscarPersonal.TabIndex = 1;
            txtBuscarPersonal.TabStop = false;
            txtBuscarPersonal.TextChanged += txtBuscarPersonal_TextChanged;
            // 
            // gbDatosPersonales
            // 
            gbDatosPersonales.Controls.Add(txtRiesgoIMSS);
            gbDatosPersonales.Controls.Add(label1);
            gbDatosPersonales.Controls.Add(mskdNSS);
            gbDatosPersonales.Controls.Add(lblNSS);
            gbDatosPersonales.Controls.Add(mskdBANAMEX);
            gbDatosPersonales.Controls.Add(mskdCURP);
            gbDatosPersonales.Controls.Add(mskdRFC);
            gbDatosPersonales.Controls.Add(lblBanamex);
            gbDatosPersonales.Controls.Add(txtApellidoMaterno);
            gbDatosPersonales.Controls.Add(lblCURP);
            gbDatosPersonales.Controls.Add(lblRFC);
            gbDatosPersonales.Controls.Add(txtApellidoPaterno);
            gbDatosPersonales.Controls.Add(txtNombre);
            gbDatosPersonales.Controls.Add(lblNombres);
            gbDatosPersonales.Controls.Add(lblApellidoMaterno);
            gbDatosPersonales.Controls.Add(lblApellidoPaterno);
            gbDatosPersonales.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDatosPersonales.Location = new Point(852, 106);
            gbDatosPersonales.Margin = new Padding(4, 3, 4, 3);
            gbDatosPersonales.Name = "gbDatosPersonales";
            gbDatosPersonales.Padding = new Padding(4, 3, 4, 3);
            gbDatosPersonales.Size = new Size(706, 257);
            gbDatosPersonales.TabIndex = 0;
            gbDatosPersonales.TabStop = false;
            gbDatosPersonales.Text = "Datos Personales";
            // 
            // txtRiesgoIMSS
            // 
            txtRiesgoIMSS.Location = new Point(489, 214);
            txtRiesgoIMSS.Margin = new Padding(4, 3, 4, 3);
            txtRiesgoIMSS.Name = "txtRiesgoIMSS";
            txtRiesgoIMSS.Size = new Size(196, 21);
            txtRiesgoIMSS.TabIndex = 72;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            label1.Location = new Point(382, 215);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(99, 18);
            label1.TabIndex = 71;
            label1.Text = "Riesgo IMSS:";
            // 
            // mskdNSS
            // 
            mskdNSS.Location = new Point(92, 215);
            mskdNSS.Margin = new Padding(4, 3, 4, 3);
            mskdNSS.Mask = "<<";
            mskdNSS.Name = "mskdNSS";
            mskdNSS.Size = new Size(230, 21);
            mskdNSS.TabIndex = 31;
            mskdNSS.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // lblNSS
            // 
            lblNSS.AutoSize = true;
            lblNSS.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblNSS.Location = new Point(35, 215);
            lblNSS.Margin = new Padding(4, 0, 4, 0);
            lblNSS.Name = "lblNSS";
            lblNSS.Size = new Size(43, 18);
            lblNSS.TabIndex = 32;
            lblNSS.Text = "NSS:";
            // 
            // mskdBANAMEX
            // 
            mskdBANAMEX.Location = new Point(382, 167);
            mskdBANAMEX.Margin = new Padding(4, 3, 4, 3);
            mskdBANAMEX.Mask = "0000000000000000";
            mskdBANAMEX.Name = "mskdBANAMEX";
            mskdBANAMEX.Size = new Size(303, 21);
            mskdBANAMEX.TabIndex = 5;
            mskdBANAMEX.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // mskdCURP
            // 
            mskdCURP.Location = new Point(385, 109);
            mskdCURP.Margin = new Padding(4, 3, 4, 3);
            mskdCURP.Mask = ">LLLL000000LAAAAAL0";
            mskdCURP.Name = "mskdCURP";
            mskdCURP.Size = new Size(303, 21);
            mskdCURP.TabIndex = 3;
            mskdCURP.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // mskdRFC
            // 
            mskdRFC.Location = new Point(22, 167);
            mskdRFC.Margin = new Padding(4, 3, 4, 3);
            mskdRFC.Mask = ">LLLL000000AAA";
            mskdRFC.Name = "mskdRFC";
            mskdRFC.Size = new Size(303, 21);
            mskdRFC.TabIndex = 4;
            mskdRFC.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // lblBanamex
            // 
            lblBanamex.AutoSize = true;
            lblBanamex.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblBanamex.Location = new Point(379, 144);
            lblBanamex.Margin = new Padding(4, 0, 4, 0);
            lblBanamex.Name = "lblBanamex";
            lblBanamex.Size = new Size(84, 18);
            lblBanamex.TabIndex = 30;
            lblBanamex.Text = "BANAMEX:";
            // 
            // txtApellidoMaterno
            // 
            txtApellidoMaterno.Location = new Point(22, 108);
            txtApellidoMaterno.Margin = new Padding(4, 3, 4, 3);
            txtApellidoMaterno.MaxLength = 60;
            txtApellidoMaterno.Name = "txtApellidoMaterno";
            txtApellidoMaterno.Size = new Size(303, 21);
            txtApellidoMaterno.TabIndex = 2;
            txtApellidoMaterno.TextChanged += txtApellidoMaterno_TextChanged;
            // 
            // lblCURP
            // 
            lblCURP.AutoSize = true;
            lblCURP.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblCURP.Location = new Point(382, 85);
            lblCURP.Margin = new Padding(4, 0, 4, 0);
            lblCURP.Name = "lblCURP";
            lblCURP.Size = new Size(55, 18);
            lblCURP.TabIndex = 20;
            lblCURP.Text = "CURP:";
            // 
            // lblRFC
            // 
            lblRFC.AutoSize = true;
            lblRFC.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblRFC.Location = new Point(19, 144);
            lblRFC.Margin = new Padding(4, 0, 4, 0);
            lblRFC.Name = "lblRFC";
            lblRFC.Size = new Size(43, 18);
            lblRFC.TabIndex = 19;
            lblRFC.Text = "RFC:";
            // 
            // txtApellidoPaterno
            // 
            txtApellidoPaterno.Location = new Point(385, 53);
            txtApellidoPaterno.Margin = new Padding(4, 3, 4, 3);
            txtApellidoPaterno.MaxLength = 60;
            txtApellidoPaterno.Name = "txtApellidoPaterno";
            txtApellidoPaterno.Size = new Size(303, 21);
            txtApellidoPaterno.TabIndex = 1;
            txtApellidoPaterno.TextChanged += txtApellidoPaterno_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(22, 53);
            txtNombre.Margin = new Padding(4, 3, 4, 3);
            txtNombre.MaxLength = 60;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(303, 21);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblNombres.Location = new Point(19, 29);
            lblNombres.Margin = new Padding(4, 0, 4, 0);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(84, 18);
            lblNombres.TabIndex = 21;
            lblNombres.Text = "Nombre(s):";
            // 
            // lblApellidoMaterno
            // 
            lblApellidoMaterno.AutoSize = true;
            lblApellidoMaterno.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblApellidoMaterno.Location = new Point(19, 85);
            lblApellidoMaterno.Margin = new Padding(4, 0, 4, 0);
            lblApellidoMaterno.Name = "lblApellidoMaterno";
            lblApellidoMaterno.Size = new Size(122, 18);
            lblApellidoMaterno.TabIndex = 23;
            lblApellidoMaterno.Text = "Apellido Materno:";
            // 
            // lblApellidoPaterno
            // 
            lblApellidoPaterno.AutoSize = true;
            lblApellidoPaterno.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblApellidoPaterno.Location = new Point(382, 29);
            lblApellidoPaterno.Margin = new Padding(4, 0, 4, 0);
            lblApellidoPaterno.Name = "lblApellidoPaterno";
            lblApellidoPaterno.Size = new Size(119, 18);
            lblApellidoPaterno.TabIndex = 22;
            lblApellidoPaterno.Text = "Apellido Paterno:";
            // 
            // lblFechaBaja
            // 
            lblFechaBaja.AutoSize = true;
            lblFechaBaja.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblFechaBaja.Location = new Point(1312, 82);
            lblFechaBaja.Margin = new Padding(4, 0, 4, 0);
            lblFechaBaja.Name = "lblFechaBaja";
            lblFechaBaja.Size = new Size(106, 18);
            lblFechaBaja.TabIndex = 11;
            lblFechaBaja.Text = "Fecha de Baja:";
            // 
            // labelFechaIngreso
            // 
            labelFechaIngreso.AutoSize = true;
            labelFechaIngreso.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            labelFechaIngreso.Location = new Point(1029, 82);
            labelFechaIngreso.Margin = new Padding(4, 0, 4, 0);
            labelFechaIngreso.Name = "labelFechaIngreso";
            labelFechaIngreso.Size = new Size(126, 18);
            labelFechaIngreso.TabIndex = 9;
            labelFechaIngreso.Text = "Fecha de Ingreso:";
            // 
            // txtIDActual
            // 
            txtIDActual.Location = new Point(944, 76);
            txtIDActual.Margin = new Padding(4, 3, 4, 3);
            txtIDActual.Name = "txtIDActual";
            txtIDActual.ReadOnly = true;
            txtIDActual.Size = new Size(63, 23);
            txtIDActual.TabIndex = 60;
            txtIDActual.TabStop = false;
            txtIDActual.TextAlign = HorizontalAlignment.Center;
            // 
            // lblIDAsignado
            // 
            lblIDAsignado.AutoSize = true;
            lblIDAsignado.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblIDAsignado.Location = new Point(852, 79);
            lblIDAsignado.Margin = new Padding(4, 0, 4, 0);
            lblIDAsignado.Name = "lblIDAsignado";
            lblIDAsignado.Size = new Size(95, 18);
            lblIDAsignado.TabIndex = 15;
            lblIDAsignado.Text = "ID Asignado: ";
            // 
            // gbIngresos
            // 
            gbIngresos.Controls.Add(lblAntiguedadDelEmpleado);
            gbIngresos.Controls.Add(btnReingresoEmpleado);
            gbIngresos.Controls.Add(lblAntiguedad);
            gbIngresos.Controls.Add(btnDarDeBajaEmpleado);
            gbIngresos.Controls.Add(lblUltimaModDePersonal);
            gbIngresos.Controls.Add(txtOtrosDiarios);
            gbIngresos.Controls.Add(lblFechaUltimaMod);
            gbIngresos.Controls.Add(txtISRMensual);
            gbIngresos.Controls.Add(txtViaticosDiarios);
            gbIngresos.Controls.Add(txtSalarioDiarioIntegrado);
            gbIngresos.Controls.Add(txtIngresoDiarioNormal);
            gbIngresos.Controls.Add(btnMostrarCFDI);
            gbIngresos.Controls.Add(btnGuardarCambios);
            gbIngresos.Controls.Add(btnModificarRegistro);
            gbIngresos.Controls.Add(lblImpuestoMensualISR);
            gbIngresos.Controls.Add(lblSalarioDiarioIntegrado);
            gbIngresos.Controls.Add(lblOtrosDiariosFijos);
            gbIngresos.Controls.Add(lblViaticosDiarios);
            gbIngresos.Controls.Add(lblIngresoDiarioNormal);
            gbIngresos.Controls.Add(btnCancelarCambios);
            gbIngresos.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbIngresos.Location = new Point(852, 369);
            gbIngresos.Margin = new Padding(4, 3, 4, 3);
            gbIngresos.Name = "gbIngresos";
            gbIngresos.Padding = new Padding(4, 3, 4, 3);
            gbIngresos.Size = new Size(706, 288);
            gbIngresos.TabIndex = 35;
            gbIngresos.TabStop = false;
            gbIngresos.Text = "Ingresos";
            // 
            // lblAntiguedadDelEmpleado
            // 
            lblAntiguedadDelEmpleado.AutoSize = true;
            lblAntiguedadDelEmpleado.ContextMenuStrip = cmsAntiguedad;
            lblAntiguedadDelEmpleado.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblAntiguedadDelEmpleado.Location = new Point(530, 115);
            lblAntiguedadDelEmpleado.Name = "lblAntiguedadDelEmpleado";
            lblAntiguedadDelEmpleado.Size = new Size(104, 18);
            lblAntiguedadDelEmpleado.TabIndex = 64;
            lblAntiguedadDelEmpleado.Text = "ANTIGÜEDAD";
            // 
            // cmsAntiguedad
            // 
            cmsAntiguedad.Items.AddRange(new ToolStripItem[] { tsConsultarAntiguedad, tssAntiguedad, tsAjustarAntiguedad });
            cmsAntiguedad.Name = "cmsAntiguedad";
            cmsAntiguedad.ShowImageMargin = false;
            cmsAntiguedad.Size = new Size(257, 54);
            cmsAntiguedad.Opening += cmsAntiguedad_Opening;
            // 
            // tsConsultarAntiguedad
            // 
            tsConsultarAntiguedad.Name = "tsConsultarAntiguedad";
            tsConsultarAntiguedad.Size = new Size(256, 22);
            tsConsultarAntiguedad.Text = "\tConsultar historial laboral y antigüedad";
            tsConsultarAntiguedad.Click += tsConsultarAntiguedad_Click;
            // 
            // tssAntiguedad
            // 
            tssAntiguedad.Name = "tssAntiguedad";
            tssAntiguedad.Size = new Size(253, 6);
            // 
            // tsAjustarAntiguedad
            // 
            tsAjustarAntiguedad.Name = "tsAjustarAntiguedad";
            tsAjustarAntiguedad.Size = new Size(256, 22);
            tsAjustarAntiguedad.Text = "Ajustar antigüedad reconocida...";
            tsAjustarAntiguedad.Click += tsAjustarAntiguedad_Click;
            // 
            // btnReingresoEmpleado
            // 
            btnReingresoEmpleado.BackgroundImageLayout = ImageLayout.Stretch;
            btnReingresoEmpleado.Font = new Font("Microsoft Sans Serif", 11.25F);
            btnReingresoEmpleado.Location = new Point(353, 236);
            btnReingresoEmpleado.Margin = new Padding(4, 3, 4, 3);
            btnReingresoEmpleado.Name = "btnReingresoEmpleado";
            btnReingresoEmpleado.Size = new Size(89, 35);
            btnReingresoEmpleado.TabIndex = 69;
            btnReingresoEmpleado.Text = "Reingreso";
            btnReingresoEmpleado.UseVisualStyleBackColor = true;
            btnReingresoEmpleado.Click += btnReingresoEmpleado_Click;
            // 
            // lblAntiguedad
            // 
            lblAntiguedad.AutoSize = true;
            lblAntiguedad.ContextMenuStrip = cmsAntiguedad;
            lblAntiguedad.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAntiguedad.Location = new Point(436, 115);
            lblAntiguedad.Name = "lblAntiguedad";
            lblAntiguedad.Size = new Size(95, 18);
            lblAntiguedad.TabIndex = 63;
            lblAntiguedad.Text = "Antigüedad:";
            // 
            // btnDarDeBajaEmpleado
            // 
            btnDarDeBajaEmpleado.BackgroundImage = (Image)resources.GetObject("btnDarDeBajaEmpleado.BackgroundImage");
            btnDarDeBajaEmpleado.BackgroundImageLayout = ImageLayout.Stretch;
            btnDarDeBajaEmpleado.Location = new Point(372, 226);
            btnDarDeBajaEmpleado.Margin = new Padding(4, 3, 4, 3);
            btnDarDeBajaEmpleado.Name = "btnDarDeBajaEmpleado";
            btnDarDeBajaEmpleado.Size = new Size(52, 54);
            btnDarDeBajaEmpleado.TabIndex = 63;
            btnDarDeBajaEmpleado.UseVisualStyleBackColor = true;
            btnDarDeBajaEmpleado.Click += btnDarDeBajaEmpleado_Click;
            // 
            // lblUltimaModDePersonal
            // 
            lblUltimaModDePersonal.AutoSize = true;
            lblUltimaModDePersonal.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblUltimaModDePersonal.Location = new Point(19, 158);
            lblUltimaModDePersonal.Margin = new Padding(4, 0, 4, 0);
            lblUltimaModDePersonal.Name = "lblUltimaModDePersonal";
            lblUltimaModDePersonal.Size = new Size(337, 18);
            lblUltimaModDePersonal.TabIndex = 15;
            lblUltimaModDePersonal.Text = "Última modificación de datos del empleado:";
            // 
            // txtOtrosDiarios
            // 
            txtOtrosDiarios.Location = new Point(186, 114);
            txtOtrosDiarios.Margin = new Padding(4, 3, 4, 3);
            txtOtrosDiarios.Name = "txtOtrosDiarios";
            txtOtrosDiarios.Size = new Size(154, 21);
            txtOtrosDiarios.TabIndex = 68;
            // 
            // lblFechaUltimaMod
            // 
            lblFechaUltimaMod.AutoSize = true;
            lblFechaUltimaMod.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFechaUltimaMod.Location = new Point(360, 158);
            lblFechaUltimaMod.Margin = new Padding(4, 0, 4, 0);
            lblFechaUltimaMod.Name = "lblFechaUltimaMod";
            lblFechaUltimaMod.Size = new Size(80, 18);
            lblFechaUltimaMod.TabIndex = 39;
            lblFechaUltimaMod.Text = "00/00/0000";
            // 
            // txtISRMensual
            // 
            txtISRMensual.Location = new Point(539, 77);
            txtISRMensual.Margin = new Padding(4, 3, 4, 3);
            txtISRMensual.Name = "txtISRMensual";
            txtISRMensual.Size = new Size(149, 21);
            txtISRMensual.TabIndex = 67;
            // 
            // txtViaticosDiarios
            // 
            txtViaticosDiarios.Location = new Point(186, 77);
            txtViaticosDiarios.Margin = new Padding(4, 3, 4, 3);
            txtViaticosDiarios.Name = "txtViaticosDiarios";
            txtViaticosDiarios.Size = new Size(154, 21);
            txtViaticosDiarios.TabIndex = 66;
            // 
            // txtSalarioDiarioIntegrado
            // 
            txtSalarioDiarioIntegrado.Location = new Point(539, 39);
            txtSalarioDiarioIntegrado.Margin = new Padding(4, 3, 4, 3);
            txtSalarioDiarioIntegrado.Name = "txtSalarioDiarioIntegrado";
            txtSalarioDiarioIntegrado.Size = new Size(149, 21);
            txtSalarioDiarioIntegrado.TabIndex = 65;
            // 
            // txtIngresoDiarioNormal
            // 
            txtIngresoDiarioNormal.Location = new Point(186, 39);
            txtIngresoDiarioNormal.Margin = new Padding(4, 3, 4, 3);
            txtIngresoDiarioNormal.Name = "txtIngresoDiarioNormal";
            txtIngresoDiarioNormal.Size = new Size(154, 21);
            txtIngresoDiarioNormal.TabIndex = 64;
            // 
            // btnMostrarCFDI
            // 
            btnMostrarCFDI.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMostrarCFDI.Location = new Point(596, 222);
            btnMostrarCFDI.Margin = new Padding(4, 3, 4, 3);
            btnMostrarCFDI.Name = "btnMostrarCFDI";
            btnMostrarCFDI.Size = new Size(102, 60);
            btnMostrarCFDI.TabIndex = 58;
            btnMostrarCFDI.TabStop = false;
            btnMostrarCFDI.Text = "Ver CFDI Completo";
            btnMostrarCFDI.UseVisualStyleBackColor = true;
            btnMostrarCFDI.Click += btnMostrarCFDI_Click;
            // 
            // btnGuardarCambios
            // 
            btnGuardarCambios.Font = new Font("Microsoft Sans Serif", 11.25F);
            btnGuardarCambios.Location = new Point(605, 234);
            btnGuardarCambios.Margin = new Padding(4, 3, 4, 3);
            btnGuardarCambios.Name = "btnGuardarCambios";
            btnGuardarCambios.Size = new Size(90, 40);
            btnGuardarCambios.TabIndex = 4;
            btnGuardarCambios.Text = "Guardar";
            btnGuardarCambios.UseVisualStyleBackColor = true;
            btnGuardarCambios.Click += btnGuardarCambios_Click;
            // 
            // btnModificarRegistro
            // 
            btnModificarRegistro.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnModificarRegistro.Location = new Point(463, 222);
            btnModificarRegistro.Margin = new Padding(4, 3, 4, 3);
            btnModificarRegistro.Name = "btnModificarRegistro";
            btnModificarRegistro.Size = new Size(102, 60);
            btnModificarRegistro.TabIndex = 13;
            btnModificarRegistro.TabStop = false;
            btnModificarRegistro.Text = "Modificar Registro";
            btnModificarRegistro.UseVisualStyleBackColor = true;
            btnModificarRegistro.Click += btnModificarRegistro_Click;
            // 
            // lblImpuestoMensualISR
            // 
            lblImpuestoMensualISR.AutoSize = true;
            lblImpuestoMensualISR.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblImpuestoMensualISR.Location = new Point(360, 80);
            lblImpuestoMensualISR.Margin = new Padding(4, 0, 4, 0);
            lblImpuestoMensualISR.Name = "lblImpuestoMensualISR";
            lblImpuestoMensualISR.Size = new Size(171, 18);
            lblImpuestoMensualISR.TabIndex = 4;
            lblImpuestoMensualISR.Text = "Impuesto Mensual (ISR):";
            // 
            // lblSalarioDiarioIntegrado
            // 
            lblSalarioDiarioIntegrado.AutoSize = true;
            lblSalarioDiarioIntegrado.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblSalarioDiarioIntegrado.Location = new Point(365, 42);
            lblSalarioDiarioIntegrado.Margin = new Padding(4, 0, 4, 0);
            lblSalarioDiarioIntegrado.Name = "lblSalarioDiarioIntegrado";
            lblSalarioDiarioIntegrado.Size = new Size(166, 18);
            lblSalarioDiarioIntegrado.TabIndex = 3;
            lblSalarioDiarioIntegrado.Text = "Salario Diario Integrado:";
            // 
            // lblOtrosDiariosFijos
            // 
            lblOtrosDiariosFijos.AutoSize = true;
            lblOtrosDiariosFijos.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblOtrosDiariosFijos.Location = new Point(41, 117);
            lblOtrosDiariosFijos.Margin = new Padding(4, 0, 4, 0);
            lblOtrosDiariosFijos.Name = "lblOtrosDiariosFijos";
            lblOtrosDiariosFijos.Size = new Size(137, 18);
            lblOtrosDiariosFijos.TabIndex = 2;
            lblOtrosDiariosFijos.Text = "Otros Diarios Fijos:";
            // 
            // lblViaticosDiarios
            // 
            lblViaticosDiarios.AutoSize = true;
            lblViaticosDiarios.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblViaticosDiarios.Location = new Point(63, 80);
            lblViaticosDiarios.Margin = new Padding(4, 0, 4, 0);
            lblViaticosDiarios.Name = "lblViaticosDiarios";
            lblViaticosDiarios.Size = new Size(115, 18);
            lblViaticosDiarios.TabIndex = 1;
            lblViaticosDiarios.Text = "Viáticos Diarios:";
            // 
            // lblIngresoDiarioNormal
            // 
            lblIngresoDiarioNormal.AutoSize = true;
            lblIngresoDiarioNormal.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblIngresoDiarioNormal.Location = new Point(21, 39);
            lblIngresoDiarioNormal.Margin = new Padding(4, 0, 4, 0);
            lblIngresoDiarioNormal.Name = "lblIngresoDiarioNormal";
            lblIngresoDiarioNormal.Size = new Size(157, 18);
            lblIngresoDiarioNormal.TabIndex = 0;
            lblIngresoDiarioNormal.Text = "Ingreso Diario Normal:";
            // 
            // btnCancelarCambios
            // 
            btnCancelarCambios.Font = new Font("Microsoft Sans Serif", 11.25F);
            btnCancelarCambios.Location = new Point(469, 233);
            btnCancelarCambios.Margin = new Padding(4, 3, 4, 3);
            btnCancelarCambios.Name = "btnCancelarCambios";
            btnCancelarCambios.Size = new Size(90, 40);
            btnCancelarCambios.TabIndex = 3;
            btnCancelarCambios.Text = "Cancelar";
            btnCancelarCambios.UseVisualStyleBackColor = true;
            btnCancelarCambios.Click += btnCancelarCambios_Click;
            // 
            // panelCFDICompleto
            // 
            panelCFDICompleto.Controls.Add(gbContactoEmpresa);
            panelCFDICompleto.Controls.Add(gbFiscales);
            panelCFDICompleto.Controls.Add(gpContactoPersonal);
            panelCFDICompleto.Controls.Add(gbDatosDomiciliarios);
            panelCFDICompleto.Location = new Point(13, 63);
            panelCFDICompleto.Margin = new Padding(4, 3, 4, 3);
            panelCFDICompleto.Name = "panelCFDICompleto";
            panelCFDICompleto.Size = new Size(819, 594);
            panelCFDICompleto.TabIndex = 3;
            // 
            // gbContactoEmpresa
            // 
            gbContactoEmpresa.Controls.Add(chckbCorreoEmpresa);
            gbContactoEmpresa.Controls.Add(txtExt);
            gbContactoEmpresa.Controls.Add(lblExtensionEmpresa);
            gbContactoEmpresa.Controls.Add(txtTelEmpr);
            gbContactoEmpresa.Controls.Add(lblTelefonoEmpresa);
            gbContactoEmpresa.Controls.Add(txtEmailEmpresa);
            gbContactoEmpresa.Controls.Add(lblEmailEmpresa);
            gbContactoEmpresa.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            gbContactoEmpresa.Location = new Point(12, 335);
            gbContactoEmpresa.Margin = new Padding(4, 3, 4, 3);
            gbContactoEmpresa.Name = "gbContactoEmpresa";
            gbContactoEmpresa.Padding = new Padding(4, 3, 4, 3);
            gbContactoEmpresa.Size = new Size(790, 81);
            gbContactoEmpresa.TabIndex = 21;
            gbContactoEmpresa.TabStop = false;
            gbContactoEmpresa.Text = "Contacto (Empresa)";
            // 
            // chckbCorreoEmpresa
            // 
            chckbCorreoEmpresa.AutoSize = true;
            chckbCorreoEmpresa.Location = new Point(148, 53);
            chckbCorreoEmpresa.Margin = new Padding(4, 3, 4, 3);
            chckbCorreoEmpresa.Name = "chckbCorreoEmpresa";
            chckbCorreoEmpresa.Size = new Size(132, 19);
            chckbCorreoEmpresa.TabIndex = 50;
            chckbCorreoEmpresa.Text = "Correo Preferido";
            chckbCorreoEmpresa.UseVisualStyleBackColor = true;
            chckbCorreoEmpresa.CheckedChanged += ChckbCorreo_CheckedChanged;
            // 
            // txtExt
            // 
            txtExt.Location = new Point(691, 26);
            txtExt.Margin = new Padding(4, 3, 4, 3);
            txtExt.MaxLength = 5;
            txtExt.Name = "txtExt";
            txtExt.Size = new Size(83, 21);
            txtExt.TabIndex = 2;
            // 
            // lblExtensionEmpresa
            // 
            lblExtensionEmpresa.AutoSize = true;
            lblExtensionEmpresa.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblExtensionEmpresa.Location = new Point(653, 29);
            lblExtensionEmpresa.Margin = new Padding(4, 0, 4, 0);
            lblExtensionEmpresa.Name = "lblExtensionEmpresa";
            lblExtensionEmpresa.Size = new Size(33, 18);
            lblExtensionEmpresa.TabIndex = 43;
            lblExtensionEmpresa.Text = "Ext:";
            // 
            // txtTelEmpr
            // 
            txtTelEmpr.Location = new Point(491, 26);
            txtTelEmpr.Margin = new Padding(4, 3, 4, 3);
            txtTelEmpr.MaxLength = 10;
            txtTelEmpr.Name = "txtTelEmpr";
            txtTelEmpr.Size = new Size(151, 21);
            txtTelEmpr.TabIndex = 1;
            // 
            // lblTelefonoEmpresa
            // 
            lblTelefonoEmpresa.AutoSize = true;
            lblTelefonoEmpresa.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblTelefonoEmpresa.Location = new Point(422, 27);
            lblTelefonoEmpresa.Margin = new Padding(4, 0, 4, 0);
            lblTelefonoEmpresa.Name = "lblTelefonoEmpresa";
            lblTelefonoEmpresa.Size = new Size(70, 18);
            lblTelefonoEmpresa.TabIndex = 41;
            lblTelefonoEmpresa.Text = "Teléfono:";
            // 
            // txtEmailEmpresa
            // 
            txtEmailEmpresa.Location = new Point(69, 26);
            txtEmailEmpresa.Margin = new Padding(4, 3, 4, 3);
            txtEmailEmpresa.Name = "txtEmailEmpresa";
            txtEmailEmpresa.Size = new Size(335, 21);
            txtEmailEmpresa.TabIndex = 0;
            // 
            // lblEmailEmpresa
            // 
            lblEmailEmpresa.AutoSize = true;
            lblEmailEmpresa.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblEmailEmpresa.Location = new Point(13, 24);
            lblEmailEmpresa.Margin = new Padding(4, 0, 4, 0);
            lblEmailEmpresa.Name = "lblEmailEmpresa";
            lblEmailEmpresa.Size = new Size(49, 18);
            lblEmailEmpresa.TabIndex = 39;
            lblEmailEmpresa.Text = "Email:";
            // 
            // gbFiscales
            // 
            gbFiscales.Controls.Add(panel1);
            gbFiscales.Controls.Add(txtPuesto);
            gbFiscales.Controls.Add(lblPuesto);
            gbFiscales.Controls.Add(label2);
            gbFiscales.Controls.Add(txtRegimen);
            gbFiscales.Controls.Add(lblRegimen);
            gbFiscales.Controls.Add(txtActividadEcon);
            gbFiscales.Controls.Add(lblActividadEconomica);
            gbFiscales.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            gbFiscales.Location = new Point(12, 432);
            gbFiscales.Margin = new Padding(4, 3, 4, 3);
            gbFiscales.Name = "gbFiscales";
            gbFiscales.Padding = new Padding(4, 3, 4, 3);
            gbFiscales.Size = new Size(790, 117);
            gbFiscales.TabIndex = 25;
            gbFiscales.TabStop = false;
            gbFiscales.Text = "Fiscales";
            // 
            // panel1
            // 
            panel1.Controls.Add(linklblSAT);
            panel1.Location = new Point(81, 70);
            panel1.Name = "panel1";
            panel1.Size = new Size(693, 41);
            panel1.TabIndex = 59;
            // 
            // linklblSAT
            // 
            linklblSAT.Dock = DockStyle.Fill;
            linklblSAT.Location = new Point(0, 0);
            linklblSAT.Name = "linklblSAT";
            linklblSAT.Size = new Size(693, 41);
            linklblSAT.TabIndex = 58;
            linklblSAT.TabStop = true;
            linklblSAT.Text = "Enlae de datos (SAT)";
            linklblSAT.TextAlign = ContentAlignment.MiddleCenter;
            linklblSAT.LinkClicked += linklblSAT_LinkClicked;
            // 
            // txtPuesto
            // 
            txtPuesto.Location = new Point(542, 43);
            txtPuesto.Margin = new Padding(4, 3, 4, 3);
            txtPuesto.Name = "txtPuesto";
            txtPuesto.Size = new Size(207, 21);
            txtPuesto.TabIndex = 57;
            // 
            // lblPuesto
            // 
            lblPuesto.AutoSize = true;
            lblPuesto.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblPuesto.Location = new Point(542, 21);
            lblPuesto.Margin = new Padding(4, 0, 4, 0);
            lblPuesto.Name = "lblPuesto";
            lblPuesto.Size = new Size(55, 18);
            lblPuesto.TabIndex = 56;
            lblPuesto.Text = "Puesto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            label2.Location = new Point(8, 81);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(71, 18);
            label2.TabIndex = 54;
            label2.Text = "Link SAT:";
            // 
            // txtRegimen
            // 
            txtRegimen.Location = new Point(260, 43);
            txtRegimen.Margin = new Padding(4, 3, 4, 3);
            txtRegimen.Name = "txtRegimen";
            txtRegimen.Size = new Size(260, 21);
            txtRegimen.TabIndex = 1;
            // 
            // lblRegimen
            // 
            lblRegimen.AutoSize = true;
            lblRegimen.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblRegimen.Location = new Point(260, 19);
            lblRegimen.Margin = new Padding(4, 0, 4, 0);
            lblRegimen.Name = "lblRegimen";
            lblRegimen.Size = new Size(67, 18);
            lblRegimen.TabIndex = 51;
            lblRegimen.Text = "Régimen";
            // 
            // txtActividadEcon
            // 
            txtActividadEcon.Location = new Point(7, 43);
            txtActividadEcon.Margin = new Padding(4, 3, 4, 3);
            txtActividadEcon.Name = "txtActividadEcon";
            txtActividadEcon.Size = new Size(240, 21);
            txtActividadEcon.TabIndex = 0;
            // 
            // lblActividadEconomica
            // 
            lblActividadEconomica.AutoSize = true;
            lblActividadEconomica.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblActividadEconomica.Location = new Point(8, 21);
            lblActividadEconomica.Margin = new Padding(4, 0, 4, 0);
            lblActividadEconomica.Name = "lblActividadEconomica";
            lblActividadEconomica.Size = new Size(146, 18);
            lblActividadEconomica.TabIndex = 49;
            lblActividadEconomica.Text = "Actividad Económica";
            // 
            // gpContactoPersonal
            // 
            gpContactoPersonal.Controls.Add(chckbCorreoPersonal);
            gpContactoPersonal.Controls.Add(mskdtxtLADATel);
            gpContactoPersonal.Controls.Add(mskdTelFijo);
            gpContactoPersonal.Controls.Add(mskdTelMovil);
            gpContactoPersonal.Controls.Add(lblLADA);
            gpContactoPersonal.Controls.Add(lblTelefonoMovilPersonal);
            gpContactoPersonal.Controls.Add(lblTelefonoFijoPersonal);
            gpContactoPersonal.Controls.Add(txtCorreoElectronicoPersonal);
            gpContactoPersonal.Controls.Add(lblEmailPersonal);
            gpContactoPersonal.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            gpContactoPersonal.Location = new Point(12, 212);
            gpContactoPersonal.Margin = new Padding(4, 3, 4, 3);
            gpContactoPersonal.Name = "gpContactoPersonal";
            gpContactoPersonal.Padding = new Padding(4, 3, 4, 3);
            gpContactoPersonal.Size = new Size(790, 107);
            gpContactoPersonal.TabIndex = 14;
            gpContactoPersonal.TabStop = false;
            gpContactoPersonal.Text = "Contacto (Personal)";
            // 
            // chckbCorreoPersonal
            // 
            chckbCorreoPersonal.AutoSize = true;
            chckbCorreoPersonal.Location = new Point(468, 70);
            chckbCorreoPersonal.Margin = new Padding(4, 3, 4, 3);
            chckbCorreoPersonal.Name = "chckbCorreoPersonal";
            chckbCorreoPersonal.Size = new Size(132, 19);
            chckbCorreoPersonal.TabIndex = 44;
            chckbCorreoPersonal.Text = "Correo Preferido";
            chckbCorreoPersonal.UseVisualStyleBackColor = true;
            chckbCorreoPersonal.CheckedChanged += ChckbCorreo_CheckedChanged;
            // 
            // mskdtxtLADATel
            // 
            mskdtxtLADATel.Location = new Point(65, 30);
            mskdtxtLADATel.Margin = new Padding(4, 3, 4, 3);
            mskdtxtLADATel.Name = "mskdtxtLADATel";
            mskdtxtLADATel.Size = new Size(75, 21);
            mskdtxtLADATel.TabIndex = 49;
            // 
            // mskdTelFijo
            // 
            mskdTelFijo.Location = new Point(629, 28);
            mskdTelFijo.Margin = new Padding(4, 3, 4, 3);
            mskdTelFijo.Mask = "0000000000";
            mskdTelFijo.Name = "mskdTelFijo";
            mskdTelFijo.Size = new Size(145, 21);
            mskdTelFijo.TabIndex = 1;
            mskdTelFijo.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // mskdTelMovil
            // 
            mskdTelMovil.Location = new Point(316, 30);
            mskdTelMovil.Margin = new Padding(4, 3, 4, 3);
            mskdTelMovil.Mask = "0000000000";
            mskdTelMovil.Name = "mskdTelMovil";
            mskdTelMovil.Size = new Size(145, 21);
            mskdTelMovil.TabIndex = 3;
            mskdTelMovil.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // lblLADA
            // 
            lblLADA.AutoSize = true;
            lblLADA.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblLADA.Location = new Point(8, 33);
            lblLADA.Margin = new Padding(4, 0, 4, 0);
            lblLADA.Name = "lblLADA";
            lblLADA.Size = new Size(49, 18);
            lblLADA.TabIndex = 48;
            lblLADA.Text = "LADA:";
            // 
            // lblTelefonoMovilPersonal
            // 
            lblTelefonoMovilPersonal.AutoSize = true;
            lblTelefonoMovilPersonal.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblTelefonoMovilPersonal.Location = new Point(199, 29);
            lblTelefonoMovilPersonal.Margin = new Padding(4, 0, 4, 0);
            lblTelefonoMovilPersonal.Name = "lblTelefonoMovilPersonal";
            lblTelefonoMovilPersonal.Size = new Size(109, 18);
            lblTelefonoMovilPersonal.TabIndex = 43;
            lblTelefonoMovilPersonal.Text = "Teléfono Móvil:";
            // 
            // lblTelefonoFijoPersonal
            // 
            lblTelefonoFijoPersonal.AutoSize = true;
            lblTelefonoFijoPersonal.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblTelefonoFijoPersonal.Location = new Point(523, 31);
            lblTelefonoFijoPersonal.Margin = new Padding(4, 0, 4, 0);
            lblTelefonoFijoPersonal.Name = "lblTelefonoFijoPersonal";
            lblTelefonoFijoPersonal.Size = new Size(98, 18);
            lblTelefonoFijoPersonal.TabIndex = 41;
            lblTelefonoFijoPersonal.Text = "Teléfono Fijo:";
            // 
            // txtCorreoElectronicoPersonal
            // 
            txtCorreoElectronicoPersonal.Location = new Point(69, 70);
            txtCorreoElectronicoPersonal.Margin = new Padding(4, 3, 4, 3);
            txtCorreoElectronicoPersonal.Name = "txtCorreoElectronicoPersonal";
            txtCorreoElectronicoPersonal.Size = new Size(391, 21);
            txtCorreoElectronicoPersonal.TabIndex = 0;
            // 
            // lblEmailPersonal
            // 
            lblEmailPersonal.AutoSize = true;
            lblEmailPersonal.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblEmailPersonal.Location = new Point(13, 71);
            lblEmailPersonal.Margin = new Padding(4, 0, 4, 0);
            lblEmailPersonal.Name = "lblEmailPersonal";
            lblEmailPersonal.Size = new Size(49, 18);
            lblEmailPersonal.TabIndex = 39;
            lblEmailPersonal.Text = "Email:";
            // 
            // gbDatosDomiciliarios
            // 
            gbDatosDomiciliarios.Controls.Add(txtDireccionCompleta);
            gbDatosDomiciliarios.Controls.Add(lblDireccionCompleta);
            gbDatosDomiciliarios.Controls.Add(lblDepartamento);
            gbDatosDomiciliarios.Controls.Add(txtDepartamento);
            gbDatosDomiciliarios.Controls.Add(lblCiudad);
            gbDatosDomiciliarios.Controls.Add(txtCiudad);
            gbDatosDomiciliarios.Controls.Add(txtColonia);
            gbDatosDomiciliarios.Controls.Add(txtMunicipio);
            gbDatosDomiciliarios.Controls.Add(txtEstado);
            gbDatosDomiciliarios.Controls.Add(txtCP);
            gbDatosDomiciliarios.Controls.Add(lblEstado);
            gbDatosDomiciliarios.Controls.Add(mskdtxtNoInterior);
            gbDatosDomiciliarios.Controls.Add(mskdtxtNoExterior);
            gbDatosDomiciliarios.Controls.Add(lblReferencias);
            gbDatosDomiciliarios.Controls.Add(txtReferencias);
            gbDatosDomiciliarios.Controls.Add(lblColonia);
            gbDatosDomiciliarios.Controls.Add(lblCP);
            gbDatosDomiciliarios.Controls.Add(lblNoInterior);
            gbDatosDomiciliarios.Controls.Add(lblMunicipio);
            gbDatosDomiciliarios.Controls.Add(lblNoExterior);
            gbDatosDomiciliarios.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            gbDatosDomiciliarios.Location = new Point(12, 13);
            gbDatosDomiciliarios.Margin = new Padding(4, 3, 4, 3);
            gbDatosDomiciliarios.Name = "gbDatosDomiciliarios";
            gbDatosDomiciliarios.Padding = new Padding(4, 3, 4, 3);
            gbDatosDomiciliarios.Size = new Size(790, 185);
            gbDatosDomiciliarios.TabIndex = 0;
            gbDatosDomiciliarios.TabStop = false;
            gbDatosDomiciliarios.Text = "Datos Domiciliarios";
            // 
            // txtDireccionCompleta
            // 
            txtDireccionCompleta.Location = new Point(158, 146);
            txtDireccionCompleta.Name = "txtDireccionCompleta";
            txtDireccionCompleta.Size = new Size(616, 21);
            txtDireccionCompleta.TabIndex = 73;
            // 
            // lblDireccionCompleta
            // 
            lblDireccionCompleta.AutoSize = true;
            lblDireccionCompleta.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblDireccionCompleta.Location = new Point(8, 147);
            lblDireccionCompleta.Margin = new Padding(4, 0, 4, 0);
            lblDireccionCompleta.Name = "lblDireccionCompleta";
            lblDireccionCompleta.Size = new Size(143, 18);
            lblDireccionCompleta.TabIndex = 72;
            lblDireccionCompleta.Text = "Dirección Completa:";
            // 
            // lblDepartamento
            // 
            lblDepartamento.AutoSize = true;
            lblDepartamento.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblDepartamento.Location = new Point(495, 85);
            lblDepartamento.Margin = new Padding(4, 0, 4, 0);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(102, 18);
            lblDepartamento.TabIndex = 68;
            lblDepartamento.Text = "Departamento";
            // 
            // txtDepartamento
            // 
            txtDepartamento.Location = new Point(495, 104);
            txtDepartamento.Margin = new Padding(4, 3, 4, 3);
            txtDepartamento.Name = "txtDepartamento";
            txtDepartamento.Size = new Size(137, 21);
            txtDepartamento.TabIndex = 67;
            // 
            // lblCiudad
            // 
            lblCiudad.AutoSize = true;
            lblCiudad.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblCiudad.Location = new Point(265, 26);
            lblCiudad.Margin = new Padding(4, 0, 4, 0);
            lblCiudad.Name = "lblCiudad";
            lblCiudad.Size = new Size(129, 18);
            lblCiudad.TabIndex = 66;
            lblCiudad.Text = "Ciudad / Localidad";
            // 
            // txtCiudad
            // 
            txtCiudad.Location = new Point(265, 47);
            txtCiudad.Margin = new Padding(4, 3, 4, 3);
            txtCiudad.Name = "txtCiudad";
            txtCiudad.Size = new Size(235, 21);
            txtCiudad.TabIndex = 65;
            // 
            // txtColonia
            // 
            txtColonia.Location = new Point(8, 104);
            txtColonia.Margin = new Padding(4, 3, 4, 3);
            txtColonia.Name = "txtColonia";
            txtColonia.Size = new Size(249, 21);
            txtColonia.TabIndex = 56;
            // 
            // txtMunicipio
            // 
            txtMunicipio.Location = new Point(521, 47);
            txtMunicipio.Margin = new Padding(4, 3, 4, 3);
            txtMunicipio.Name = "txtMunicipio";
            txtMunicipio.Size = new Size(253, 21);
            txtMunicipio.TabIndex = 55;
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(86, 47);
            txtEstado.Margin = new Padding(4, 3, 4, 3);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(171, 21);
            txtEstado.TabIndex = 54;
            // 
            // txtCP
            // 
            txtCP.Location = new Point(8, 47);
            txtCP.Margin = new Padding(4, 3, 4, 3);
            txtCP.Name = "txtCP";
            txtCP.Size = new Size(69, 21);
            txtCP.TabIndex = 53;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblEstado.Location = new Point(86, 26);
            lblEstado.Margin = new Padding(4, 0, 4, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(55, 18);
            lblEstado.TabIndex = 48;
            lblEstado.Text = "Estado";
            // 
            // mskdtxtNoInterior
            // 
            mskdtxtNoInterior.Location = new Point(373, 104);
            mskdtxtNoInterior.Margin = new Padding(4, 3, 4, 3);
            mskdtxtNoInterior.Mask = "00000";
            mskdtxtNoInterior.Name = "mskdtxtNoInterior";
            mskdtxtNoInterior.Size = new Size(110, 21);
            mskdtxtNoInterior.TabIndex = 43;
            // 
            // mskdtxtNoExterior
            // 
            mskdtxtNoExterior.Location = new Point(265, 104);
            mskdtxtNoExterior.Margin = new Padding(4, 3, 4, 3);
            mskdtxtNoExterior.Mask = "00000";
            mskdtxtNoExterior.Name = "mskdtxtNoExterior";
            mskdtxtNoExterior.Size = new Size(100, 21);
            mskdtxtNoExterior.TabIndex = 42;
            // 
            // lblReferencias
            // 
            lblReferencias.AutoSize = true;
            lblReferencias.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblReferencias.Location = new Point(640, 83);
            lblReferencias.Margin = new Padding(4, 0, 4, 0);
            lblReferencias.Name = "lblReferencias";
            lblReferencias.Size = new Size(87, 18);
            lblReferencias.TabIndex = 41;
            lblReferencias.Text = "Referencias";
            // 
            // txtReferencias
            // 
            txtReferencias.Location = new Point(640, 104);
            txtReferencias.Margin = new Padding(4, 3, 4, 3);
            txtReferencias.Name = "txtReferencias";
            txtReferencias.Size = new Size(134, 21);
            txtReferencias.TabIndex = 6;
            // 
            // lblColonia
            // 
            lblColonia.AutoSize = true;
            lblColonia.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblColonia.Location = new Point(8, 83);
            lblColonia.Margin = new Padding(4, 0, 4, 0);
            lblColonia.Name = "lblColonia";
            lblColonia.Size = new Size(59, 18);
            lblColonia.TabIndex = 25;
            lblColonia.Text = "Colonia";
            // 
            // lblCP
            // 
            lblCP.AutoSize = true;
            lblCP.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblCP.Location = new Point(8, 26);
            lblCP.Margin = new Padding(4, 0, 4, 0);
            lblCP.Name = "lblCP";
            lblCP.Size = new Size(37, 18);
            lblCP.TabIndex = 22;
            lblCP.Text = "C.P.";
            // 
            // lblNoInterior
            // 
            lblNoInterior.AutoSize = true;
            lblNoInterior.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblNoInterior.Location = new Point(373, 83);
            lblNoInterior.Margin = new Padding(4, 0, 4, 0);
            lblNoInterior.Name = "lblNoInterior";
            lblNoInterior.Size = new Size(65, 18);
            lblNoInterior.TabIndex = 30;
            lblNoInterior.Text = "# Interior";
            // 
            // lblMunicipio
            // 
            lblMunicipio.AutoSize = true;
            lblMunicipio.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblMunicipio.Location = new Point(521, 26);
            lblMunicipio.Margin = new Padding(4, 0, 4, 0);
            lblMunicipio.Name = "lblMunicipio";
            lblMunicipio.Size = new Size(133, 18);
            lblMunicipio.TabIndex = 31;
            lblMunicipio.Text = "Municipio / Alcaldía";
            // 
            // lblNoExterior
            // 
            lblNoExterior.AutoSize = true;
            lblNoExterior.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Italic);
            lblNoExterior.Location = new Point(265, 85);
            lblNoExterior.Margin = new Padding(4, 0, 4, 0);
            lblNoExterior.Name = "lblNoExterior";
            lblNoExterior.Size = new Size(71, 18);
            lblNoExterior.TabIndex = 28;
            lblNoExterior.Text = "# Exterior";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsFiltrar, tsConsultarNuevosBD });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1575, 25);
            toolStrip1.TabIndex = 42;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsFiltrar
            // 
            tsFiltrar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsFiltrar.DropDownItems.AddRange(new ToolStripItem[] { tsOrdenarAlfabeticamente, tsOrdenarPorID, ordenarPorFechaDeIngresoToolStripMenuItem, tsMostrarPersonal, tsSinIngresoDiario });
            tsFiltrar.Image = (Image)resources.GetObject("tsFiltrar.Image");
            tsFiltrar.ImageTransparentColor = Color.Magenta;
            tsFiltrar.Name = "tsFiltrar";
            tsFiltrar.Size = new Size(50, 22);
            tsFiltrar.Text = "Filtrar";
            // 
            // tsOrdenarAlfabeticamente
            // 
            tsOrdenarAlfabeticamente.DropDownItems.AddRange(new ToolStripItem[] { tsAscendente, tsDescendente });
            tsOrdenarAlfabeticamente.Name = "tsOrdenarAlfabeticamente";
            tsOrdenarAlfabeticamente.Size = new Size(230, 22);
            tsOrdenarAlfabeticamente.Text = "Ordenar Alfabéticamente";
            // 
            // tsAscendente
            // 
            tsAscendente.Name = "tsAscendente";
            tsAscendente.Size = new Size(179, 22);
            tsAscendente.Text = "Ascendente (A - Z)";
            tsAscendente.Click += tsAscendente_Click;
            // 
            // tsDescendente
            // 
            tsDescendente.Name = "tsDescendente";
            tsDescendente.Size = new Size(179, 22);
            tsDescendente.Text = "Descendente (Z - A)";
            tsDescendente.Click += tsDescendente_Click;
            // 
            // tsOrdenarPorID
            // 
            tsOrdenarPorID.DropDownItems.AddRange(new ToolStripItem[] { tsMenorAMayor, tsMayorAMenor });
            tsOrdenarPorID.Name = "tsOrdenarPorID";
            tsOrdenarPorID.Size = new Size(230, 22);
            tsOrdenarPorID.Text = "Ordenar Por ID";
            // 
            // tsMenorAMayor
            // 
            tsMenorAMayor.Name = "tsMenorAMayor";
            tsMenorAMayor.Size = new Size(209, 22);
            tsMenorAMayor.Text = "Menor a Mayor (1 - MAX)";
            tsMenorAMayor.Click += tsMenorAMayor_Click;
            // 
            // tsMayorAMenor
            // 
            tsMayorAMenor.Name = "tsMayorAMenor";
            tsMayorAMenor.Size = new Size(209, 22);
            tsMayorAMenor.Text = "Mayor a Menor (MAX - 1)";
            tsMayorAMenor.Click += tsMayorAMenor_Click;
            // 
            // ordenarPorFechaDeIngresoToolStripMenuItem
            // 
            ordenarPorFechaDeIngresoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsMasAntiguos, tsMasRecientes });
            ordenarPorFechaDeIngresoToolStripMenuItem.Name = "ordenarPorFechaDeIngresoToolStripMenuItem";
            ordenarPorFechaDeIngresoToolStripMenuItem.Size = new Size(230, 22);
            ordenarPorFechaDeIngresoToolStripMenuItem.Text = "Ordenar por Fecha de Ingreso";
            // 
            // tsMasAntiguos
            // 
            tsMasAntiguos.Name = "tsMasAntiguos";
            tsMasAntiguos.Size = new Size(146, 22);
            tsMasAntiguos.Text = "Más antigüos";
            tsMasAntiguos.Click += tsMasAntiguos_Click;
            // 
            // tsMasRecientes
            // 
            tsMasRecientes.Name = "tsMasRecientes";
            tsMasRecientes.Size = new Size(146, 22);
            tsMasRecientes.Text = "Más recientes";
            tsMasRecientes.Click += tsMasRecientes_Click;
            // 
            // tsMostrarPersonal
            // 
            tsMostrarPersonal.DropDownItems.AddRange(new ToolStripItem[] { tsMostrarConBaja, tsMostrarSinBaja, tsMostrarAmbos });
            tsMostrarPersonal.Name = "tsMostrarPersonal";
            tsMostrarPersonal.Size = new Size(230, 22);
            tsMostrarPersonal.Text = "Mostrar Personal...";
            // 
            // tsMostrarConBaja
            // 
            tsMostrarConBaja.Name = "tsMostrarConBaja";
            tsMostrarConBaja.Size = new Size(121, 22);
            tsMostrarConBaja.Text = "Con Baja";
            tsMostrarConBaja.Click += tsMostrarConBaja_Click;
            // 
            // tsMostrarSinBaja
            // 
            tsMostrarSinBaja.Name = "tsMostrarSinBaja";
            tsMostrarSinBaja.Size = new Size(121, 22);
            tsMostrarSinBaja.Text = "Sin Baja";
            tsMostrarSinBaja.Click += tsMostrarSinBaja_Click;
            // 
            // tsMostrarAmbos
            // 
            tsMostrarAmbos.Name = "tsMostrarAmbos";
            tsMostrarAmbos.Size = new Size(121, 22);
            tsMostrarAmbos.Text = "Ambos";
            tsMostrarAmbos.Click += tsMostrarAmbos_Click;
            // 
            // tsSinIngresoDiario
            // 
            tsSinIngresoDiario.CheckOnClick = true;
            tsSinIngresoDiario.Name = "tsSinIngresoDiario";
            tsSinIngresoDiario.Size = new Size(230, 22);
            tsSinIngresoDiario.Text = "Sin ingreso diario normal";
            tsSinIngresoDiario.Click += tsSinIngresoDiario_Click;
            // 
            // tsConsultarNuevosBD
            // 
            tsConsultarNuevosBD.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsConsultarNuevosBD.Image = (Image)resources.GetObject("tsConsultarNuevosBD.Image");
            tsConsultarNuevosBD.ImageTransparentColor = Color.Magenta;
            tsConsultarNuevosBD.Name = "tsConsultarNuevosBD";
            tsConsultarNuevosBD.Size = new Size(164, 22);
            tsConsultarNuevosBD.Text = "Consultar nuevos empleados";
            tsConsultarNuevosBD.ToolTipText = "Consultar empleados pendientes de incorporar desde BD.";
            tsConsultarNuevosBD.Click += tsConsultarNuevosBD_Click;
            // 
            // btnAgregarEmpleado
            // 
            btnAgregarEmpleado.Location = new Point(1436, 28);
            btnAgregarEmpleado.Margin = new Padding(4, 3, 4, 3);
            btnAgregarEmpleado.Name = "btnAgregarEmpleado";
            btnAgregarEmpleado.Size = new Size(121, 35);
            btnAgregarEmpleado.TabIndex = 57;
            btnAgregarEmpleado.TabStop = false;
            btnAgregarEmpleado.Text = "Agregar Empleado";
            btnAgregarEmpleado.UseVisualStyleBackColor = true;
            btnAgregarEmpleado.Click += btnAgregarEmpleado_Click;
            // 
            // btnBuscarEnDGV
            // 
            btnBuscarEnDGV.BackgroundImage = (Image)resources.GetObject("btnBuscarEnDGV.BackgroundImage");
            btnBuscarEnDGV.BackgroundImageLayout = ImageLayout.Stretch;
            btnBuscarEnDGV.Location = new Point(358, 28);
            btnBuscarEnDGV.Margin = new Padding(4, 3, 4, 3);
            btnBuscarEnDGV.Name = "btnBuscarEnDGV";
            btnBuscarEnDGV.Size = new Size(36, 32);
            btnBuscarEnDGV.TabIndex = 2;
            btnBuscarEnDGV.TabStop = false;
            btnBuscarEnDGV.UseVisualStyleBackColor = true;
            btnBuscarEnDGV.Click += btnBuscarEnDGV_Click;
            // 
            // dtpFechaIngreso
            // 
            dtpFechaIngreso.CustomFormat = "dd/MM/yyyy";
            dtpFechaIngreso.Format = DateTimePickerFormat.Custom;
            dtpFechaIngreso.Location = new Point(1163, 79);
            dtpFechaIngreso.Margin = new Padding(4, 3, 4, 3);
            dtpFechaIngreso.Name = "dtpFechaIngreso";
            dtpFechaIngreso.Size = new Size(112, 23);
            dtpFechaIngreso.TabIndex = 61;
            dtpFechaIngreso.TabStop = false;
            // 
            // dtpFechaBaja
            // 
            dtpFechaBaja.Checked = false;
            dtpFechaBaja.CustomFormat = "dd/MM/yyyy";
            dtpFechaBaja.Format = DateTimePickerFormat.Custom;
            dtpFechaBaja.Location = new Point(1425, 79);
            dtpFechaBaja.Margin = new Padding(4, 3, 4, 3);
            dtpFechaBaja.Name = "dtpFechaBaja";
            dtpFechaBaja.Size = new Size(112, 23);
            dtpFechaBaja.TabIndex = 62;
            dtpFechaBaja.TabStop = false;
            // 
            // FormEDICIONCENTRALPERSONAL
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1575, 669);
            Controls.Add(dtpFechaBaja);
            Controls.Add(dtpFechaIngreso);
            Controls.Add(btnBuscarEnDGV);
            Controls.Add(btnAgregarEmpleado);
            Controls.Add(toolStrip1);
            Controls.Add(lblFechaBaja);
            Controls.Add(gbIngresos);
            Controls.Add(gbDatosPersonales);
            Controls.Add(labelFechaIngreso);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscarPersonal);
            Controls.Add(panelCFDICompleto);
            Controls.Add(dgvEditPersonal);
            Controls.Add(txtIDActual);
            Controls.Add(lblIDAsignado);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "FormEDICIONCENTRALPERSONAL";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edición de Personal";
            FormClosing += FormEDICIONCENTRALPERSONAL_FormClosing;
            Load += FormEDICIONCENTRALPERSONAL_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEditPersonal).EndInit();
            gbDatosPersonales.ResumeLayout(false);
            gbDatosPersonales.PerformLayout();
            gbIngresos.ResumeLayout(false);
            gbIngresos.PerformLayout();
            cmsAntiguedad.ResumeLayout(false);
            panelCFDICompleto.ResumeLayout(false);
            gbContactoEmpresa.ResumeLayout(false);
            gbContactoEmpresa.PerformLayout();
            gbFiscales.ResumeLayout(false);
            gbFiscales.PerformLayout();
            panel1.ResumeLayout(false);
            gpContactoPersonal.ResumeLayout(false);
            gpContactoPersonal.PerformLayout();
            gbDatosDomiciliarios.ResumeLayout(false);
            gbDatosDomiciliarios.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.DataGridView dgvEditPersonal;
        private System.Windows.Forms.TextBox txtBuscarPersonal;
        private System.Windows.Forms.GroupBox gbDatosPersonales;
        private System.Windows.Forms.Label lblFechaBaja;
        private System.Windows.Forms.Label labelFechaIngreso;
        private System.Windows.Forms.TextBox txtApellidoMaterno;
        private System.Windows.Forms.TextBox txtApellidoPaterno;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellidoMaterno;
        private System.Windows.Forms.Label lblApellidoPaterno;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.Label lblCURP;
        private System.Windows.Forms.TextBox txtIDActual;
        private System.Windows.Forms.Label lblIDAsignado;
        private System.Windows.Forms.GroupBox gbIngresos;
        private System.Windows.Forms.Label lblImpuestoMensualISR;
        private System.Windows.Forms.Label lblSalarioDiarioIntegrado;
        private System.Windows.Forms.Label lblOtrosDiariosFijos;
        private System.Windows.Forms.Label lblViaticosDiarios;
        private System.Windows.Forms.Label lblIngresoDiarioNormal;
        private System.Windows.Forms.Button btnModificarRegistro;
        private System.Windows.Forms.Panel panelCFDICompleto;
        private System.Windows.Forms.GroupBox gpContactoPersonal;
        private System.Windows.Forms.Label lblTelefonoMovilPersonal;
        private System.Windows.Forms.Label lblTelefonoFijoPersonal;
        private System.Windows.Forms.TextBox txtCorreoElectronicoPersonal;
        private System.Windows.Forms.Label lblEmailPersonal;
        private System.Windows.Forms.GroupBox gbDatosDomiciliarios;
        private System.Windows.Forms.Label lblMunicipio;
        private System.Windows.Forms.Label lblNoInterior;
        private System.Windows.Forms.Label lblNoExterior;
        private System.Windows.Forms.Label lblColonia;
        private System.Windows.Forms.Label lblCP;
        private System.Windows.Forms.Label lblUltimaModDePersonal;
        private System.Windows.Forms.Label lblFechaUltimaMod;
        private System.Windows.Forms.GroupBox gbFiscales;
        private System.Windows.Forms.TextBox txtRegimen;
        private System.Windows.Forms.Label lblRegimen;
        private System.Windows.Forms.TextBox txtActividadEcon;
        private System.Windows.Forms.Label lblActividadEconomica;
        private System.Windows.Forms.Button btnGuardarCambios;
        private System.Windows.Forms.Button btnCancelarCambios;
        private System.Windows.Forms.Button btnMostrarCFDI;
        private System.Windows.Forms.GroupBox gbContactoEmpresa;
        private System.Windows.Forms.TextBox txtExt;
        private System.Windows.Forms.Label lblExtensionEmpresa;
        private System.Windows.Forms.TextBox txtTelEmpr;
        private System.Windows.Forms.Label lblTelefonoEmpresa;
        private System.Windows.Forms.TextBox txtEmailEmpresa;
        private System.Windows.Forms.Label lblEmailEmpresa;
        private System.Windows.Forms.Label lblLADA;
        private System.Windows.Forms.Label lblBanamex;
        private System.Windows.Forms.Label lblRFC;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton tsFiltrar;
        private System.Windows.Forms.ToolStripMenuItem tsOrdenarAlfabeticamente;
        private System.Windows.Forms.ToolStripMenuItem tsOrdenarPorID;
        private System.Windows.Forms.ToolStripMenuItem tsMostrarPersonal;
        private System.Windows.Forms.ToolStripMenuItem tsAscendente;
        private System.Windows.Forms.ToolStripMenuItem tsDescendente;
        private System.Windows.Forms.ToolStripMenuItem tsMenorAMayor;
        private System.Windows.Forms.ToolStripMenuItem tsMayorAMenor;
        private System.Windows.Forms.ToolStripMenuItem tsMostrarConBaja;
        private System.Windows.Forms.ToolStripMenuItem tsMostrarSinBaja;
        private System.Windows.Forms.ToolStripMenuItem tsMostrarAmbos;
        private System.Windows.Forms.Button btnAgregarEmpleado;
        private System.Windows.Forms.Button btnBuscarEnDGV;
        private System.Windows.Forms.DateTimePicker dtpFechaIngreso;
        private System.Windows.Forms.DateTimePicker dtpFechaBaja;
        private System.Windows.Forms.MaskedTextBox mskdBANAMEX;
        private System.Windows.Forms.MaskedTextBox mskdCURP;
        private System.Windows.Forms.MaskedTextBox mskdRFC;
        private System.Windows.Forms.MaskedTextBox mskdTelFijo;
        private System.Windows.Forms.MaskedTextBox mskdTelMovil;
        private System.Windows.Forms.MaskedTextBox mskdtxtLADATel;
        private System.Windows.Forms.CheckBox chckbCorreoEmpresa;
        private System.Windows.Forms.CheckBox chckbCorreoPersonal;
        private System.Windows.Forms.MaskedTextBox mskdtxtNoInterior;
        private System.Windows.Forms.MaskedTextBox mskdtxtNoExterior;
        private System.Windows.Forms.TextBox txtOtrosDiarios;
        private System.Windows.Forms.TextBox txtISRMensual;
        private System.Windows.Forms.TextBox txtViaticosDiarios;
        private System.Windows.Forms.TextBox txtSalarioDiarioIntegrado;
        private System.Windows.Forms.TextBox txtIngresoDiarioNormal;
        private System.Windows.Forms.Button btnDarDeBajaEmpleado;
        private System.Windows.Forms.MaskedTextBox mskdNSS;
        private System.Windows.Forms.Label lblNSS;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtColonia;
        private System.Windows.Forms.TextBox txtMunicipio;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.TextBox txtCP;
        private DataGridViewTextBoxColumn IdArchivo;
        private DataGridViewTextBoxColumn NumeroEmpleado;
        private DataGridViewTextBoxColumn NombreEmpleado;
        private DataGridViewTextBoxColumn RFCEmpleado;
        private DataGridViewTextBoxColumn CURPEmpleado;
        private DataGridViewTextBoxColumn IMSSEmpleado;
        private ToolStripMenuItem ordenarPorFechaDeIngresoToolStripMenuItem;
        private ToolStripMenuItem tsMasAntiguos;
        private ToolStripMenuItem tsMasRecientes;
        private Label lblAntiguedad;
        private Label lblAntiguedadDelEmpleado;
        private Button btnReingresoEmpleado;
        private Label lblCiudad;
        private TextBox txtCiudad;
        private Label lblReferencias;
        private TextBox txtReferencias;
        private Label lblDepartamento;
        private TextBox txtDepartamento;
        private Label label2;
        private TextBox txtRiesgoIMSS;
        private Label label1;
        private TextBox txtPuesto;
        private Label lblPuesto;
        private TextBox txtDireccionCompleta;
        private Label lblDireccionCompleta;
        private ToolStripButton tsConsultarNuevosBD;
        private ContextMenuStrip cmsAntiguedad;
        private ToolStripMenuItem tsConsultarAntiguedad;
        private ToolStripSeparator tssAntiguedad;
        private ToolStripMenuItem tsAjustarAntiguedad;
        private LinkLabel linklblSAT;
        private ToolStripMenuItem tsSinIngresoDiario;
        private Panel panel1;
    }
}