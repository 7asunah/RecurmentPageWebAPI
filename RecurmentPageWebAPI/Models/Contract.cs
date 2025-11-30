using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecurmentPageWebAPI.Models
{
    [Table("contracts")]
    public class Contract
    {
        [Column("contractid")]
        public int ContractId { get; set; }

        [Column("clientid")]
        public int? ClientId { get; set; }
        public Client Client { get; set; }

        [Column("workerid")]
        public int? WorkerId { get; set; }
        public Worker Worker { get; set; }

        [Column("contractdate")]
        public DateTime? ContractDate { get; set; }

        [Column("requeststatus")]
        public string RequestStatus { get; set; }

        [Column("totalamount")]
        public decimal TotalAmount { get; set; }

        [Column("paidamount")]
        public decimal PaidAmount { get; set; }

        [Column("visafee")]
        public decimal VisaFee { get; set; }

        [Column("recruitmentfee")]
        public decimal RecruitmentFee { get; set; }

        [Column("servicefee")]
        public decimal ServiceFee { get; set; }

        [Column("notes")]
        public string Notes { get; set; }

        [Column("operationtime")]
        public DateTime? OperationTime { get; set; }

        public ICollection<Arrival> Arrivals { get; set; }
    }
}
