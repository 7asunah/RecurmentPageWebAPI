using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecurmentPageWebAPI.Models
{
    [Table("clients")]
    public class Client
    {
        [Column("clientid")]
        public int ClientId { get; set; }

        [Column("fullname")]
        public string FullName { get; set; }

        [Column("nationalid")]
        public string NationalId { get; set; }

        [Column("phonenumber")]
        public string PhoneNumber { get; set; }

        [Column("notes")]
        public string Notes { get; set; }

        public ICollection<Contract> Contracts { get; set; }
    }
}
