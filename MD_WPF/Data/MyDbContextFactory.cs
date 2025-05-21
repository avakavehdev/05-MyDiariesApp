using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MD_WPF.Data
{
    // ✅ Factory baraye ejad ya taghire database ast
    // ✅ IDesignTimeDbContextFactory: in baes mishe, vaghti migration mizani, ghabl az inke migration ro bezane, aval DbContext ro baraye un migration config mikone
    // ✅ ke EF Core bedone ejraye barname befahme baraye che database ba che address va settingi bayad migration bezane
    // ✅ in factory faghat baraye add-migration va update-database estefade mishe
    // ✅ In kelas vazife sakht DbContext makhsoos abzarhaye EF Core mesle Add-Migration ra darad
    // ✅ baes mishe EF Core betune settinghaye database ro begire hatta zamani ke barname ejra nashode

    // ✅ Vaghti mikhay add-migration ya update-database ro bezani,
    // ✅ EF Core bayad bedone be kodom database vasl beshe.
    // ✅ Ama chon barname hanooz ejra nashode,
    // ✅ EF nemidoone chetor bayad vasl beshe.
    // ✅ In file komak mikone:
    // ✅ 1. Ghabl az ejraye barname DbContext besaze
    // ✅ 2. Address va setting database ro behesh bede
    // ✅ 3. Ta EF betone migration ya update bezane


    public class MyDbContextFactory : IDesignTimeDbContextFactory<MyDbContext>
    {
        public MyDbContext CreateDbContext(string[] args) // In method yek DbContext amade barmigardone ke EF Core betune migration besaze ya database ro update kone
        {
            return SetDatabase.BuildDatabase(DatabaseTypes.SQLServer);
        }
    }
}
