using System.ComponentModel.DataAnnotations;

namespace Calendar.Models
{
    public class MeetingModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string OwnerId { get; set; } = string.Empty;

        [Required]
        public string OwnerName { get; set; } = string.Empty;

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public string GuestName { get; set; } = string.Empty;

        [Required]
        public Guid LinkId { get; set; }
    }
}
