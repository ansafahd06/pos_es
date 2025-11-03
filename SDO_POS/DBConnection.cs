using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SDO_POS
{
    internal class DBConnection
    {
        public static string GetDatabasePath()
        {
            // Construct the dynamic path
            string dbPath = @"Data Source=../../../../../SDO_POSDB.db";
            string connectionString = $"Data Source={dbPath};Version=3;";

            if (!File.Exists(dbPath))
            {
                return null;
            }
            else
            {
                return connectionString;
            }
        }
    }
}
