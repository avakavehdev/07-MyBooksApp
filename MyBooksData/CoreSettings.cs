using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBooksApp
{
    public class CoreSettings
    {
        public static string ConnectionStringSQLServer = "Server=.;Database=MyBooksAppDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";
        public static string ConnectionStringSQLite = "Data Source=MyBooksApp.db";
    }
}
