using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecurmentPageWebAPI.Models
{
    [Table("jobs")]
    public class Job
    {
        [Column("jobid")]
        public int JobId { get; set; }

        [Column("title")]
        public string Title { get; set; }

        public ICollection<Worker> Workers { get; set; }
    }
}
