using System;
using System.Data;
using System.Drawing; 
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;

namespace QuanLyCuaHangTruyen.GUI
{
    public partial class frmBaoCaoTonKho : Form
    {
        TonKhoBLL tkBLL = new TonKhoBLL();

        public frmBaoCaoTonKho()
        {
            InitializeComponent();
            this.Load += frmBaoCaoTonKho_Load;

       
            dgvTonKho.CellFormatting += dgvTonKho_CellFormatting;
        }

        private void frmBaoCaoTonKho_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            DataTable dt = tkBLL.LayTonKho();
            dgvTonKho.DataSource = dt;

     
            if (dgvTonKho.Columns.Count >= 6)
            {
                dgvTonKho.Columns["MaTruyen"].HeaderText = "Mã Truyện";
                dgvTonKho.Columns["TenTruyen"].HeaderText = "Tên Truyện";
                dgvTonKho.Columns["Tap"].HeaderText = "Tập";
                dgvTonKho.Columns["TacGia"].HeaderText = "Tác Giả";
                dgvTonKho.Columns["NhaXuatBan"].HeaderText = "Nhà XB";
                dgvTonKho.Columns["SoLuongTon"].HeaderText = "Tồn Kho";

              
                dgvTonKho.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

  
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }
     
        private void dgvTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
        
            if (dgvTonKho.Columns[e.ColumnIndex].Name == "SoLuongTon" && e.Value != null)
            {
                int soLuong = Convert.ToInt32(e.Value);

               
                if (soLuong <= 5)
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                    e.CellStyle.ForeColor = Color.White;
                }
              
                else if (soLuong <= 15)
                {
                    e.CellStyle.BackColor = Color.LightYellow;
                }
            }
        }

        private void btnXuatBaoCao_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng xuất file Excel/PDF cần cài thêm thư viện hỗ trợ (như EPPlus).\nSinh viên có thể bổ sung trong tương lai!", "Hướng phát triển", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}