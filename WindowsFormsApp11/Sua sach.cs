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
    public partial class Sua_sach : Form
    {
        private UserRepo _userRepo;
        private SachRepo _sachRepo;
        public Sua_sach()
        {
            InitializeComponent();
            _sachRepo = new SachRepo();
            DataSet sach = _sachRepo.hienthisach();
            dataGridView_Sach.DataSource = sach.Tables["HienthiSach"];
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _sachRepo = new SachRepo();
            string MaSach = textBox_MaSach.Text.Trim();
            try
            {
                if (_sachRepo.xoasach(MaSach) > 0)
                {
                    MessageBox.Show("Đã xóa sách");
                }
                else
                {
                    MessageBox.Show("Chưa xóa sách");                    
                }
                DataSet sach = _sachRepo.hienthisach();
                dataGridView_Sach.DataSource = sach.Tables["HienthiSach"];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_Them_Click(object sender, EventArgs e)
        {
            _sachRepo = new SachRepo();
            string MaSach = textBox_MaSach.Text.Trim();
            string TenSach = textBox_TenSach.Text.Trim();
            string TacGia = textBox_TacGia.Text.Trim();
            string slgton = textBox_SoLuongTon.Text.Trim();
            int SoLuongTon = int.Parse(slgton);
            string MaTheLoai = textBox_MaTheLoai.Text.Trim();
            try
            {
                if (_sachRepo.themsach(MaSach, TenSach, TacGia, SoLuongTon, MaTheLoai) > 0)
                {
                    MessageBox.Show("Đã thêm sách");
                }
                else
                {
                    MessageBox.Show("Chưa thêm sách");
                }
                DataSet sach = _sachRepo.hienthisach();
                dataGridView_Sach.DataSource = sach.Tables["HienthiSach"];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            } 
        }

        private void Sua_sach_Load(object sender, EventArgs e)
        {

        }

        private void button_CâpNhat_Click(object sender, EventArgs e)
        {
            _sachRepo = new SachRepo();
            string MaSach = textBox_MaSach.Text.Trim();
            string TenSach = textBox_TenSach.Text.Trim();
            string TacGia = textBox_TacGia.Text.Trim();
            string slgton = textBox_SoLuongTon.Text.Trim();
            int SoLuongTon = int.Parse(slgton);
            string MaTheLoai = textBox_MaTheLoai.Text.Trim();

            if (_sachRepo.capnhatsach(MaSach, TenSach, TacGia, SoLuongTon, MaTheLoai) > 0)
            {
                MessageBox.Show("Đã cập nhật sách");
            }
            else
            {
                MessageBox.Show("Chưa cập nhật sách");
            }
            DataSet sach = _sachRepo.hienthisach();
            dataGridView_Sach.DataSource = sach.Tables["HienthiSach"];
        }
    }
}
