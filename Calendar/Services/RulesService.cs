using PublicHoliday;

namespace Calendar.Services
{
    public class RulesService
    {
        private readonly CzechRepublicPublicHoliday _holidays = new();

        public TimeSpan DayStart => TimeSpan.FromHours(9);
        public TimeSpan DayEnd => TimeSpan.FromHours(16);
        public int MaxMeetingsPerDay => 3;
        public int MinPauseMinutes => 15;

        public bool IsWeekend(DateTime date) => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        public bool IsPublicHoliday(DateTime date) => _holidays.IsPublicHoliday(date);

        public bool IsPastOrToday(DateTime date) => date.Date <= DateTime.Today;

        public bool IsTooFarInFuture(DateTime date) => date.Date > DateTime.Today.AddMonths(2);

        public bool CanSchedule(DateTime date, int existingMeetings) =>
            !IsWeekend(date) &&
            !IsPublicHoliday(date) &&
            !IsPastOrToday(date) &&
            !IsTooFarInFuture(date) &&
            existingMeetings < MaxMeetingsPerDay;

        public List<(DateTime Start, DateTime End)> GenerateSlots(DateTime date, int durationMinutes)
        {
            var interval = Math.Min(durationMinutes, 60);
            var slots = new List<(DateTime, DateTime)>();

            var current = date.Date.Add(DayStart);
            var dayEnd = date.Date.Add(DayEnd);

            while (current.AddMinutes(durationMinutes) <= dayEnd)
            {
                slots.Add((current, current.AddMinutes(durationMinutes)));
                current = current.AddMinutes(interval);
            }

            return slots;
        }

        public bool IsSlotAvailable(DateTime start, DateTime end, List<MeetingModel> existingMeetings)
        {
            var expandedStart = start.AddMinutes(-MinPauseMinutes);
            var expandedEnd = end.AddMinutes(MinPauseMinutes);

            return !existingMeetings.Any(m => m.StartTime < expandedEnd && m.EndTime > expandedStart);
        }
    }
}
