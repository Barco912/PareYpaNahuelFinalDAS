namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmConceptos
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
            pnlContenido = new System.Windows.Forms.Panel();
            dgvConceptos = new System.Windows.Forms.DataGridView();
            pnlForm = new System.Windows.Forms.Panel();
            lblCodigo = new System.Windows.Forms.Label();
            txtCodigo = new System.Windows.Forms.TextBox();
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblTipo = new System.Windows.Forms.Label();
            cmbTipo = new System.Windows.Forms.ComboBox();
            lblCalculo = new System.Windows.Forms.Label();
            cmbCalculo = new System.Windows.Forms.ComboBox();
            lblValor = new System.Windows.Forms.Label();
            nudValor = new System.Windows.Forms.NumericUpDown();
            chkAplicaATodos = new System.Windows.Forms.CheckBox();
            chkConceptoActivo = new System.Windows.Forms.CheckBox();
            btnNuevo = new System.Windows.Forms.Button();
            btnGuardar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            lblTit = new System.Windows.Forms.Label();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConceptos).BeginInit();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudValor).BeginInit();
            SuspendLayout();
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = System.Drawing.Color.White;
            pnlContenido.Controls.Add(dgvConceptos);
            pnlContenido.Controls.Add(pnlForm);
            pnlContenido.Controls.Add(lblTit);
            pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContenido.Location = new System.Drawing.Point(16, 16);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new System.Windows.Forms.Padding(16);
            pnlContenido.Size = new System.Drawing.Size(972, 569);
            pnlContenido.TabIndex = 0;
            // 
            // dgvConceptos
            // 
            dgvConceptos.AllowUserToAddRows = false;
            dgvConceptos.AllowUserToDeleteRows = false;
            dgvConceptos.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(250, 252, 250);
            dgvConceptos.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvConceptos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvConceptos.BackgroundColor = System.Drawing.Color.White;
            dgvConceptos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvConceptos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvConceptos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Padding = new System.Windows.Forms.Padding(6);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvConceptos.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvConceptos.ColumnHeadersHeight = 36;
            dgvConceptos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 237, 222);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvConceptos.DefaultCellStyle = cellStyle;
            dgvConceptos.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvConceptos.EnableHeadersVisualStyles = false;
            dgvConceptos.Location = new System.Drawing.Point(16, 213);
            dgvConceptos.MultiSelect = false;
            dgvConceptos.Name = "dgvConceptos";
            dgvConceptos.ReadOnly = true;
            dgvConceptos.RowHeadersVisible = false;
            dgvConceptos.RowTemplate.Height = 30;
            dgvConceptos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvConceptos.Size = new System.Drawing.Size(940, 340);
            dgvConceptos.TabIndex = 2;
            dgvConceptos.SelectionChanged += new System.EventHandler(dgvConceptos_SelectionChanged);
            // 
            // pnlForm
            // 
            pnlForm.Controls.Add(lblCodigo);
            pnlForm.Controls.Add(txtCodigo);
            pnlForm.Controls.Add(lblNombre);
            pnlForm.Controls.Add(txtNombre);
            pnlForm.Controls.Add(lblTipo);
            pnlForm.Controls.Add(cmbTipo);
            pnlForm.Controls.Add(lblCalculo);
            pnlForm.Controls.Add(cmbCalculo);
            pnlForm.Controls.Add(lblValor);
            pnlForm.Controls.Add(nudValor);
            pnlForm.Controls.Add(chkAplicaATodos);
            pnlForm.Controls.Add(chkConceptoActivo);
            pnlForm.Controls.Add(btnNuevo);
            pnlForm.Controls.Add(btnGuardar);
            pnlForm.Controls.Add(btnEliminar);
            pnlForm.Dock = System.Windows.Forms.DockStyle.Top;
            pnlForm.Location = new System.Drawing.Point(16, 48);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new System.Drawing.Size(940, 165);
            pnlForm.TabIndex = 1;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new System.Drawing.Point(0, 12);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new System.Drawing.Size(58, 17);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código *:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new System.Drawing.Point(100, 9);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new System.Drawing.Size(140, 23);
            txtCodigo.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new System.Drawing.Point(265, 12);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(64, 17);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre *:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new System.Drawing.Point(345, 9);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(280, 23);
            txtNombre.TabIndex = 3;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new System.Drawing.Point(0, 48);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new System.Drawing.Size(44, 17);
            lblTipo.TabIndex = 4;
            lblTipo.Text = "Tipo *:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Adicional (+)", "Deducción (-)" });
            cmbTipo.Location = new System.Drawing.Point(100, 45);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new System.Drawing.Size(140, 25);
            cmbTipo.TabIndex = 5;
            // 
            // lblCalculo
            // 
            lblCalculo.AutoSize = true;
            lblCalculo.Location = new System.Drawing.Point(265, 48);
            lblCalculo.Name = "lblCalculo";
            lblCalculo.Size = new System.Drawing.Size(58, 17);
            lblCalculo.TabIndex = 6;
            lblCalculo.Text = "Cálculo *:";
            // 
            // cmbCalculo
            // 
            cmbCalculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCalculo.FormattingEnabled = true;
            cmbCalculo.Items.AddRange(new object[] { "Monto Fijo ($)", "Porcentaje (%)" });
            cmbCalculo.Location = new System.Drawing.Point(345, 45);
            cmbCalculo.Name = "cmbCalculo";
            cmbCalculo.Size = new System.Drawing.Size(145, 25);
            cmbCalculo.TabIndex = 7;
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new System.Drawing.Point(510, 48);
            lblValor.Name = "lblValor";
            lblValor.Size = new System.Drawing.Size(49, 17);
            lblValor.TabIndex = 8;
            lblValor.Text = "Valor *:";
            // 
            // nudValor
            // 
            nudValor.DecimalPlaces = 2;
            nudValor.Location = new System.Drawing.Point(570, 45);
            nudValor.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudValor.Name = "nudValor";
            nudValor.Size = new System.Drawing.Size(135, 23);
            nudValor.TabIndex = 9;
            nudValor.ThousandsSeparator = true;
            // 
            // chkAplicaATodos
            // 
            chkAplicaATodos.AutoSize = true;
            chkAplicaATodos.Location = new System.Drawing.Point(100, 82);
            chkAplicaATodos.Name = "chkAplicaATodos";
            chkAplicaATodos.Size = new System.Drawing.Size(344, 21);
            chkAplicaATodos.TabIndex = 10;
            chkAplicaATodos.Text = "Aplica automáticamente a todos los empleados activos";
            chkAplicaATodos.UseVisualStyleBackColor = true;
            // 
            // chkConceptoActivo
            // 
            chkConceptoActivo.AutoSize = true;
            chkConceptoActivo.Checked = true;
            chkConceptoActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            chkConceptoActivo.Location = new System.Drawing.Point(470, 82);
            chkConceptoActivo.Name = "chkConceptoActivo";
            chkConceptoActivo.Size = new System.Drawing.Size(118, 21);
            chkConceptoActivo.TabIndex = 11;
            chkConceptoActivo.Text = "Concepto activo";
            chkConceptoActivo.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnNuevo.ForeColor = System.Drawing.Color.White;
            btnNuevo.Location = new System.Drawing.Point(0, 118);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new System.Drawing.Size(95, 34);
            btnNuevo.TabIndex = 12;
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
            btnGuardar.Location = new System.Drawing.Point(103, 118);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(155, 34);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar Concepto";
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
            btnEliminar.Location = new System.Drawing.Point(266, 118);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(165, 34);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar / Desactivar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += new System.EventHandler(btnEliminar_Click);
            // 
            // lblTit
            // 
            lblTit.Dock = System.Windows.Forms.DockStyle.Top;
            lblTit.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            lblTit.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblTit.Location = new System.Drawing.Point(16, 16);
            lblTit.Name = "lblTit";
            lblTit.Size = new System.Drawing.Size(940, 32);
            lblTit.TabIndex = 0;
            lblTit.Text = "ABM de Conceptos Salariales (Adicionales y Deducciones)";
            // 
            // FrmConceptos
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(1004, 601);
            Controls.Add(pnlContenido);
            MinimumSize = new System.Drawing.Size(920, 580);
            Name = "FrmConceptos";
            Padding = new System.Windows.Forms.Padding(16);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Administración de Conceptos Salariales - Infusiones del Litoral S.A.";
            Load += new System.EventHandler(FrmConceptos_Load);
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvConceptos).EndInit();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudValor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblTit;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblCalculo;
        private System.Windows.Forms.ComboBox cmbCalculo;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.NumericUpDown nudValor;
        private System.Windows.Forms.CheckBox chkAplicaATodos;
        private System.Windows.Forms.CheckBox chkConceptoActivo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dgvConceptos;
    }
}
