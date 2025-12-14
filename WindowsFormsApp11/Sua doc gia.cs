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
    public partial class Sua_doc_gia : Form
    {
        private UserRepo _userRepo;
        private DocGiaRepo _docgiaRepo;
        public Sua_doc_gia()
        {
            InitializeComponent();
            _docgiaRepo = new DocGiaRepo();
            DataSet docgia = _docgiaRepo.hienthidocgia();
            dataGridView_DocGia.DataSource = docgia.Tables["HienthiDocGia"];
        }

        private void Sua_doc_gia_Load(object sender, EventArgs e)
        {

        }

        private void button_Them_Click(object sender, EventArgs e)
        {
            _docgiaRepo = new DocGiaRepo();
            string MaDG = textBox_MaDocGia.Text.Trim();
            string TenDG = textBox_TenDocGia.Text.Trim();
            string Lop = textBox_Lop.Text.Trim();
            string SDT = textBox_SDT.Text.Trim();
            try
            {
                if (_docgiaRepo.themdocgia(MaDG, TenDG, Lop, SDT) > 0)
                {
                    MessageBox.Show("Đã thêm độc giả");
                }
                else
                {
                    MessageBox.Show("Chưa thêm độc giả");
                }
                DataSet docgia = _docgiaRepo.hienthidocgia();
                dataGridView_DocGia.DataSource = docgia.Tables["HienthiDocGia"];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_CapNhat_Click(object sender, EventArgs e)
        {
            _docgiaRepo = new DocGiaRepo();
            string MaDG = textBox_MaDocGia.Text.Trim();
            string TenDG = textBox_TenDocGia.Text.Trim();
            string Lop = textBox_Lop.Text.Trim();
            string SDT = textBox_SDT.Text.Trim();

            if (_docgiaRepo.capnhatdocgia(MaDG, TenDG, Lop, SDT) > 0)
            {
                MessageBox.Show("Đã cập nhật độc giả");
            }
            else
            {
                MessageBox.Show("Chưa cập nhật độc giả");
            }
            DataSet docgia = _docgiaRepo.hienthidocgia();
            dataGridView_DocGia.DataSource = docgia.Tables["HienthiDocGia"];
        }

        private void button_Xoa_Click(object sender, EventArgs e)
        {
            _docgiaRepo = new DocGiaRepo();
            string MaDG = textBox_MaDocGia.Text.Trim();
            try
            {
                if (_docgiaRepo.xoadocgia(MaDG) > 0)
                {
                    MessageBox.Show("Đã xóa độc giả");
                }
                else
                {
                    MessageBox.Show("Chưa xóa độc giả");
                }
                DataSet docgia = _docgiaRepo.hienthidocgia();
                dataGridView_DocGia.DataSource = docgia.Tables["HienthiDocGia"];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
