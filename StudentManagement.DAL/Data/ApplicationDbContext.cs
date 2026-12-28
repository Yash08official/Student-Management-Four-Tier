using Microsoft.EntityFrameworkCore;
using StudentManagement.DAL.Entities;

namespace StudentManagement.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<User> Users => Set<User>();
    }

}
