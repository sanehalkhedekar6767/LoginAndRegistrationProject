using Microsoft.EntityFrameworkCore;

namespace LoginAndRegistrationProject.Models
{
    public class MyDBContext:DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
       
    }
}
