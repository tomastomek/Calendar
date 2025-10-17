namespace Calendar
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // unikatni index slozeny z id, starttime, endtime
            modelBuilder.Entity<MeetingModel>()
                .HasIndex(m => new { m.OwnerId, m.StartTime, m.EndTime })
                .IsUnique();
        }

        public DbSet<MeetingModel> Meetings => Set<MeetingModel>();
        public DbSet<MeetingLink> MeetingLinks => Set<MeetingLink>();
    }
}
