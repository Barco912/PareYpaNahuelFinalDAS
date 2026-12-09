namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmConfiguracionBd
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
            lblTitulo = new System.Windows.Forms.Label();
            lblSub = new System.Windows.Forms.Label();
            pnlCampos = new System.Windows.Forms.Panel();
            lblServidor = new System.Windows.Forms.Label();
            txtServidor = new System.Windows.Forms.TextBox();
            btnAutoDetectar = new System.Windows.Forms.Button();
            lblBaseDatos = new System.Windows.Forms.Label();
            txtBaseDatos = new System.Windows.Forms.TextBox();
            chkWindowsAuth = new System.Windows.Forms.CheckBox();
            lblUsuario = new System.Windows.Forms.Label();
            txtUsuario = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            btnProbar = new System.Windows.Forms.Button();
            btnCrearBd = new System.Windows.Forms.Button();
            btnAceptar = new System.Windows.Forms.Button();
            txtLog = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lblTitulo.Location = new System.Drawing.Point(20, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(400, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Conexión a SQL Server (LiquidacionSueldosDB)";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSub.Location = new System.Drawing.Point(20, 44);
            lblSub.Name = "lblSub";
            lblSub.Size = new System.Drawing.Size(470, 17);
            lblSub.TabIndex = 1;
            lblSub.Text = "Configure la instancia de SQL Server o utilice Auto-Detectar y Crear Base de Datos.";
            // 
            // pnlCampos
            // 
            pnlCampos.BackColor = System.Drawing.Color.White;
            pnlCampos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlCampos.Controls.Add(lblServidor);
            pnlCampos.Controls.Add(txtServidor);
            pnlCampos.Controls.Add(btnAutoDetectar);
            pnlCampos.Controls.Add(lblBaseDatos);
            pnlCampos.Controls.Add(txtBaseDatos);
            pnlCampos.Controls.Add(chkWindowsAuth);
            pnlCampos.Controls.Add(lblUsuario);
            pnlCampos.Controls.Add(txtUsuario);
            pnlCampos.Controls.Add(lblPassword);
            pnlCampos.Controls.Add(txtPassword);
            pnlCampos.Location = new System.Drawing.Point(20, 74);
            pnlCampos.Name = "pnlCampos";
            pnlCampos.Size = new System.Drawing.Size(584, 178);
            pnlCampos.TabIndex = 2;
            // 
            // lblServidor
            // 
            lblServidor.AutoSize = true;
            lblServidor.Location = new System.Drawing.Point(16, 18);
            lblServidor.Name = "lblServidor";
            lblServidor.Size = new System.Drawing.Size(120, 17);
            lblServidor.TabIndex = 0;
            lblServidor.Text = "Servidor / Instancia:";
            // 
            // txtServidor
            // 
            txtServidor.Location = new System.Drawing.Point(170, 15);
            txtServidor.Name = "txtServidor";
            txtServidor.Size = new System.Drawing.Size(250, 24);
            txtServidor.TabIndex = 1;
            // 
            // btnAutoDetectar
            // 
            btnAutoDetectar.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            btnAutoDetectar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAutoDetectar.FlatAppearance.BorderSize = 0;
            btnAutoDetectar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAutoDetectar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnAutoDetectar.ForeColor = System.Drawing.Color.White;
            btnAutoDetectar.Location = new System.Drawing.Point(432, 13);
            btnAutoDetectar.Name = "btnAutoDetectar";
            btnAutoDetectar.Size = new System.Drawing.Size(130, 28);
            btnAutoDetectar.TabIndex = 2;
            btnAutoDetectar.Text = "Auto-Detectar";
            btnAutoDetectar.UseVisualStyleBackColor = false;
            btnAutoDetectar.Click += new System.EventHandler(btnAutoDetectar_Click);
            // 
            // lblBaseDatos
            // 
            lblBaseDatos.AutoSize = true;
            lblBaseDatos.Location = new System.Drawing.Point(16, 54);
            lblBaseDatos.Name = "lblBaseDatos";
            lblBaseDatos.Size = new System.Drawing.Size(96, 17);
            lblBaseDatos.TabIndex = 3;
            lblBaseDatos.Text = "Base de Datos:";
            // 
            // txtBaseDatos
            // 
            txtBaseDatos.Location = new System.Drawing.Point(170, 51);
            txtBaseDatos.Name = "txtBaseDatos";
            txtBaseDatos.Size = new System.Drawing.Size(250, 24);
            txtBaseDatos.TabIndex = 4;
            // 
            // chkWindowsAuth
            // 
            chkWindowsAuth.AutoSize = true;
            chkWindowsAuth.Checked = true;
            chkWindowsAuth.CheckState = System.Windows.Forms.CheckState.Checked;
            chkWindowsAuth.Location = new System.Drawing.Point(170, 86);
            chkWindowsAuth.Name = "chkWindowsAuth";
            chkWindowsAuth.Size = new System.Drawing.Size(295, 21);
            chkWindowsAuth.TabIndex = 5;
            chkWindowsAuth.Text = "Autenticación de Windows (Seguridad Integrada)";
            chkWindowsAuth.UseVisualStyleBackColor = true;
            chkWindowsAuth.CheckedChanged += new System.EventHandler(chkWindowsAuth_CheckedChanged);
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new System.Drawing.Point(16, 118);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new System.Drawing.Size(80, 17);
            lblUsuario.TabIndex = 6;
            lblUsuario.Text = "Usuario SQL:";
            // 
            // txtUsuario
            // 
            txtUsuario.Enabled = false;
            txtUsuario.Location = new System.Drawing.Point(170, 115);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new System.Drawing.Size(170, 24);
            txtUsuario.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(352, 118);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(100, 17);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Contraseña SQL:";
            // 
            // txtPassword
            // 
            txtPassword.Enabled = false;
            txtPassword.Location = new System.Drawing.Point(455, 115);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(110, 24);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnProbar
            // 
            btnProbar.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnProbar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnProbar.FlatAppearance.BorderSize = 0;
            btnProbar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnProbar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnProbar.ForeColor = System.Drawing.Color.White;
            btnProbar.Location = new System.Drawing.Point(20, 264);
            btnProbar.Name = "btnProbar";
            btnProbar.Size = new System.Drawing.Size(145, 34);
            btnProbar.TabIndex = 3;
            btnProbar.Text = "Probar Conexión";
            btnProbar.UseVisualStyleBackColor = false;
            btnProbar.Click += new System.EventHandler(btnProbar_Click);
            // 
            // btnCrearBd
            // 
            btnCrearBd.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnCrearBd.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCrearBd.FlatAppearance.BorderSize = 0;
            btnCrearBd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCrearBd.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnCrearBd.ForeColor = System.Drawing.Color.White;
            btnCrearBd.Location = new System.Drawing.Point(175, 264);
            btnCrearBd.Name = "btnCrearBd";
            btnCrearBd.Size = new System.Drawing.Size(185, 34);
            btnCrearBd.TabIndex = 4;
            btnCrearBd.Text = "Crear e Inicializar BD";
            btnCrearBd.UseVisualStyleBackColor = false;
            btnCrearBd.Click += new System.EventHandler(btnCrearBd_Click);
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            btnAceptar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAceptar.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            btnAceptar.ForeColor = System.Drawing.Color.White;
            btnAceptar.Location = new System.Drawing.Point(434, 264);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new System.Drawing.Size(170, 34);
            btnAceptar.TabIndex = 5;
            btnAceptar.Text = "Guardar y Continuar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += new System.EventHandler(btnAceptar_Click);
            // 
            // txtLog
            // 
            txtLog.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            txtLog.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            txtLog.Location = new System.Drawing.Point(20, 310);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtLog.Size = new System.Drawing.Size(584, 155);
            txtLog.TabIndex = 6;
            // 
            // FrmConfiguracionBd
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(624, 481);
            Controls.Add(lblTitulo);
            Controls.Add(lblSub);
            Controls.Add(pnlCampos);
            Controls.Add(btnProbar);
            Controls.Add(btnCrearBd);
            Controls.Add(btnAceptar);
            Controls.Add(txtLog);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConfiguracionBd";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Configuración de Base de Datos - Infusiones del Litoral S.A.";
            Load += new System.EventHandler(FrmConfiguracionBd_Load);
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlCampos;
        private System.Windows.Forms.Label lblServidor;
        private System.Windows.Forms.TextBox txtServidor;
        private System.Windows.Forms.Button btnAutoDetectar;
        private System.Windows.Forms.Label lblBaseDatos;
        private System.Windows.Forms.TextBox txtBaseDatos;
        private System.Windows.Forms.CheckBox chkWindowsAuth;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnProbar;
        private System.Windows.Forms.Button btnCrearBd;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.TextBox txtLog;
    }
}
