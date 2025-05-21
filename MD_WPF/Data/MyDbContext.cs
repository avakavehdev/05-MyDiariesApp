using Microsoft.EntityFrameworkCore;
using MD_WPF.Models;

namespace MD_WPF.Data
{
    // ✅ Tarif kelas asli baraye modiriyat database
    // ✅ In maghze database to hast. yani inja tarif kardi ke:
    // ✅ Barname to che jadval hayi dare va chetor bayad be database vasl beshe.
    // ✅ To in file jadval ha ro moarefi mikoni va settinghaye vasl shodan be database ro midi.
    // ✅ Barname az in rah mifahme chetor data ro bekhone ya benevise.

    public class MyDbContext : DbContext  // ✅ In kelas az EF Core yad migire chetor ba database kar kone chon az DbContext be ers borde

    {
        // ✅ yani ba in 2ta, EF Core midone che jadval haei to database bayad bashe

        // تعریف جدول دفترچه‌ها (Diary)
        public DbSet<Diary> Diaries { get; set; }



        // سازنده کلاس که تنظیمات اتصال به دیتابیس را می‌گیرد
        public MyDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions) // ✅ dbContextOptions: moshakhasat vasl shodan be database ro migire va be EF Core pass mide

        {

        }
    }
}
