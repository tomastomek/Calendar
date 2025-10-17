namespace Calendar.Services.IServices
{
    public interface IMeetingLinkService
    {
        Task<MeetingLink> GenerateLinkAsync(string ownerId, string ownerName, string ownerEmail);
        Task<MeetingLink?> GetLinkAsync(Guid linkId);
        Task<List<MeetingLink>> GetLinksForUserAsync(string ownerId);
        Task<bool> TryMarkLinkAsUsedAsync(Guid linkId);
        Task<bool> MarkLinkAsUnusedAsync(Guid linkId);
    }
}
