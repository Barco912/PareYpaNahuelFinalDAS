namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmFeriados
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
            dgvFeriados = new System.Windows.Forms.DataGridView();
            pnlForm = new System.Windows.Forms.Panel();
            lblFecha = new System.Windows.Forms.Label();
            dtpFeriado = new System.Windows.Forms.DateTimePicker();
            lblDescripcion = new System.Windows.Forms.Label();
            txtFeriadoDesc = new System.Windows.Forms.TextBox();
            chkFeriadoActivo = new System.Windows.Forms.CheckBox();
            btnNuevo = new System.Windows.Forms.Button();
            btnGuardar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            lblTit = new System.Windows.Forms.Label();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFeriados).BeginInit();
            pnlForm.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = System.Drawing.Color.White;
            pnlContenido.Controls.Add(dgvFeriados);
            pnlContenido.Controls.Add(pnlForm);
            pnlContenido.Controls.Add(lblTit);
            pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContenido.Location = new System.Drawing.Point(16, 16);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new System.Windows.Forms.Padding(16);
            pnlContenido.Size = new System.Drawing.Size(892, 509);
            pnlContenido.TabIndex = 0;
            // 
            // dgvFeriados
            // 
            dgvFeriados.AllowUserToAddRows = false;
            dgvFeriados.AllowUserToDeleteRows = false;
            dgvFeriados.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(250, 252, 250);
            dgvFeriados.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvFeriados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvFeriados.BackgroundColor = System.Drawing.Color.White;
            dgvFeriados.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvFeriados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvFeriados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Padding = new System.Windows.Forms.Padding(6);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvFeriados.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvFeriados.ColumnHeadersHeight = 36;
            dgvFeriados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 237, 222);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvFeriados.DefaultCellStyle = cellStyle;
            dgvFeriados.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvFeriados.EnableHeadersVisualStyles = false;
            dgvFeriados.Location = new System.Drawing.Point(16, 168);
            dgvFeriados.MultiSelect = false;
            dgvFeriados.Name = "dgvFeriados";
            dgvFeriados.ReadOnly = true;
            dgvFeriados.RowHeadersVisible = false;
            dgvFeriados.RowTemplate.Height = 30;
            dgvFeriados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvFeriados.Size = new System.Drawing.Size(860, 325);
            dgvFeriados.TabIndex = 2;
            dgvFeriados.SelectionChanged += new System.EventHandler(dgvFeriados_SelectionChanged);
            // 
            // pnlForm
            // 
            pnlForm.Controls.Add(lblFecha);
            pnlForm.Controls.Add(dtpFeriado);
            pnlForm.Controls.Add(lblDescripcion);
            pnlForm.Controls.Add(txtFeriadoDesc);
            pnlForm.Controls.Add(chkFeriadoActivo);
            pnlForm.Controls.Add(btnNuevo);
            pnlForm.Controls.Add(btnGuardar);
            pnlForm.Controls.Add(btnEliminar);
            pnlForm.Dock = System.Windows.Forms.DockStyle.Top;
            pnlForm.Location = new System.Drawing.Point(16, 48);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new System.Drawing.Size(860, 120);
            pnlForm.TabIndex = 1;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new System.Drawing.Point(0, 12);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new System.Drawing.Size(50, 17);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha *:";
            // 
            // dtpFeriado
            // 
            dtpFeriado.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpFeriado.Location = new System.Drawing.Point(95, 9);
            dtpFeriado.Name = "dtpFeriado";
            dtpFeriado.Size = new System.Drawing.Size(140, 23);
            dtpFeriado.TabIndex = 1;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new System.Drawing.Point(255, 12);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new System.Drawing.Size(86, 17);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Descripción *:";
            // 
            // txtFeriadoDesc
            // 
            txtFeriadoDesc.Location = new System.Drawing.Point(355, 9);
            txtFeriadoDesc.Name = "txtFeriadoDesc";
            txtFeriadoDesc.Size = new System.Drawing.Size(310, 23);
            txtFeriadoDesc.TabIndex = 3;
            // 
            // chkFeriadoActivo
            // 
            chkFeriadoActivo.AutoSize = true;
            chkFeriadoActivo.Checked = true;
            chkFeriadoActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            chkFeriadoActivo.Location = new System.Drawing.Point(680, 11);
            chkFeriadoActivo.Name = "chkFeriadoActivo";
            chkFeriadoActivo.Size = new System.Drawing.Size(108, 21);
            chkFeriadoActivo.TabIndex = 4;
            chkFeriadoActivo.Text = "Feriado activo";
            chkFeriadoActivo.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnNuevo.ForeColor = System.Drawing.Color.White;
            btnNuevo.Location = new System.Drawing.Point(0, 62);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new System.Drawing.Size(95, 34);
            btnNuevo.TabIndex = 5;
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
            btnGuardar.Location = new System.Drawing.Point(103, 62);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(150, 34);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar Feriado";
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
            btnEliminar.Location = new System.Drawing.Point(261, 62);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(145, 34);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar Feriado";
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
            lblTit.Size = new System.Drawing.Size(860, 32);
            lblTit.TabIndex = 0;
            lblTit.Text = "Calendario de Feriados (Las horas trabajadas en feriados se liquidan al 100%)";
            // 
            // FrmFeriados
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(924, 541);
            Controls.Add(pnlContenido);
            MinimumSize = new System.Drawing.Size(860, 520);
            Name = "FrmFeriados";
            Padding = new System.Windows.Forms.Padding(16);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Calendario de Feriados - Infusiones del Litoral S.A.";
            Load += new System.EventHandler(FrmFeriados_Load);
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFeriados).EndInit();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblTit;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFeriado;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtFeriadoDesc;
        private System.Windows.Forms.CheckBox chkFeriadoActivo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dgvFeriados;
    }
}
