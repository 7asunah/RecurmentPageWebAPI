using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecurmentPageWebAPI.Models
{
    [Table("workers")]
    public class Worker
    {
        [Column("workerid")]
        public int WorkerId { get; set; }

        [Column("fullname")]
        public string FullName { get; set; }

        [Column("passportnumber")]
        public string PassportNumber { get; set; }

        [Column("notes")]
        public string Notes { get; set; }

        [Column("representativeid")]
        public int? RepresentativeId { get; set; }

        [Column("jobid")]
        public int? JobId { get; set; }
        public Job Job { get; set; }

        [Column("nationalityid")]
        public int? NationalityId { get; set; }
        public Nationality Nationality { get; set; }

        [Column("visanumber")]
        public string VisaNumber { get; set; }

        public ICollection<Contract> Contracts { get; set; }
    }
}
