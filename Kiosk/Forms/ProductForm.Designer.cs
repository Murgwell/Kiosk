using System.Windows.Forms;

namespace Kiosk
{
    partial class ProductForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel mainContainer;
        private System.Windows.Forms.Panel categoryPanel;
        private System.Windows.Forms.Panel productPanel;
        private System.Windows.Forms.Panel cartPanel;
        private System.Windows.Forms.Label cartLabel;
        private System.Windows.Forms.ListBox cartListBox;
        private System.Windows.Forms.Button checkoutBtn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainContainer = new System.Windows.Forms.Panel();
            this.categoryPanel = new System.Windows.Forms.Panel();
            this.productPanel = new System.Windows.Forms.Panel();
            this.logoutBtn = new System.Windows.Forms.Button();
            this.exitBtn = new System.Windows.Forms.Button();
            this.cartPanel = new System.Windows.Forms.Panel();
            this.cartLabel = new System.Windows.Forms.Label();
            this.cartListBox = new System.Windows.Forms.ListBox();
            this.checkoutBtn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.mainContainer.SuspendLayout();
            this.cartPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // mainContainer
            // 
            this.mainContainer.Controls.Add(this.categoryPanel);
            this.mainContainer.Controls.Add(this.productPanel);
            this.mainContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainContainer.Location = new System.Drawing.Point(0, 0);
            this.mainContainer.Name = "mainContainer";
            this.mainContainer.Size = new System.Drawing.Size(1000, 600);
            this.mainContainer.TabIndex = 1;
            // 
            // categoryPanel
            // 
            this.categoryPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.categoryPanel.BackColor = System.Drawing.Color.LightGray;
            this.categoryPanel.Location = new System.Drawing.Point(0, 0);
            this.categoryPanel.Name = "categoryPanel";
            this.categoryPanel.Size = new System.Drawing.Size(749, 54);
            this.categoryPanel.TabIndex = 0;
            // 
            // productPanel
            // 
            this.productPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.productPanel.AutoSize = true;
            this.productPanel.BackColor = System.Drawing.Color.White;
            this.productPanel.Location = new System.Drawing.Point(0, 53);
            this.productPanel.Name = "productPanel";
            this.productPanel.Size = new System.Drawing.Size(749, 547);
            this.productPanel.TabIndex = 1;
            this.productPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.productPanel_Paint);
            // 
            // logoutBtn
            // 
            this.logoutBtn.Location = new System.Drawing.Point(137, 29);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Size = new System.Drawing.Size(108, 25);
            this.logoutBtn.TabIndex = 0;
            this.logoutBtn.Text = "Exit";
            this.logoutBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // exitBtn
            // 
            this.exitBtn.Location = new System.Drawing.Point(137, 3);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(108, 25);
            this.exitBtn.TabIndex = 0;
            this.exitBtn.Text = "Logout";
            this.exitBtn.Click += new System.EventHandler(this.logoutBtn_Click);
            // 
            // cartPanel
            // 
            this.cartPanel.BackColor = System.Drawing.Color.LightBlue;
            this.cartPanel.Controls.Add(this.cartLabel);
            this.cartPanel.Controls.Add(this.cartListBox);
            this.cartPanel.Controls.Add(this.checkoutBtn);
            this.cartPanel.Controls.Add(this.logoutBtn);
            this.cartPanel.Controls.Add(this.exitBtn);
            this.cartPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.cartPanel.Location = new System.Drawing.Point(750, 0);
            this.cartPanel.Name = "cartPanel";
            this.cartPanel.Padding = new System.Windows.Forms.Padding(5);
            this.cartPanel.Size = new System.Drawing.Size(250, 600);
            this.cartPanel.TabIndex = 0;
            // 
            // cartLabel
            // 
            this.cartLabel.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.cartLabel.Location = new System.Drawing.Point(5, 5);
            this.cartLabel.Name = "cartLabel";
            this.cartLabel.Size = new System.Drawing.Size(126, 49);
            this.cartLabel.TabIndex = 0;
            this.cartLabel.Text = "Cart";
            this.cartLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cartListBox
            // 
            this.cartListBox.BackColor = System.Drawing.SystemColors.Window;
            this.cartListBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cartListBox.Location = new System.Drawing.Point(5, 57);
            this.cartListBox.Name = "cartListBox";
            this.cartListBox.Size = new System.Drawing.Size(240, 498);
            this.cartListBox.TabIndex = 1;
            this.cartListBox.SelectedIndexChanged += new System.EventHandler(this.cartListBox_SelectedIndexChanged);
            // 
            // checkoutBtn
            // 
            this.checkoutBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.checkoutBtn.Location = new System.Drawing.Point(5, 555);
            this.checkoutBtn.Name = "checkoutBtn";
            this.checkoutBtn.Size = new System.Drawing.Size(240, 40);
            this.checkoutBtn.TabIndex = 2;
            this.checkoutBtn.Text = "Checkout";
            this.checkoutBtn.Click += new System.EventHandler(this.CheckoutBtn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // ProductForm
            // 
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.cartPanel);
            this.Controls.Add(this.mainContainer);
            this.Name = "ProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kiosk - Products";
            this.mainContainer.ResumeLayout(false);
            this.mainContainer.PerformLayout();
            this.cartPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private Button logoutBtn;
        private Button exitBtn;
        private PictureBox pictureBox1;
    }
}
