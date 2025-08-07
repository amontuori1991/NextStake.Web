using System;
using System.ComponentModel.DataAnnotations;

namespace NextStake.Web.Models
{
    public class User
    {
        [Key]  // <- QUESTA È LA PARTE FONDAMENTALE
        public string Username { get; set; }
        public string Password { get; set; }
        public DateTime? DueDate { get; set; }
        public string License { get; set; }
    }
}
