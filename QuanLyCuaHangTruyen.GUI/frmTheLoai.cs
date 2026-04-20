using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;

namespace QuanLyCuaHangTruyen.GUI
{
    public partial class frmTheLoai : Form
    {
        TheLoaiBLL theLoaiBLL = new TheLoaiBLL();
        int flag = 0; 

        public frmTheLoai()
        {
            InitializeComponent();
            this.Load += frmTheLoai_Load;
     
            dgvTheLoai.CellClick += dgvTheLoai_CellClick;
        }

        private void frmTheLoai_Load(object sender, EventArgs e)
        {
            LoadData();
            LockControls();
        }

        private void LoadData()
        {
            dgvTheLoai.Columns.Clear();
            dgvTheLoai.DataSource = theLoaiBLL.LayTatCa();
            if (dgvTheLoai.Columns.Count >= 2)
            {
                dgvTheLoai.Columns[0].HeaderText = "Mã thể loại";
                dgvTheLoai.Columns[1].HeaderText = "Tên thể loại";
            }
        }

        private void LockControls()
        {
            txtMaTheLoai.Enabled = false;
            txtTenTheLoai.Enabled = false;
            btnLuu.Enabled = false;
            btnHuy.Enabled = false;
            btnXoa.Enabled = true;
        }

        private void UnlockControls()
        {
            txtTenTheLoai.Enabled = true;
            btnLuu.Enabled = true;
            btnHuy.Enabled = true;
        }

      
        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTheLoai.Rows[e.RowIndex];
                txtMaTheLoai.Text = row.Cells[0].Value.ToString();
                txtTenTheLoai.Text = row.Cells[1].Value.ToString();

              
                flag = 2;
                UnlockControls();
            }
        }


        private void btnThem_Click_1(object sender, EventArgs e)
        {
            flag = 1;
            UnlockControls();
            txtMaTheLoai.Text = "";
            txtTenTheLoai.Text = "";
            txtTenTheLoai.Focus();
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenTheLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên thể loại!");
                return;
            }

            if (flag == 1)
            {
                theLoaiBLL.Them(txtTenTheLoai.Text);
                MessageBox.Show("Thêm thành công!");
            }
            else if (flag == 2) 
            {
                int ma = int.Parse(txtMaTheLoai.Text);
                theLoaiBLL.Sua(ma, txtTenTheLoai.Text);
                MessageBox.Show("Cập nhật thành công!");
            }

            LoadData();
            LockControls();
            txtTenTheLoai.Text = "";
            txtMaTheLoai.Text = "";
        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            LockControls();
            txtTenTheLoai.Text = "";
            txtMaTheLoai.Text = "";
            flag = 0;
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaTheLoai.Text)) return;

            if (MessageBox.Show("Bạn có muốn xóa thể loại này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ma = int.Parse(txtMaTheLoai.Text);
                theLoaiBLL.Xoa(ma);
                LoadData();
                txtTenTheLoai.Text = "";
                txtMaTheLoai.Text = "";
                MessageBox.Show("Xóa thành công!");
            }
        }
    }
}