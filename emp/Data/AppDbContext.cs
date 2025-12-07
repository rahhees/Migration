    using emp.Models;
    using Microsoft.EntityFrameworkCore;

    namespace emp.Data
    {
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> Options) : base(Options)
            {
            }

            public DbSet<Emp> Employeesss { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<Emp>().Property(e => e.Id).ValueGeneratedNever();

            modelBuilder.Entity<Emp>().HasData(
                          new Emp { Id = 1, EmpName = "Arjun Kumar", Salary = 45000 },
                    new Emp { Id = 2, EmpName = "Sneha Ramesh", Salary = 52000 },
                    new Emp { Id = 3, EmpName = "David Thomas", Salary = 980000 }
                    );
            }

   
        }
    }
