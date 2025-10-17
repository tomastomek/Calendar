namespace Calendar.Services.IServices
{
    public interface IMeetingService
    {
        Task AddMeetingAsync(MeetingModel meeting, Guid linkId);
        Task DeleteMeetingAsync(Guid meetingId);
        Task<List<MeetingModel>> GetMeetingsForDayAsync(string ownerId, DateTime date);
        Task<List<MeetingModel>> GetMeetingsForMonthAsync(string ownerId, int year, int month);
        Task<List<TimeSlot>> GetAvailableTimeSlots(string ownerId, DateTime date, int duration);
    }
}
