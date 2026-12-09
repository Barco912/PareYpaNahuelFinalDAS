namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmEmpleados
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            split = new System.Windows.Forms.SplitContainer();
            dgvEmpleados = new System.Windows.Forms.DataGridView();
            pnlTop = new System.Windows.Forms.Panel();
            lblTitulo = new System.Windows.Forms.Label();
            lblBuscar = new System.Windows.Forms.Label();
            txtBuscar = new System.Windows.Forms.TextBox();
            lblFiltroArea = new System.Windows.Forms.Label();
            cmbFiltroArea = new System.Windows.Forms.ComboBox();
            chkSoloActivos = new System.Windows.Forms.CheckBox();
            splitAbajo = new System.Windows.Forms.SplitContainer();
            lblDatosTit = new System.Windows.Forms.Label();
            lblLegajo = new System.Windows.Forms.Label();
            txtLegajo = new System.Windows.Forms.TextBox();
            lblDocumento = new System.Windows.Forms.Label();
            txtDocumento = new System.Windows.Forms.TextBox();
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblApellido = new System.Windows.Forms.Label();
            txtApellido = new System.Windows.Forms.TextBox();
            lblEmail = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            lblIngreso = new System.Windows.Forms.Label();
            dtpIngreso = new System.Windows.Forms.DateTimePicker();
            lblArea = new System.Windows.Forms.Label();
            cmbArea = new System.Windows.Forms.ComboBox();
            lblRol = new System.Windows.Forms.Label();
            cmbRol = new System.Windows.Forms.ComboBox();
            lblSueldoBase = new System.Windows.Forms.Label();
            txtSueldoBase = new System.Windows.Forms.TextBox();
            lblAutoRol = new System.Windows.Forms.Label();
            chkActivo = new System.Windows.Forms.CheckBox();
            btnNuevo = new System.Windows.Forms.Button();
            btnGuardar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            clbConceptos = new System.Windows.Forms.CheckedListBox();
            pnlBtnCon = new System.Windows.Forms.Panel();
            btnGuardarConceptos = new System.Windows.Forms.Button();
            lblGlobales = new System.Windows.Forms.Label();
            lblConTit = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitAbajo).BeginInit();
            splitAbajo.Panel1.SuspendLayout();
            splitAbajo.Panel2.SuspendLayout();
            splitAbajo.SuspendLayout();
            pnlBtnCon.SuspendLayout();
            SuspendLayout();
            // 
            // split
            // 
            split.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            split.Dock = System.Windows.Forms.DockStyle.Fill;
            split.Location = new System.Drawing.Point(16, 16);
            split.Name = "split";
            split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            split.Panel1.BackColor = System.Drawing.Color.White;
            split.Panel1.Controls.Add(dgvEmpleados);
            split.Panel1.Controls.Add(pnlTop);
            split.Panel1.Padding = new System.Windows.Forms.Padding(14);
            // 
            // split.Panel2
            // 
            split.Panel2.BackColor = System.Drawing.Color.White;
            split.Panel2.Controls.Add(splitAbajo);
            split.Panel2.Padding = new System.Windows.Forms.Padding(14);
            split.Size = new System.Drawing.Size(1132, 669);
            split.SplitterDistance = 308;
            split.SplitterWidth = 8;
            split.TabIndex = 0;
            // 
            // dgvEmpleados
            // 
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.AllowUserToDeleteRows = false;
            dgvEmpleados.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(250, 252, 250);
            dgvEmpleados.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvEmpleados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpleados.BackgroundColor = System.Drawing.Color.White;
            dgvEmpleados.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvEmpleados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEmpleados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Padding = new System.Windows.Forms.Padding(6);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvEmpleados.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvEmpleados.ColumnHeadersHeight = 36;
            dgvEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 237, 222);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvEmpleados.DefaultCellStyle = cellStyle;
            dgvEmpleados.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvEmpleados.EnableHeadersVisualStyles = false;
            dgvEmpleados.Location = new System.Drawing.Point(14, 56);
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.RowHeadersVisible = false;
            dgvEmpleados.RowTemplate.Height = 30;
            dgvEmpleados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.Size = new System.Drawing.Size(1104, 238);
            dgvEmpleados.TabIndex = 1;
            dgvEmpleados.SelectionChanged += new System.EventHandler(dgvEmpleados_SelectionChanged);
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(lblBuscar);
            pnlTop.Controls.Add(txtBuscar);
            pnlTop.Controls.Add(lblFiltroArea);
            pnlTop.Controls.Add(cmbFiltroArea);
            pnlTop.Controls.Add(chkSoloActivos);
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Location = new System.Drawing.Point(14, 14);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new System.Drawing.Size(1104, 42);
            pnlTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblTitulo.Location = new System.Drawing.Point(0, 8);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(250, 23);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Administración de Empleados";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new System.Drawing.Point(280, 11);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new System.Drawing.Size(49, 17);
            lblBuscar.TabIndex = 1;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new System.Drawing.Point(332, 8);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Legajo, nombre o DNI...";
            txtBuscar.Size = new System.Drawing.Size(190, 23);
            txtBuscar.TabIndex = 2;
            txtBuscar.TextChanged += new System.EventHandler(txtBuscar_TextChanged);
            // 
            // lblFiltroArea
            // 
            lblFiltroArea.AutoSize = true;
            lblFiltroArea.Location = new System.Drawing.Point(536, 11);
            lblFiltroArea.Name = "lblFiltroArea";
            lblFiltroArea.Size = new System.Drawing.Size(39, 17);
            lblFiltroArea.TabIndex = 3;
            lblFiltroArea.Text = "Área:";
            // 
            // cmbFiltroArea
            // 
            cmbFiltroArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbFiltroArea.FormattingEnabled = true;
            cmbFiltroArea.Location = new System.Drawing.Point(576, 8);
            cmbFiltroArea.Name = "cmbFiltroArea";
            cmbFiltroArea.Size = new System.Drawing.Size(175, 25);
            cmbFiltroArea.TabIndex = 4;
            cmbFiltroArea.SelectedIndexChanged += new System.EventHandler(cmbFiltroArea_SelectedIndexChanged);
            // 
            // chkSoloActivos
            // 
            chkSoloActivos.AutoSize = true;
            chkSoloActivos.Checked = true;
            chkSoloActivos.CheckState = System.Windows.Forms.CheckState.Checked;
            chkSoloActivos.Location = new System.Drawing.Point(765, 10);
            chkSoloActivos.Name = "chkSoloActivos";
            chkSoloActivos.Size = new System.Drawing.Size(96, 21);
            chkSoloActivos.TabIndex = 5;
            chkSoloActivos.Text = "Solo activos";
            chkSoloActivos.UseVisualStyleBackColor = true;
            chkSoloActivos.CheckedChanged += new System.EventHandler(chkSoloActivos_CheckedChanged);
            // 
            // splitAbajo
            // 
            splitAbajo.Dock = System.Windows.Forms.DockStyle.Fill;
            splitAbajo.Location = new System.Drawing.Point(14, 14);
            splitAbajo.Name = "splitAbajo";
            // 
            // splitAbajo.Panel1
            // 
            splitAbajo.Panel1.AutoScroll = true;
            splitAbajo.Panel1.Controls.Add(lblDatosTit);
            splitAbajo.Panel1.Controls.Add(lblLegajo);
            splitAbajo.Panel1.Controls.Add(txtLegajo);
            splitAbajo.Panel1.Controls.Add(lblDocumento);
            splitAbajo.Panel1.Controls.Add(txtDocumento);
            splitAbajo.Panel1.Controls.Add(lblNombre);
            splitAbajo.Panel1.Controls.Add(txtNombre);
            splitAbajo.Panel1.Controls.Add(lblApellido);
            splitAbajo.Panel1.Controls.Add(txtApellido);
            splitAbajo.Panel1.Controls.Add(lblEmail);
            splitAbajo.Panel1.Controls.Add(txtEmail);
            splitAbajo.Panel1.Controls.Add(lblIngreso);
            splitAbajo.Panel1.Controls.Add(dtpIngreso);
            splitAbajo.Panel1.Controls.Add(lblArea);
            splitAbajo.Panel1.Controls.Add(cmbArea);
            splitAbajo.Panel1.Controls.Add(lblRol);
            splitAbajo.Panel1.Controls.Add(cmbRol);
            splitAbajo.Panel1.Controls.Add(lblSueldoBase);
            splitAbajo.Panel1.Controls.Add(txtSueldoBase);
            splitAbajo.Panel1.Controls.Add(lblAutoRol);
            splitAbajo.Panel1.Controls.Add(chkActivo);
            splitAbajo.Panel1.Controls.Add(btnNuevo);
            splitAbajo.Panel1.Controls.Add(btnGuardar);
            splitAbajo.Panel1.Controls.Add(btnEliminar);
            // 
            // splitAbajo.Panel2
            // 
            splitAbajo.Panel2.Controls.Add(clbConceptos);
            splitAbajo.Panel2.Controls.Add(pnlBtnCon);
            splitAbajo.Panel2.Controls.Add(lblGlobales);
            splitAbajo.Panel2.Controls.Add(lblConTit);
            splitAbajo.Panel2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            splitAbajo.Size = new System.Drawing.Size(1104, 325);
            splitAbajo.SplitterDistance = 610;
            splitAbajo.SplitterWidth = 8;
            splitAbajo.TabIndex = 0;
            // 
            // lblDatosTit
            // 
            lblDatosTit.AutoSize = true;
            lblDatosTit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblDatosTit.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblDatosTit.Location = new System.Drawing.Point(0, 2);
            lblDatosTit.Name = "lblDatosTit";
            lblDatosTit.Size = new System.Drawing.Size(204, 20);
            lblDatosTit.TabIndex = 0;
            lblDatosTit.Text = "Datos del Empleado (ABM)";
            // 
            // lblLegajo
            // 
            lblLegajo.AutoSize = true;
            lblLegajo.Location = new System.Drawing.Point(0, 37);
            lblLegajo.Name = "lblLegajo";
            lblLegajo.Size = new System.Drawing.Size(55, 17);
            lblLegajo.TabIndex = 1;
            lblLegajo.Text = "Legajo *:";
            // 
            // txtLegajo
            // 
            txtLegajo.Location = new System.Drawing.Point(95, 34);
            txtLegajo.Name = "txtLegajo";
            txtLegajo.Size = new System.Drawing.Size(130, 23);
            txtLegajo.TabIndex = 2;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new System.Drawing.Point(245, 37);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new System.Drawing.Size(87, 17);
            lblDocumento.TabIndex = 3;
            lblDocumento.Text = "Documento *:";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new System.Drawing.Point(338, 34);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new System.Drawing.Size(145, 23);
            txtDocumento.TabIndex = 4;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new System.Drawing.Point(0, 71);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(64, 17);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre *:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new System.Drawing.Point(95, 68);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(145, 23);
            txtNombre.TabIndex = 6;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new System.Drawing.Point(250, 71);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new System.Drawing.Size(66, 17);
            lblApellido.TabIndex = 7;
            lblApellido.Text = "Apellido *:";
            // 
            // txtApellido
            // 
            txtApellido.Location = new System.Drawing.Point(338, 68);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new System.Drawing.Size(145, 23);
            txtApellido.TabIndex = 8;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new System.Drawing.Point(0, 105);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(44, 17);
            lblEmail.TabIndex = 9;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new System.Drawing.Point(95, 102);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(215, 23);
            txtEmail.TabIndex = 10;
            // 
            // lblIngreso
            // 
            lblIngreso.AutoSize = true;
            lblIngreso.Location = new System.Drawing.Point(322, 105);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new System.Drawing.Size(55, 17);
            lblIngreso.TabIndex = 11;
            lblIngreso.Text = "Ingreso:";
            // 
            // dtpIngreso
            // 
            dtpIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpIngreso.Location = new System.Drawing.Point(380, 102);
            dtpIngreso.Name = "dtpIngreso";
            dtpIngreso.Size = new System.Drawing.Size(103, 23);
            dtpIngreso.TabIndex = 12;
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new System.Drawing.Point(0, 139);
            lblArea.Name = "lblArea";
            lblArea.Size = new System.Drawing.Size(48, 17);
            lblArea.TabIndex = 13;
            lblArea.Text = "Área *:";
            // 
            // cmbArea
            // 
            cmbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbArea.FormattingEnabled = true;
            cmbArea.Location = new System.Drawing.Point(95, 136);
            cmbArea.Name = "cmbArea";
            cmbArea.Size = new System.Drawing.Size(175, 25);
            cmbArea.TabIndex = 14;
            cmbArea.SelectedIndexChanged += new System.EventHandler(cmbArea_SelectedIndexChanged);
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new System.Drawing.Point(282, 139);
            lblRol.Name = "lblRol";
            lblRol.Size = new System.Drawing.Size(42, 17);
            lblRol.TabIndex = 15;
            lblRol.Text = "Rol *:";
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new System.Drawing.Point(328, 136);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new System.Drawing.Size(185, 25);
            cmbRol.TabIndex = 16;
            cmbRol.SelectedIndexChanged += new System.EventHandler(cmbRol_SelectedIndexChanged);
            // 
            // lblSueldoBase
            // 
            lblSueldoBase.AutoSize = true;
            lblSueldoBase.Location = new System.Drawing.Point(0, 173);
            lblSueldoBase.Name = "lblSueldoBase";
            lblSueldoBase.Size = new System.Drawing.Size(81, 17);
            lblSueldoBase.TabIndex = 17;
            lblSueldoBase.Text = "Sueldo Base:";
            // 
            // txtSueldoBase
            // 
            txtSueldoBase.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            txtSueldoBase.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            txtSueldoBase.Location = new System.Drawing.Point(95, 170);
            txtSueldoBase.Name = "txtSueldoBase";
            txtSueldoBase.ReadOnly = true;
            txtSueldoBase.Size = new System.Drawing.Size(175, 24);
            txtSueldoBase.TabIndex = 18;
            // 
            // lblAutoRol
            // 
            lblAutoRol.AutoSize = true;
            lblAutoRol.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblAutoRol.Location = new System.Drawing.Point(276, 174);
            lblAutoRol.Name = "lblAutoRol";
            lblAutoRol.Size = new System.Drawing.Size(173, 17);
            lblAutoRol.TabIndex = 19;
            lblAutoRol.Text = "(Automático según el rol)";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            chkActivo.Location = new System.Drawing.Point(455, 173);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new System.Drawing.Size(64, 21);
            chkActivo.TabIndex = 20;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnNuevo.ForeColor = System.Drawing.Color.White;
            btnNuevo.Location = new System.Drawing.Point(0, 210);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new System.Drawing.Size(95, 34);
            btnNuevo.TabIndex = 21;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += new System.EventHandler(btnNuevo_Click);
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.Location = new System.Drawing.Point(103, 210);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(155, 34);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "Guardar Empleado";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += new System.EventHandler(btnGuardar_Click);
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.Location = new System.Drawing.Point(266, 210);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(135, 34);
            btnEliminar.TabIndex = 23;
            btnEliminar.Text = "Baja / Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += new System.EventHandler(btnEliminar_Click);
            // 
            // clbConceptos
            // 
            clbConceptos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            clbConceptos.CheckOnClick = true;
            clbConceptos.Dock = System.Windows.Forms.DockStyle.Fill;
            clbConceptos.FormattingEnabled = true;
            clbConceptos.Location = new System.Drawing.Point(10, 62);
            clbConceptos.Name = "clbConceptos";
            clbConceptos.Size = new System.Drawing.Size(476, 221);
            clbConceptos.TabIndex = 3;
            // 
            // pnlBtnCon
            // 
            pnlBtnCon.Controls.Add(btnGuardarConceptos);
            pnlBtnCon.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlBtnCon.Location = new System.Drawing.Point(10, 283);
            pnlBtnCon.Name = "pnlBtnCon";
            pnlBtnCon.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            pnlBtnCon.Size = new System.Drawing.Size(476, 42);
            pnlBtnCon.TabIndex = 2;
            // 
            // btnGuardarConceptos
            // 
            btnGuardarConceptos.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            btnGuardarConceptos.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardarConceptos.FlatAppearance.BorderSize = 0;
            btnGuardarConceptos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardarConceptos.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnGuardarConceptos.ForeColor = System.Drawing.Color.White;
            btnGuardarConceptos.Location = new System.Drawing.Point(0, 6);
            btnGuardarConceptos.Name = "btnGuardarConceptos";
            btnGuardarConceptos.Size = new System.Drawing.Size(220, 32);
            btnGuardarConceptos.TabIndex = 0;
            btnGuardarConceptos.Text = "Guardar Conceptos Asignados";
            btnGuardarConceptos.UseVisualStyleBackColor = false;
            btnGuardarConceptos.Click += new System.EventHandler(btnGuardarConceptos_Click);
            // 
            // lblGlobales
            // 
            lblGlobales.Dock = System.Windows.Forms.DockStyle.Top;
            lblGlobales.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            lblGlobales.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblGlobales.Location = new System.Drawing.Point(10, 26);
            lblGlobales.Name = "lblGlobales";
            lblGlobales.Size = new System.Drawing.Size(476, 36);
            lblGlobales.TabIndex = 1;
            lblGlobales.Text = "Globales automáticos: (cargando...)";
            // 
            // lblConTit
            // 
            lblConTit.Dock = System.Windows.Forms.DockStyle.Top;
            lblConTit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblConTit.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblConTit.Location = new System.Drawing.Point(10, 0);
            lblConTit.Name = "lblConTit";
            lblConTit.Size = new System.Drawing.Size(476, 26);
            lblConTit.TabIndex = 0;
            lblConTit.Text = "Conceptos Salariales Específicos del Empleado";
            // 
            // FrmEmpleados
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(1164, 701);
            Controls.Add(split);
            MinimumSize = new System.Drawing.Size(1060, 660);
            Name = "FrmEmpleados";
            Padding = new System.Windows.Forms.Padding(16);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Administración de Empleados y Conceptos Asignados - Infusiones del Litoral S.A.";
            Load += new System.EventHandler(FrmEmpleados_Load);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            splitAbajo.Panel1.ResumeLayout(false);
            splitAbajo.Panel1.PerformLayout();
            splitAbajo.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitAbajo).EndInit();
            splitAbajo.ResumeLayout(false);
            pnlBtnCon.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblFiltroArea;
        private System.Windows.Forms.ComboBox cmbFiltroArea;
        private System.Windows.Forms.CheckBox chkSoloActivos;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.SplitContainer splitAbajo;
        private System.Windows.Forms.Label lblDatosTit;
        private System.Windows.Forms.Label lblLegajo;
        private System.Windows.Forms.TextBox txtLegajo;
        private System.Windows.Forms.Label lblDocumento;
        private System.Windows.Forms.TextBox txtDocumento;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.DateTimePicker dtpIngreso;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.ComboBox cmbArea;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Label lblSueldoBase;
        private System.Windows.Forms.TextBox txtSueldoBase;
        private System.Windows.Forms.Label lblAutoRol;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lblConTit;
        private System.Windows.Forms.Label lblGlobales;
        private System.Windows.Forms.CheckedListBox clbConceptos;
        private System.Windows.Forms.Panel pnlBtnCon;
        private System.Windows.Forms.Button btnGuardarConceptos;
    }
}
