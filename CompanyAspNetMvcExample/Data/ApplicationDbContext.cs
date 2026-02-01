using CompanyAspNetMvcExample.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyAspNetMvcExample.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Tag> Tags { get; set; }

        public DbSet<Note> Notes { get; set; }

        public DbSet<NoteTags> NotesTags { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Вибираються всі сутності, що наслідуються від Auditable і були змінені або додані
            foreach (var entry in ChangeTracker.Entries<Auditable>())
            {
                //Якщо сутність додано, то оновлюються обидва поля
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
                //Якщо оновлено, то тільки UpdatedAt
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Налаштування складеного первинного ключа для NoteTags
            modelBuilder.Entity<NoteTags>().HasKey(nt => new { nt.NoteId, nt.TagId});

            new DbInitializer(modelBuilder).Seed();
        }
    }
}
