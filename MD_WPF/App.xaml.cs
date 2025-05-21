using MD_WPF.Data;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace MD_WPF
{
    // ✅ Baraye khandane data dar hameye barname estefade mishe
    // ✅ Ino gozashtim tu App ta betunim az harja be database dastresi dashte bashim
    // ✅ vali bayad khodemoon config esh konim (mesle inja)

    // ✅ OnStartup yani vaghti barname ejra mishe in method ejra mishe
    // ✅ Vali vaghti mikhay migration bezani, barname aslan ejra nemishe va in method ejra nemishe

    // ✅ Baraye vasl shodan be database dar zamane ejraye barname az in method estefade mishe
    // ✅ Dar inja optionsBuilder misazim va behesh address database ro midim
    // ✅ KavehDBContext ro bar asas in options misazim ta dar hame barname dastresi dashte bashim


    public partial class App : Application // App klas e asli baraye start kardan barname 
    {
        public static MyDbContext KavehDBContext; // Inja DbContext ro static gozashtim ta hame ja betoonim be database dastresi dashte bashim

        protected override void OnStartup(StartupEventArgs e) // In method vaghti barname start mishe ejra mishe
        {
            KavehDBContext = SetDatabase.BuildDatabase(DatabaseTypes.SQLServer);
        }
    }
}
