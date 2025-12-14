using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp11.BackEnd
{
    public class UserRepo
    {
        public Users GetUserByUsername(string username)
        {
            Users user = null;
            string query = "SELECT Username, Password FROM TAIKHOAN WHERE Username = @u";
            using (SqlConnection conn = DBconnection.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new Users
                                {
                                    username = reader.GetString(0),
                                    password = reader.GetString(1),

                                };
                            }
                            return user;
                        }

                    }


                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi truy vấn \n" + ex.Message);
                }


            }
        }
        
    }
}