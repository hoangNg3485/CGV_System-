
namespace GUI
{
    partial class frmCustomerView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlIdle = new System.Windows.Forms.Panel();
            this.wbTrailer = new System.Windows.Forms.WebBrowser();
            this.lblTrailer = new System.Windows.Forms.Label();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.lblTotalParams = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lvCart = new System.Windows.Forms.ListView();
            this.colItem = new System.Windows.Forms.ColumnHeader();
            this.colQty = new System.Windows.Forms.ColumnHeader();
            this.colPrice = new System.Windows.Forms.ColumnHeader();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlQR = new System.Windows.Forms.Panel();
            this.pbCustomerQR = new System.Windows.Forms.PictureBox();
            this.lblQRInstruction = new System.Windows.Forms.Label();

            this.pnlIdle.SuspendLayout();
            this.pnlOrder.SuspendLayout();
            this.pnlQR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCustomerQR)).BeginInit();
            this.SuspendLayout();

            this.pnlIdle.BackColor = System.Drawing.Color.Black;
            this.pnlIdle.Controls.Add(this.wbTrailer);
            this.pnlIdle.Controls.Add(this.lblTrailer);
            this.pnlIdle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIdle.Location = new System.Drawing.Point(0, 50);
            this.pnlIdle.Name = "pnlIdle";
            this.pnlIdle.Size = new System.Drawing.Size(800, 400);
            this.pnlIdle.TabIndex = 0;

            this.wbTrailer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wbTrailer.Location = new System.Drawing.Point(0, 0);
            this.wbTrailer.MinimumSize = new System.Drawing.Size(20, 20);
            this.wbTrailer.Name = "wbTrailer";
            this.wbTrailer.ScriptErrorsSuppressed = true;
            this.wbTrailer.ScrollBarsEnabled = false;
            this.wbTrailer.Size = new System.Drawing.Size(800, 400);
            this.wbTrailer.TabIndex = 1;

            this.lblTrailer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrailer.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTrailer.ForeColor = System.Drawing.Color.DimGray;
            this.lblTrailer.Location = new System.Drawing.Point(0, 0);
            this.lblTrailer.Name = "lblTrailer";
            this.lblTrailer.Size = new System.Drawing.Size(800, 400);
            this.lblTrailer.TabIndex = 0;
            this.lblTrailer.Text = "COMING SOON: AVATAR 3\n(Trailer Loading...)";
            this.lblTrailer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTrailer.Visible = false; 

            this.pnlOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.pnlOrder.Controls.Add(this.lblTotalParams);
            this.pnlOrder.Controls.Add(this.lblTotalTitle);
            this.pnlOrder.Controls.Add(this.lvCart);
            this.pnlOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrder.Location = new System.Drawing.Point(0, 50);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Padding = new System.Windows.Forms.Padding(20);
            this.pnlOrder.Size = new System.Drawing.Size(800, 400);
            this.pnlOrder.TabIndex = 1;
            this.pnlOrder.Visible = false;

            this.lvCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.lvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvCart.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colItem,
            this.colQty,
            this.colPrice});
            this.lvCart.Dock = System.Windows.Forms.DockStyle.Top;
            this.lvCart.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lvCart.ForeColor = System.Drawing.Color.White;
            this.lvCart.FullRowSelect = true;
            this.lvCart.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvCart.HideSelection = false;
            this.lvCart.Location = new System.Drawing.Point(20, 20);
            this.lvCart.Name = "lvCart";
            this.lvCart.OwnerDraw = true; 
            this.lvCart.Size = new System.Drawing.Size(760, 250);
            this.lvCart.TabIndex = 0;
            this.lvCart.UseCompatibleStateImageBehavior = false;
            this.lvCart.View = System.Windows.Forms.View.Details;
            this.lvCart.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.lvCart_DrawColumnHeader);
            this.lvCart.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.lvCart_DrawItem);
            this.lvCart.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.lvCart_DrawSubItem);

            this.colItem.Text = "Item";
            this.colItem.Width = 450;
            
            this.colQty.Text = "Qty";
            this.colQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colQty.Width = 100;
            
            this.colPrice.Text = "Price";
            this.colPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colPrice.Width = 200;

            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.Silver;
            this.lblTotalTitle.Location = new System.Drawing.Point(20, 300);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(100, 25);
            this.lblTotalTitle.TabIndex = 1;
            this.lblTotalTitle.Text = "Total Due:";

            this.lblTotalParams.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalParams.ForeColor = System.Drawing.Color.Yellow;
            this.lblTotalParams.Location = new System.Drawing.Point(200, 285);
            this.lblTotalParams.Name = "lblTotalParams";
            this.lblTotalParams.Size = new System.Drawing.Size(580, 50);
            this.lblTotalParams.TabIndex = 2;
            this.lblTotalParams.Text = "0 VND";
            this.lblTotalParams.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlQR.BackColor = System.Drawing.Color.White;
            this.pnlQR.Controls.Add(this.lblQRInstruction);
            this.pnlQR.Controls.Add(this.pbCustomerQR);
            this.pnlQR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQR.Location = new System.Drawing.Point(0, 50);
            this.pnlQR.Name = "pnlQR";
            this.pnlQR.Size = new System.Drawing.Size(800, 400);
            this.pnlQR.TabIndex = 3;
            this.pnlQR.Visible = false;

            this.pbCustomerQR.Location = new System.Drawing.Point(250, 50);
            this.pbCustomerQR.Name = "pbCustomerQR";
            this.pbCustomerQR.Size = new System.Drawing.Size(300, 300);
            this.pbCustomerQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCustomerQR.TabIndex = 0;
            this.pbCustomerQR.TabStop = false;

            this.lblQRInstruction.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblQRInstruction.ForeColor = System.Drawing.Color.Black;
            this.lblQRInstruction.Location = new System.Drawing.Point(0, 360);
            this.lblQRInstruction.Name = "lblQRInstruction";
            this.lblQRInstruction.Size = new System.Drawing.Size(800, 40);
            this.lblQRInstruction.TabIndex = 1;
            this.lblQRInstruction.Text = "Please Scan QR to Pay";
            this.lblQRInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblWelcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(0, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(800, 50);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "WELCOME TO CGV CINEMAS";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlIdle);
            this.Controls.Add(this.pnlOrder);
            this.Controls.Add(this.pnlQR);
            this.Controls.Add(this.lblWelcome);
            this.Name = "frmCustomerView";
            this.Text = "Customer View";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual; 
            this.pnlIdle.ResumeLayout(false);
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            this.pnlQR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbCustomerQR)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlIdle;
        private System.Windows.Forms.Label lblTrailer;
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.ListView lvCart;
        private System.Windows.Forms.ColumnHeader colItem;
        private System.Windows.Forms.ColumnHeader colQty;
        private System.Windows.Forms.ColumnHeader colPrice;
        private System.Windows.Forms.Label lblTotalParams;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlQR;
        private System.Windows.Forms.PictureBox pbCustomerQR;
        private System.Windows.Forms.Label lblQRInstruction;
        private System.Windows.Forms.WebBrowser wbTrailer;
    }
}
