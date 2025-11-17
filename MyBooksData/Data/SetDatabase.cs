using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyBooksApp;

namespace MyBooksData.Data
{
    public static class SetDatabase
    {
        public static MyDbContext BuildDatabase(DatabaseTypes dbType)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MyDbContext>();

            if (dbType == DatabaseTypes.SQLite)
            {
                optionsBuilder.UseSqlite(CoreSettings.ConnectionStringSQLite);
            }
            else if (dbType == DatabaseTypes.SQLServer)
            {
                //optionsBuilder.UseSqlServer(CoreSettings.ConnectionStringSQLServer);
            }

            return new MyDbContext(optionsBuilder.Options);
        }
    }
    public enum DatabaseTypes
    {
        SQLite = 0,
        SQLServer = 1,
        MySQL = 2
    }
}
