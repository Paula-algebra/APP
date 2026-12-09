using Krznaric_AADBDT.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Krznaric_AADBDT.Data
{
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Photo> Photos { get; set; }
        public DbSet<ActionLog> ActionLogs { get; set; }

    }
}