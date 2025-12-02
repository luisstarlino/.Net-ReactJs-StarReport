using Microsoft.EntityFrameworkCore;
using StarReport.Shared.Models;
using System;

namespace StarReport.Api.Context
{
    public class StarReportContext : DbContext
    {
        public StarReportContext(DbContextOptions<StarReportContext> options) : base(options) { }
        public DbSet<Report> Reports => Set<Report>();
    }
}
