namespace PareYpaNahuelFinalDAS.UI
{
    partial class FrmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            menu = new MenuStrip();
            mnuOrg = new ToolStripMenuItem();
            mnuAreasRoles = new ToolStripMenuItem();
            mnuEmpleados = new ToolStripMenuItem();
            mnuParam = new ToolStripMenuItem();
            mnuConceptos = new ToolStripMenuItem();
            mnuFeriados = new ToolStripMenuItem();
            mnuAsist = new ToolStripMenuItem();
            mnuImportar = new ToolStripMenuItem();
            mnuLiq = new ToolStripMenuItem();
            mnuLiquidar = new ToolStripMenuItem();
            mnuConsultar = new ToolStripMenuItem();
            mnuSistema = new ToolStripMenuItem();
            mnuConfigBd = new ToolStripMenuItem();
            mnuSep = new ToolStripSeparator();
            mnuSalir = new ToolStripMenuItem();
            pnlSidebar = new Panel();
            pnlNavBotones = new FlowLayoutPanel();
            btnNavAreasRoles = new Button();
            btnNavEmpleados = new Button();
            btnNavConceptos = new Button();
            btnNavFeriados = new Button();
            btnNavImportar = new Button();
            btnNavLiquidar = new Button();
            btnNavConsultar = new Button();
            pnlBottomSidebar = new Panel();
            btnConfigBd = new Button();
            pnlMarca = new Panel();
            lblMarcaTit = new Label();
            lblMarcaSub = new Label();
            pnlHeader = new Panel();
            lblTitulo = new Label();
            lblConexion = new Label();
            pnlHeaderBorde = new Panel();
            pnlDashboard = new Panel();
            layout = new TableLayoutPanel();
            pnlIntro = new Panel();
            lblIntroTit = new Label();
            lblIntroSub = new Label();
            flowKpis = new FlowLayoutPanel();
            cardAreas = new Panel();
            barAreas = new Panel();
            lblAreasTit = new Label();
            lblAreasVal = new Label();
            cardRoles = new Panel();
            barRoles = new Panel();
            lblRolesTit = new Label();
            lblRolesVal = new Label();
            cardEmpleados = new Panel();
            barEmpleados = new Panel();
            lblEmpleadosTit = new Label();
            lblEmpleadosVal = new Label();
            cardConceptos = new Panel();
            barConceptos = new Panel();
            lblConceptosTit = new Label();
            lblConceptosVal = new Label();
            cardAsistencias = new Panel();
            barAsistencias = new Panel();
            lblAsistenciasTit = new Label();
            lblAsistenciasVal = new Label();
            cardLiquidaciones = new Panel();
            barLiquidaciones = new Panel();
            lblLiquidacionesTit = new Label();
            lblLiquidacionesVal = new Label();
            cardNeto = new Panel();
            barNeto = new Panel();
            lblNetoTit = new Label();
            lblNetoMesVal = new Label();
            grpAcciones = new GroupBox();
            flowAcciones = new FlowLayoutPanel();
            btnAccAreas = new Button();
            btnAccEmpleados = new Button();
            btnAccConceptos = new Button();
            btnAccFeriados = new Button();
            btnAccImportar = new Button();
            btnAccLiquidar = new Button();
            btnAccConsultar = new Button();
            grpReglas = new GroupBox();
            lblReglas = new Label();
            menu.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlNavBotones.SuspendLayout();
            pnlBottomSidebar.SuspendLayout();
            pnlMarca.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlDashboard.SuspendLayout();
            layout.SuspendLayout();
            pnlIntro.SuspendLayout();
            flowKpis.SuspendLayout();
            cardAreas.SuspendLayout();
            cardRoles.SuspendLayout();
            cardEmpleados.SuspendLayout();
            cardConceptos.SuspendLayout();
            cardAsistencias.SuspendLayout();
            cardLiquidaciones.SuspendLayout();
            cardNeto.SuspendLayout();
            grpAcciones.SuspendLayout();
            flowAcciones.SuspendLayout();
            grpReglas.SuspendLayout();
            SuspendLayout();
            // 
            // menu
            // 
            menu.BackColor = Color.White;
            menu.Font = new Font("Segoe UI", 9.5F);
            menu.Items.AddRange(new ToolStripItem[] { mnuOrg, mnuParam, mnuAsist, mnuLiq, mnuSistema });
            menu.Location = new Point(0, 0);
            menu.Name = "menu";
            menu.Size = new Size(1224, 25);
            menu.TabIndex = 0;
            // 
            // mnuOrg
            // 
            mnuOrg.DropDownItems.AddRange(new ToolStripItem[] { mnuAreasRoles, mnuEmpleados });
            mnuOrg.Name = "mnuOrg";
            mnuOrg.Size = new Size(97, 21);
            mnuOrg.Text = "Organización";
            // 
            // mnuAreasRoles
            // 
            mnuAreasRoles.Name = "mnuAreasRoles";
            mnuAreasRoles.Size = new Size(282, 22);
            mnuAreasRoles.Text = "Áreas y Roles";
            mnuAreasRoles.Click += AbrirAreasRoles;
            // 
            // mnuEmpleados
            // 
            mnuEmpleados.Name = "mnuEmpleados";
            mnuEmpleados.Size = new Size(282, 22);
            mnuEmpleados.Text = "Empleados y Conceptos Asignados";
            mnuEmpleados.Click += AbrirEmpleados;
            // 
            // mnuParam
            // 
            mnuParam.DropDownItems.AddRange(new ToolStripItem[] { mnuConceptos, mnuFeriados });
            mnuParam.Name = "mnuParam";
            mnuParam.Size = new Size(159, 21);
            mnuParam.Text = "Conceptos y Calendario";
            // 
            // mnuConceptos
            // 
            mnuConceptos.Name = "mnuConceptos";
            mnuConceptos.Size = new Size(362, 22);
            mnuConceptos.Text = "Conceptos Salariales (Adicionales / Deducciones)";
            mnuConceptos.Click += AbrirConceptos;
            // 
            // mnuFeriados
            // 
            mnuFeriados.Name = "mnuFeriados";
            mnuFeriados.Size = new Size(362, 22);
            mnuFeriados.Text = "Calendario de Feriados";
            mnuFeriados.Click += AbrirFeriados;
            // 
            // mnuAsist
            // 
            mnuAsist.DropDownItems.AddRange(new ToolStripItem[] { mnuImportar });
            mnuAsist.Name = "mnuAsist";
            mnuAsist.Size = new Size(77, 21);
            mnuAsist.Text = "Asistencia";
            // 
            // mnuImportar
            // 
            mnuImportar.Name = "mnuImportar";
            mnuImportar.Size = new Size(260, 22);
            mnuImportar.Text = "Importar Excel y Ver Asistencias";
            mnuImportar.Click += AbrirImportar;
            // 
            // mnuLiq
            // 
            mnuLiq.DropDownItems.AddRange(new ToolStripItem[] { mnuLiquidar, mnuConsultar });
            mnuLiq.Name = "mnuLiq";
            mnuLiq.Size = new Size(155, 21);
            mnuLiq.Text = "Liquidación de Sueldos";
            // 
            // mnuLiquidar
            // 
            mnuLiquidar.Name = "mnuLiquidar";
            mnuLiquidar.Size = new Size(274, 22);
            mnuLiquidar.Text = "Procesar Liquidación Mensual";
            mnuLiquidar.Click += AbrirLiquidacion;
            // 
            // mnuConsultar
            // 
            mnuConsultar.Name = "mnuConsultar";
            mnuConsultar.Size = new Size(274, 22);
            mnuConsultar.Text = "Consultar Liquidaciones y Recibos";
            mnuConsultar.Click += AbrirConsultar;
            // 
            // mnuSistema
            // 
            mnuSistema.DropDownItems.AddRange(new ToolStripItem[] { mnuConfigBd, mnuSep, mnuSalir });
            mnuSistema.Name = "mnuSistema";
            mnuSistema.Size = new Size(65, 21);
            mnuSistema.Text = "Sistema";
            // 
            // mnuConfigBd
            // 
            mnuConfigBd.Name = "mnuConfigBd";
            mnuConfigBd.Size = new Size(206, 22);
            mnuConfigBd.Text = "Configurar SQL Server";
            mnuConfigBd.Click += btnConfigBd_Click;
            // 
            // mnuSep
            // 
            mnuSep.Name = "mnuSep";
            mnuSep.Size = new Size(203, 6);
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(206, 22);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(24, 34, 45);
            pnlSidebar.Controls.Add(pnlNavBotones);
            pnlSidebar.Controls.Add(pnlBottomSidebar);
            pnlSidebar.Controls.Add(pnlMarca);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 25);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 696);
            pnlSidebar.TabIndex = 1;
            // 
            // pnlNavBotones
            // 
            pnlNavBotones.Controls.Add(btnNavAreasRoles);
            pnlNavBotones.Controls.Add(btnNavEmpleados);
            pnlNavBotones.Controls.Add(btnNavConceptos);
            pnlNavBotones.Controls.Add(btnNavFeriados);
            pnlNavBotones.Controls.Add(btnNavImportar);
            pnlNavBotones.Controls.Add(btnNavLiquidar);
            pnlNavBotones.Controls.Add(btnNavConsultar);
            pnlNavBotones.Dock = DockStyle.Fill;
            pnlNavBotones.FlowDirection = FlowDirection.TopDown;
            pnlNavBotones.Location = new Point(0, 88);
            pnlNavBotones.Name = "pnlNavBotones";
            pnlNavBotones.Padding = new Padding(0, 12, 0, 12);
            pnlNavBotones.Size = new Size(240, 550);
            pnlNavBotones.TabIndex = 1;
            pnlNavBotones.WrapContents = false;
            // 
            // btnNavAreasRoles
            // 
            btnNavAreasRoles.BackColor = Color.FromArgb(24, 34, 45);
            btnNavAreasRoles.Cursor = Cursors.Hand;
            btnNavAreasRoles.FlatAppearance.BorderSize = 0;
            btnNavAreasRoles.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 52, 68);
            btnNavAreasRoles.FlatStyle = FlatStyle.Flat;
            btnNavAreasRoles.Font = new Font("Segoe UI", 10F);
            btnNavAreasRoles.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavAreasRoles.Location = new Point(0, 14);
            btnNavAreasRoles.Margin = new Padding(0, 2, 0, 2);
            btnNavAreasRoles.Name = "btnNavAreasRoles";
            btnNavAreasRoles.Padding = new Padding(12, 0, 0, 0);
            btnNavAreasRoles.Size = new Size(240, 44);
            btnNavAreasRoles.TabIndex = 0;
            btnNavAreasRoles.Text = "  Áreas y Roles";
            btnNavAreasRoles.TextAlign = ContentAlignment.MiddleLeft;
            btnNavAreasRoles.UseVisualStyleBackColor = false;
            btnNavAreasRoles.Click += AbrirAreasRoles;
            // 
            // btnNavEmpleados
            // 
            btnNavEmpleados.BackColor = Color.FromArgb(24, 34, 45);
            btnNavEmpleados.Cursor = Cursors.Hand;
            btnNavEmpleados.FlatAppearance.BorderSize = 0;
            btnNavEmpleados.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 52, 68);
            btnNavEmpleados.FlatStyle = FlatStyle.Flat;
            btnNavEmpleados.Font = new Font("Segoe UI", 10F);
            btnNavEmpleados.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavEmpleados.Location = new Point(0, 62);
            btnNavEmpleados.Margin = new Padding(0, 2, 0, 2);
            btnNavEmpleados.Name = "btnNavEmpleados";
            btnNavEmpleados.Padding = new Padding(12, 0, 0, 0);
            btnNavEmpleados.Size = new Size(240, 44);
            btnNavEmpleados.TabIndex = 1;
            btnNavEmpleados.Text = "  Empleados";
            btnNavEmpleados.TextAlign = ContentAlignment.MiddleLeft;
            btnNavEmpleados.UseVisualStyleBackColor = false;
            btnNavEmpleados.Click += AbrirEmpleados;
            // 
            // btnNavConceptos
            // 
            btnNavConceptos.BackColor = Color.FromArgb(24, 34, 45);
            btnNavConceptos.Cursor = Cursors.Hand;
            btnNavConceptos.FlatAppearance.BorderSize = 0;
            btnNavConceptos.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 52, 68);
            btnNavConceptos.FlatStyle = FlatStyle.Flat;
            btnNavConceptos.Font = new Font("Segoe UI", 10F);
            btnNavConceptos.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavConceptos.Location = new Point(0, 110);
            btnNavConceptos.Margin = new Padding(0, 2, 0, 2);
            btnNavConceptos.Name = "btnNavConceptos";
            btnNavConceptos.Padding = new Padding(12, 0, 0, 0);
            btnNavConceptos.Size = new Size(240, 44);
            btnNavConceptos.TabIndex = 2;
            btnNavConceptos.Text = "  Conceptos Salariales";
            btnNavConceptos.TextAlign = ContentAlignment.MiddleLeft;
            btnNavConceptos.UseVisualStyleBackColor = false;
            btnNavConceptos.Click += AbrirConceptos;
            // 
            // btnNavFeriados
            // 
            btnNavFeriados.BackColor = Color.FromArgb(24, 34, 45);
            btnNavFeriados.Cursor = Cursors.Hand;
            btnNavFeriados.FlatAppearance.BorderSize = 0;
            btnNavFeriados.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 52, 68);
            btnNavFeriados.FlatStyle = FlatStyle.Flat;
            btnNavFeriados.Font = new Font("Segoe UI", 10F);
            btnNavFeriados.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavFeriados.Location = new Point(0, 158);
            btnNavFeriados.Margin = new Padding(0, 2, 0, 2);
            btnNavFeriados.Name = "btnNavFeriados";
            btnNavFeriados.Padding = new Padding(12, 0, 0, 0);
            btnNavFeriados.Size = new Size(240, 44);
            btnNavFeriados.TabIndex = 3;
            btnNavFeriados.Text = "  Feriados";
            btnNavFeriados.TextAlign = ContentAlignment.MiddleLeft;
            btnNavFeriados.UseVisualStyleBackColor = false;
            btnNavFeriados.Click += AbrirFeriados;
            // 
            // btnNavImportar
            // 
            btnNavImportar.BackColor = Color.FromArgb(24, 34, 45);
            btnNavImportar.Cursor = Cursors.Hand;
            btnNavImportar.FlatAppearance.BorderSize = 0;
            btnNavImportar.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 52, 68);
            btnNavImportar.FlatStyle = FlatStyle.Flat;
            btnNavImportar.Font = new Font("Segoe UI", 10F);
            btnNavImportar.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavImportar.Location = new Point(0, 206);
            btnNavImportar.Margin = new Padding(0, 2, 0, 2);
            btnNavImportar.Name = "btnNavImportar";
            btnNavImportar.Padding = new Padding(12, 0, 0, 0);
            btnNavImportar.Size = new Size(240, 44);
            btnNavImportar.TabIndex = 4;
            btnNavImportar.Text = "  Asistencias y Excel";
            btnNavImportar.TextAlign = ContentAlignment.MiddleLeft;
            btnNavImportar.UseVisualStyleBackColor = false;
            btnNavImportar.Click += AbrirImportar;
            // 
            // btnNavLiquidar
            // 
            btnNavLiquidar.BackColor = Color.FromArgb(24, 34, 45);
            btnNavLiquidar.Cursor = Cursors.Hand;
            btnNavLiquidar.FlatAppearance.BorderSize = 0;
            btnNavLiquidar.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 52, 68);
            btnNavLiquidar.FlatStyle = FlatStyle.Flat;
            btnNavLiquidar.Font = new Font("Segoe UI", 10F);
            btnNavLiquidar.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavLiquidar.Location = new Point(0, 254);
            btnNavLiquidar.Margin = new Padding(0, 2, 0, 2);
            btnNavLiquidar.Name = "btnNavLiquidar";
            btnNavLiquidar.Padding = new Padding(12, 0, 0, 0);
            btnNavLiquidar.Size = new Size(240, 44);
            btnNavLiquidar.TabIndex = 5;
            btnNavLiquidar.Text = "  Procesar Liquidación";
            btnNavLiquidar.TextAlign = ContentAlignment.MiddleLeft;
            btnNavLiquidar.UseVisualStyleBackColor = false;
            btnNavLiquidar.Click += AbrirLiquidacion;
            // 
            // btnNavConsultar
            // 
            btnNavConsultar.BackColor = Color.FromArgb(24, 34, 45);
            btnNavConsultar.Cursor = Cursors.Hand;
            btnNavConsultar.FlatAppearance.BorderSize = 0;
            btnNavConsultar.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 52, 68);
            btnNavConsultar.FlatStyle = FlatStyle.Flat;
            btnNavConsultar.Font = new Font("Segoe UI", 10F);
            btnNavConsultar.ForeColor = Color.FromArgb(226, 232, 240);
            btnNavConsultar.Location = new Point(0, 302);
            btnNavConsultar.Margin = new Padding(0, 2, 0, 2);
            btnNavConsultar.Name = "btnNavConsultar";
            btnNavConsultar.Padding = new Padding(12, 0, 0, 0);
            btnNavConsultar.Size = new Size(240, 44);
            btnNavConsultar.TabIndex = 6;
            btnNavConsultar.Text = "  Consultar Liquidaciones";
            btnNavConsultar.TextAlign = ContentAlignment.MiddleLeft;
            btnNavConsultar.UseVisualStyleBackColor = false;
            btnNavConsultar.Click += AbrirConsultar;
            // 
            // pnlBottomSidebar
            // 
            pnlBottomSidebar.Controls.Add(btnConfigBd);
            pnlBottomSidebar.Dock = DockStyle.Bottom;
            pnlBottomSidebar.Location = new Point(0, 638);
            pnlBottomSidebar.Name = "pnlBottomSidebar";
            pnlBottomSidebar.Padding = new Padding(12);
            pnlBottomSidebar.Size = new Size(240, 58);
            pnlBottomSidebar.TabIndex = 2;
            // 
            // btnConfigBd
            // 
            btnConfigBd.BackColor = Color.FromArgb(51, 65, 85);
            btnConfigBd.Cursor = Cursors.Hand;
            btnConfigBd.FlatAppearance.BorderSize = 0;
            btnConfigBd.FlatStyle = FlatStyle.Flat;
            btnConfigBd.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnConfigBd.ForeColor = Color.White;
            btnConfigBd.Location = new Point(12, 12);
            btnConfigBd.Name = "btnConfigBd";
            btnConfigBd.Size = new Size(216, 34);
            btnConfigBd.TabIndex = 0;
            btnConfigBd.Text = "Configurar SQL Server";
            btnConfigBd.UseVisualStyleBackColor = false;
            btnConfigBd.Click += btnConfigBd_Click;
            // 
            // pnlMarca
            // 
            pnlMarca.BackColor = Color.FromArgb(27, 94, 32);
            pnlMarca.Controls.Add(lblMarcaTit);
            pnlMarca.Controls.Add(lblMarcaSub);
            pnlMarca.Dock = DockStyle.Top;
            pnlMarca.Location = new Point(0, 0);
            pnlMarca.Name = "pnlMarca";
            pnlMarca.Padding = new Padding(14);
            pnlMarca.Size = new Size(240, 88);
            pnlMarca.TabIndex = 0;
            // 
            // lblMarcaTit
            // 
            lblMarcaTit.AutoSize = true;
            lblMarcaTit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMarcaTit.ForeColor = Color.White;
            lblMarcaTit.Location = new Point(14, 16);
            lblMarcaTit.Name = "lblMarcaTit";
            lblMarcaTit.Size = new Size(177, 19);
            lblMarcaTit.TabIndex = 0;
            lblMarcaTit.Text = "INFUSIONES DEL LITORAL";
            // 
            // lblMarcaSub
            // 
            lblMarcaSub.AutoSize = true;
            lblMarcaSub.Font = new Font("Segoe UI", 9F);
            lblMarcaSub.ForeColor = Color.FromArgb(220, 252, 231);
            lblMarcaSub.Location = new Point(14, 44);
            lblMarcaSub.Name = "lblMarcaSub";
            lblMarcaSub.Size = new Size(129, 15);
            lblMarcaSub.TabIndex = 1;
            lblMarcaSub.Text = "Liquidación de Sueldos";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblConexion);
            pnlHeader.Controls.Add(pnlHeaderBorde);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(240, 25);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 0, 20, 0);
            pnlHeader.Size = new Size(984, 50);
            pnlHeader.TabIndex = 2;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(138, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Panel Principal";
            // 
            // lblConexion
            // 
            lblConexion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblConexion.AutoSize = true;
            lblConexion.Font = new Font("Segoe UI", 9F);
            lblConexion.ForeColor = Color.FromArgb(27, 94, 32);
            lblConexion.Location = new Point(680, 16);
            lblConexion.Name = "lblConexion";
            lblConexion.Size = new Size(291, 15);
            lblConexion.TabIndex = 1;
            lblConexion.Text = "SQL Server: .\\SQLEXPRESS | BD: LiquidacionSueldosDB";
            lblConexion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlHeaderBorde
            // 
            pnlHeaderBorde.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderBorde.Dock = DockStyle.Bottom;
            pnlHeaderBorde.Location = new Point(20, 49);
            pnlHeaderBorde.Name = "pnlHeaderBorde";
            pnlHeaderBorde.Size = new Size(944, 1);
            pnlHeaderBorde.TabIndex = 2;
            // 
            // pnlDashboard
            // 
            pnlDashboard.AutoScroll = true;
            pnlDashboard.BackColor = Color.FromArgb(244, 246, 249);
            pnlDashboard.Controls.Add(layout);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(240, 75);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(24);
            pnlDashboard.Size = new Size(984, 646);
            pnlDashboard.TabIndex = 3;
            // 
            // layout
            // 
            layout.AutoSize = true;
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(pnlIntro, 0, 0);
            layout.Controls.Add(flowKpis, 0, 1);
            layout.Controls.Add(grpAcciones, 0, 2);
            layout.Controls.Add(grpReglas, 0, 3);
            layout.Dock = DockStyle.Top;
            layout.Location = new Point(24, 24);
            layout.Name = "layout";
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.Size = new Size(919, 718);
            layout.TabIndex = 0;
            // 
            // pnlIntro
            // 
            pnlIntro.Controls.Add(lblIntroTit);
            pnlIntro.Controls.Add(lblIntroSub);
            pnlIntro.Dock = DockStyle.Top;
            pnlIntro.Location = new Point(0, 0);
            pnlIntro.Margin = new Padding(0, 0, 0, 16);
            pnlIntro.Name = "pnlIntro";
            pnlIntro.Size = new Size(919, 72);
            pnlIntro.TabIndex = 0;
            // 
            // lblIntroTit
            // 
            lblIntroTit.AutoSize = true;
            lblIntroTit.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
            lblIntroTit.ForeColor = Color.FromArgb(27, 94, 32);
            lblIntroTit.Location = new Point(0, 2);
            lblIntroTit.Name = "lblIntroTit";
            lblIntroTit.Size = new Size(638, 30);
            lblIntroTit.TabIndex = 0;
            lblIntroTit.Text = "Infusiones del Litoral S.A. — Sistema de Liquidación de Sueldos";
            // 
            // lblIntroSub
            // 
            lblIntroSub.AutoSize = true;
            lblIntroSub.Font = new Font("Segoe UI", 10F);
            lblIntroSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblIntroSub.Location = new Point(2, 36);
            lblIntroSub.Name = "lblIntroSub";
            lblIntroSub.Size = new Size(615, 19);
            lblIntroSub.TabIndex = 1;
            lblIntroSub.Text = "Seleccione un módulo desde el menú, la barra lateral o las tarjetas para abrir su ventana de gestión.";
            // 
            // flowKpis
            // 
            flowKpis.AutoSize = true;
            flowKpis.Controls.Add(cardAreas);
            flowKpis.Controls.Add(cardRoles);
            flowKpis.Controls.Add(cardEmpleados);
            flowKpis.Controls.Add(cardConceptos);
            flowKpis.Controls.Add(cardAsistencias);
            flowKpis.Controls.Add(cardLiquidaciones);
            flowKpis.Controls.Add(cardNeto);
            flowKpis.Dock = DockStyle.Top;
            flowKpis.Location = new Point(0, 88);
            flowKpis.Margin = new Padding(0, 0, 0, 18);
            flowKpis.Name = "flowKpis";
            flowKpis.Size = new Size(919, 220);
            flowKpis.TabIndex = 1;
            // 
            // cardAreas
            // 
            cardAreas.BackColor = Color.White;
            cardAreas.Controls.Add(barAreas);
            cardAreas.Controls.Add(lblAreasTit);
            cardAreas.Controls.Add(lblAreasVal);
            cardAreas.Cursor = Cursors.Hand;
            cardAreas.Location = new Point(0, 0);
            cardAreas.Margin = new Padding(0, 0, 14, 14);
            cardAreas.Name = "cardAreas";
            cardAreas.Size = new Size(200, 96);
            cardAreas.TabIndex = 0;
            cardAreas.Click += AbrirAreasRoles;
            // 
            // barAreas
            // 
            barAreas.BackColor = Color.FromArgb(27, 94, 32);
            barAreas.Dock = DockStyle.Left;
            barAreas.Location = new Point(0, 0);
            barAreas.Name = "barAreas";
            barAreas.Size = new Size(6, 96);
            barAreas.TabIndex = 0;
            // 
            // lblAreasTit
            // 
            lblAreasTit.AutoSize = true;
            lblAreasTit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAreasTit.ForeColor = Color.FromArgb(100, 116, 139);
            lblAreasTit.Location = new Point(16, 14);
            lblAreasTit.Name = "lblAreasTit";
            lblAreasTit.Size = new Size(81, 15);
            lblAreasTit.TabIndex = 1;
            lblAreasTit.Text = "Áreas Activas";
            lblAreasTit.Click += AbrirAreasRoles;
            // 
            // lblAreasVal
            // 
            lblAreasVal.AutoSize = true;
            lblAreasVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAreasVal.ForeColor = Color.FromArgb(30, 41, 59);
            lblAreasVal.Location = new Point(16, 40);
            lblAreasVal.Name = "lblAreasVal";
            lblAreasVal.Size = new Size(28, 32);
            lblAreasVal.TabIndex = 2;
            lblAreasVal.Text = "0";
            lblAreasVal.Click += AbrirAreasRoles;
            // 
            // cardRoles
            // 
            cardRoles.BackColor = Color.White;
            cardRoles.Controls.Add(barRoles);
            cardRoles.Controls.Add(lblRolesTit);
            cardRoles.Controls.Add(lblRolesVal);
            cardRoles.Cursor = Cursors.Hand;
            cardRoles.Location = new Point(214, 0);
            cardRoles.Margin = new Padding(0, 0, 14, 14);
            cardRoles.Name = "cardRoles";
            cardRoles.Size = new Size(200, 96);
            cardRoles.TabIndex = 1;
            cardRoles.Click += AbrirAreasRoles;
            // 
            // barRoles
            // 
            barRoles.BackColor = Color.FromArgb(21, 128, 61);
            barRoles.Dock = DockStyle.Left;
            barRoles.Location = new Point(0, 0);
            barRoles.Name = "barRoles";
            barRoles.Size = new Size(6, 96);
            barRoles.TabIndex = 0;
            // 
            // lblRolesTit
            // 
            lblRolesTit.AutoSize = true;
            lblRolesTit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRolesTit.ForeColor = Color.FromArgb(100, 116, 139);
            lblRolesTit.Location = new Point(16, 14);
            lblRolesTit.Name = "lblRolesTit";
            lblRolesTit.Size = new Size(91, 15);
            lblRolesTit.TabIndex = 1;
            lblRolesTit.Text = "Roles / Puestos";
            lblRolesTit.Click += AbrirAreasRoles;
            // 
            // lblRolesVal
            // 
            lblRolesVal.AutoSize = true;
            lblRolesVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRolesVal.ForeColor = Color.FromArgb(30, 41, 59);
            lblRolesVal.Location = new Point(16, 40);
            lblRolesVal.Name = "lblRolesVal";
            lblRolesVal.Size = new Size(28, 32);
            lblRolesVal.TabIndex = 2;
            lblRolesVal.Text = "0";
            lblRolesVal.Click += AbrirAreasRoles;
            // 
            // cardEmpleados
            // 
            cardEmpleados.BackColor = Color.White;
            cardEmpleados.Controls.Add(barEmpleados);
            cardEmpleados.Controls.Add(lblEmpleadosTit);
            cardEmpleados.Controls.Add(lblEmpleadosVal);
            cardEmpleados.Cursor = Cursors.Hand;
            cardEmpleados.Location = new Point(428, 0);
            cardEmpleados.Margin = new Padding(0, 0, 14, 14);
            cardEmpleados.Name = "cardEmpleados";
            cardEmpleados.Size = new Size(200, 96);
            cardEmpleados.TabIndex = 2;
            cardEmpleados.Click += AbrirEmpleados;
            // 
            // barEmpleados
            // 
            barEmpleados.BackColor = Color.FromArgb(3, 105, 161);
            barEmpleados.Dock = DockStyle.Left;
            barEmpleados.Location = new Point(0, 0);
            barEmpleados.Name = "barEmpleados";
            barEmpleados.Size = new Size(6, 96);
            barEmpleados.TabIndex = 0;
            // 
            // lblEmpleadosTit
            // 
            lblEmpleadosTit.AutoSize = true;
            lblEmpleadosTit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpleadosTit.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmpleadosTit.Location = new Point(16, 14);
            lblEmpleadosTit.Name = "lblEmpleadosTit";
            lblEmpleadosTit.Size = new Size(110, 15);
            lblEmpleadosTit.TabIndex = 1;
            lblEmpleadosTit.Text = "Empleados Activos";
            lblEmpleadosTit.Click += AbrirEmpleados;
            // 
            // lblEmpleadosVal
            // 
            lblEmpleadosVal.AutoSize = true;
            lblEmpleadosVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblEmpleadosVal.ForeColor = Color.FromArgb(30, 41, 59);
            lblEmpleadosVal.Location = new Point(16, 40);
            lblEmpleadosVal.Name = "lblEmpleadosVal";
            lblEmpleadosVal.Size = new Size(28, 32);
            lblEmpleadosVal.TabIndex = 2;
            lblEmpleadosVal.Text = "0";
            lblEmpleadosVal.Click += AbrirEmpleados;
            // 
            // cardConceptos
            // 
            cardConceptos.BackColor = Color.White;
            cardConceptos.Controls.Add(barConceptos);
            cardConceptos.Controls.Add(lblConceptosTit);
            cardConceptos.Controls.Add(lblConceptosVal);
            cardConceptos.Cursor = Cursors.Hand;
            cardConceptos.Location = new Point(642, 0);
            cardConceptos.Margin = new Padding(0, 0, 14, 14);
            cardConceptos.Name = "cardConceptos";
            cardConceptos.Size = new Size(200, 96);
            cardConceptos.TabIndex = 3;
            cardConceptos.Click += AbrirConceptos;
            // 
            // barConceptos
            // 
            barConceptos.BackColor = Color.FromArgb(217, 119, 6);
            barConceptos.Dock = DockStyle.Left;
            barConceptos.Location = new Point(0, 0);
            barConceptos.Name = "barConceptos";
            barConceptos.Size = new Size(6, 96);
            barConceptos.TabIndex = 0;
            // 
            // lblConceptosTit
            // 
            lblConceptosTit.AutoSize = true;
            lblConceptosTit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConceptosTit.ForeColor = Color.FromArgb(100, 116, 139);
            lblConceptosTit.Location = new Point(16, 14);
            lblConceptosTit.Name = "lblConceptosTit";
            lblConceptosTit.Size = new Size(109, 15);
            lblConceptosTit.TabIndex = 1;
            lblConceptosTit.Text = "Conceptos Activos";
            lblConceptosTit.Click += AbrirConceptos;
            // 
            // lblConceptosVal
            // 
            lblConceptosVal.AutoSize = true;
            lblConceptosVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblConceptosVal.ForeColor = Color.FromArgb(30, 41, 59);
            lblConceptosVal.Location = new Point(16, 40);
            lblConceptosVal.Name = "lblConceptosVal";
            lblConceptosVal.Size = new Size(28, 32);
            lblConceptosVal.TabIndex = 2;
            lblConceptosVal.Text = "0";
            lblConceptosVal.Click += AbrirConceptos;
            // 
            // cardAsistencias
            // 
            cardAsistencias.BackColor = Color.White;
            cardAsistencias.Controls.Add(barAsistencias);
            cardAsistencias.Controls.Add(lblAsistenciasTit);
            cardAsistencias.Controls.Add(lblAsistenciasVal);
            cardAsistencias.Cursor = Cursors.Hand;
            cardAsistencias.Location = new Point(0, 110);
            cardAsistencias.Margin = new Padding(0, 0, 14, 14);
            cardAsistencias.Name = "cardAsistencias";
            cardAsistencias.Size = new Size(200, 96);
            cardAsistencias.TabIndex = 4;
            cardAsistencias.Click += AbrirImportar;
            // 
            // barAsistencias
            // 
            barAsistencias.BackColor = Color.FromArgb(109, 40, 217);
            barAsistencias.Dock = DockStyle.Left;
            barAsistencias.Location = new Point(0, 0);
            barAsistencias.Name = "barAsistencias";
            barAsistencias.Size = new Size(6, 96);
            barAsistencias.TabIndex = 0;
            // 
            // lblAsistenciasTit
            // 
            lblAsistenciasTit.AutoSize = true;
            lblAsistenciasTit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAsistenciasTit.ForeColor = Color.FromArgb(100, 116, 139);
            lblAsistenciasTit.Location = new Point(16, 14);
            lblAsistenciasTit.Name = "lblAsistenciasTit";
            lblAsistenciasTit.Size = new Size(101, 15);
            lblAsistenciasTit.TabIndex = 1;
            lblAsistenciasTit.Text = "Asistencias (Mes)";
            lblAsistenciasTit.Click += AbrirImportar;
            // 
            // lblAsistenciasVal
            // 
            lblAsistenciasVal.AutoSize = true;
            lblAsistenciasVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAsistenciasVal.ForeColor = Color.FromArgb(30, 41, 59);
            lblAsistenciasVal.Location = new Point(16, 40);
            lblAsistenciasVal.Name = "lblAsistenciasVal";
            lblAsistenciasVal.Size = new Size(28, 32);
            lblAsistenciasVal.TabIndex = 2;
            lblAsistenciasVal.Text = "0";
            lblAsistenciasVal.Click += AbrirImportar;
            // 
            // cardLiquidaciones
            // 
            cardLiquidaciones.BackColor = Color.White;
            cardLiquidaciones.Controls.Add(barLiquidaciones);
            cardLiquidaciones.Controls.Add(lblLiquidacionesTit);
            cardLiquidaciones.Controls.Add(lblLiquidacionesVal);
            cardLiquidaciones.Cursor = Cursors.Hand;
            cardLiquidaciones.Location = new Point(214, 110);
            cardLiquidaciones.Margin = new Padding(0, 0, 14, 14);
            cardLiquidaciones.Name = "cardLiquidaciones";
            cardLiquidaciones.Size = new Size(200, 96);
            cardLiquidaciones.TabIndex = 5;
            cardLiquidaciones.Click += AbrirConsultar;
            // 
            // barLiquidaciones
            // 
            barLiquidaciones.BackColor = Color.FromArgb(15, 118, 110);
            barLiquidaciones.Dock = DockStyle.Left;
            barLiquidaciones.Location = new Point(0, 0);
            barLiquidaciones.Name = "barLiquidaciones";
            barLiquidaciones.Size = new Size(6, 96);
            barLiquidaciones.TabIndex = 0;
            // 
            // lblLiquidacionesTit
            // 
            lblLiquidacionesTit.AutoSize = true;
            lblLiquidacionesTit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLiquidacionesTit.ForeColor = Color.FromArgb(100, 116, 139);
            lblLiquidacionesTit.Location = new Point(16, 14);
            lblLiquidacionesTit.Name = "lblLiquidacionesTit";
            lblLiquidacionesTit.Size = new Size(115, 15);
            lblLiquidacionesTit.TabIndex = 1;
            lblLiquidacionesTit.Text = "Liquidaciones (Mes)";
            lblLiquidacionesTit.Click += AbrirConsultar;
            // 
            // lblLiquidacionesVal
            // 
            lblLiquidacionesVal.AutoSize = true;
            lblLiquidacionesVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLiquidacionesVal.ForeColor = Color.FromArgb(30, 41, 59);
            lblLiquidacionesVal.Location = new Point(16, 40);
            lblLiquidacionesVal.Name = "lblLiquidacionesVal";
            lblLiquidacionesVal.Size = new Size(28, 32);
            lblLiquidacionesVal.TabIndex = 2;
            lblLiquidacionesVal.Text = "0";
            lblLiquidacionesVal.Click += AbrirConsultar;
            // 
            // cardNeto
            // 
            cardNeto.BackColor = Color.White;
            cardNeto.Controls.Add(barNeto);
            cardNeto.Controls.Add(lblNetoTit);
            cardNeto.Controls.Add(lblNetoMesVal);
            cardNeto.Cursor = Cursors.Hand;
            cardNeto.Location = new Point(428, 110);
            cardNeto.Margin = new Padding(0, 0, 14, 14);
            cardNeto.Name = "cardNeto";
            cardNeto.Size = new Size(255, 96);
            cardNeto.TabIndex = 6;
            cardNeto.Click += AbrirConsultar;
            // 
            // barNeto
            // 
            barNeto.BackColor = Color.FromArgb(30, 41, 59);
            barNeto.Dock = DockStyle.Left;
            barNeto.Location = new Point(0, 0);
            barNeto.Name = "barNeto";
            barNeto.Size = new Size(6, 96);
            barNeto.TabIndex = 0;
            // 
            // lblNetoTit
            // 
            lblNetoTit.AutoSize = true;
            lblNetoTit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNetoTit.ForeColor = Color.FromArgb(100, 116, 139);
            lblNetoTit.Location = new Point(16, 14);
            lblNetoTit.Name = "lblNetoTit";
            lblNetoTit.Size = new Size(99, 15);
            lblNetoTit.TabIndex = 1;
            lblNetoTit.Text = "Total Neto (Mes)";
            lblNetoTit.Click += AbrirConsultar;
            // 
            // lblNetoMesVal
            // 
            lblNetoMesVal.AutoSize = true;
            lblNetoMesVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNetoMesVal.ForeColor = Color.FromArgb(30, 41, 59);
            lblNetoMesVal.Location = new Point(16, 40);
            lblNetoMesVal.Name = "lblNetoMesVal";
            lblNetoMesVal.Size = new Size(77, 32);
            lblNetoMesVal.TabIndex = 2;
            lblNetoMesVal.Text = "$0,00";
            lblNetoMesVal.Click += AbrirConsultar;
            // 
            // grpAcciones
            // 
            grpAcciones.BackColor = Color.White;
            grpAcciones.Controls.Add(flowAcciones);
            grpAcciones.Dock = DockStyle.Top;
            grpAcciones.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpAcciones.ForeColor = Color.FromArgb(30, 41, 59);
            grpAcciones.Location = new Point(0, 326);
            grpAcciones.Margin = new Padding(0, 0, 0, 18);
            grpAcciones.Name = "grpAcciones";
            grpAcciones.Padding = new Padding(16);
            grpAcciones.Size = new Size(919, 163);
            grpAcciones.TabIndex = 2;
            grpAcciones.TabStop = false;
            grpAcciones.Text = " Accesos Rápidos (Formularios Independientes) ";
            // 
            // flowAcciones
            // 
            flowAcciones.Controls.Add(btnAccAreas);
            flowAcciones.Controls.Add(btnAccEmpleados);
            flowAcciones.Controls.Add(btnAccConceptos);
            flowAcciones.Controls.Add(btnAccFeriados);
            flowAcciones.Controls.Add(btnAccImportar);
            flowAcciones.Controls.Add(btnAccLiquidar);
            flowAcciones.Controls.Add(btnAccConsultar);
            flowAcciones.Dock = DockStyle.Fill;
            flowAcciones.Location = new Point(16, 35);
            flowAcciones.Name = "flowAcciones";
            flowAcciones.Padding = new Padding(4, 10, 4, 4);
            flowAcciones.Size = new Size(887, 112);
            flowAcciones.TabIndex = 0;
            // 
            // btnAccAreas
            // 
            btnAccAreas.BackColor = Color.FromArgb(27, 94, 32);
            btnAccAreas.Cursor = Cursors.Hand;
            btnAccAreas.FlatAppearance.BorderSize = 0;
            btnAccAreas.FlatStyle = FlatStyle.Flat;
            btnAccAreas.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnAccAreas.ForeColor = Color.White;
            btnAccAreas.Location = new Point(7, 13);
            btnAccAreas.Name = "btnAccAreas";
            btnAccAreas.Size = new Size(145, 38);
            btnAccAreas.TabIndex = 0;
            btnAccAreas.Text = "1. Áreas y Roles";
            btnAccAreas.UseVisualStyleBackColor = false;
            btnAccAreas.Click += AbrirAreasRoles;
            // 
            // btnAccEmpleados
            // 
            btnAccEmpleados.BackColor = Color.FromArgb(3, 105, 161);
            btnAccEmpleados.Cursor = Cursors.Hand;
            btnAccEmpleados.FlatAppearance.BorderSize = 0;
            btnAccEmpleados.FlatStyle = FlatStyle.Flat;
            btnAccEmpleados.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnAccEmpleados.ForeColor = Color.White;
            btnAccEmpleados.Location = new Point(158, 13);
            btnAccEmpleados.Name = "btnAccEmpleados";
            btnAccEmpleados.Size = new Size(130, 38);
            btnAccEmpleados.TabIndex = 1;
            btnAccEmpleados.Text = "2. Empleados";
            btnAccEmpleados.UseVisualStyleBackColor = false;
            btnAccEmpleados.Click += AbrirEmpleados;
            // 
            // btnAccConceptos
            // 
            btnAccConceptos.BackColor = Color.FromArgb(217, 119, 6);
            btnAccConceptos.Cursor = Cursors.Hand;
            btnAccConceptos.FlatAppearance.BorderSize = 0;
            btnAccConceptos.FlatStyle = FlatStyle.Flat;
            btnAccConceptos.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnAccConceptos.ForeColor = Color.White;
            btnAccConceptos.Location = new Point(294, 13);
            btnAccConceptos.Name = "btnAccConceptos";
            btnAccConceptos.Size = new Size(130, 38);
            btnAccConceptos.TabIndex = 2;
            btnAccConceptos.Text = "3. Conceptos";
            btnAccConceptos.UseVisualStyleBackColor = false;
            btnAccConceptos.Click += AbrirConceptos;
            // 
            // btnAccFeriados
            // 
            btnAccFeriados.BackColor = Color.FromArgb(180, 83, 9);
            btnAccFeriados.Cursor = Cursors.Hand;
            btnAccFeriados.FlatAppearance.BorderSize = 0;
            btnAccFeriados.FlatStyle = FlatStyle.Flat;
            btnAccFeriados.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnAccFeriados.ForeColor = Color.White;
            btnAccFeriados.Location = new Point(430, 13);
            btnAccFeriados.Name = "btnAccFeriados";
            btnAccFeriados.Size = new Size(120, 38);
            btnAccFeriados.TabIndex = 3;
            btnAccFeriados.Text = "4. Feriados";
            btnAccFeriados.UseVisualStyleBackColor = false;
            btnAccFeriados.Click += AbrirFeriados;
            // 
            // btnAccImportar
            // 
            btnAccImportar.BackColor = Color.FromArgb(109, 40, 217);
            btnAccImportar.Cursor = Cursors.Hand;
            btnAccImportar.FlatAppearance.BorderSize = 0;
            btnAccImportar.FlatStyle = FlatStyle.Flat;
            btnAccImportar.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnAccImportar.ForeColor = Color.White;
            btnAccImportar.Location = new Point(556, 13);
            btnAccImportar.Name = "btnAccImportar";
            btnAccImportar.Size = new Size(150, 38);
            btnAccImportar.TabIndex = 4;
            btnAccImportar.Text = "5. Importar Excel";
            btnAccImportar.UseVisualStyleBackColor = false;
            btnAccImportar.Click += AbrirImportar;
            // 
            // btnAccLiquidar
            // 
            btnAccLiquidar.BackColor = Color.FromArgb(21, 128, 61);
            btnAccLiquidar.Cursor = Cursors.Hand;
            btnAccLiquidar.FlatAppearance.BorderSize = 0;
            btnAccLiquidar.FlatStyle = FlatStyle.Flat;
            btnAccLiquidar.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnAccLiquidar.ForeColor = Color.White;
            btnAccLiquidar.Location = new Point(712, 13);
            btnAccLiquidar.Name = "btnAccLiquidar";
            btnAccLiquidar.Size = new Size(155, 38);
            btnAccLiquidar.TabIndex = 5;
            btnAccLiquidar.Text = "6. Liquidar Sueldos";
            btnAccLiquidar.UseVisualStyleBackColor = false;
            btnAccLiquidar.Click += AbrirLiquidacion;
            // 
            // btnAccConsultar
            // 
            btnAccConsultar.BackColor = Color.FromArgb(15, 118, 110);
            btnAccConsultar.Cursor = Cursors.Hand;
            btnAccConsultar.FlatAppearance.BorderSize = 0;
            btnAccConsultar.FlatStyle = FlatStyle.Flat;
            btnAccConsultar.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnAccConsultar.ForeColor = Color.White;
            btnAccConsultar.Location = new Point(7, 57);
            btnAccConsultar.Name = "btnAccConsultar";
            btnAccConsultar.Size = new Size(145, 38);
            btnAccConsultar.TabIndex = 6;
            btnAccConsultar.Text = "7. Ver Recibos";
            btnAccConsultar.UseVisualStyleBackColor = false;
            btnAccConsultar.Click += AbrirConsultar;
            // 
            // grpReglas
            // 
            grpReglas.BackColor = Color.White;
            grpReglas.Controls.Add(lblReglas);
            grpReglas.Dock = DockStyle.Top;
            grpReglas.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpReglas.ForeColor = Color.FromArgb(30, 41, 59);
            grpReglas.Location = new Point(3, 510);
            grpReglas.Name = "grpReglas";
            grpReglas.Padding = new Padding(16);
            grpReglas.Size = new Size(913, 205);
            grpReglas.TabIndex = 3;
            grpReglas.TabStop = false;
            grpReglas.Text = " Reglas de Negocio Implementadas ";
            // 
            // lblReglas
            // 
            lblReglas.Dock = DockStyle.Fill;
            lblReglas.Font = new Font("Segoe UI", 9.5F);
            lblReglas.ForeColor = Color.FromArgb(30, 41, 59);
            lblReglas.Location = new Point(16, 35);
            lblReglas.Name = "lblReglas";
            lblReglas.Size = new Size(881, 154);
            lblReglas.TabIndex = 0;
            lblReglas.Text = resources.GetString("lblReglas.Text");
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1224, 721);
            Controls.Add(pnlDashboard);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Controls.Add(menu);
            MainMenuStrip = menu;
            MinimumSize = new Size(1080, 680);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Infusiones del Litoral S.A. — Sistema de Liquidación de Sueldos";
            Load += FrmPrincipal_Load;
            menu.ResumeLayout(false);
            menu.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlNavBotones.ResumeLayout(false);
            pnlBottomSidebar.ResumeLayout(false);
            pnlMarca.ResumeLayout(false);
            pnlMarca.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            layout.ResumeLayout(false);
            layout.PerformLayout();
            pnlIntro.ResumeLayout(false);
            pnlIntro.PerformLayout();
            flowKpis.ResumeLayout(false);
            cardAreas.ResumeLayout(false);
            cardAreas.PerformLayout();
            cardRoles.ResumeLayout(false);
            cardRoles.PerformLayout();
            cardEmpleados.ResumeLayout(false);
            cardEmpleados.PerformLayout();
            cardConceptos.ResumeLayout(false);
            cardConceptos.PerformLayout();
            cardAsistencias.ResumeLayout(false);
            cardAsistencias.PerformLayout();
            cardLiquidaciones.ResumeLayout(false);
            cardLiquidaciones.PerformLayout();
            cardNeto.ResumeLayout(false);
            cardNeto.PerformLayout();
            grpAcciones.ResumeLayout(false);
            flowAcciones.ResumeLayout(false);
            grpReglas.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem mnuOrg;
        private System.Windows.Forms.ToolStripMenuItem mnuAreasRoles;
        private System.Windows.Forms.ToolStripMenuItem mnuEmpleados;
        private System.Windows.Forms.ToolStripMenuItem mnuParam;
        private System.Windows.Forms.ToolStripMenuItem mnuConceptos;
        private System.Windows.Forms.ToolStripMenuItem mnuFeriados;
        private System.Windows.Forms.ToolStripMenuItem mnuAsist;
        private System.Windows.Forms.ToolStripMenuItem mnuImportar;
        private System.Windows.Forms.ToolStripMenuItem mnuLiq;
        private System.Windows.Forms.ToolStripMenuItem mnuLiquidar;
        private System.Windows.Forms.ToolStripMenuItem mnuConsultar;
        private System.Windows.Forms.ToolStripMenuItem mnuSistema;
        private System.Windows.Forms.ToolStripMenuItem mnuConfigBd;
        private System.Windows.Forms.ToolStripSeparator mnuSep;
        private System.Windows.Forms.ToolStripMenuItem mnuSalir;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMarca;
        private System.Windows.Forms.Label lblMarcaTit;
        private System.Windows.Forms.Label lblMarcaSub;
        private System.Windows.Forms.FlowLayoutPanel pnlNavBotones;
        private System.Windows.Forms.Button btnNavAreasRoles;
        private System.Windows.Forms.Button btnNavEmpleados;
        private System.Windows.Forms.Button btnNavConceptos;
        private System.Windows.Forms.Button btnNavFeriados;
        private System.Windows.Forms.Button btnNavImportar;
        private System.Windows.Forms.Button btnNavLiquidar;
        private System.Windows.Forms.Button btnNavConsultar;
        private System.Windows.Forms.Panel pnlBottomSidebar;
        private System.Windows.Forms.Button btnConfigBd;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblConexion;
        private System.Windows.Forms.Panel pnlHeaderBorde;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Panel pnlIntro;
        private System.Windows.Forms.Label lblIntroTit;
        private System.Windows.Forms.Label lblIntroSub;
        private System.Windows.Forms.FlowLayoutPanel flowKpis;
        private System.Windows.Forms.Panel cardAreas;
        private System.Windows.Forms.Panel barAreas;
        private System.Windows.Forms.Label lblAreasTit;
        private System.Windows.Forms.Label lblAreasVal;
        private System.Windows.Forms.Panel cardRoles;
        private System.Windows.Forms.Panel barRoles;
        private System.Windows.Forms.Label lblRolesTit;
        private System.Windows.Forms.Label lblRolesVal;
        private System.Windows.Forms.Panel cardEmpleados;
        private System.Windows.Forms.Panel barEmpleados;
        private System.Windows.Forms.Label lblEmpleadosTit;
        private System.Windows.Forms.Label lblEmpleadosVal;
        private System.Windows.Forms.Panel cardConceptos;
        private System.Windows.Forms.Panel barConceptos;
        private System.Windows.Forms.Label lblConceptosTit;
        private System.Windows.Forms.Label lblConceptosVal;
        private System.Windows.Forms.Panel cardAsistencias;
        private System.Windows.Forms.Panel barAsistencias;
        private System.Windows.Forms.Label lblAsistenciasTit;
        private System.Windows.Forms.Label lblAsistenciasVal;
        private System.Windows.Forms.Panel cardLiquidaciones;
        private System.Windows.Forms.Panel barLiquidaciones;
        private System.Windows.Forms.Label lblLiquidacionesTit;
        private System.Windows.Forms.Label lblLiquidacionesVal;
        private System.Windows.Forms.Panel cardNeto;
        private System.Windows.Forms.Panel barNeto;
        private System.Windows.Forms.Label lblNetoTit;
        private System.Windows.Forms.Label lblNetoMesVal;
        private System.Windows.Forms.GroupBox grpAcciones;
        private System.Windows.Forms.FlowLayoutPanel flowAcciones;
        private System.Windows.Forms.Button btnAccAreas;
        private System.Windows.Forms.Button btnAccEmpleados;
        private System.Windows.Forms.Button btnAccConceptos;
        private System.Windows.Forms.Button btnAccFeriados;
        private System.Windows.Forms.Button btnAccImportar;
        private System.Windows.Forms.Button btnAccLiquidar;
        private System.Windows.Forms.Button btnAccConsultar;
        private System.Windows.Forms.GroupBox grpReglas;
        private System.Windows.Forms.Label lblReglas;
    }
}
