using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WindowsFormsApp11.BackEnd
{
    public class SachRepo
    {
        public int themsach(string MaSach, string TenSach, string TacGia, int SoLuongTon, string MaTheLoai)
        {
            string query = "INSERT INTO SACH(MaSach,TenSach,TacGia,SoLuongTon,MaTheLoai) VALUES (@MaSach,@TenSach,@TacGia,@SoLuongTon,@MaTheLoai)";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        ht.Parameters.AddWithValue("@Masach", MaSach);
                        ht.Parameters.AddWithValue("@TenSach", TenSach);
                        ht.Parameters.AddWithValue("@TacGia", TacGia);
                        ht.Parameters.AddWithValue("@SoLuongTon", SoLuongTon);
                        ht.Parameters.AddWithValue("@MaTheLoai", MaTheLoai);
                        return ht.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception(e.Message);
                }
            }
        }
        public DataSet hienthisach()
        {
            DataSet ds = null;
            string query = "SELECT * FROM SACH";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        ds = new DataSet();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(ht))
                        {
                            adapter.Fill(ds, "HienthiSach");
                        }
                        return ds;
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("Lỗi truy vấn\n" + e.Message);
                }
            }
        }
        public int capnhatsach(string MaSach, string TenSach, string TacGia, int SoLuongTon, string MaTheLoai)
        {
            string query = "UPDATE SACH SET TenSach = @TenSach,TacGia = @TacGia,SoLuongTon = @SoLuongTon, MaTheLoai = @MaTheLoai WHERE MaSach = @MaSach";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        ht.Parameters.AddWithValue("@MaSach", MaSach);
                        ht.Parameters.AddWithValue("@TenSach", TenSach);
                        ht.Parameters.AddWithValue("@TacGia", TacGia);
                        ht.Parameters.AddWithValue("@SoLuongTon", SoLuongTon);
                        ht.Parameters.AddWithValue("@MaTheLoai", MaTheLoai);
                        return ht.ExecuteNonQuery();
                    }
                }
                catch (Exception e)
                {
                    throw new Exception(e.Message);
                }
            }
        }
        public int xoasach(string MaSach)
        {
            string query = "DELETE FROM SACH WHERE MaSach = @MaSach";
            using (SqlConnection con = DBconnection.GetConnection())
            {
                try
                {
                    con.Open();
                    using (SqlCommand ht = new SqlCommand(query, con))
                    {
                        ht.Parameters.AddWithValue("@MaSach", MaSach);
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
