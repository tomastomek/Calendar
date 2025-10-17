namespace Calendar.Services
{
    public class MeetingService : IMeetingService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
        private readonly RulesService _rules;
        private readonly IMeetingLinkService _linkService;
        private readonly EventNotifierService _notifier;
        private readonly EmailService _emailService;

        public MeetingService(IDbContextFactory<ApplicationDbContext> dbFactory, RulesService rules, IMeetingLinkService linkService, EventNotifierService notifier, EmailService emailService)
        {
            _dbFactory = dbFactory;
            _rules = rules;
            _linkService = linkService;
            _notifier = notifier;
            _emailService = emailService;
        }

        public async Task AddMeetingAsync(MeetingModel meeting, Guid linkId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            try
            {
                var link = await _linkService.GetLinkAsync(linkId);
                if (link == null)
                    throw new InvalidOperationException("Odkaz neexistuje");
                if (link.IsUsed)
                    throw new InvalidOperationException("Odkaz uz byl použitý");

                var slotTaken = await db.Meetings.AnyAsync(m =>
                    m.OwnerId == meeting.OwnerId &&
                    m.StartTime < meeting.EndTime &&
                    m.EndTime > meeting.StartTime);


                if (slotTaken)
                    throw new InvalidOperationException("Tento čas již byl obsazen");

                var marked = await _linkService.TryMarkLinkAsUsedAsync(linkId);
                if (!marked)
                    throw new InvalidOperationException("Odkaz byl právě použit někým jiným");

                db.Meetings.Add(meeting);

                await db.SaveChangesAsync();

                await transaction.CommitAsync();

                _notifier.NotifyMeetingChanged(meeting);

                await _emailService.SendMeetingConfirmationAsync(link.OwnerEmail, meeting);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteMeetingAsync(Guid meetingId)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var meeting = await db.Meetings.FindAsync(meetingId);
            if (meeting != null)
            {
                await _linkService.MarkLinkAsUnusedAsync(meeting.LinkId);
                db.Meetings.Remove(meeting);
                await db.SaveChangesAsync();
                _notifier.NotifyMeetingChanged(meeting);
            }
        }

        public async Task<List<MeetingModel>> GetMeetingsForDayAsync(string ownerId, DateTime date)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            return await db.Meetings
                .Where(m => m.OwnerId == ownerId && m.StartTime.Date == date.Date)
                .OrderBy(m => m.StartTime)
                .ToListAsync();
        }

        public async Task<List<MeetingModel>> GetMeetingsForMonthAsync(string ownerId, int year, int month)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            return await db.Meetings
                .Where(m => m.OwnerId == ownerId && m.StartTime.Date >= start && m.StartTime.Date <= end)
                .ToListAsync();
        }

        public async Task<List<TimeSlot>> GetAvailableTimeSlots(string ownerId, DateTime date, int duration)
        {
            var slots = new List<TimeSlot>();
            var existingMeetings = await GetMeetingsForDayAsync(ownerId, date);

            foreach (var (start, end) in _rules.GenerateSlots(date, duration))
            {
                var available = _rules.IsSlotAvailable(start, end, existingMeetings);
                var directOverlap = existingMeetings.Any(m => m.StartTime < end && m.EndTime > start);
                var reason = available ? "" : directOverlap ? "obsazeno" : "nedostupné";
                slots.Add(new TimeSlot
                {
                    StartTime = start,
                    EndTime = end,
                    IsAvailable = available,
                    Label = $"{start:HH:mm} - {end:HH:mm}" + (available ? "" : $" ({reason})"),
                    Reason = reason
                });
            }

            return slots;
        }
    }
}
