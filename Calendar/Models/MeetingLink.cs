using System.ComponentModel.DataAnnotations;

namespace Calendar.Models
{
    public class MeetingLink
    {
        [Key]
        public Guid LinkId { get; set; } = Guid.NewGuid();

        [Required]
        public string OwnerId { get; set; } = string.Empty;

        [Required]
        public string OwnerName { get; set; } = string.Empty;

        [Required]
        public string OwnerEmail { get; set; } = string.Empty;

        public bool IsUsed { get; set; } = false;
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
