using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp11.BackEnd
{
    public class DocGiaRepo
    {
        public int themdocgia(string MaDG, string TenDG, string Lop, string SDT)
        {
            string query = "INSERT INTO DOCGIA(MaDG,TenDG,Lop,SDT) VALUES (@MaDG,@TenDG,@Lop,@SDT)";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        ht.Parameters.AddWithValue("@MaDG", MaDG);
                        ht.Parameters.AddWithValue("@TenDG", TenDG);
                        ht.Parameters.AddWithValue("@Lop", Lop);
                        ht.Parameters.AddWithValue("@SDT", SDT);
                        return ht.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception(e.Message);
                }
            }
        }
        public DataSet hienthidocgia()
        {
            DataSet dg = null;
            string query = "SELECT * FROM DOCGIA";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        dg = new DataSet();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(ht))
                        {
                            adapter.Fill(dg, "HienthiDocGia");
                        }
                        return dg;
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("Lỗi truy vấn\n" + e.Message);
                }
            }
        }
        public int capnhatdocgia(string MaDG, string TenDG, string Lop, string SDT)
        {
            string query = "UPDATE DOCGIA SET TenDG = @TenDG,Lop = @Lop,SDT = @SDT WHERE MaDG = @MaDG";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        ht.Parameters.AddWithValue("@MaDG", MaDG);
                        ht.Parameters.AddWithValue("@TenDG", TenDG);
                        ht.Parameters.AddWithValue("@Lop", Lop);
                        ht.Parameters.AddWithValue("@SDT", SDT);
                        return ht.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception(e.Message);
                }
            }
        }
        public int xoadocgia(string MaDG)
        {
            string query = "DELETE FROM DOCGIA WHERE MaDG = @MaDG";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        ht.Parameters.AddWithValue("@MaDG", MaDG);
                        return ht.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception(e.Message);
                }
            }
        }
    }
}
