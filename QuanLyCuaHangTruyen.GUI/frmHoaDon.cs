using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;

namespace QuanLyCuaHangTruyen.GUI__Presentation_Layer_
{
    public partial class frmHoaDon : Form
    {
       
        DataTable dtGioHang = new DataTable();

        KhachHangBLL khBLL = new KhachHangBLL();
        TruyenTranhBLL truyenBLL = new TruyenTranhBLL();
        NhanVienBLL nvBLL = new NhanVienBLL();

        public frmHoaDon()
        {
            InitializeComponent();
            this.Load += frmHoaDon_Load;
            cboTruyen.SelectedIndexChanged += cboTruyen_SelectedIndexChanged;
            btnThemGio.Click += btnThemGio_Click;
            btnThanhToan.Click += btnThanhToan_Click;
            dgvChiTiet.CellDoubleClick += dgvChiTiet_CellDoubleClick;
            TaoCauTrucGioHang();
        }

        private void TaoCauTrucGioHang()
        {
  
            dtGioHang.Columns.Add("MaTruyen");
            dtGioHang.Columns.Add("TenTruyen");
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
         
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia");

          
            dgvChiTiet.DataSource = dtGioHang;
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadCombobox();
        }
        private void dgvChiTiet_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
            if (e.RowIndex >= 0)
            {
                DialogResult result = MessageBox.Show("Bạn có muốn xóa truyện này khỏi giỏ hàng?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                   
                    dtGioHang.Rows.RemoveAt(e.RowIndex);

                   
                    TinhTongTien();
                }
            }
        }
        private void LoadCombobox()
        {
           
            cboKhachHang.DataSource = khBLL.LayTatCa();
            cboKhachHang.DisplayMember = "HoTen"; 
            cboKhachHang.ValueMember = "MaKH";   
            cboKhachHang.SelectedIndex = -1;

           
            cboTruyen.DataSource = truyenBLL.LayTatCaTruyen();
            cboTruyen.DisplayMember = "TenTruyen";
            cboTruyen.ValueMember = "MaTruyen";
            cboTruyen.SelectedIndex = -1;

            cboNhanVien.DataSource = nvBLL.LayTatCa();
            cboNhanVien.DisplayMember = "HoTen"; 
            cboNhanVien.ValueMember = "MaNV";    
            cboNhanVien.SelectedIndex = -1;
        }

        private void cboTruyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTruyen.SelectedValue != null && cboTruyen.SelectedIndex != -1)
            {
                DataRowView row = (DataRowView)cboTruyen.SelectedItem;
                txtDonGia.Text = row["GiaBan"].ToString();
                txtTonKho.Text = row["SoLuongTon"].ToString();
                nmSoLuong.Value = 1;
            }
        }

  
        private void btnThemGio_Click(object sender, EventArgs e)
        {
           
            int tonKho = int.Parse(txtTonKho.Text);
            int slMua = (int)nmSoLuong.Value;

            if (slMua > tonKho)
            {
                MessageBox.Show("Số lượng tồn không đủ!");
                return;
            }

          
            DataRow newRow = dtGioHang.NewRow();
            newRow["MaTruyen"] = cboTruyen.SelectedValue;
            newRow["TenTruyen"] = cboTruyen.Text;
            newRow["SoLuong"] = slMua;
            newRow["DonGia"] = decimal.Parse(txtDonGia.Text);

            dtGioHang.Rows.Add(newRow);

            TinhTongTien();
        }

        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in dtGioHang.Rows)
            {
                tong += Convert.ToDecimal(r["ThanhTien"]);
            }
  
            txtTongTien.Text = tong.ToString("N0");
        }


        HoaDonBLL hdBLL = new HoaDonBLL();

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
           
                if (dtGioHang.Rows.Count == 0)
                {
                    MessageBox.Show("Giỏ hàng đang trống! Vui lòng chọn truyện.", "Thông báo");
                    return;
                }

               
                int maNV = Convert.ToInt32(cboNhanVien.SelectedValue);

            
                int maKH = 0;
                if (cboKhachHang.SelectedValue != null)
                {
                    maKH = Convert.ToInt32(cboKhachHang.SelectedValue);
                }


                decimal tongTien = decimal.Parse(txtTongTien.Text.Replace(",", ""));

           
                bool kếtQuả = hdBLL.ThanhToan(maKH, maNV, tongTien, dtGioHang);

                if (kếtQuả)
                {
                    MessageBox.Show("Thanh toán thành công! Tồn kho đã tự động cập nhật.", "Thông báo");

               
                    dtGioHang.Rows.Clear();
                    txtTongTien.Text = "0";
                    cboKhachHang.SelectedIndex = -1;
                    cboTruyen.SelectedIndex = -1;
                    nmSoLuong.Value = 1;
                }
                else
                {
                    MessageBox.Show("Có lỗi xảy ra trong quá trình lưu hóa đơn.", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}