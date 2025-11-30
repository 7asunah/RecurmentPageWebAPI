using System;
using System.Collections.Generic;

namespace RecurmentPageWebAPI.DTOs
{
    public class ContractDto
    {
        public int ContractId { get; set; }
        public DateTime? ContractDate { get; set; }
        public string RequestStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public WorkerDto Worker { get; set; }
        public List<ArrivalDto> Arrivals { get; set; }
    }
}
