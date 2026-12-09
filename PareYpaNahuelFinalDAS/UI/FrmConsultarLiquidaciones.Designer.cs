namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmConsultarLiquidaciones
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
            pnlTop = new System.Windows.Forms.Panel();
            lblTitulo = new System.Windows.Forms.Label();
            lblMes = new System.Windows.Forms.Label();
            cmbMes = new System.Windows.Forms.ComboBox();
            lblAnio = new System.Windows.Forms.Label();
            nudAnio = new System.Windows.Forms.NumericUpDown();
            chkTodosAnios = new System.Windows.Forms.CheckBox();
            lblArea = new System.Windows.Forms.Label();
            cmbArea = new System.Windows.Forms.ComboBox();
            lblEmpleado = new System.Windows.Forms.Label();
            cmbEmpleado = new System.Windows.Forms.ComboBox();
            chkIncluirAnuladas = new System.Windows.Forms.CheckBox();
            split = new System.Windows.Forms.SplitContainer();
            dgvLiquidaciones = new System.Windows.Forms.DataGridView();
            pnlPie = new System.Windows.Forms.Panel();
            lblTotales = new System.Windows.Forms.Label();
            btnExportarRecibo = new System.Windows.Forms.Button();
            btnAnular = new System.Windows.Forms.Button();
            dgvDetalles = new System.Windows.Forms.DataGridView();
            lblDetalleTit = new System.Windows.Forms.Label();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLiquidaciones).BeginInit();
            pnlPie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = System.Drawing.Color.White;
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(lblMes);
            pnlTop.Controls.Add(cmbMes);
            pnlTop.Controls.Add(lblAnio);
            pnlTop.Controls.Add(nudAnio);
            pnlTop.Controls.Add(chkTodosAnios);
            pnlTop.Controls.Add(lblArea);
            pnlTop.Controls.Add(cmbArea);
            pnlTop.Controls.Add(lblEmpleado);
            pnlTop.Controls.Add(cmbEmpleado);
            pnlTop.Controls.Add(chkIncluirAnuladas);
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Location = new System.Drawing.Point(16, 16);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new System.Windows.Forms.Padding(14);
            pnlTop.Size = new System.Drawing.Size(1172, 104);
            pnlTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblTitulo.Location = new System.Drawing.Point(14, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(374, 23);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Consulta de Liquidaciones y Recibos de Sueldo";
            // 
            // lblMes
            // 
            lblMes.AutoSize = true;
            lblMes.Location = new System.Drawing.Point(14, 54);
            lblMes.Name = "lblMes";
            lblMes.Size = new System.Drawing.Size(34, 17);
            lblMes.TabIndex = 1;
            lblMes.Text = "Mes:";
            // 
            // cmbMes
            // 
            cmbMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMes.FormattingEnabled = true;
            cmbMes.Location = new System.Drawing.Point(52, 50);
            cmbMes.Name = "cmbMes";
            cmbMes.Size = new System.Drawing.Size(135, 25);
            cmbMes.TabIndex = 2;
            cmbMes.SelectedIndexChanged += new System.EventHandler(Filtro_Changed);
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Location = new System.Drawing.Point(198, 54);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new System.Drawing.Size(34, 17);
            lblAnio.TabIndex = 3;
            lblAnio.Text = "Año:";
            // 
            // nudAnio
            // 
            nudAnio.Location = new System.Drawing.Point(236, 50);
            nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new System.Drawing.Size(70, 23);
            nudAnio.TabIndex = 4;
            nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            nudAnio.ValueChanged += new System.EventHandler(Filtro_Changed);
            // 
            // chkTodosAnios
            // 
            chkTodosAnios.AutoSize = true;
            chkTodosAnios.Location = new System.Drawing.Point(312, 53);
            chkTodosAnios.Name = "chkTodosAnios";
            chkTodosAnios.Size = new System.Drawing.Size(60, 21);
            chkTodosAnios.TabIndex = 5;
            chkTodosAnios.Text = "Todos";
            chkTodosAnios.UseVisualStyleBackColor = true;
            chkTodosAnios.CheckedChanged += new System.EventHandler(chkTodosAnios_CheckedChanged);
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new System.Drawing.Point(385, 54);
            lblArea.Name = "lblArea";
            lblArea.Size = new System.Drawing.Size(39, 17);
            lblArea.TabIndex = 6;
            lblArea.Text = "Área:";
            // 
            // cmbArea
            // 
            cmbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbArea.FormattingEnabled = true;
            cmbArea.Location = new System.Drawing.Point(425, 50);
            cmbArea.Name = "cmbArea";
            cmbArea.Size = new System.Drawing.Size(150, 25);
            cmbArea.TabIndex = 7;
            cmbArea.SelectedIndexChanged += new System.EventHandler(Filtro_Changed);
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new System.Drawing.Point(585, 54);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new System.Drawing.Size(68, 17);
            lblEmpleado.TabIndex = 8;
            lblEmpleado.Text = "Empleado:";
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new System.Drawing.Point(655, 50);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new System.Drawing.Size(190, 25);
            cmbEmpleado.TabIndex = 9;
            cmbEmpleado.SelectedIndexChanged += new System.EventHandler(Filtro_Changed);
            // 
            // chkIncluirAnuladas
            // 
            chkIncluirAnuladas.AutoSize = true;
            chkIncluirAnuladas.Location = new System.Drawing.Point(855, 53);
            chkIncluirAnuladas.Name = "chkIncluirAnuladas";
            chkIncluirAnuladas.Size = new System.Drawing.Size(99, 21);
            chkIncluirAnuladas.TabIndex = 10;
            chkIncluirAnuladas.Text = "Ver anuladas";
            chkIncluirAnuladas.UseVisualStyleBackColor = true;
            chkIncluirAnuladas.CheckedChanged += new System.EventHandler(Filtro_Changed);
            // 
            // split
            // 
            split.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            split.Dock = System.Windows.Forms.DockStyle.Fill;
            split.Location = new System.Drawing.Point(16, 120);
            split.Name = "split";
            split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            split.Panel1.BackColor = System.Drawing.Color.White;
            split.Panel1.Controls.Add(dgvLiquidaciones);
            split.Panel1.Controls.Add(pnlPie);
            split.Panel1.Padding = new System.Windows.Forms.Padding(14);
            // 
            // split.Panel2
            // 
            split.Panel2.BackColor = System.Drawing.Color.White;
            split.Panel2.Controls.Add(dgvDetalles);
            split.Panel2.Controls.Add(lblDetalleTit);
            split.Panel2.Padding = new System.Windows.Forms.Padding(14);
            split.Size = new System.Drawing.Size(1172, 565);
            split.SplitterDistance = 300;
            split.SplitterWidth = 8;
            split.TabIndex = 1;
            // 
            // dgvLiquidaciones
            // 
            dgvLiquidaciones.AllowUserToAddRows = false;
            dgvLiquidaciones.AllowUserToDeleteRows = false;
            dgvLiquidaciones.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(250, 252, 250);
            dgvLiquidaciones.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvLiquidaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvLiquidaciones.BackgroundColor = System.Drawing.Color.White;
            dgvLiquidaciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvLiquidaciones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLiquidaciones.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Padding = new System.Windows.Forms.Padding(6);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvLiquidaciones.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvLiquidaciones.ColumnHeadersHeight = 36;
            dgvLiquidaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 237, 222);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvLiquidaciones.DefaultCellStyle = cellStyle;
            dgvLiquidaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvLiquidaciones.EnableHeadersVisualStyles = false;
            dgvLiquidaciones.Location = new System.Drawing.Point(14, 14);
            dgvLiquidaciones.MultiSelect = false;
            dgvLiquidaciones.Name = "dgvLiquidaciones";
            dgvLiquidaciones.ReadOnly = true;
            dgvLiquidaciones.RowHeadersVisible = false;
            dgvLiquidaciones.RowTemplate.Height = 30;
            dgvLiquidaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvLiquidaciones.Size = new System.Drawing.Size(1144, 228);
            dgvLiquidaciones.TabIndex = 0;
            dgvLiquidaciones.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(dgvLiquidaciones_CellFormatting);
            dgvLiquidaciones.SelectionChanged += new System.EventHandler(dgvLiquidaciones_SelectionChanged);
            // 
            // pnlPie
            // 
            pnlPie.Controls.Add(lblTotales);
            pnlPie.Controls.Add(btnExportarRecibo);
            pnlPie.Controls.Add(btnAnular);
            pnlPie.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlPie.Location = new System.Drawing.Point(14, 242);
            pnlPie.Name = "pnlPie";
            pnlPie.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            pnlPie.Size = new System.Drawing.Size(1144, 44);
            pnlPie.TabIndex = 1;
            // 
            // lblTotales
            // 
            lblTotales.AutoSize = true;
            lblTotales.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblTotales.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblTotales.Location = new System.Drawing.Point(0, 12);
            lblTotales.Name = "lblTotales";
            lblTotales.Size = new System.Drawing.Size(160, 17);
            lblTotales.TabIndex = 0;
            lblTotales.Text = "Total Neto a Pagar: $0,00";
            // 
            // btnExportarRecibo
            // 
            btnExportarRecibo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExportarRecibo.BackColor = System.Drawing.Color.FromArgb(3, 105, 161);
            btnExportarRecibo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExportarRecibo.FlatAppearance.BorderSize = 0;
            btnExportarRecibo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportarRecibo.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnExportarRecibo.ForeColor = System.Drawing.Color.White;
            btnExportarRecibo.Location = new System.Drawing.Point(799, 6);
            btnExportarRecibo.Name = "btnExportarRecibo";
            btnExportarRecibo.Size = new System.Drawing.Size(180, 32);
            btnExportarRecibo.TabIndex = 1;
            btnExportarRecibo.Text = "Exportar Recibo (.html)";
            btnExportarRecibo.UseVisualStyleBackColor = false;
            btnExportarRecibo.Click += new System.EventHandler(btnExportarRecibo_Click);
            // 
            // btnAnular
            // 
            btnAnular.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnAnular.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnAnular.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAnular.FlatAppearance.BorderSize = 0;
            btnAnular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAnular.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnAnular.ForeColor = System.Drawing.Color.White;
            btnAnular.Location = new System.Drawing.Point(989, 6);
            btnAnular.Name = "btnAnular";
            btnAnular.Size = new System.Drawing.Size(155, 32);
            btnAnular.TabIndex = 2;
            btnAnular.Text = "Anular Liquidación";
            btnAnular.UseVisualStyleBackColor = false;
            btnAnular.Click += new System.EventHandler(btnAnular_Click);
            // 
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.AllowUserToResizeRows = false;
            dgvDetalles.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvDetalles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.BackgroundColor = System.Drawing.Color.White;
            dgvDetalles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvDetalles.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalles.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvDetalles.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvDetalles.ColumnHeadersHeight = 36;
            dgvDetalles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalles.DefaultCellStyle = cellStyle;
            dgvDetalles.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvDetalles.EnableHeadersVisualStyles = false;
            dgvDetalles.Location = new System.Drawing.Point(14, 42);
            dgvDetalles.MultiSelect = false;
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.RowTemplate.Height = 30;
            dgvDetalles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new System.Drawing.Size(1144, 201);
            dgvDetalles.TabIndex = 1;
            // 
            // lblDetalleTit
            // 
            lblDetalleTit.Dock = System.Windows.Forms.DockStyle.Top;
            lblDetalleTit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblDetalleTit.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblDetalleTit.Location = new System.Drawing.Point(14, 14);
            lblDetalleTit.Name = "lblDetalleTit";
            lblDetalleTit.Size = new System.Drawing.Size(1144, 28);
            lblDetalleTit.TabIndex = 0;
            lblDetalleTit.Text = "Detalle de Liquidación Seleccionada";
            // 
            // FrmConsultarLiquidaciones
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(1204, 701);
            Controls.Add(split);
            Controls.Add(pnlTop);
            MinimumSize = new System.Drawing.Size(1080, 660);
            Name = "FrmConsultarLiquidaciones";
            Padding = new System.Windows.Forms.Padding(16);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Consulta de Liquidaciones y Recibos - Infusiones del Litoral S.A.";
            Load += new System.EventHandler(FrmConsultarLiquidaciones_Load);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLiquidaciones).EndInit();
            pnlPie.ResumeLayout(false);
            pnlPie.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblMes;
        private System.Windows.Forms.ComboBox cmbMes;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.NumericUpDown nudAnio;
        private System.Windows.Forms.CheckBox chkTodosAnios;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.ComboBox cmbArea;
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.ComboBox cmbEmpleado;
        private System.Windows.Forms.CheckBox chkIncluirAnuladas;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.DataGridView dgvLiquidaciones;
        private System.Windows.Forms.Panel pnlPie;
        private System.Windows.Forms.Label lblTotales;
        private System.Windows.Forms.Button btnExportarRecibo;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.Label lblDetalleTit;
        private System.Windows.Forms.DataGridView dgvDetalles;
    }
}
