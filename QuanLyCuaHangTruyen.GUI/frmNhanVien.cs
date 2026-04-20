using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;

namespace QuanLyCuaHangTruyen.GUI
{
    public partial class frmNhanVien : Form
    {
        NhanVienBLL nvBLL = new NhanVienBLL();
        int flag = 0; 

        public frmNhanVien()
        {
            InitializeComponent();
            this.Load += frmNhanVien_Load;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
            LockControls();
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = nvBLL.LayTatCa();
            if (dgvNhanVien.Columns.Count >= 6)
            {
                dgvNhanVien.Columns[0].HeaderText = "Mã NV";
                dgvNhanVien.Columns[1].HeaderText = "Họ tên";
                dgvNhanVien.Columns[2].HeaderText = "Tên đăng nhập";
                dgvNhanVien.Columns[3].HeaderText = "Mật khẩu";
                dgvNhanVien.Columns[4].HeaderText = "Vai trò";
                dgvNhanVien.Columns[5].HeaderText = "SĐT";
            }
        }

        private void LockControls()
        {
            txtHoTen.Enabled = txtSDT.Enabled = txtTenDangNhap.Enabled = txtMatKhau.Enabled = cboVaiTro.Enabled = false;
            btnLuu.Enabled = btnThem.Enabled = false;
            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = true;
        }

        private void UnlockControls()
        {
            txtHoTen.Enabled = txtSDT.Enabled = txtTenDangNhap.Enabled = txtMatKhau.Enabled = cboVaiTro.Enabled = true;
            btnLuu.Enabled = btnThem.Enabled = true;
            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = false;
        }
    

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtHoTen.Text = row.Cells[1].Value.ToString();
                txtTenDangNhap.Text = row.Cells[2].Value.ToString();
                txtMatKhau.Text = row.Cells[3].Value.ToString();
                cboVaiTro.Text = row.Cells[4].Value.ToString();
                txtSDT.Text = row.Cells[5].Value.ToString();
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;
            flag = 2;
            UnlockControls();
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ma = int.Parse(dgvNhanVien.CurrentRow.Cells[0].Value.ToString());
                nvBLL.Xoa(ma);
                LoadData();
                MessageBox.Show("Đã xóa!");
            }
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text;
            string sdt = txtSDT.Text;
            string user = txtTenDangNhap.Text;
            string pass = txtMatKhau.Text;
            string vaiTro = cboVaiTro.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được để trống!");
                return;
            }

            if (flag == 1)
            {
                nvBLL.Them(hoTen, user, pass, vaiTro, sdt);
                MessageBox.Show("Thêm nhân viên thành công!");
            }
            else if (flag == 2)
            {
                int ma = int.Parse(dgvNhanVien.CurrentRow.Cells[0].Value.ToString());
                nvBLL.Sua(ma, hoTen, user, pass, vaiTro, sdt);
                MessageBox.Show("Cập nhật thành công!");
            }
            LoadData();
            LockControls();
        }

        private void btnThem_Click_2(object sender, EventArgs e)
        {
            flag = 1;
            UnlockControls();
            txtHoTen.Text = txtSDT.Text = txtTenDangNhap.Text = txtMatKhau.Text = "";
            cboVaiTro.SelectedIndex = 1; n
            txtHoTen.Focus();
        }

        private void btnHuy_Click_1(object sender, EventArgs e) => LockControls();
    }
}