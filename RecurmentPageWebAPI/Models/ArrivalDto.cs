using System;

namespace RecurmentPageWebAPI.DTOs
{
    public class ArrivalDto
    {
        public int ArrivalId { get; set; }
        public DateTime? ArrivalDay { get; set; }
        public TimeSpan? ArrivalTime { get; set; }
        public string ArrivalStatus { get; set; }
    }
}
