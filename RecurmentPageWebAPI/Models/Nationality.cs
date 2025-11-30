using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecurmentPageWebAPI.Models
{
    [Table("nationalities")]
    public class Nationality
    {
        [Column("nationalityid")]
        public int NationalityId { get; set; }

        [Column("name")]
        public string Name { get; set; }

        public ICollection<Worker> Workers { get; set; }
    }
}
