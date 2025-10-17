namespace BurgerHouse.App
{
    partial class LoginScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginScreen));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.OrdersManagementStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.NewOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.OrderInformation = new System.Windows.Forms.ToolStripMenuItem();
            this.MaterialManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.NewMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.NewExtraMaterial = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::OOP_HW_Hamburgerci.Properties.Resources.flaming_frame_burger_menu_advertisement_free_vector;
            this.pictureBox1.Location = new System.Drawing.Point(0, 27);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1034, 452);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OrdersManagementStrip,
            this.MaterialManagement});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(14, 4, 0, 4);
            this.menuStrip1.Size = new System.Drawing.Size(1034, 27);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // OrdersManagementStrip
            // 
            this.OrdersManagementStrip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.NewOrder,
            this.OrderInformation});
            this.OrdersManagementStrip.Name = "OrdersManagementStrip";
            this.OrdersManagementStrip.Size = new System.Drawing.Size(123, 19);
            this.OrdersManagementStrip.Text = "Order Management";
            this.OrdersManagementStrip.Click += new System.EventHandler(this.OrdersManagementStrip_Click);
            // 
            // NewOrder
            // 
            this.NewOrder.Name = "NewOrder";
            this.NewOrder.Size = new System.Drawing.Size(170, 22);
            this.NewOrder.Text = "Create an Order";
            this.NewOrder.Click += new System.EventHandler(this.NewOrder_Click);
            // 
            // OrderInformation
            // 
            this.OrderInformation.Name = "OrderInformation";
            this.OrderInformation.Size = new System.Drawing.Size(170, 22);
            this.OrderInformation.Text = "Order Information";
            this.OrderInformation.Click += new System.EventHandler(this.OrderInformation_Click);
            // 
            // MaterialManagement
            // 
            this.MaterialManagement.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.NewMenu,
            this.NewExtraMaterial});
            this.MaterialManagement.Name = "MaterialManagement";
            this.MaterialManagement.Size = new System.Drawing.Size(135, 19);
            this.MaterialManagement.Text = "Product Management";
            this.MaterialManagement.Click += new System.EventHandler(this.MaterialManagement_Click);
            // 
            // NewMenu
            // 
            this.NewMenu.Name = "NewMenu";
            this.NewMenu.Size = new System.Drawing.Size(157, 22);
            this.NewMenu.Text = "Add New Menu";
            this.NewMenu.Click += new System.EventHandler(this.NewMenu_Click);
            // 
            // NewExtraMaterial
            // 
            this.NewExtraMaterial.Name = "NewExtraMaterial";
            this.NewExtraMaterial.Size = new System.Drawing.Size(157, 22);
            this.NewExtraMaterial.Text = "Add New Extra";
            this.NewExtraMaterial.Click += new System.EventHandler(this.NewExtraMaterial_Click);
            // 
            // LoginScreen
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1034, 479);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.Name = "LoginScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login Screen";
            this.Load += new System.EventHandler(this.LoginScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStripMenuItem OrdersManagementStrip;
        private System.Windows.Forms.ToolStripMenuItem NewOrder;
        private System.Windows.Forms.ToolStripMenuItem OrderInformation;
        private System.Windows.Forms.ToolStripMenuItem MaterialManagement;
        private System.Windows.Forms.ToolStripMenuItem NewMenu;
        private System.Windows.Forms.ToolStripMenuItem NewExtraMaterial;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

