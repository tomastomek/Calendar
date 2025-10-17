namespace Calendar.Models
{
    public class TimeSlot
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Label { get; set; } = "";
        public string Key => $"{StartTime:yyyyMMddHHmm}_{EndTime:yyyyMMddHHmm}";

        public override bool Equals(object? obj)
        {
            if (obj is not TimeSlot other)
                return false;
            return StartTime == other.StartTime && EndTime == other.EndTime;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(StartTime, EndTime);
        }
    }
}
