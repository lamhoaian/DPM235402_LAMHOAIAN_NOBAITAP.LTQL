using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;

namespace QuanLyCuaHangTruyen.GUI
{
    public partial class frmNhapKho : Form
    {
        NhapKhoBLL nkBLL = new NhapKhoBLL();

     
        TruyenTranhBLL truyenBLL = new TruyenTranhBLL();
        NhanVienBLL nvBLL = new NhanVienBLL();

    
        DataTable dtGioHang = new DataTable();

        public frmNhapKho()
        {
            InitializeComponent();
            this.Load += frmNhapKho_Load;
        }

        private void frmNhapKho_Load(object sender, EventArgs e)
        {
           
            txtMaPhieu.Enabled = false;
            dtpNgayNhap.Enabled = false;
            txtTongTien.Text = "0";
            txtTongTien.Enabled = false; 
            dtGioHang.Columns.Add("MaTruyen", typeof(int));
            dtGioHang.Columns.Add("TenTruyen", typeof(string));
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("GiaNhap", typeof(decimal));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));

            dgvChiTietNhap.DataSource = dtGioHang;

           
            dgvChiTietNhap.Columns["MaTruyen"].Visible = false;
            dgvChiTietNhap.Columns["TenTruyen"].HeaderText = "Tên Truyện";
            dgvChiTietNhap.Columns["SoLuong"].HeaderText = "Số Lượng";
            dgvChiTietNhap.Columns["GiaNhap"].HeaderText = "Giá Nhập";
            dgvChiTietNhap.Columns["ThanhTien"].HeaderText = "Thành Tiền";

            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            
            cboNhanVien.DataSource = nvBLL.LayTatCa();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";

            cboTruyen.DataSource = truyenBLL.LayTatCaTruyen();
            cboTruyen.DisplayMember = "TenTruyen";
            cboTruyen.ValueMember = "MaTruyen";
        }

      
        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow row in dtGioHang.Rows)
            {
                tong += Convert.ToDecimal(row["ThanhTien"]);
            }
            txtTongTien.Text = tong.ToString("N0"); 
        }

        

        private void btnThemVaoGio_Click_1(object sender, EventArgs e)
        {
            if (cboTruyen.SelectedValue == null || string.IsNullOrEmpty(txtGiaNhap.Text))
            {
                MessageBox.Show("Vui lòng chọn truyện và nhập giá nhập!");
                return;
            }

            int maTruyen = Convert.ToInt32(cboTruyen.SelectedValue);
            string tenTruyen = cboTruyen.Text;
            int soLuong = (int)nmSoLuong.Value;
            decimal giaNhap = decimal.Parse(txtGiaNhap.Text);
            decimal thanhTien = soLuong * giaNhap;

            
            dtGioHang.Rows.Add(maTruyen, tenTruyen, soLuong, giaNhap, thanhTien);

            
            TinhTongTien();

          
            nmSoLuong.Value = 1;
            txtGiaNhap.Text = "";
            cboTruyen.Focus();
        }

        private void btnLuuPhieu_Click_1(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có truyện nào trong phiếu nhập!");
                return;
            }

            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên lập phiếu!");
                return;
            }

            int maNV = Convert.ToInt32(cboNhanVien.SelectedValue);
            decimal tongTien = decimal.Parse(txtTongTien.Text.Replace(",", "")); 

            bool ketQua = nkBLL.LuuNhapKho(maNV, tongTien, dtGioHang);

            if (ketQua)
            {
                MessageBox.Show("Nhập kho thành công! Số lượng tồn kho đã được cộng thêm.", "Thông báo");

              
                dtGioHang.Rows.Clear();
                txtTongTien.Text = "0";
            }
            else
            {
                MessageBox.Show("Lỗi khi lưu phiếu nhập!");
            }
        }
    }
}