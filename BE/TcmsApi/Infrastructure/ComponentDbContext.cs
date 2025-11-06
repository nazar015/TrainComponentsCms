using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class ComponentDbContext: DbContext
    {
        public DbSet<Rule> Rules { get; set; }
        public DbSet<Component> Components { get; set; }

        public ComponentDbContext(DbContextOptions<ComponentDbContext> options) : base(options)
        {
            bool created = Database.EnsureCreated();
            if (created)
            {
                var query = File.ReadAllText("..\\Infrastructure\\20250411SeedData.sql");
                Database.ExecuteSqlRaw(query);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rule>(entity =>
            {
                entity.Property(_ => _.Id).ValueGeneratedOnAdd();

                entity.HasIndex(_ => _.Name).IsUnique().HasDatabaseName("UQ_Rule_Name_Asc");

                entity.HasIndex(_ => _.UniqueNumber).IsUnique().HasDatabaseName("UQ_Rule_UniqueNumber_Asc");

                entity.Property(_ => _.CreatedOn).HasComputedColumnSql("getdate()");
            });

            modelBuilder.Entity<Component>(entity =>
            {
                entity.Property(_ => _.Id).ValueGeneratedOnAdd();

                entity.HasIndex(_ => _.Title).IsUnique().HasDatabaseName("UQ_Component_Title_Asc");

                entity.Property(_ => _.CreatedOn).HasComputedColumnSql("getdate()");

                entity.HasOne<Rule>(c => c.Rule).WithMany(r => r.Components).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
