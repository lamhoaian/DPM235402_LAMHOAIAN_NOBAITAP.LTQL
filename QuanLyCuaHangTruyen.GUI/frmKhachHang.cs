using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;

namespace QuanLyCuaHangTruyen.GUI
{
    public partial class frmKhachHang : Form
    {
        KhachHangBLL khBLL = new KhachHangBLL();
        int flag = 0; 

        public frmKhachHang()
        {
            InitializeComponent();
            this.Load += frmKhachHang_Load;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
            LockControls();
        }

        private void LoadData()
        {
            dgvKhachHang.DataSource = khBLL.LayTatCa();
            if (dgvKhachHang.Columns.Count >= 5)
            {
                dgvKhachHang.Columns[0].HeaderText = "Mã KH";
                dgvKhachHang.Columns[1].HeaderText = "Họ tên";
                dgvKhachHang.Columns[2].HeaderText = "SĐT";
                dgvKhachHang.Columns[3].HeaderText = "Điểm";
                dgvKhachHang.Columns[4].HeaderText = "Hạng";
            }
        }

        private void LockControls()
        {
            txtHoTen.Enabled = false;
            txtSDT.Enabled = false;
            txtDiemTichLuy.Enabled = false;
            cboHangThanhVien.Enabled = false;
            btnLuu.Enabled = false;
            btnHuy.Enabled = false;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
        }

        private void UnlockControls()
        {
            txtHoTen.Enabled = true;
            txtSDT.Enabled = true;
            cboHangThanhVien.Enabled = true;
            btnLuu.Enabled = true;
            btnHuy.Enabled = true;
            btnThem.Enabled = false;
            btnSua.Enabled = false;
        }

       

        private void btnThem_Click(object sender, EventArgs e)
        {
            flag = 1;
            UnlockControls();
            txtHoTen.Text = "";
            txtSDT.Text = "";
            txtDiemTichLuy.Text = "0";
            cboHangThanhVien.SelectedIndex = 0; 
            txtHoTen.Focus();
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null) return;
            flag = 2;
            UnlockControls();
        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            LockControls();
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            string sdt = txtSDT.Text;
            int diem = int.Parse(txtDiemTichLuy.Text);
            string hang = cboHangThanhVien.Text;

            if (flag == 1)
            {
                khBLL.Them(hoTen, sdt, diem, hang);
                MessageBox.Show("Thêm khách hàng thành công!");
            }
            else if (flag == 2)
            {
                int ma = int.Parse(dgvKhachHang.CurrentRow.Cells[0].Value.ToString());
                khBLL.Sua(ma, hoTen, sdt, diem, hang);
                MessageBox.Show("Cập nhật thành công!");
            }
            LoadData();
            LockControls();
        }
    }
}