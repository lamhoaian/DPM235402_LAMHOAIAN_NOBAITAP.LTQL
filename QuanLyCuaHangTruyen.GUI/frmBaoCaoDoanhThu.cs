using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;

namespace QuanLyCuaHangTruyen.GUI
{
    public partial class frmBaoCaoDoanhThu : Form
    {
        BaoCaoBLL bcBLL = new BaoCaoBLL();

        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
        }

        private void btnXuatPDF_Click_1(object sender, EventArgs e)
        {
                MessageBox.Show("Tính năng in PDF yêu cầu tích hợp thư viện iTextSharp hoặc thiết kế Report Viewer.\nSinh viên sẽ cập nhật trong các phiên bản sau của đồ án!", "Hướng phát triển");
            
        }

        private void btnXuatExcel_Click_1(object sender, EventArgs e)
        {
            if (dgvBaoCao.Rows == null || dgvBaoCao.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                return;
            }
            MessageBox.Show("Tính năng này yêu cầu tích hợp thư viện EPPlus hoặc Microsoft Excel Interop.\nSinh viên sẽ cập nhật trong các phiên bản sau của đồ án!", "Hướng phát triển");
        }

        private void btnXemBaoCao_Click_1(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;


            if (tuNgay > denNgay)
            {
                MessageBox.Show("Lỗi: 'Từ ngày' không được lớn hơn 'Đến ngày'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

       
            DataTable dt = bcBLL.LayDoanhThu(tuNgay, denNgay);
            dgvBaoCao.DataSource = dt;

          
            if (dgvBaoCao.Columns.Count >= 5)
            {
                dgvBaoCao.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
                dgvBaoCao.Columns["NgayLap"].HeaderText = "Ngày Lập";
                dgvBaoCao.Columns["TenNhanVien"].HeaderText = "Nhân Viên Thu Ngân";
                dgvBaoCao.Columns["TenKhachHang"].HeaderText = "Khách Hàng";
                dgvBaoCao.Columns["TongTien"].HeaderText = "Tổng Tiền";

              
                dgvBaoCao.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvBaoCao.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

         
            decimal tongDoanhThu = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongDoanhThu += Convert.ToDecimal(row["TongTien"]);
            }

            MessageBox.Show(string.Format("Đã tải xong dữ liệu!\n\nTổng doanh thu trong kỳ: {0:N0} VNĐ", tongDoanhThu), "Thống Kê", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}