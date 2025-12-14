using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace WindowsFormsApp11.BackEnd
{
    public class DBconnection
    {
        private static string strcon = "Data Source=DESKTOP-LRNAUQJ\\NDBT;Initial Catalog=QLTV;Integrated Security=True;TrustServerCertificate=True";
        //SqlConnection
        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(strcon);
            return conn;
        }
        //SqlDataAdapter
        //SqlDataReader
        //SqlCommand
        //SqlParameters
    }
}
