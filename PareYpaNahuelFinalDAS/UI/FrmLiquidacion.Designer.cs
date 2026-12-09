namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmLiquidacion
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
            lblArea = new System.Windows.Forms.Label();
            cmbArea = new System.Windows.Forms.ComboBox();
            lblEmpleado = new System.Windows.Forms.Label();
            cmbEmpleado = new System.Windows.Forms.ComboBox();
            btnPrevisualizar = new System.Windows.Forms.Button();
            split = new System.Windows.Forms.SplitContainer();
            dgvPreview = new System.Windows.Forms.DataGridView();
            pnlAccionesPreview = new System.Windows.Forms.Panel();
            lblResumenTotales = new System.Windows.Forms.Label();
            btnConfirmar = new System.Windows.Forms.Button();
            dgvDetalle = new System.Windows.Forms.DataGridView();
            lblDetalleTitulo = new System.Windows.Forms.Label();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPreview).BeginInit();
            pnlAccionesPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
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
            pnlTop.Controls.Add(lblArea);
            pnlTop.Controls.Add(cmbArea);
            pnlTop.Controls.Add(lblEmpleado);
            pnlTop.Controls.Add(cmbEmpleado);
            pnlTop.Controls.Add(btnPrevisualizar);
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
            lblTitulo.Size = new System.Drawing.Size(348, 23);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Procesar Liquidación Mensual de Sueldos";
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
            cmbMes.Size = new System.Drawing.Size(125, 25);
            cmbMes.TabIndex = 2;
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Location = new System.Drawing.Point(190, 54);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new System.Drawing.Size(34, 17);
            lblAnio.TabIndex = 3;
            lblAnio.Text = "Año:";
            // 
            // nudAnio
            // 
            nudAnio.Location = new System.Drawing.Point(228, 50);
            nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new System.Drawing.Size(72, 23);
            nudAnio.TabIndex = 4;
            nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Location = new System.Drawing.Point(312, 54);
            lblArea.Name = "lblArea";
            lblArea.Size = new System.Drawing.Size(39, 17);
            lblArea.TabIndex = 5;
            lblArea.Text = "Área:";
            // 
            // cmbArea
            // 
            cmbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbArea.FormattingEnabled = true;
            cmbArea.Location = new System.Drawing.Point(352, 50);
            cmbArea.Name = "cmbArea";
            cmbArea.Size = new System.Drawing.Size(160, 25);
            cmbArea.TabIndex = 6;
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new System.Drawing.Point(522, 54);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new System.Drawing.Size(68, 17);
            lblEmpleado.TabIndex = 7;
            lblEmpleado.Text = "Empleado:";
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new System.Drawing.Point(594, 50);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new System.Drawing.Size(205, 25);
            cmbEmpleado.TabIndex = 8;
            // 
            // btnPrevisualizar
            // 
            btnPrevisualizar.BackColor = System.Drawing.Color.FromArgb(3, 105, 161);
            btnPrevisualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnPrevisualizar.FlatAppearance.BorderSize = 0;
            btnPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPrevisualizar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnPrevisualizar.ForeColor = System.Drawing.Color.White;
            btnPrevisualizar.Location = new System.Drawing.Point(812, 46);
            btnPrevisualizar.Name = "btnPrevisualizar";
            btnPrevisualizar.Size = new System.Drawing.Size(175, 34);
            btnPrevisualizar.TabIndex = 9;
            btnPrevisualizar.Text = "Previsualizar Cálculo";
            btnPrevisualizar.UseVisualStyleBackColor = false;
            btnPrevisualizar.Click += new System.EventHandler(btnPrevisualizar_Click);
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
            split.Panel1.Controls.Add(dgvPreview);
            split.Panel1.Controls.Add(pnlAccionesPreview);
            split.Panel1.Padding = new System.Windows.Forms.Padding(14);
            // 
            // split.Panel2
            // 
            split.Panel2.BackColor = System.Drawing.Color.White;
            split.Panel2.Controls.Add(dgvDetalle);
            split.Panel2.Controls.Add(lblDetalleTitulo);
            split.Panel2.Padding = new System.Windows.Forms.Padding(14);
            split.Size = new System.Drawing.Size(1172, 565);
            split.SplitterDistance = 300;
            split.SplitterWidth = 8;
            split.TabIndex = 1;
            // 
            // dgvPreview
            // 
            dgvPreview.AllowUserToAddRows = false;
            dgvPreview.AllowUserToDeleteRows = false;
            dgvPreview.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(250, 252, 250);
            dgvPreview.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvPreview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvPreview.BackgroundColor = System.Drawing.Color.White;
            dgvPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvPreview.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPreview.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Padding = new System.Windows.Forms.Padding(6);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvPreview.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvPreview.ColumnHeadersHeight = 36;
            dgvPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 237, 222);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvPreview.DefaultCellStyle = cellStyle;
            dgvPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvPreview.EnableHeadersVisualStyles = false;
            dgvPreview.Location = new System.Drawing.Point(14, 14);
            dgvPreview.MultiSelect = false;
            dgvPreview.Name = "dgvPreview";
            dgvPreview.RowHeadersVisible = false;
            dgvPreview.RowTemplate.Height = 30;
            dgvPreview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvPreview.Size = new System.Drawing.Size(1144, 226);
            dgvPreview.TabIndex = 0;
            dgvPreview.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(dgvPreview_CellFormatting);
            dgvPreview.SelectionChanged += new System.EventHandler(dgvPreview_SelectionChanged);
            // 
            // pnlAccionesPreview
            // 
            pnlAccionesPreview.Controls.Add(lblResumenTotales);
            pnlAccionesPreview.Controls.Add(btnConfirmar);
            pnlAccionesPreview.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAccionesPreview.Location = new System.Drawing.Point(14, 240);
            pnlAccionesPreview.Name = "pnlAccionesPreview";
            pnlAccionesPreview.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            pnlAccionesPreview.Size = new System.Drawing.Size(1144, 46);
            pnlAccionesPreview.TabIndex = 1;
            // 
            // lblResumenTotales
            // 
            lblResumenTotales.AutoSize = true;
            lblResumenTotales.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblResumenTotales.Location = new System.Drawing.Point(0, 14);
            lblResumenTotales.Name = "lblResumenTotales";
            lblResumenTotales.Size = new System.Drawing.Size(540, 17);
            lblResumenTotales.TabIndex = 0;
            lblResumenTotales.Text = "Presione 'Previsualizar Cálculo' para evaluar las asistencias y conceptos del período.";
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnConfirmar.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnConfirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnConfirmar.Enabled = false;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnConfirmar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnConfirmar.ForeColor = System.Drawing.Color.White;
            btnConfirmar.Location = new System.Drawing.Point(909, 4);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new System.Drawing.Size(235, 36);
            btnConfirmar.TabIndex = 1;
            btnConfirmar.Text = "Confirmar y Guardar Liquidación";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += new System.EventHandler(btnConfirmar_Click);
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AllowUserToResizeRows = false;
            dgvDetalle.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.BackgroundColor = System.Drawing.Color.White;
            dgvDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvDetalle.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvDetalle.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvDetalle.ColumnHeadersHeight = 36;
            dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalle.DefaultCellStyle = cellStyle;
            dgvDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvDetalle.EnableHeadersVisualStyles = false;
            dgvDetalle.Location = new System.Drawing.Point(14, 42);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.RowTemplate.Height = 30;
            dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new System.Drawing.Size(1144, 201);
            dgvDetalle.TabIndex = 1;
            // 
            // lblDetalleTitulo
            // 
            lblDetalleTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            lblDetalleTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblDetalleTitulo.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblDetalleTitulo.Location = new System.Drawing.Point(14, 14);
            lblDetalleTitulo.Name = "lblDetalleTitulo";
            lblDetalleTitulo.Size = new System.Drawing.Size(1144, 28);
            lblDetalleTitulo.TabIndex = 0;
            lblDetalleTitulo.Text = "Detalle de Conceptos Aplicados (seleccione un empleado en la grilla superior)";
            // 
            // FrmLiquidacion
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(1204, 701);
            Controls.Add(split);
            Controls.Add(pnlTop);
            MinimumSize = new System.Drawing.Size(1080, 660);
            Name = "FrmLiquidacion";
            Padding = new System.Windows.Forms.Padding(16);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Procesar Liquidación Mensual de Sueldos - Infusiones del Litoral S.A.";
            Load += new System.EventHandler(FrmLiquidacion_Load);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPreview).EndInit();
            pnlAccionesPreview.ResumeLayout(false);
            pnlAccionesPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblMes;
        private System.Windows.Forms.ComboBox cmbMes;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.NumericUpDown nudAnio;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.ComboBox cmbArea;
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.ComboBox cmbEmpleado;
        private System.Windows.Forms.Button btnPrevisualizar;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.DataGridView dgvPreview;
        private System.Windows.Forms.Panel pnlAccionesPreview;
        private System.Windows.Forms.Label lblResumenTotales;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Label lblDetalleTitulo;
        private System.Windows.Forms.DataGridView dgvDetalle;
    }
}
