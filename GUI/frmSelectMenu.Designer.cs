
namespace GUI
{
    partial class frmSelectMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbPopcorn = new System.Windows.Forms.GroupBox();
            this.rbSweet = new System.Windows.Forms.RadioButton();
            this.rbCaramel = new System.Windows.Forms.RadioButton();
            this.rbCheese = new System.Windows.Forms.RadioButton();
            this.rbMix = new System.Windows.Forms.RadioButton();
            this.gbDrink = new System.Windows.Forms.GroupBox();
            this.rbCoke = new System.Windows.Forms.RadioButton();
            this.rbMilkTea = new System.Windows.Forms.RadioButton();
            this.rbLychee = new System.Windows.Forms.RadioButton();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.gbPopcorn.SuspendLayout();
            this.gbDrink.SuspendLayout();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "SELECT YOUR FLAVOR";

            this.gbPopcorn.Controls.Add(this.rbSweet);
            this.gbPopcorn.Controls.Add(this.rbCaramel);
            this.gbPopcorn.Controls.Add(this.rbCheese);
            this.gbPopcorn.Controls.Add(this.rbMix);
            this.gbPopcorn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.gbPopcorn.ForeColor = System.Drawing.Color.LightGray;
            this.gbPopcorn.Location = new System.Drawing.Point(30, 80);
            this.gbPopcorn.Name = "gbPopcorn";
            this.gbPopcorn.Size = new System.Drawing.Size(460, 240);
            this.gbPopcorn.Text = "Popcorn Flavor";

            this.rbSweet.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbSweet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.rbSweet.FlatAppearance.BorderSize = 0;
            this.rbSweet.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.rbSweet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbSweet.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rbSweet.ForeColor = System.Drawing.Color.White;
            this.rbSweet.Location = new System.Drawing.Point(20, 40);
            this.rbSweet.Name = "rbSweet";
            this.rbSweet.Size = new System.Drawing.Size(200, 80);
            this.rbSweet.Text = "Sweet\n(Default)";
            this.rbSweet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbSweet.Checked = true;

            this.rbCaramel.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbCaramel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.rbCaramel.FlatAppearance.BorderSize = 0;
            this.rbCaramel.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.rbCaramel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbCaramel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rbCaramel.ForeColor = System.Drawing.Color.White;
            this.rbCaramel.Location = new System.Drawing.Point(240, 40);
            this.rbCaramel.Name = "rbCaramel";
            this.rbCaramel.Size = new System.Drawing.Size(200, 80);
            this.rbCaramel.Text = "Caramel\n(+0)"; 
            this.rbCaramel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.rbCheese.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbCheese.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.rbCheese.FlatAppearance.BorderSize = 0;
            this.rbCheese.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.rbCheese.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbCheese.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rbCheese.ForeColor = System.Drawing.Color.White;
            this.rbCheese.Location = new System.Drawing.Point(20, 140);
            this.rbCheese.Name = "rbCheese";
            this.rbCheese.Size = new System.Drawing.Size(200, 80);
            this.rbCheese.Text = "Cheese\n(+10,000)"; 
            this.rbCheese.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.rbMix.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbMix.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.rbMix.FlatAppearance.BorderSize = 0;
            this.rbMix.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.rbMix.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbMix.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rbMix.ForeColor = System.Drawing.Color.White;
            this.rbMix.Location = new System.Drawing.Point(240, 140);
            this.rbMix.Name = "rbMix";
            this.rbMix.Size = new System.Drawing.Size(200, 80);
            this.rbMix.Text = "Mix\n(+19,000)";
            this.rbMix.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.gbDrink.Controls.Add(this.rbCoke);
            this.gbDrink.Controls.Add(this.rbMilkTea);
            this.gbDrink.Controls.Add(this.rbLychee);
            this.gbDrink.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.gbDrink.ForeColor = System.Drawing.Color.LightGray;
            this.gbDrink.Location = new System.Drawing.Point(510, 80); 
            this.gbDrink.Name = "gbDrink";
            this.gbDrink.Size = new System.Drawing.Size(240, 340); 
            this.gbDrink.Text = "Drink";

            this.rbCoke.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbCoke.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.rbCoke.FlatAppearance.BorderSize = 0;
            this.rbCoke.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.rbCoke.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbCoke.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rbCoke.ForeColor = System.Drawing.Color.White;
            this.rbCoke.Location = new System.Drawing.Point(20, 40);
            this.rbCoke.Name = "rbCoke";
            this.rbCoke.Size = new System.Drawing.Size(200, 80);
            this.rbCoke.Text = "Coke\n(Default)";
            this.rbCoke.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbCoke.Checked = true;

            this.rbMilkTea.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbMilkTea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.rbMilkTea.FlatAppearance.BorderSize = 0;
            this.rbMilkTea.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.rbMilkTea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbMilkTea.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rbMilkTea.ForeColor = System.Drawing.Color.White;
            this.rbMilkTea.Location = new System.Drawing.Point(20, 140);
            this.rbMilkTea.Name = "rbMilkTea";
            this.rbMilkTea.Size = new System.Drawing.Size(200, 80);
            this.rbMilkTea.Text = "Milk Tea\n(+15,000)";
            this.rbMilkTea.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.rbLychee.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbLychee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.rbLychee.FlatAppearance.BorderSize = 0;
            this.rbLychee.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.rbLychee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbLychee.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rbLychee.ForeColor = System.Drawing.Color.White;
            this.rbLychee.Location = new System.Drawing.Point(20, 240);
            this.rbLychee.Name = "rbLychee";
            this.rbLychee.Size = new System.Drawing.Size(200, 80);
            this.rbLychee.Text = "Lychee Tea\n(+15,000)"; 
            this.rbLychee.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(200, 450);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(160, 50);
            this.btnConfirm.Text = "CONFIRM";
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);

            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(400, 450);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(160, 50);
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(780, 530);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.gbPopcorn);
            this.Controls.Add(this.gbDrink);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSelectMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Menu";
            
            this.gbPopcorn.ResumeLayout(false);
            this.gbDrink.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbPopcorn;
        private System.Windows.Forms.RadioButton rbSweet;
        private System.Windows.Forms.RadioButton rbCaramel;
        private System.Windows.Forms.RadioButton rbCheese;
        private System.Windows.Forms.RadioButton rbMix;
        private System.Windows.Forms.GroupBox gbDrink;
        private System.Windows.Forms.RadioButton rbCoke;
        private System.Windows.Forms.RadioButton rbMilkTea;
        private System.Windows.Forms.RadioButton rbLychee;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}
