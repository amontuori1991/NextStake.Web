using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NextStake.Web.Models
{
    public class Match
    {
        public int Id { get; set; }

        public int HomeId { get; set; }
        public int AwayId { get; set; }

        [ForeignKey("HomeId")]
        public Team HomeTeam { get; set; }

        [ForeignKey("AwayId")]
        public Team AwayTeam { get; set; }

        public DateTime Date { get; set; }

        public string StatusShort { get; set; }

        public int? HomeGoal { get; set; }

        public int? AwayGoal { get; set; }

        public int LeagueId { get; set; }
        public int Season { get; set; }

        public string LeagueRound { get; set; } // Es: "Giornata 5"
    }
}
