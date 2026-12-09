namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmImportarAsistencia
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
            tabs = new System.Windows.Forms.TabControl();
            tabImport = new System.Windows.Forms.TabPage();
            subTabs = new System.Windows.Forms.TabControl();
            subTabAsist = new System.Windows.Forms.TabPage();
            dgvExcelAsistencia = new System.Windows.Forms.DataGridView();
            subTabEmp = new System.Windows.Forms.TabPage();
            dgvExcelEmpleados = new System.Windows.Forms.DataGridView();
            pnlTopImport = new System.Windows.Forms.Panel();
            lblTitImport = new System.Windows.Forms.Label();
            btnEjemplo = new System.Windows.Forms.Button();
            btnSeleccionar = new System.Windows.Forms.Button();
            txtRutaExcel = new System.Windows.Forms.TextBox();
            chkSincronizarEmp = new System.Windows.Forms.CheckBox();
            btnImportar = new System.Windows.Forms.Button();
            lblResumenExcel = new System.Windows.Forms.Label();
            tabBd = new System.Windows.Forms.TabPage();
            dgvBdAsistencia = new System.Windows.Forms.DataGridView();
            pnlFiltroBd = new System.Windows.Forms.Panel();
            lblMes = new System.Windows.Forms.Label();
            cmbMes = new System.Windows.Forms.ComboBox();
            lblAnio = new System.Windows.Forms.Label();
            nudAnio = new System.Windows.Forms.NumericUpDown();
            lblFiltroEmp = new System.Windows.Forms.Label();
            cmbFiltroEmp = new System.Windows.Forms.ComboBox();
            btnEliminarReg = new System.Windows.Forms.Button();
            lblManual = new System.Windows.Forms.Label();
            cmbManualEmp = new System.Windows.Forms.ComboBox();
            dtpManualFecha = new System.Windows.Forms.DateTimePicker();
            lblEnt = new System.Windows.Forms.Label();
            dtpManualEntrada = new System.Windows.Forms.DateTimePicker();
            lblSal = new System.Windows.Forms.Label();
            dtpManualSalida = new System.Windows.Forms.DateTimePicker();
            btnAgregarManual = new System.Windows.Forms.Button();
            tabs.SuspendLayout();
            tabImport.SuspendLayout();
            subTabs.SuspendLayout();
            subTabAsist.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExcelAsistencia).BeginInit();
            subTabEmp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExcelEmpleados).BeginInit();
            pnlTopImport.SuspendLayout();
            tabBd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBdAsistencia).BeginInit();
            pnlFiltroBd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            SuspendLayout();
            // 
            // tabs
            // 
            tabs.Controls.Add(tabImport);
            tabs.Controls.Add(tabBd);
            tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            tabs.Font = new System.Drawing.Font("Segoe UI", 10F);
            tabs.Location = new System.Drawing.Point(16, 16);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new System.Drawing.Size(1072, 629);
            tabs.TabIndex = 0;
            tabs.SelectedIndexChanged += new System.EventHandler(tabs_SelectedIndexChanged);
            // 
            // tabImport
            // 
            tabImport.BackColor = System.Drawing.Color.White;
            tabImport.Controls.Add(subTabs);
            tabImport.Controls.Add(pnlTopImport);
            tabImport.Location = new System.Drawing.Point(4, 26);
            tabImport.Name = "tabImport";
            tabImport.Padding = new System.Windows.Forms.Padding(14);
            tabImport.Size = new System.Drawing.Size(1064, 599);
            tabImport.TabIndex = 0;
            tabImport.Text = "Importar desde Excel (.xlsx)";
            // 
            // subTabs
            // 
            subTabs.Controls.Add(subTabAsist);
            subTabs.Controls.Add(subTabEmp);
            subTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            subTabs.Location = new System.Drawing.Point(14, 142);
            subTabs.Name = "subTabs";
            subTabs.SelectedIndex = 0;
            subTabs.Size = new System.Drawing.Size(1036, 443);
            subTabs.TabIndex = 1;
            // 
            // subTabAsist
            // 
            subTabAsist.Controls.Add(dgvExcelAsistencia);
            subTabAsist.Location = new System.Drawing.Point(4, 26);
            subTabAsist.Name = "subTabAsist";
            subTabAsist.Size = new System.Drawing.Size(1028, 413);
            subTabAsist.TabIndex = 0;
            subTabAsist.Text = "Vista previa: Registro de asistencia";
            // 
            // dgvExcelAsistencia
            // 
            dgvExcelAsistencia.AllowUserToAddRows = false;
            dgvExcelAsistencia.AllowUserToDeleteRows = false;
            dgvExcelAsistencia.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(250, 252, 250);
            dgvExcelAsistencia.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvExcelAsistencia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvExcelAsistencia.BackgroundColor = System.Drawing.Color.White;
            dgvExcelAsistencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvExcelAsistencia.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvExcelAsistencia.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Padding = new System.Windows.Forms.Padding(6);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvExcelAsistencia.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvExcelAsistencia.ColumnHeadersHeight = 36;
            dgvExcelAsistencia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 237, 222);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvExcelAsistencia.DefaultCellStyle = cellStyle;
            dgvExcelAsistencia.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvExcelAsistencia.EnableHeadersVisualStyles = false;
            dgvExcelAsistencia.Location = new System.Drawing.Point(0, 0);
            dgvExcelAsistencia.MultiSelect = false;
            dgvExcelAsistencia.Name = "dgvExcelAsistencia";
            dgvExcelAsistencia.ReadOnly = true;
            dgvExcelAsistencia.RowHeadersVisible = false;
            dgvExcelAsistencia.RowTemplate.Height = 30;
            dgvExcelAsistencia.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvExcelAsistencia.Size = new System.Drawing.Size(1028, 413);
            dgvExcelAsistencia.TabIndex = 0;
            dgvExcelAsistencia.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(dgvPreview_CellFormatting);
            // 
            // subTabEmp
            // 
            subTabEmp.Controls.Add(dgvExcelEmpleados);
            subTabEmp.Location = new System.Drawing.Point(4, 26);
            subTabEmp.Name = "subTabEmp";
            subTabEmp.Size = new System.Drawing.Size(1028, 413);
            subTabEmp.TabIndex = 1;
            subTabEmp.Text = "Vista previa: Listado de empleados";
            // 
            // dgvExcelEmpleados
            // 
            dgvExcelEmpleados.AllowUserToAddRows = false;
            dgvExcelEmpleados.AllowUserToDeleteRows = false;
            dgvExcelEmpleados.AllowUserToResizeRows = false;
            dgvExcelEmpleados.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvExcelEmpleados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvExcelEmpleados.BackgroundColor = System.Drawing.Color.White;
            dgvExcelEmpleados.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvExcelEmpleados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvExcelEmpleados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvExcelEmpleados.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvExcelEmpleados.ColumnHeadersHeight = 36;
            dgvExcelEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvExcelEmpleados.DefaultCellStyle = cellStyle;
            dgvExcelEmpleados.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvExcelEmpleados.EnableHeadersVisualStyles = false;
            dgvExcelEmpleados.Location = new System.Drawing.Point(0, 0);
            dgvExcelEmpleados.MultiSelect = false;
            dgvExcelEmpleados.Name = "dgvExcelEmpleados";
            dgvExcelEmpleados.ReadOnly = true;
            dgvExcelEmpleados.RowHeadersVisible = false;
            dgvExcelEmpleados.RowTemplate.Height = 30;
            dgvExcelEmpleados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvExcelEmpleados.Size = new System.Drawing.Size(1028, 413);
            dgvExcelEmpleados.TabIndex = 0;
            dgvExcelEmpleados.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(dgvPreview_CellFormatting);
            // 
            // pnlTopImport
            // 
            pnlTopImport.Controls.Add(lblTitImport);
            pnlTopImport.Controls.Add(btnEjemplo);
            pnlTopImport.Controls.Add(btnSeleccionar);
            pnlTopImport.Controls.Add(txtRutaExcel);
            pnlTopImport.Controls.Add(chkSincronizarEmp);
            pnlTopImport.Controls.Add(btnImportar);
            pnlTopImport.Controls.Add(lblResumenExcel);
            pnlTopImport.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTopImport.Location = new System.Drawing.Point(14, 14);
            pnlTopImport.Name = "pnlTopImport";
            pnlTopImport.Size = new System.Drawing.Size(1036, 128);
            pnlTopImport.TabIndex = 0;
            // 
            // lblTitImport
            // 
            lblTitImport.AutoSize = true;
            lblTitImport.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            lblTitImport.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblTitImport.Location = new System.Drawing.Point(0, 2);
            lblTitImport.Name = "lblTitImport";
            lblTitImport.Size = new System.Drawing.Size(555, 23);
            lblTitImport.TabIndex = 0;
            lblTitImport.Text = "Importación de Empleados y Registros de Asistencia (Excel .xlsx)";
            // 
            // btnEjemplo
            // 
            btnEjemplo.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            btnEjemplo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEjemplo.FlatAppearance.BorderSize = 0;
            btnEjemplo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEjemplo.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnEjemplo.ForeColor = System.Drawing.Color.White;
            btnEjemplo.Location = new System.Drawing.Point(0, 36);
            btnEjemplo.Name = "btnEjemplo";
            btnEjemplo.Size = new System.Drawing.Size(195, 34);
            btnEjemplo.TabIndex = 1;
            btnEjemplo.Text = "Generar Excel de Ejemplo";
            btnEjemplo.UseVisualStyleBackColor = false;
            btnEjemplo.Click += new System.EventHandler(btnEjemplo_Click);
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.BackColor = System.Drawing.Color.FromArgb(3, 105, 161);
            btnSeleccionar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSeleccionar.FlatAppearance.BorderSize = 0;
            btnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSeleccionar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnSeleccionar.ForeColor = System.Drawing.Color.White;
            btnSeleccionar.Location = new System.Drawing.Point(205, 36);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new System.Drawing.Size(205, 34);
            btnSeleccionar.TabIndex = 2;
            btnSeleccionar.Text = "Seleccionar Excel (.xlsx)...";
            btnSeleccionar.UseVisualStyleBackColor = false;
            btnSeleccionar.Click += new System.EventHandler(btnSeleccionar_Click);
            // 
            // txtRutaExcel
            // 
            txtRutaExcel.Location = new System.Drawing.Point(420, 41);
            txtRutaExcel.Name = "txtRutaExcel";
            txtRutaExcel.PlaceholderText = "Ningún archivo seleccionado...";
            txtRutaExcel.ReadOnly = true;
            txtRutaExcel.Size = new System.Drawing.Size(380, 25);
            txtRutaExcel.TabIndex = 3;
            // 
            // chkSincronizarEmp
            // 
            chkSincronizarEmp.AutoSize = true;
            chkSincronizarEmp.Checked = true;
            chkSincronizarEmp.CheckState = System.Windows.Forms.CheckState.Checked;
            chkSincronizarEmp.Location = new System.Drawing.Point(0, 82);
            chkSincronizarEmp.Name = "chkSincronizarEmp";
            chkSincronizarEmp.Size = new System.Drawing.Size(470, 22);
            chkSincronizarEmp.TabIndex = 4;
            chkSincronizarEmp.Text = "Sincronizar empleados desde hoja 'Listado de empleados' (si está presente)";
            chkSincronizarEmp.UseVisualStyleBackColor = true;
            // 
            // btnImportar
            // 
            btnImportar.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnImportar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnImportar.Enabled = false;
            btnImportar.FlatAppearance.BorderSize = 0;
            btnImportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnImportar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnImportar.ForeColor = System.Drawing.Color.White;
            btnImportar.Location = new System.Drawing.Point(515, 77);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new System.Drawing.Size(205, 34);
            btnImportar.TabIndex = 5;
            btnImportar.Text = "Confirmar e Importar a BD";
            btnImportar.UseVisualStyleBackColor = false;
            btnImportar.Click += new System.EventHandler(btnImportar_Click);
            // 
            // lblResumenExcel
            // 
            lblResumenExcel.AutoSize = true;
            lblResumenExcel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblResumenExcel.Location = new System.Drawing.Point(0, 107);
            lblResumenExcel.Name = "lblResumenExcel";
            lblResumenExcel.Size = new System.Drawing.Size(520, 19);
            lblResumenExcel.TabIndex = 6;
            lblResumenExcel.Text = "Seleccione un archivo Excel o genere una plantilla de ejemplo con empleados y asistencias.";
            // 
            // tabBd
            // 
            tabBd.BackColor = System.Drawing.Color.White;
            tabBd.Controls.Add(dgvBdAsistencia);
            tabBd.Controls.Add(pnlFiltroBd);
            tabBd.Location = new System.Drawing.Point(4, 26);
            tabBd.Name = "tabBd";
            tabBd.Padding = new System.Windows.Forms.Padding(14);
            tabBd.Size = new System.Drawing.Size(1064, 599);
            tabBd.TabIndex = 1;
            tabBd.Text = "Asistencias Registradas en Base de Datos";
            // 
            // dgvBdAsistencia
            // 
            dgvBdAsistencia.AllowUserToAddRows = false;
            dgvBdAsistencia.AllowUserToDeleteRows = false;
            dgvBdAsistencia.AllowUserToResizeRows = false;
            dgvBdAsistencia.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvBdAsistencia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvBdAsistencia.BackgroundColor = System.Drawing.Color.White;
            dgvBdAsistencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvBdAsistencia.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBdAsistencia.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvBdAsistencia.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvBdAsistencia.ColumnHeadersHeight = 36;
            dgvBdAsistencia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBdAsistencia.DefaultCellStyle = cellStyle;
            dgvBdAsistencia.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvBdAsistencia.EnableHeadersVisualStyles = false;
            dgvBdAsistencia.Location = new System.Drawing.Point(14, 110);
            dgvBdAsistencia.MultiSelect = false;
            dgvBdAsistencia.Name = "dgvBdAsistencia";
            dgvBdAsistencia.ReadOnly = true;
            dgvBdAsistencia.RowHeadersVisible = false;
            dgvBdAsistencia.RowTemplate.Height = 30;
            dgvBdAsistencia.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvBdAsistencia.Size = new System.Drawing.Size(1036, 475);
            dgvBdAsistencia.TabIndex = 1;
            // 
            // pnlFiltroBd
            // 
            pnlFiltroBd.Controls.Add(lblMes);
            pnlFiltroBd.Controls.Add(cmbMes);
            pnlFiltroBd.Controls.Add(lblAnio);
            pnlFiltroBd.Controls.Add(nudAnio);
            pnlFiltroBd.Controls.Add(lblFiltroEmp);
            pnlFiltroBd.Controls.Add(cmbFiltroEmp);
            pnlFiltroBd.Controls.Add(btnEliminarReg);
            pnlFiltroBd.Controls.Add(lblManual);
            pnlFiltroBd.Controls.Add(cmbManualEmp);
            pnlFiltroBd.Controls.Add(dtpManualFecha);
            pnlFiltroBd.Controls.Add(lblEnt);
            pnlFiltroBd.Controls.Add(dtpManualEntrada);
            pnlFiltroBd.Controls.Add(lblSal);
            pnlFiltroBd.Controls.Add(dtpManualSalida);
            pnlFiltroBd.Controls.Add(btnAgregarManual);
            pnlFiltroBd.Dock = System.Windows.Forms.DockStyle.Top;
            pnlFiltroBd.Location = new System.Drawing.Point(14, 14);
            pnlFiltroBd.Name = "pnlFiltroBd";
            pnlFiltroBd.Size = new System.Drawing.Size(1036, 96);
            pnlFiltroBd.TabIndex = 0;
            // 
            // lblMes
            // 
            lblMes.AutoSize = true;
            lblMes.Location = new System.Drawing.Point(0, 10);
            lblMes.Name = "lblMes";
            lblMes.Size = new System.Drawing.Size(37, 19);
            lblMes.TabIndex = 0;
            lblMes.Text = "Mes:";
            // 
            // cmbMes
            // 
            cmbMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMes.FormattingEnabled = true;
            cmbMes.Location = new System.Drawing.Point(38, 7);
            cmbMes.Name = "cmbMes";
            cmbMes.Size = new System.Drawing.Size(120, 25);
            cmbMes.TabIndex = 1;
            cmbMes.SelectedIndexChanged += new System.EventHandler(cmbMes_SelectedIndexChanged);
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Location = new System.Drawing.Point(172, 10);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new System.Drawing.Size(36, 19);
            lblAnio.TabIndex = 2;
            lblAnio.Text = "Año:";
            // 
            // nudAnio
            // 
            nudAnio.Location = new System.Drawing.Point(212, 7);
            nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new System.Drawing.Size(75, 25);
            nudAnio.TabIndex = 3;
            nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            nudAnio.ValueChanged += new System.EventHandler(nudAnio_ValueChanged);
            // 
            // lblFiltroEmp
            // 
            lblFiltroEmp.AutoSize = true;
            lblFiltroEmp.Location = new System.Drawing.Point(305, 10);
            lblFiltroEmp.Name = "lblFiltroEmp";
            lblFiltroEmp.Size = new System.Drawing.Size(73, 19);
            lblFiltroEmp.TabIndex = 4;
            lblFiltroEmp.Text = "Empleado:";
            // 
            // cmbFiltroEmp
            // 
            cmbFiltroEmp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbFiltroEmp.FormattingEnabled = true;
            cmbFiltroEmp.Location = new System.Drawing.Point(380, 7);
            cmbFiltroEmp.Name = "cmbFiltroEmp";
            cmbFiltroEmp.Size = new System.Drawing.Size(260, 25);
            cmbFiltroEmp.TabIndex = 5;
            cmbFiltroEmp.SelectedIndexChanged += new System.EventHandler(cmbFiltroEmp_SelectedIndexChanged);
            // 
            // btnEliminarReg
            // 
            btnEliminarReg.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnEliminarReg.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminarReg.FlatAppearance.BorderSize = 0;
            btnEliminarReg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminarReg.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnEliminarReg.ForeColor = System.Drawing.Color.White;
            btnEliminarReg.Location = new System.Drawing.Point(655, 4);
            btnEliminarReg.Name = "btnEliminarReg";
            btnEliminarReg.Size = new System.Drawing.Size(175, 30);
            btnEliminarReg.TabIndex = 6;
            btnEliminarReg.Text = "Eliminar Seleccionado";
            btnEliminarReg.UseVisualStyleBackColor = false;
            btnEliminarReg.Click += new System.EventHandler(btnEliminarReg_Click);
            // 
            // lblManual
            // 
            lblManual.AutoSize = true;
            lblManual.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblManual.Location = new System.Drawing.Point(0, 54);
            lblManual.Name = "lblManual";
            lblManual.Size = new System.Drawing.Size(92, 15);
            lblManual.TabIndex = 7;
            lblManual.Text = "Carga manual:";
            // 
            // cmbManualEmp
            // 
            cmbManualEmp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbManualEmp.FormattingEnabled = true;
            cmbManualEmp.Location = new System.Drawing.Point(98, 50);
            cmbManualEmp.Name = "cmbManualEmp";
            cmbManualEmp.Size = new System.Drawing.Size(225, 25);
            cmbManualEmp.TabIndex = 8;
            // 
            // dtpManualFecha
            // 
            dtpManualFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpManualFecha.Location = new System.Drawing.Point(332, 50);
            dtpManualFecha.Name = "dtpManualFecha";
            dtpManualFecha.Size = new System.Drawing.Size(105, 25);
            dtpManualFecha.TabIndex = 9;
            // 
            // lblEnt
            // 
            lblEnt.AutoSize = true;
            lblEnt.Location = new System.Drawing.Point(445, 54);
            lblEnt.Name = "lblEnt";
            lblEnt.Size = new System.Drawing.Size(30, 19);
            lblEnt.TabIndex = 10;
            lblEnt.Text = "Ent:";
            // 
            // dtpManualEntrada
            // 
            dtpManualEntrada.CustomFormat = "HH:mm";
            dtpManualEntrada.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpManualEntrada.Location = new System.Drawing.Point(475, 50);
            dtpManualEntrada.Name = "dtpManualEntrada";
            dtpManualEntrada.ShowUpDown = true;
            dtpManualEntrada.Size = new System.Drawing.Size(70, 25);
            dtpManualEntrada.TabIndex = 11;
            // 
            // lblSal
            // 
            lblSal.AutoSize = true;
            lblSal.Location = new System.Drawing.Point(553, 54);
            lblSal.Name = "lblSal";
            lblSal.Size = new System.Drawing.Size(28, 19);
            lblSal.TabIndex = 12;
            lblSal.Text = "Sal:";
            // 
            // dtpManualSalida
            // 
            dtpManualSalida.CustomFormat = "HH:mm";
            dtpManualSalida.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpManualSalida.Location = new System.Drawing.Point(581, 50);
            dtpManualSalida.Name = "dtpManualSalida";
            dtpManualSalida.ShowUpDown = true;
            dtpManualSalida.Size = new System.Drawing.Size(70, 25);
            dtpManualSalida.TabIndex = 13;
            // 
            // btnAgregarManual
            // 
            btnAgregarManual.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnAgregarManual.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAgregarManual.FlatAppearance.BorderSize = 0;
            btnAgregarManual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAgregarManual.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnAgregarManual.ForeColor = System.Drawing.Color.White;
            btnAgregarManual.Location = new System.Drawing.Point(662, 48);
            btnAgregarManual.Name = "btnAgregarManual";
            btnAgregarManual.Size = new System.Drawing.Size(145, 30);
            btnAgregarManual.TabIndex = 14;
            btnAgregarManual.Text = "Guardar Registro";
            btnAgregarManual.UseVisualStyleBackColor = false;
            btnAgregarManual.Click += new System.EventHandler(btnAgregarManual_Click);
            // 
            // FrmImportarAsistencia
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(1104, 661);
            Controls.Add(tabs);
            MinimumSize = new System.Drawing.Size(1020, 640);
            Name = "FrmImportarAsistencia";
            Padding = new System.Windows.Forms.Padding(16);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Importación de Excel y Registros de Asistencia - Infusiones del Litoral S.A.";
            Load += new System.EventHandler(FrmImportarAsistencia_Load);
            tabs.ResumeLayout(false);
            tabImport.ResumeLayout(false);
            subTabs.ResumeLayout(false);
            subTabAsist.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvExcelAsistencia).EndInit();
            subTabEmp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvExcelEmpleados).EndInit();
            pnlTopImport.ResumeLayout(false);
            pnlTopImport.PerformLayout();
            tabBd.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBdAsistencia).EndInit();
            pnlFiltroBd.ResumeLayout(false);
            pnlFiltroBd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabImport;
        private System.Windows.Forms.Panel pnlTopImport;
        private System.Windows.Forms.Label lblTitImport;
        private System.Windows.Forms.Button btnEjemplo;
        private System.Windows.Forms.Button btnSeleccionar;
        private System.Windows.Forms.TextBox txtRutaExcel;
        private System.Windows.Forms.CheckBox chkSincronizarEmp;
        private System.Windows.Forms.Button btnImportar;
        private System.Windows.Forms.Label lblResumenExcel;
        private System.Windows.Forms.TabControl subTabs;
        private System.Windows.Forms.TabPage subTabAsist;
        private System.Windows.Forms.DataGridView dgvExcelAsistencia;
        private System.Windows.Forms.TabPage subTabEmp;
        private System.Windows.Forms.DataGridView dgvExcelEmpleados;
        private System.Windows.Forms.TabPage tabBd;
        private System.Windows.Forms.Panel pnlFiltroBd;
        private System.Windows.Forms.Label lblMes;
        private System.Windows.Forms.ComboBox cmbMes;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.NumericUpDown nudAnio;
        private System.Windows.Forms.Label lblFiltroEmp;
        private System.Windows.Forms.ComboBox cmbFiltroEmp;
        private System.Windows.Forms.Button btnEliminarReg;
        private System.Windows.Forms.Label lblManual;
        private System.Windows.Forms.ComboBox cmbManualEmp;
        private System.Windows.Forms.DateTimePicker dtpManualFecha;
        private System.Windows.Forms.Label lblEnt;
        private System.Windows.Forms.DateTimePicker dtpManualEntrada;
        private System.Windows.Forms.Label lblSal;
        private System.Windows.Forms.DateTimePicker dtpManualSalida;
        private System.Windows.Forms.Button btnAgregarManual;
        private System.Windows.Forms.DataGridView dgvBdAsistencia;
    }
}
