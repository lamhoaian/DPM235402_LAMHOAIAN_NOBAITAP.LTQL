using System;
using System.Security.Policy;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.GUI__Presentation_Layer_;

namespace QuanLyCuaHangTruyen.GUI
{
    public partial class frmMain : Form
    {
        private string vaiTro;

        public frmMain(string quyenHienTai)
        {
            frmFlash flash = new frmFlash();
            flash.ShowDialog();
            InitializeComponent();
            this.vaiTro = quyenHienTai;
            this.IsMdiContainer = true;

           
            this.Load += frmMain_Load;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            PhanQuyen();
        }

        private void PhanQuyen()
        {
           
            if (vaiTro.Trim().ToLower() != "admin")
            {
            
                mnuNhanVien.Enabled = false;
                mnuBaoCaoDoanhThu.Enabled = false;
                mnuBaoCaoTonKho.Enabled = false;

             
                mnuTheLoai.Enabled = false;
                mnuTruyenTranh.Enabled = false;
                mnuNhapKho.Enabled = false; 
            }
        }


        private void MoFormCon(Form f)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child.Name == f.Name)
                {
                    child.Activate();
                    return;
                }
            }
            f.MdiParent = this;
            f.Show();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmKhachHang());
        }

        private void mnuBanHang_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmHoaDon());
        }

        private void mnuNhapKho_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmNhapKho());
        }

        
        private void mnuTheLoai_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmTheLoai());
        }

        private void mnuTruyenTranh_Click_1(object sender, EventArgs e)
        {
            MoFormCon(new frmTruyenTranh());
        }

        private void mnuBaoCaoDoanhThu_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmBaoCaoDoanhThu());
        }

        private void mnuBaoCaoTonKho_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmBaoCaoTonKho());
        }

        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            MoFormCon(new AboutBox1());
        }

        private void tstThongKe_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmBaoCaoDoanhThu());
        }

        private void tstKhachHang_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmKhachHang());
        }

        private void tsbTheLoai_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmTheLoai());
        }

        private void tsbThoat_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmLogin());
        }

        private void tsbAbout_Click(object sender, EventArgs e)
        {
            MoFormCon(new AboutBox1());
        }

        private void mnuDangXuat_Click_1(object sender, EventArgs e)
        {
            MoFormCon(new frmLogin());
        }

        private void mnuThoat_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void hệThốngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void trợGiúpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mnuHuongDan_Click(object sender, EventArgs e)
        {
            try
            {
             
                System.Diagnostics.Process.Start("notepad.exe", "HuongDan.txt");
            }
            catch (Exception)
            {
                MessageBox.Show("Không tìm thấy file HuongDan.txt! Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void mnuNhanVien_Click_1(object sender, EventArgs e)
        {
            MoFormCon(new frmNhanVien());
        }
    }
}