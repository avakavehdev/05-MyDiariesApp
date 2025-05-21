using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD_WPF.Data
{
    public static class SetDatabase
    {
        public static MyDbContext BuildDatabase(DatabaseTypes dbType)
        {
            // ✅ ساخت تنظیمات اتصال به دیتابیس
            var optionsBuilder = new DbContextOptionsBuilder<MyDbContext>();

            // ✅ تعریف رشته اتصال به SQL Server (اینجا می‌تونی تنظیمات خودت رو وارد کنی)
            if (dbType == DatabaseTypes.SQLite)
            {
                optionsBuilder.UseSqlite(CoreSettings.ConnectionStringSQLite);
            }
            else if (dbType == DatabaseTypes.SQLServer)
            {
                optionsBuilder.UseSqlServer(CoreSettings.ConnectionStringSQLServer);
            }

            // ✅ برگرداندن DbContext با تنظیمات بالا
            return new MyDbContext(optionsBuilder.Options); //Returns a ready-to-use DbContext instance, so EF can build migrations or update your database
        }
    }
    public enum DatabaseTypes
    {
        SQLite = 0,
        SQLServer = 1,
        MySQL = 2
    }
}



