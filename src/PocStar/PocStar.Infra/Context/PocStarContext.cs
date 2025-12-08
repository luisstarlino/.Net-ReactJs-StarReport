using Microsoft.EntityFrameworkCore;
using PocStar.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PocStar.Infra.Context
{
    public class PocStarContext : DbContext
    {
        public PocStarContext(DbContextOptions<PocStarContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
