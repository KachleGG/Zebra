using Google.Protobuf.Compiler;
using Microsoft.EntityFrameworkCore;

namespace Zebra
{
    public class MyContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("server=mysqlstudenti.litv.sssvt.cz;database=4b1_kachlikmarek_db2;user=kachlikmare;password=123456");
        }

    }

}
