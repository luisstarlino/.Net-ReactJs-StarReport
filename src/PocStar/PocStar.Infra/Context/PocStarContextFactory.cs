using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace PocStar.Infra.Context
{
    public class PocStarContextFactory : IDesignTimeDbContextFactory<PocStarContext>
    {
        public PocStarContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PocStarContext>();

            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=pocstar;Username=admin;Password=admin123");

            return new PocStarContext(optionsBuilder.Options);
        }
    }
}
