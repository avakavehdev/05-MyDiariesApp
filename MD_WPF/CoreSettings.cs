using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD_WPF
{
    public class CoreSettings
    {
        public static string ConnectionStringSQLServer = "Server=.;Database=DiaryAppDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";
        public static string ConnectionStringSQLite = "Data Source=MD_DB.db";
    }
}
