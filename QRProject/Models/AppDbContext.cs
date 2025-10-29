using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace QRProject.Models
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }

        public DbSet<Participant> Participants { get; set; }
        public DbSet<ParticipantEntry> ParticipantEntries { get; set; }
        public DbSet<QrCode> QrCodes { get; set; }
    }
}
