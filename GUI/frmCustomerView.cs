using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DAL.Model1;

namespace GUI
{
    public partial class frmCustomerView : Form
    {
        public frmCustomerView()
        {
            InitializeComponent();
        }

        public void ShowIdle()
        {
            if (this.InvokeRequired) { this.Invoke(new Action(ShowIdle)); return; }

            pnlIdle.Visible = true;
            pnlOrder.Visible = false;
            pnlQR.Visible = false;

            string trailerPath = @"D:\LapTrinhWindows\CGV_System\CGV_System\VideoTrailer\trailer.html";
            if (System.IO.File.Exists(trailerPath))
            {
                if (wbTrailer.Url == null || wbTrailer.Url.LocalPath != trailerPath)
                {
                    wbTrailer.Navigate(trailerPath);
                }
            }
            else
            {
                lblTrailer.Visible = true;
                lblTrailer.Text = "Trailer not found at: " + trailerPath;
            }
        }

        public void ShowQR(string url)
        {
             if (this.InvokeRequired) { this.Invoke(new Action<string>(ShowQR), url); return; }

             pnlIdle.Visible = false;
             pnlOrder.Visible = false;
             pnlQR.Visible = true;

             pbCustomerQR.LoadAsync(url);
        }

        public void HideQR()
        {
             if (this.InvokeRequired) { this.Invoke(new Action(HideQR)); return; }

             pnlQR.Visible = false;
             pnlIdle.Visible = true; 
        }

        public void UpdateCart(List<ChiTietHoaDon> cart, decimal subTotal, decimal discount, decimal finalTotal)
        {
             if (this.InvokeRequired) { this.Invoke(new Action<List<ChiTietHoaDon>, decimal, decimal, decimal>(UpdateCart), cart, subTotal, discount, finalTotal); return; }

             pnlIdle.Visible = false;
             pnlQR.Visible = false;
             pnlOrder.Visible = true;

             lvCart.Items.Clear();
             foreach (var item in cart)
             {
                 string name = item.SanPham.TenSP;
                 if(!string.IsNullOrEmpty(item.GhiChu)) name += $"\n({item.GhiChu})";

                 var lvi = new ListViewItem(name);
                 lvi.SubItems.Add(item.SoLuong.ToString());
                 lvi.SubItems.Add((item.SoLuong * item.DonGia).ToString("N0"));
                 lvCart.Items.Add(lvi);
             }

             string totalText = $"{finalTotal:N0} VND";
             if (discount > 0) totalText += $" (Saved {discount:N0})";
             lblTotalParams.Text = totalText;
        }

        private void lvCart_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawBackground();
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(64,64,64)), e.Bounds);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, new Font("Segoe UI", 10, FontStyle.Bold), e.Bounds, Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void lvCart_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void lvCart_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            e.DrawDefault = true;
        }
    }
}
