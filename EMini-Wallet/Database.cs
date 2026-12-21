using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace EMini_Wallet
{
    internal class Database
    {
        private const string ConnectionString =
            @"Server=DESKTOP-S9AMSQL\SQLEXPRESS;" +
            "Database=Mini_Ewallet;" +
            "Integrated Security=True;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
