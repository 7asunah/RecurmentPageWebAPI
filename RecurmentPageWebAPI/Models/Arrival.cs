using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecurmentPageWebAPI.Models
{
    [Table("arrivals")]
    public class Arrival
    {
        [Column("arrivalid")]
        public int ArrivalId { get; set; }

        [Column("contractid")]
        public int? ContractId { get; set; }
        public Contract Contract { get; set; }

        [Column("airport")]
        public string Airport { get; set; }

        [Column("flightnumber")]
        public string FlightNumber { get; set; }

        [Column("arrivalstatus")]
        public string ArrivalStatus { get; set; }

        [Column("note")]
        public string Note { get; set; }

        [Column("arrivalday")]
        public DateTime? ArrivalDay { get; set; }

        [Column("arrivaltime")]
        public TimeSpan? ArrivalTime { get; set; }

        [Column("operationtime")]
        public DateTime? OperationTime { get; set; }
    }
}
