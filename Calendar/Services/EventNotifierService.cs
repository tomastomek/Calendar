namespace Calendar.Services
{
    public class EventNotifierService
    {
        public event Action<MeetingLink>? LinkChanged;
        public event Action<MeetingModel>? MeetingChanged;

        public void NotifyLinkChanged(MeetingLink link) => LinkChanged?.Invoke(link);
        public void NotifyMeetingChanged(MeetingModel meeting) => MeetingChanged?.Invoke(meeting);
    }
}
