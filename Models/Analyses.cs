using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NextStake.Web.Models
{
    [Table("Analyses")] // Specifica il nome della tabella se è diverso dal nome della classe
    public class Analyses
    {
        [Key]
        public int Id { get; set; }

        public string ViewName { get; set; }

        public string Description { get; set; }

        public string Type { get; set; }

        public string Enabled { get; set; }

        public int Progressive { get; set; }

        public string Query { get; set; }
    }
}