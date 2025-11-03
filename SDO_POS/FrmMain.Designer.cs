namespace SDO_POS
{
    partial class FrmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.navigator_sm = new Guna.UI2.WinForms.Guna2Panel();
            this.btnNavigator = new Guna.UI2.WinForms.Guna2Panel();
            this.pctrLogo_sm = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.btnDecollapse = new Guna.UI2.WinForms.Guna2CircleButton();
            this.btncollapse = new Guna.UI2.WinForms.Guna2CircleButton();
            this.pctrLogo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btnSettings = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnExpenses = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnOrders = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnSales = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnProducts = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnCustomers = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnDashboard = new Guna.UI2.WinForms.Guna2GradientButton();
            this.guna2ResizeBox1 = new Guna.UI2.WinForms.Guna2ResizeBox();
            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();
            this.uC_Products1 = new SDO_POS.UC_Products();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctrLogo_sm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctrLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BorderRadius = 10;
            this.pnlSidebar.Controls.Add(this.navigator_sm);
            this.pnlSidebar.Controls.Add(this.btnNavigator);
            this.pnlSidebar.Controls.Add(this.pctrLogo_sm);
            this.pnlSidebar.Controls.Add(this.btnDecollapse);
            this.pnlSidebar.Controls.Add(this.btncollapse);
            this.pnlSidebar.Controls.Add(this.pctrLogo);
            this.pnlSidebar.Controls.Add(this.btnSettings);
            this.pnlSidebar.Controls.Add(this.btnExpenses);
            this.pnlSidebar.Controls.Add(this.btnOrders);
            this.pnlSidebar.Controls.Add(this.btnSales);
            this.pnlSidebar.Controls.Add(this.btnProducts);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.CustomizableEdges.BottomLeft = false;
            this.pnlSidebar.CustomizableEdges.TopLeft = false;
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.pnlSidebar.Size = new System.Drawing.Size(194, 578);
            this.pnlSidebar.TabIndex = 1;
            // 
            // navigator_sm
            // 
            this.navigator_sm.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.navigator_sm.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.navigator_sm.Location = new System.Drawing.Point(1, 133);
            this.navigator_sm.Name = "navigator_sm";
            this.navigator_sm.Size = new System.Drawing.Size(4, 36);
            this.navigator_sm.TabIndex = 1;
            this.navigator_sm.Visible = false;
            // 
            // btnNavigator
            // 
            this.btnNavigator.BackColor = System.Drawing.Color.Transparent;
            this.btnNavigator.BorderColor = System.Drawing.Color.Transparent;
            this.btnNavigator.BorderRadius = 5;
            this.btnNavigator.CustomBorderColor = System.Drawing.Color.Transparent;
            this.btnNavigator.CustomizableEdges.BottomRight = false;
            this.btnNavigator.CustomizableEdges.TopRight = false;
            this.btnNavigator.Enabled = false;
            this.btnNavigator.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.btnNavigator.ForeColor = System.Drawing.Color.Transparent;
            this.btnNavigator.Location = new System.Drawing.Point(156, 145);
            this.btnNavigator.Name = "btnNavigator";
            this.btnNavigator.ShadowDecoration.Color = System.Drawing.Color.Empty;
            this.btnNavigator.Size = new System.Drawing.Size(38, 13);
            this.btnNavigator.TabIndex = 1;
            this.btnNavigator.UseTransparentBackground = true;
            // 
            // pctrLogo_sm
            // 
            this.pctrLogo_sm.BackColor = System.Drawing.Color.Transparent;
            this.pctrLogo_sm.Image = global::SDO_POS.Properties.Resources.mainicon;
            this.pctrLogo_sm.ImageRotate = 0F;
            this.pctrLogo_sm.Location = new System.Drawing.Point(5, 23);
            this.pctrLogo_sm.Name = "pctrLogo_sm";
            this.pctrLogo_sm.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.pctrLogo_sm.Size = new System.Drawing.Size(30, 30);
            this.pctrLogo_sm.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctrLogo_sm.TabIndex = 1;
            this.pctrLogo_sm.TabStop = false;
            this.pctrLogo_sm.UseTransparentBackground = true;
            this.pctrLogo_sm.Visible = false;
            // 
            // btnDecollapse
            // 
            this.btnDecollapse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDecollapse.Animated = true;
            this.btnDecollapse.BackColor = System.Drawing.Color.Transparent;
            this.btnDecollapse.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDecollapse.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDecollapse.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDecollapse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDecollapse.FillColor = System.Drawing.Color.White;
            this.btnDecollapse.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnDecollapse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(244)))));
            this.btnDecollapse.Location = new System.Drawing.Point(3, 535);
            this.btnDecollapse.Name = "btnDecollapse";
            this.btnDecollapse.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnDecollapse.Size = new System.Drawing.Size(32, 32);
            this.btnDecollapse.TabIndex = 8;
            this.btnDecollapse.Text = ">";
            this.btnDecollapse.UseTransparentBackground = true;
            this.btnDecollapse.Visible = false;
            this.btnDecollapse.Click += new System.EventHandler(this.btnDecollapse_Click);
            // 
            // btncollapse
            // 
            this.btncollapse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btncollapse.Animated = true;
            this.btncollapse.BackColor = System.Drawing.Color.Transparent;
            this.btncollapse.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btncollapse.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btncollapse.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btncollapse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btncollapse.FillColor = System.Drawing.Color.White;
            this.btncollapse.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold);
            this.btncollapse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(244)))));
            this.btncollapse.Location = new System.Drawing.Point(157, 535);
            this.btncollapse.Name = "btncollapse";
            this.btncollapse.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btncollapse.Size = new System.Drawing.Size(32, 32);
            this.btncollapse.TabIndex = 8;
            this.btncollapse.Text = ">";
            this.btncollapse.UseTransparentBackground = true;
            this.btncollapse.Click += new System.EventHandler(this.btncollapse_Click);
            // 
            // pctrLogo
            // 
            this.pctrLogo.ImageRotate = 0F;
            this.pctrLogo.Location = new System.Drawing.Point(6, 23);
            this.pctrLogo.Name = "pctrLogo";
            this.pctrLogo.Size = new System.Drawing.Size(182, 76);
            this.pctrLogo.TabIndex = 7;
            this.pctrLogo.TabStop = false;
            // 
            // btnSettings
            // 
            this.btnSettings.Animated = true;
            this.btnSettings.BackColor = System.Drawing.Color.Transparent;
            this.btnSettings.BorderRadius = 10;
            this.btnSettings.CustomizableEdges.BottomLeft = false;
            this.btnSettings.CustomizableEdges.TopLeft = false;
            this.btnSettings.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSettings.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSettings.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSettings.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSettings.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSettings.FillColor = System.Drawing.Color.White;
            this.btnSettings.FillColor2 = System.Drawing.Color.GhostWhite;
            this.btnSettings.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.btnSettings.HoverState.FillColor = System.Drawing.Color.Cyan;
            this.btnSettings.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSettings.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Image = ((System.Drawing.Image)(resources.GetObject("btnSettings.Image")));
            this.btnSettings.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSettings.IndicateFocus = true;
            this.btnSettings.Location = new System.Drawing.Point(0, 398);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(194, 35);
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Text = "Settings";
            this.btnSettings.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSettings.UseTransparentBackground = true;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnExpenses
            // 
            this.btnExpenses.Animated = true;
            this.btnExpenses.BackColor = System.Drawing.Color.Transparent;
            this.btnExpenses.BorderRadius = 10;
            this.btnExpenses.CustomizableEdges.BottomLeft = false;
            this.btnExpenses.CustomizableEdges.TopLeft = false;
            this.btnExpenses.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnExpenses.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnExpenses.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExpenses.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExpenses.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnExpenses.FillColor = System.Drawing.Color.White;
            this.btnExpenses.FillColor2 = System.Drawing.Color.GhostWhite;
            this.btnExpenses.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnExpenses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.btnExpenses.HoverState.FillColor = System.Drawing.Color.Cyan;
            this.btnExpenses.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnExpenses.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnExpenses.Image = ((System.Drawing.Image)(resources.GetObject("btnExpenses.Image")));
            this.btnExpenses.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnExpenses.IndicateFocus = true;
            this.btnExpenses.Location = new System.Drawing.Point(0, 354);
            this.btnExpenses.Name = "btnExpenses";
            this.btnExpenses.Size = new System.Drawing.Size(194, 35);
            this.btnExpenses.TabIndex = 5;
            this.btnExpenses.Text = "Expenses";
            this.btnExpenses.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnExpenses.UseTransparentBackground = true;
            this.btnExpenses.Click += new System.EventHandler(this.btnExpenses_Click);
            // 
            // btnOrders
            // 
            this.btnOrders.Animated = true;
            this.btnOrders.BackColor = System.Drawing.Color.Transparent;
            this.btnOrders.BorderRadius = 10;
            this.btnOrders.CustomizableEdges.BottomLeft = false;
            this.btnOrders.CustomizableEdges.TopLeft = false;
            this.btnOrders.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOrders.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOrders.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOrders.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOrders.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOrders.FillColor = System.Drawing.Color.White;
            this.btnOrders.FillColor2 = System.Drawing.Color.GhostWhite;
            this.btnOrders.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.btnOrders.HoverState.FillColor = System.Drawing.Color.Cyan;
            this.btnOrders.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnOrders.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnOrders.Image = ((System.Drawing.Image)(resources.GetObject("btnOrders.Image")));
            this.btnOrders.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnOrders.IndicateFocus = true;
            this.btnOrders.Location = new System.Drawing.Point(0, 310);
            this.btnOrders.Name = "btnOrders";
            this.btnOrders.Size = new System.Drawing.Size(194, 35);
            this.btnOrders.TabIndex = 4;
            this.btnOrders.Text = "Orders";
            this.btnOrders.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnOrders.UseTransparentBackground = true;
            this.btnOrders.Click += new System.EventHandler(this.btnOrders_Click);
            // 
            // btnSales
            // 
            this.btnSales.Animated = true;
            this.btnSales.BackColor = System.Drawing.Color.Transparent;
            this.btnSales.BorderRadius = 10;
            this.btnSales.CustomizableEdges.BottomLeft = false;
            this.btnSales.CustomizableEdges.TopLeft = false;
            this.btnSales.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSales.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSales.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSales.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSales.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSales.FillColor = System.Drawing.Color.White;
            this.btnSales.FillColor2 = System.Drawing.Color.GhostWhite;
            this.btnSales.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.btnSales.HoverState.FillColor = System.Drawing.Color.Cyan;
            this.btnSales.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSales.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnSales.Image = ((System.Drawing.Image)(resources.GetObject("btnSales.Image")));
            this.btnSales.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSales.IndicateFocus = true;
            this.btnSales.Location = new System.Drawing.Point(0, 266);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(194, 35);
            this.btnSales.TabIndex = 3;
            this.btnSales.Text = "Sales";
            this.btnSales.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSales.UseTransparentBackground = true;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.Animated = true;
            this.btnProducts.BackColor = System.Drawing.Color.Transparent;
            this.btnProducts.BorderRadius = 10;
            this.btnProducts.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.btnProducts.CustomizableEdges.BottomLeft = false;
            this.btnProducts.CustomizableEdges.TopLeft = false;
            this.btnProducts.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnProducts.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnProducts.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnProducts.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnProducts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnProducts.FillColor = System.Drawing.Color.White;
            this.btnProducts.FillColor2 = System.Drawing.Color.GhostWhite;
            this.btnProducts.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.btnProducts.HoverState.FillColor = System.Drawing.Color.Cyan;
            this.btnProducts.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnProducts.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Image = ((System.Drawing.Image)(resources.GetObject("btnProducts.Image")));
            this.btnProducts.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnProducts.IndicateFocus = true;
            this.btnProducts.Location = new System.Drawing.Point(0, 178);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(194, 35);
            this.btnProducts.TabIndex = 2;
            this.btnProducts.Text = "Products";
            this.btnProducts.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnProducts.UseTransparentBackground = true;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.Animated = true;
            this.btnCustomers.BackColor = System.Drawing.Color.Transparent;
            this.btnCustomers.BorderRadius = 10;
            this.btnCustomers.CustomizableEdges.BottomLeft = false;
            this.btnCustomers.CustomizableEdges.TopLeft = false;
            this.btnCustomers.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCustomers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCustomers.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCustomers.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCustomers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCustomers.FillColor = System.Drawing.Color.White;
            this.btnCustomers.FillColor2 = System.Drawing.Color.GhostWhite;
            this.btnCustomers.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnCustomers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.btnCustomers.HoverState.FillColor = System.Drawing.Color.Cyan;
            this.btnCustomers.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCustomers.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Image = ((System.Drawing.Image)(resources.GetObject("btnCustomers.Image")));
            this.btnCustomers.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCustomers.IndicateFocus = true;
            this.btnCustomers.Location = new System.Drawing.Point(0, 222);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(194, 35);
            this.btnCustomers.TabIndex = 1;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCustomers.UseTransparentBackground = true;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.Animated = true;
            this.btnDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnDashboard.BorderRadius = 8;
            this.btnDashboard.CustomizableEdges.BottomLeft = false;
            this.btnDashboard.CustomizableEdges.TopLeft = false;
            this.btnDashboard.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDashboard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDashboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDashboard.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDashboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDashboard.FillColor = System.Drawing.Color.White;
            this.btnDashboard.FillColor2 = System.Drawing.Color.GhostWhite;
            this.btnDashboard.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(172)))), ((int)(((byte)(224)))));
            this.btnDashboard.HoverState.FillColor = System.Drawing.Color.Cyan;
            this.btnDashboard.HoverState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDashboard.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Image = ((System.Drawing.Image)(resources.GetObject("btnDashboard.Image")));
            this.btnDashboard.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDashboard.IndicateFocus = true;
            this.btnDashboard.Location = new System.Drawing.Point(0, 134);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(194, 35);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDashboard.UseTransparentBackground = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // guna2ResizeBox1
            // 
            this.guna2ResizeBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ResizeBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2ResizeBox1.Location = new System.Drawing.Point(779, 562);
            this.guna2ResizeBox1.Name = "guna2ResizeBox1";
            this.guna2ResizeBox1.Size = new System.Drawing.Size(16, 16);
            this.guna2ResizeBox1.TabIndex = 0;
            this.guna2ResizeBox1.TargetControl = this;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.AutoSize = true;
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.BorderThickness = 1;
            this.pnlMain.Controls.Add(this.uC_Products1);
            this.pnlMain.Controls.Add(this.guna2ResizeBox1);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(194, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(795, 578);
            this.pnlMain.TabIndex = 2;
            // 
            // uC_Products1
            // 
            this.uC_Products1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uC_Products1.AutoScroll = true;
            this.uC_Products1.Location = new System.Drawing.Point(0, 0);
            this.uC_Products1.MinimumSize = new System.Drawing.Size(566, 481);
            this.uC_Products1.Name = "uC_Products1";
            this.uC_Products1.Size = new System.Drawing.Size(795, 578);
            this.uC_Products1.TabIndex = 1;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(989, 578);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Anf POS";
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pctrLogo_sm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctrLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private Guna.UI2.WinForms.Guna2GradientButton btnDashboard;
        private Guna.UI2.WinForms.Guna2GradientButton btnSettings;
        private Guna.UI2.WinForms.Guna2GradientButton btnExpenses;
        private Guna.UI2.WinForms.Guna2GradientButton btnOrders;
        private Guna.UI2.WinForms.Guna2GradientButton btnSales;
        private Guna.UI2.WinForms.Guna2GradientButton btnProducts;
        private Guna.UI2.WinForms.Guna2GradientButton btnCustomers;
        private Guna.UI2.WinForms.Guna2PictureBox pctrLogo;
        private Guna.UI2.WinForms.Guna2CircleButton btncollapse;
        private Guna.UI2.WinForms.Guna2CircleButton btnDecollapse;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pctrLogo_sm;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private Guna.UI2.WinForms.Guna2ResizeBox guna2ResizeBox1;
        private Guna.UI2.WinForms.Guna2Panel btnNavigator;
        private Guna.UI2.WinForms.Guna2Panel navigator_sm;
        private UC_Products uC_Products1;
    }
}

