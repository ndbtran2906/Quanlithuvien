using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp11.BackEnd
{
    internal class PhieuMuonRepo
    {
        public DataSet hienthiphieumuon()
        {
            DataSet pm = null;
            string query = "SELECT * FROM PHIEUMUON";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        pm = new DataSet();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(ht))
                        {
                            adapter.Fill(pm, "HienthiPhieuMuon");
                        }
                        return pm;
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("Lỗi truy vấn\n" + e.Message);
                }
            }
        }
}
