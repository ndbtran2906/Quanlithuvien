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
    public partial class Sua_phieu_muon : Form
    {
        private UserRepo _userRepo;
        private PhieuMuonRepo _phieumuonRepo;
        public Sua_phieu_muon()
        {
            InitializeComponent();
            _phieumuonRepo = new PhieuMuonRepo();
            DataSet phieumuon = _phieumuonRepo.hienthiphieumuon();
            dataGridView_PM.DataSource = phieumuon.Tables["HienthiPhieuMuon"];
        }

        private void Sua_phieu_muon_Load(object sender, EventArgs e)
        {

        }

    }

}
