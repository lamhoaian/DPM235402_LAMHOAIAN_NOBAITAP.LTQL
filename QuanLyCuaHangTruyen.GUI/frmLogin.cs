using System;
using System.Windows.Forms;
using QuanLyCuaHangTruyen.BLL;

namespace QuanLyCuaHangTruyen.GUI
{

    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            NhanVienBLL nvBLL = new NhanVienBLL();
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            try
            {
                if (nvBLL.KiemTraDangNhap(user, pass))
                {
                    string vaiTro = nvBLL.LayVaiTro(user, pass);

                    MessageBox.Show("Đăng nhập thành công! Quyền của bạn là: [" + vaiTro + "]", "Thông báo");

                    frmMain main = new frmMain(vaiTro);
                    this.Hide();
                    main.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
         
            else
            {
                txtPassword.UseSystemPasswordChar = true;  
            }
        }
    }
}