using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DAL.Model1;

namespace GUI
{
    public partial class frmSelectMenu : Form
    {
        public SanPham SelectedDetails { get; private set; }
        public string SelectedNote { get; private set; }
        public decimal ExtraPrice { get; private set; }
        private SanPhamBUS bus = new SanPhamBUS();

        private RadioButton rbMixCheCar;
        private RadioButton rbMixCheSwe;
        private RadioButton rbMixCarSwe;

        public frmSelectMenu(SanPham sp)
        {
            InitializeComponent();
            InitializeCustomControls();
            SelectedDetails = sp;
            lblTitle.Text = sp.TenSP;
            SetupDisplayLogic();
        }

        private void InitializeCustomControls()
        {
            StyleButton(btnConfirm, Color.FromArgb(192, 57, 43));
            StyleButton(btnCancel, Color.FromArgb(64, 64, 64));

            rbMixCheCar = CreateRadioButton("Cheese + Caramel", 20, 40);
            rbMixCheSwe = CreateRadioButton("Cheese + Sweet", 240, 40);
            rbMixCarSwe = CreateRadioButton("Caramel + Sweet", 20, 140);
            
            gbPopcorn.Controls.Add(rbMixCheCar);
            gbPopcorn.Controls.Add(rbMixCheSwe);
            gbPopcorn.Controls.Add(rbMixCarSwe);
        }

        private void StyleButton(Button btn, Color backColor)
        {
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(backColor);
            btn.MouseLeave += (s, e) => btn.BackColor = backColor;
        }

        private RadioButton CreateRadioButton(string text, int x, int y)
        {
            RadioButton rb = new RadioButton();
            rb.Appearance = Appearance.Button;
            rb.BackColor = Color.FromArgb(51, 51, 51);
            rb.FlatAppearance.BorderSize = 0;
            rb.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 57, 43);
            rb.FlatStyle = FlatStyle.Flat;
            rb.Font = new Font("Segoe UI", 11F);
            rb.ForeColor = Color.White;
            rb.Location = new Point(x, y);
            rb.Size = new Size(200, 80);
            rb.Text = text;
            rb.TextAlign = ContentAlignment.MiddleCenter;
            rb.Visible = false;
            rb.Cursor = Cursors.Hand;
            return rb;
        }

        private void SetupDisplayLogic()
        {
            if (SelectedDetails == null) return;
            string name = SelectedDetails.TenSP.ToLower();
            bool isPopcorn = name.Contains("popcorn");
            bool isMix = name.Contains("mix"); 
            bool isCombo = SelectedDetails.IsCombo.GetValueOrDefault();

            if (isPopcorn && !isCombo)
            {
                gbDrink.Visible = false;

                if (isMix)
                {
                    rbSweet.Visible = false;
                    rbCaramel.Visible = false;
                    rbCheese.Visible = false;
                    rbMix.Visible = false;

                    rbMixCheCar.Visible = true;
                    rbMixCheSwe.Visible = true;
                    rbMixCarSwe.Visible = true;
                    rbMixCheCar.Checked = true; 
                }
                else
                {
                    rbMix.Visible = false; 
                }
            }
            else
            {
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            SelectedNote = "";
            ExtraPrice = 0;

            string popFlavor = "";
            if (rbSweet.Visible && rbSweet.Checked) popFlavor = "Sweet Popcorn";
            if (rbCaramel.Visible && rbCaramel.Checked) popFlavor = "Caramel Popcorn";
            if (rbCheese.Visible && rbCheese.Checked) popFlavor = "Cheese Popcorn";
            if (rbMix.Visible && rbMix.Checked) popFlavor = "Mix Popcorn"; 

            if (rbMixCheCar.Visible && rbMixCheCar.Checked) popFlavor = "Mix: Cheese + Caramel";
            if (rbMixCheSwe.Visible && rbMixCheSwe.Checked) popFlavor = "Mix: Cheese + Sweet";
            if (rbMixCarSwe.Visible && rbMixCarSwe.Checked) popFlavor = "Mix: Caramel + Sweet";

            if (string.IsNullOrEmpty(popFlavor) && gbPopcorn.Visible) popFlavor = "Sweet Popcorn";

            string drink = "";
            if (gbDrink.Visible)
            {
                if (rbCoke.Checked) drink = "Coke";
                if (rbMilkTea.Checked) drink = "Milk Tea";
                if (rbLychee.Checked) drink = "Lychee Tea";
                
                if (string.IsNullOrEmpty(drink)) drink = "Coke"; 
            }

            bool isCombo = SelectedDetails.IsCombo.GetValueOrDefault();

            if (!string.IsNullOrEmpty(drink) && (drink == "Milk Tea" || drink == "Lychee Tea"))
            {
                ExtraPrice += 15000;
            }

            if (popFlavor.Contains("Mix"))
            {
                ExtraPrice += 19000;
            }
            else if (popFlavor.Contains("Cheese"))
            {
                 ExtraPrice += isCombo ? 10000 : 19000;
            }
            else if (popFlavor.Contains("Caramel"))
            {
                 ExtraPrice += isCombo ? 0 : 10000;
            }
            
            if (!string.IsNullOrEmpty(drink)) 
                SelectedNote = popFlavor + ", " + drink;
            else 
                SelectedNote = popFlavor;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
