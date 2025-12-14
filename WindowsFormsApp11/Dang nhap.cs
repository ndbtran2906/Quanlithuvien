using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp11.BackEnd;

namespace WindowsFormsApp11
{
    public partial class Dangnhap : Form
    {
        private UserService _userService;
        public Dangnhap()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

  
      private void button_Dangnhap_Click(object sender, EventArgs e)
        {
            string username = textBox_Tendangnhap.Text.Trim();
            string password = textBox_Matkhau.Text.Trim();
            _userService = new UserService();
            if (username.IsNullOrEmpty())
            {
                MessageBox.Show("Tên đăng nhập không được để trống", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.textBox_Tendangnhap.Focus();
                return;
            }
            else if (password.IsNullOrEmpty())
            {
                MessageBox.Show("Mật khẩu không được để trống", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.textBox_Matkhau.Focus();
                return;
            }
            Users authenticatedUser = _userService.AuthenticatedUser(username, password);
            if (authenticatedUser != null)
            {
                MessageBox.Show("Đăng nhập thành công");
                this.Hide();
                new Trang_chu().ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng kiểm tra lại tên người dùng hoặc mật khẩu");
                return;
            }

        }

        private void button_Huy_Click(object sender, EventArgs e)
        {
            DialogResult xacnhan = MessageBox.Show("Bạn có muốn thoát chương trình không ?", "Thông báo",MessageBoxButtons.YesNo);
            if(xacnhan == DialogResult.Yes)
            {
                Application.Exit();
            }    
        }

        private void Dangnhap_Load(object sender, EventArgs e)
        {
           
        }
    }
}