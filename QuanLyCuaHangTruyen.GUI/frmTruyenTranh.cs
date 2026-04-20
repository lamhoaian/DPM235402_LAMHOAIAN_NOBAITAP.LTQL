using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;
namespace QuanLyCuaHangTruyen.GUI
{
    public partial class frmTruyenTranh : Form
    {
        TruyenTranhBLL truyenBLL = new TruyenTranhBLL();
        int flag = 0; 

        public frmTruyenTranh()
        {
            InitializeComponent();
            this.Load += frmTruyenTranh_Load;
        }

        private void frmTruyenTranh_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadComboBoxTheLoai();
            LockControls();
        }

       
        private void LoadData()
        {
           
            dgvTruyenTranh.Columns.Clear();

        
            dgvTruyenTranh.DataSource = truyenBLL.LayTatCaTruyen();

           
            if (dgvTruyenTranh.Columns.Count >= 9)
            {
                dgvTruyenTranh.Columns[0].HeaderText = "Mã";
                dgvTruyenTranh.Columns[1].HeaderText = "Tên Truyện";
                dgvTruyenTranh.Columns[2].HeaderText = "Tập";
                dgvTruyenTranh.Columns[3].HeaderText = "Tác Giả";
                dgvTruyenTranh.Columns[4].HeaderText = "Nhà Xuất Bản";
                dgvTruyenTranh.Columns[5].HeaderText = "Mã Thể Loại";
                dgvTruyenTranh.Columns[6].HeaderText = "Giá Nhập";
                dgvTruyenTranh.Columns[7].HeaderText = "Giá Bán";
                dgvTruyenTranh.Columns[8].HeaderText = "Tồn Kho";
            }
        }

      
        private void LoadComboBoxTheLoai()
        {
          
        }

 
        private void LockControls()
        {
            txtTenTruyen.Enabled = false;
            txtTacGia.Enabled = false;
            txtGiaBan.Enabled = false;
            nmTap.Enabled = false;
            cboTheLoai.Enabled = false;

            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }

        private void UnlockControls()
        {
            txtTenTruyen.Enabled = true;
            txtTacGia.Enabled = true;
            txtGiaBan.Enabled = true;
            nmTap.Enabled = true;
            cboTheLoai.Enabled = true;

            btnThem.Enabled = false;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
        }

        private void ResetValues()
        {
            txtTenTruyen.Text = "";
            txtTacGia.Text = "";
            txtGiaBan.Text = "0";
            nmTap.Value = 1;
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            flag = 1;
            UnlockControls();
            ResetValues();
            txtTenTruyen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTruyenTranh.CurrentRow == null) return;
            flag = 2;
            UnlockControls();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            LockControls();
            ResetValues();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string ten = txtTenTruyen.Text;
            int tap = (int)nmTap.Value;
            string tacgia = txtTacGia.Text;
            decimal gia = decimal.Parse(txtGiaBan.Text);
            int maLoai = 1;

            if (flag == 1)
            {
                truyenBLL.ThemTruyen(ten, tap, tacgia, "NXB Trẻ", maLoai, gia);
                MessageBox.Show("Thêm thành công!");
            }
            else if (flag == 2) 
            {
                int ma = int.Parse(dgvTruyenTranh.CurrentRow.Cells[0].Value.ToString());
                truyenBLL.SuaTruyen(ma, ten, tap, tacgia, "NXB Trẻ", maLoai, gia);
                MessageBox.Show("Cập nhật thành công!");
            }

            LoadData();
            LockControls();
        }


 
        private void dgvTruyenTranh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTruyenTranh.Rows[e.RowIndex];
                txtTenTruyen.Text = row.Cells[1].Value.ToString();
                nmTap.Value = decimal.Parse(row.Cells[2].Value.ToString());
                txtTacGia.Text = row.Cells[3].Value.ToString();
                txtGiaBan.Text = row.Cells[7].Value.ToString();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTruyenTranh.CurrentRow == null) return;
            if (MessageBox.Show("Bạn có muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ma = int.Parse(dgvTruyenTranh.CurrentRow.Cells[0].Value.ToString());

             
                truyenBLL.XoaTruyen(ma);

                LoadData();
                MessageBox.Show("Xóa thành công!", "Thông báo");
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
   
            string tuKhoa = txtTimKiem.Text.Trim();


            dgvTruyenTranh.DataSource = truyenBLL.TimKiemTruyen(tuKhoa);
        }
    }
}