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
    public partial class frmInventory : Form
    {
        private IngredientService _service;

        public frmInventory()
        {
            InitializeComponent();
            _service = new IngredientService();
        }

        private void frmInventory_Load(object sender, EventArgs e)
        {
            dgvInventory.CellFormatting += dgvInventory_CellFormatting;
            LoadData();
        }

        private void LoadData()
        {
            dgvInventory.DataSource = null; // Reset to refresh logic if needed
            dgvInventory.DataSource = _service.GetAllIngredients();
        }

        private void btnSellCombo_Click(object sender, EventArgs e)
        {
            // Bán theo công thức "CGV Combo"
            string result = _service.SellProduct("CGV Combo");
            
            if (result != "OK")
            {
                MessageBox.Show(result, "Cảnh báo hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            LoadData(); // Refresh UI
            dgvInventory.Refresh();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            // Lấy dòng đang chọn
            if (dgvInventory.SelectedRows.Count > 0)
            {
                var item = dgvInventory.SelectedRows[0].DataBoundItem as Ingredient;
                if (item != null)
                {
                    _service.ImportIngredient(item.Name, 10); // Nhập thêm 10
                    LoadData();
                    dgvInventory.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần nhập kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvInventory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInventory.Rows[e.RowIndex].DataBoundItem is Ingredient item)
            {
                // Reset background mặc định
                e.CellStyle.BackColor = Color.White;

                if (item.Stock <= 5)
                {
                    // Sắp hết/Hết: Chữ màu Đỏ
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.SelectionForeColor = Color.Red;
                }
                else
                {
                    // Đủ hàng: Chữ màu Xanh lá (theo hình mẫu)
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.SelectionForeColor = Color.Green;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
