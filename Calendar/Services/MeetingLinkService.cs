namespace Calendar.Services
{
    public class MeetingLinkService : IMeetingLinkService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
        private readonly EventNotifierService _notifier;

        public MeetingLinkService(IDbContextFactory<ApplicationDbContext> dbFactory, EventNotifierService notifier)
        {
            _dbFactory = dbFactory;
            _notifier = notifier;
        }

        public async Task<MeetingLink> GenerateLinkAsync(string ownerId, string ownerName, string ownerEmail)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var link = new MeetingLink
            {
                OwnerId = ownerId,
                OwnerName = ownerName,
                OwnerEmail = ownerEmail
            };

            db.MeetingLinks.Add(link);
            await db.SaveChangesAsync();

            _notifier.NotifyLinkChanged(link);

            return link;
        }

        public async Task<MeetingLink?> GetLinkAsync(Guid linkId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            return await db.MeetingLinks.FirstOrDefaultAsync(l => l.LinkId == linkId);
        }

        public async Task<List<MeetingLink>> GetLinksForUserAsync(string ownerId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            return await db.MeetingLinks
                    .Where(l => l.OwnerId == ownerId)
                    .OrderByDescending(l => l.CreatedAt)
                    .ToListAsync();
        }

        public async Task<bool> TryMarkLinkAsUsedAsync(Guid linkId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var link = await db.MeetingLinks.FirstOrDefaultAsync(l => l.LinkId == linkId);
            if (link == null || link.IsUsed) return false;
            link.IsUsed = true;
            try
            {
                await db.SaveChangesAsync();
                _notifier.NotifyLinkChanged(link);
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> MarkLinkAsUnusedAsync(Guid linkId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var link = await db.MeetingLinks.FirstOrDefaultAsync(l => l.LinkId == linkId);
            if (link == null || !link.IsUsed) return false;

            link.IsUsed = false;
            try
            {
                await db.SaveChangesAsync();
                _notifier.NotifyLinkChanged(link);
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }
    }
}
