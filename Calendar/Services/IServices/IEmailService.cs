namespace Calendar.Services.IServices
{
    public interface IEmailService
    {
        Task SendMeetingConfirmationAsync(string ownerEmail, MeetingModel meeting);
    }
}
