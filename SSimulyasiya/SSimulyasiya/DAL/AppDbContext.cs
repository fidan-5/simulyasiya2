//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;
//using SSimulyasiya.DAL;
//using SSimulyasiya.Models;

//namespace SSimulyasiya.DAL
//{
//    public class AppDbContext: DbContext
//    {
//        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
//        {
//        }
//        public DbSet<Members> members { get; set; }
//    }
//}


using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SSimulasiya.Models;

namespace SSimulasiya.DAL
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Member> Members { get; set; }
    }
}