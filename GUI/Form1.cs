using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupLoginColors();
        }

        private void SetupLoginColors()
        {
            btnLogin.BackColor = Color.FromArgb(231, 76, 60); 
            btnLogin.ForeColor = Color.White;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(192, 57, 43);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(231, 76, 60);

            btnExit.BackColor = Color.FromArgb(90, 90, 90);
            btnExit.ForeColor = Color.White;
            btnExit.MouseEnter += (s, e) => btnExit.BackColor = Color.FromArgb(70, 70, 70);
            btnExit.MouseLeave += (s, e) => btnExit.BackColor = Color.FromArgb(90, 90, 90);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Text;

            BUS.NhanVienBUS bus = new BUS.NhanVienBUS();
            var nv = bus.Login(user, pass);

            if (nv != null)
            {
                MessageBox.Show("Đăng nhập thành công! Xin chào " + nv.HoTen);
                this.Hide();
                frmMain main = new frmMain(nv);
                main.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
