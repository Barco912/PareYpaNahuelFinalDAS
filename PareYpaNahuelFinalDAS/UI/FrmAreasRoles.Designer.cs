namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmAreasRoles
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
            dgvAreas = new System.Windows.Forms.DataGridView();
            pnlFormAreas = new System.Windows.Forms.Panel();
            lblAreaNombre = new System.Windows.Forms.Label();
            txtAreaNombre = new System.Windows.Forms.TextBox();
            lblAreaDesc = new System.Windows.Forms.Label();
            txtAreaDesc = new System.Windows.Forms.TextBox();
            chkAreaActiva = new System.Windows.Forms.CheckBox();
            btnNuevaArea = new System.Windows.Forms.Button();
            btnGuardarArea = new System.Windows.Forms.Button();
            btnEliminarArea = new System.Windows.Forms.Button();
            lblTitAreas = new System.Windows.Forms.Label();
            dgvRoles = new System.Windows.Forms.DataGridView();
            pnlFormRoles = new System.Windows.Forms.Panel();
            lblRolArea = new System.Windows.Forms.Label();
            cmbRolArea = new System.Windows.Forms.ComboBox();
            lblRolNombre = new System.Windows.Forms.Label();
            txtRolNombre = new System.Windows.Forms.TextBox();
            lblRolSueldo = new System.Windows.Forms.Label();
            nudRolSueldo = new System.Windows.Forms.NumericUpDown();
            chkRolActivo = new System.Windows.Forms.CheckBox();
            chkFiltrarPorArea = new System.Windows.Forms.CheckBox();
            btnNuevoRol = new System.Windows.Forms.Button();
            btnGuardarRol = new System.Windows.Forms.Button();
            btnEliminarRol = new System.Windows.Forms.Button();
            lblTitRoles = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAreas).BeginInit();
            pnlFormAreas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            pnlFormRoles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRolSueldo).BeginInit();
            SuspendLayout();
            // 
            // split
            // 
            split.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            split.Dock = System.Windows.Forms.DockStyle.Fill;
            split.Location = new System.Drawing.Point(16, 16);
            split.Name = "split";
            // 
            // split.Panel1
            // 
            split.Panel1.BackColor = System.Drawing.Color.White;
            split.Panel1.Controls.Add(dgvAreas);
            split.Panel1.Controls.Add(pnlFormAreas);
            split.Panel1.Controls.Add(lblTitAreas);
            split.Panel1.Padding = new System.Windows.Forms.Padding(14);
            // 
            // split.Panel2
            // 
            split.Panel2.BackColor = System.Drawing.Color.White;
            split.Panel2.Controls.Add(dgvRoles);
            split.Panel2.Controls.Add(pnlFormRoles);
            split.Panel2.Controls.Add(lblTitRoles);
            split.Panel2.Padding = new System.Windows.Forms.Padding(14);
            split.Size = new System.Drawing.Size(1112, 609);
            split.SplitterDistance = 500;
            split.SplitterWidth = 8;
            split.TabIndex = 0;
            // 
            // dgvAreas
            // 
            dgvAreas.AllowUserToAddRows = false;
            dgvAreas.AllowUserToDeleteRows = false;
            dgvAreas.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(250, 252, 250);
            dgvAreas.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvAreas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvAreas.BackgroundColor = System.Drawing.Color.White;
            dgvAreas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvAreas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAreas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Padding = new System.Windows.Forms.Padding(6);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvAreas.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvAreas.ColumnHeadersHeight = 36;
            dgvAreas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 237, 222);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvAreas.DefaultCellStyle = cellStyle;
            dgvAreas.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvAreas.EnableHeadersVisualStyles = false;
            dgvAreas.Location = new System.Drawing.Point(14, 198);
            dgvAreas.MultiSelect = false;
            dgvAreas.Name = "dgvAreas";
            dgvAreas.ReadOnly = true;
            dgvAreas.RowHeadersVisible = false;
            dgvAreas.RowTemplate.Height = 30;
            dgvAreas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvAreas.Size = new System.Drawing.Size(472, 397);
            dgvAreas.TabIndex = 2;
            dgvAreas.SelectionChanged += new System.EventHandler(dgvAreas_SelectionChanged);
            // 
            // pnlFormAreas
            // 
            pnlFormAreas.Controls.Add(lblAreaNombre);
            pnlFormAreas.Controls.Add(txtAreaNombre);
            pnlFormAreas.Controls.Add(lblAreaDesc);
            pnlFormAreas.Controls.Add(txtAreaDesc);
            pnlFormAreas.Controls.Add(chkAreaActiva);
            pnlFormAreas.Controls.Add(btnNuevaArea);
            pnlFormAreas.Controls.Add(btnGuardarArea);
            pnlFormAreas.Controls.Add(btnEliminarArea);
            pnlFormAreas.Dock = System.Windows.Forms.DockStyle.Top;
            pnlFormAreas.Location = new System.Drawing.Point(14, 46);
            pnlFormAreas.Name = "pnlFormAreas";
            pnlFormAreas.Size = new System.Drawing.Size(472, 152);
            pnlFormAreas.TabIndex = 1;
            // 
            // lblAreaNombre
            // 
            lblAreaNombre.AutoSize = true;
            lblAreaNombre.Location = new System.Drawing.Point(0, 10);
            lblAreaNombre.Name = "lblAreaNombre";
            lblAreaNombre.Size = new System.Drawing.Size(112, 17);
            lblAreaNombre.TabIndex = 0;
            lblAreaNombre.Text = "Nombre del Área:";
            // 
            // txtAreaNombre
            // 
            txtAreaNombre.Location = new System.Drawing.Point(125, 7);
            txtAreaNombre.Name = "txtAreaNombre";
            txtAreaNombre.Size = new System.Drawing.Size(260, 23);
            txtAreaNombre.TabIndex = 1;
            // 
            // lblAreaDesc
            // 
            lblAreaDesc.AutoSize = true;
            lblAreaDesc.Location = new System.Drawing.Point(0, 42);
            lblAreaDesc.Name = "lblAreaDesc";
            lblAreaDesc.Size = new System.Drawing.Size(78, 17);
            lblAreaDesc.TabIndex = 2;
            lblAreaDesc.Text = "Descripción:";
            // 
            // txtAreaDesc
            // 
            txtAreaDesc.Location = new System.Drawing.Point(125, 39);
            txtAreaDesc.Name = "txtAreaDesc";
            txtAreaDesc.Size = new System.Drawing.Size(260, 23);
            txtAreaDesc.TabIndex = 3;
            // 
            // chkAreaActiva
            // 
            chkAreaActiva.AutoSize = true;
            chkAreaActiva.Checked = true;
            chkAreaActiva.CheckState = System.Windows.Forms.CheckState.Checked;
            chkAreaActiva.Location = new System.Drawing.Point(125, 70);
            chkAreaActiva.Name = "chkAreaActiva";
            chkAreaActiva.Size = new System.Drawing.Size(92, 21);
            chkAreaActiva.TabIndex = 4;
            chkAreaActiva.Text = "Área activa";
            chkAreaActiva.UseVisualStyleBackColor = true;
            // 
            // btnNuevaArea
            // 
            btnNuevaArea.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnNuevaArea.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevaArea.FlatAppearance.BorderSize = 0;
            btnNuevaArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevaArea.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnNuevaArea.ForeColor = System.Drawing.Color.White;
            btnNuevaArea.Location = new System.Drawing.Point(0, 106);
            btnNuevaArea.Name = "btnNuevaArea";
            btnNuevaArea.Size = new System.Drawing.Size(90, 32);
            btnNuevaArea.TabIndex = 5;
            btnNuevaArea.Text = "Nueva";
            btnNuevaArea.UseVisualStyleBackColor = false;
            btnNuevaArea.Click += new System.EventHandler(btnNuevaArea_Click);
            // 
            // btnGuardarArea
            // 
            btnGuardarArea.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnGuardarArea.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardarArea.FlatAppearance.BorderSize = 0;
            btnGuardarArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardarArea.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnGuardarArea.ForeColor = System.Drawing.Color.White;
            btnGuardarArea.Location = new System.Drawing.Point(98, 106);
            btnGuardarArea.Name = "btnGuardarArea";
            btnGuardarArea.Size = new System.Drawing.Size(125, 32);
            btnGuardarArea.TabIndex = 6;
            btnGuardarArea.Text = "Guardar Área";
            btnGuardarArea.UseVisualStyleBackColor = false;
            btnGuardarArea.Click += new System.EventHandler(btnGuardarArea_Click);
            // 
            // btnEliminarArea
            // 
            btnEliminarArea.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnEliminarArea.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminarArea.FlatAppearance.BorderSize = 0;
            btnEliminarArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminarArea.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnEliminarArea.ForeColor = System.Drawing.Color.White;
            btnEliminarArea.Location = new System.Drawing.Point(231, 106);
            btnEliminarArea.Name = "btnEliminarArea";
            btnEliminarArea.Size = new System.Drawing.Size(130, 32);
            btnEliminarArea.TabIndex = 7;
            btnEliminarArea.Text = "Eliminar / Baja";
            btnEliminarArea.UseVisualStyleBackColor = false;
            btnEliminarArea.Click += new System.EventHandler(btnEliminarArea_Click);
            // 
            // lblTitAreas
            // 
            lblTitAreas.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitAreas.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            lblTitAreas.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblTitAreas.Location = new System.Drawing.Point(14, 14);
            lblTitAreas.Name = "lblTitAreas";
            lblTitAreas.Size = new System.Drawing.Size(472, 32);
            lblTitAreas.TabIndex = 0;
            lblTitAreas.Text = "Administración de Áreas";
            // 
            // dgvRoles
            // 
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.AllowUserToResizeRows = false;
            dgvRoles.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvRoles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.BackgroundColor = System.Drawing.Color.White;
            dgvRoles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvRoles.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRoles.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvRoles.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvRoles.ColumnHeadersHeight = 36;
            dgvRoles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRoles.DefaultCellStyle = cellStyle;
            dgvRoles.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvRoles.EnableHeadersVisualStyles = false;
            dgvRoles.Location = new System.Drawing.Point(14, 231);
            dgvRoles.MultiSelect = false;
            dgvRoles.Name = "dgvRoles";
            dgvRoles.ReadOnly = true;
            dgvRoles.RowHeadersVisible = false;
            dgvRoles.RowTemplate.Height = 30;
            dgvRoles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.Size = new System.Drawing.Size(576, 364);
            dgvRoles.TabIndex = 2;
            dgvRoles.SelectionChanged += new System.EventHandler(dgvRoles_SelectionChanged);
            // 
            // pnlFormRoles
            // 
            pnlFormRoles.Controls.Add(lblRolArea);
            pnlFormRoles.Controls.Add(cmbRolArea);
            pnlFormRoles.Controls.Add(lblRolNombre);
            pnlFormRoles.Controls.Add(txtRolNombre);
            pnlFormRoles.Controls.Add(lblRolSueldo);
            pnlFormRoles.Controls.Add(nudRolSueldo);
            pnlFormRoles.Controls.Add(chkRolActivo);
            pnlFormRoles.Controls.Add(chkFiltrarPorArea);
            pnlFormRoles.Controls.Add(btnNuevoRol);
            pnlFormRoles.Controls.Add(btnGuardarRol);
            pnlFormRoles.Controls.Add(btnEliminarRol);
            pnlFormRoles.Dock = System.Windows.Forms.DockStyle.Top;
            pnlFormRoles.Location = new System.Drawing.Point(14, 46);
            pnlFormRoles.Name = "pnlFormRoles";
            pnlFormRoles.Size = new System.Drawing.Size(576, 185);
            pnlFormRoles.TabIndex = 1;
            // 
            // lblRolArea
            // 
            lblRolArea.AutoSize = true;
            lblRolArea.Location = new System.Drawing.Point(0, 10);
            lblRolArea.Name = "lblRolArea";
            lblRolArea.Size = new System.Drawing.Size(123, 17);
            lblRolArea.TabIndex = 0;
            lblRolArea.Text = "Área perteneciente:";
            // 
            // cmbRolArea
            // 
            cmbRolArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRolArea.FormattingEnabled = true;
            cmbRolArea.Location = new System.Drawing.Point(145, 7);
            cmbRolArea.Name = "cmbRolArea";
            cmbRolArea.Size = new System.Drawing.Size(270, 25);
            cmbRolArea.TabIndex = 1;
            // 
            // lblRolNombre
            // 
            lblRolNombre.AutoSize = true;
            lblRolNombre.Location = new System.Drawing.Point(0, 42);
            lblRolNombre.Name = "lblRolNombre";
            lblRolNombre.Size = new System.Drawing.Size(106, 17);
            lblRolNombre.TabIndex = 2;
            lblRolNombre.Text = "Nombre del Rol:";
            // 
            // txtRolNombre
            // 
            txtRolNombre.Location = new System.Drawing.Point(145, 39);
            txtRolNombre.Name = "txtRolNombre";
            txtRolNombre.Size = new System.Drawing.Size(270, 23);
            txtRolNombre.TabIndex = 3;
            // 
            // lblRolSueldo
            // 
            lblRolSueldo.AutoSize = true;
            lblRolSueldo.Location = new System.Drawing.Point(0, 74);
            lblRolSueldo.Name = "lblRolSueldo";
            lblRolSueldo.Size = new System.Drawing.Size(100, 17);
            lblRolSueldo.TabIndex = 4;
            lblRolSueldo.Text = "Sueldo Base ($):";
            // 
            // nudRolSueldo
            // 
            nudRolSueldo.DecimalPlaces = 2;
            nudRolSueldo.Location = new System.Drawing.Point(145, 71);
            nudRolSueldo.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudRolSueldo.Name = "nudRolSueldo";
            nudRolSueldo.Size = new System.Drawing.Size(170, 23);
            nudRolSueldo.TabIndex = 5;
            nudRolSueldo.ThousandsSeparator = true;
            // 
            // chkRolActivo
            // 
            chkRolActivo.AutoSize = true;
            chkRolActivo.Checked = true;
            chkRolActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            chkRolActivo.Location = new System.Drawing.Point(330, 73);
            chkRolActivo.Name = "chkRolActivo";
            chkRolActivo.Size = new System.Drawing.Size(85, 21);
            chkRolActivo.TabIndex = 6;
            chkRolActivo.Text = "Rol activo";
            chkRolActivo.UseVisualStyleBackColor = true;
            // 
            // chkFiltrarPorArea
            // 
            chkFiltrarPorArea.AutoSize = true;
            chkFiltrarPorArea.Checked = true;
            chkFiltrarPorArea.CheckState = System.Windows.Forms.CheckState.Checked;
            chkFiltrarPorArea.Location = new System.Drawing.Point(0, 106);
            chkFiltrarPorArea.Name = "chkFiltrarPorArea";
            chkFiltrarPorArea.Size = new System.Drawing.Size(344, 21);
            chkFiltrarPorArea.TabIndex = 7;
            chkFiltrarPorArea.Text = "Mostrar solo roles del área seleccionada a la izquierda";
            chkFiltrarPorArea.UseVisualStyleBackColor = true;
            chkFiltrarPorArea.CheckedChanged += new System.EventHandler(chkFiltrarPorArea_CheckedChanged);
            // 
            // btnNuevoRol
            // 
            btnNuevoRol.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnNuevoRol.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevoRol.FlatAppearance.BorderSize = 0;
            btnNuevoRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevoRol.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnNuevoRol.ForeColor = System.Drawing.Color.White;
            btnNuevoRol.Location = new System.Drawing.Point(0, 138);
            btnNuevoRol.Name = "btnNuevoRol";
            btnNuevoRol.Size = new System.Drawing.Size(90, 32);
            btnNuevoRol.TabIndex = 8;
            btnNuevoRol.Text = "Nuevo";
            btnNuevoRol.UseVisualStyleBackColor = false;
            btnNuevoRol.Click += new System.EventHandler(btnNuevoRol_Click);
            // 
            // btnGuardarRol
            // 
            btnGuardarRol.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnGuardarRol.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardarRol.FlatAppearance.BorderSize = 0;
            btnGuardarRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardarRol.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnGuardarRol.ForeColor = System.Drawing.Color.White;
            btnGuardarRol.Location = new System.Drawing.Point(98, 138);
            btnGuardarRol.Name = "btnGuardarRol";
            btnGuardarRol.Size = new System.Drawing.Size(125, 32);
            btnGuardarRol.TabIndex = 9;
            btnGuardarRol.Text = "Guardar Rol";
            btnGuardarRol.UseVisualStyleBackColor = false;
            btnGuardarRol.Click += new System.EventHandler(btnGuardarRol_Click);
            // 
            // btnEliminarRol
            // 
            btnEliminarRol.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnEliminarRol.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminarRol.FlatAppearance.BorderSize = 0;
            btnEliminarRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminarRol.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnEliminarRol.ForeColor = System.Drawing.Color.White;
            btnEliminarRol.Location = new System.Drawing.Point(231, 138);
            btnEliminarRol.Name = "btnEliminarRol";
            btnEliminarRol.Size = new System.Drawing.Size(130, 32);
            btnEliminarRol.TabIndex = 10;
            btnEliminarRol.Text = "Eliminar / Baja";
            btnEliminarRol.UseVisualStyleBackColor = false;
            btnEliminarRol.Click += new System.EventHandler(btnEliminarRol_Click);
            // 
            // lblTitRoles
            // 
            lblTitRoles.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitRoles.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            lblTitRoles.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblTitRoles.Location = new System.Drawing.Point(14, 14);
            lblTitRoles.Name = "lblTitRoles";
            lblTitRoles.Size = new System.Drawing.Size(576, 32);
            lblTitRoles.TabIndex = 0;
            lblTitRoles.Text = "Administración de Roles por Área (Sueldo Base Mensual)";
            // 
            // FrmAreasRoles
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(1144, 641);
            Controls.Add(split);
            MinimumSize = new System.Drawing.Size(1020, 620);
            Name = "FrmAreasRoles";
            Padding = new System.Windows.Forms.Padding(16);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Administración de Áreas y Roles - Infusiones del Litoral S.A.";
            Load += new System.EventHandler(FrmAreasRoles_Load);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAreas).EndInit();
            pnlFormAreas.ResumeLayout(false);
            pnlFormAreas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            pnlFormRoles.ResumeLayout(false);
            pnlFormRoles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRolSueldo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.Label lblTitAreas;
        private System.Windows.Forms.Panel pnlFormAreas;
        private System.Windows.Forms.Label lblAreaNombre;
        private System.Windows.Forms.TextBox txtAreaNombre;
        private System.Windows.Forms.Label lblAreaDesc;
        private System.Windows.Forms.TextBox txtAreaDesc;
        private System.Windows.Forms.CheckBox chkAreaActiva;
        private System.Windows.Forms.Button btnNuevaArea;
        private System.Windows.Forms.Button btnGuardarArea;
        private System.Windows.Forms.Button btnEliminarArea;
        private System.Windows.Forms.DataGridView dgvAreas;
        private System.Windows.Forms.Label lblTitRoles;
        private System.Windows.Forms.Panel pnlFormRoles;
        private System.Windows.Forms.Label lblRolArea;
        private System.Windows.Forms.ComboBox cmbRolArea;
        private System.Windows.Forms.Label lblRolNombre;
        private System.Windows.Forms.TextBox txtRolNombre;
        private System.Windows.Forms.Label lblRolSueldo;
        private System.Windows.Forms.NumericUpDown nudRolSueldo;
        private System.Windows.Forms.CheckBox chkRolActivo;
        private System.Windows.Forms.CheckBox chkFiltrarPorArea;
        private System.Windows.Forms.Button btnNuevoRol;
        private System.Windows.Forms.Button btnGuardarRol;
        private System.Windows.Forms.Button btnEliminarRol;
        private System.Windows.Forms.DataGridView dgvRoles;
    }
}
