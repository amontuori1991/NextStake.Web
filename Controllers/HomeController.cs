using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NextStake.Web.Data;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace NextStake.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetLeagues()
        {
            var leagues = await (from m in _context.Matches
                                 join l in _context.Leagues on m.LeagueId equals l.Id
                                 where !new[] { "FT", "AET", "PEN", "CANC" }.Contains(m.StatusShort)
                                 select new
                                 {
                                     l.Id,
                                     l.Name,
                                     l.CountryCode
                                 })
                                .Distinct()
                                .OrderBy(x => x.CountryCode)
                                .ThenBy(x => x.Id)
                                .ToListAsync();

            var result = leagues.Select(l => new
            {
                id = l.Id,
                name = $"{l.CountryCode} - {l.Name}"
            });

            return Json(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetRoundsByLeague(int leagueId)
        {
            var today = DateTime.UtcNow.Date;

            var upcomingRounds = await _context.Matches
                .Where(m => m.LeagueId == leagueId &&
                            m.StatusShort == "NS" &&
                            m.Date >= today) // solo partite future reali
                .GroupBy(m => m.LeagueRound)
                .Select(g => new
                {
                    Round = g.Key,
                    FirstDate = g.Min(x => x.Date)
                })
                .OrderBy(g => g.FirstDate)
                .Select(g => g.Round)
                .ToListAsync();

            return Json(new { success = true, rounds = upcomingRounds });
        }



        [HttpGet]
        public async Task<IActionResult> GetMatchesByDate(string date)
        {
            if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime selectedDate))
            {
                return BadRequest("Formato data non valido");
            }

            var matches = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Where(m => m.Date.Date == selectedDate.Date)
                .OrderBy(m => m.Id) // Ordina per ID match come richiesto
                .Select(m => new
                {
                    Id = m.Id,  // Mostra ID del match
                    Partita = m.HomeTeam.Name + " - " + m.AwayTeam.Name,
                    Data = m.Date.ToString("dd/MM/yyyy"),
                    Risultato = (m.StatusShort == "FT" || m.StatusShort == "AET" || m.StatusShort == "PEN")
                                ? $"{m.HomeGoal} - {m.AwayGoal}"
                                : ""
                })
                .ToListAsync();

            return Json(matches);
        }

        [HttpGet]
        public async Task<IActionResult> GetUpcomingMatchesByLeague(int leagueId)
        {
            var matches = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Where(m => m.LeagueId == leagueId &&
                            m.StatusShort != "FT" &&
                            m.StatusShort != "AET" &&
                            m.StatusShort != "PEN")
                .OrderBy(m => m.Id)
                .Select(m => new
                {
                    Id = m.Id,  // nuovo campo per debug
                    Partita = m.HomeTeam.Name + " - " + m.AwayTeam.Name,
                    Data = m.Date.ToString("dd/MM/yyyy"), // data completa
                    Risultato = new[] { "FT", "AET", "PEN" }.Contains(m.StatusShort)
                                ? $"{m.HomeGoal} - {m.AwayGoal}"
                                : ""
                })
                .ToListAsync();

            return Json(matches);
        }

        [HttpGet]
        public async Task<IActionResult> GetMatchesByLeagueAndRound(int leagueId, string round)
        {
            // Ricaviamo la stagione più recente tra le partite concluse per quella lega
            var seasonAttuale = await _context.Matches
                .Where(m => m.LeagueId == leagueId &&
                            (m.StatusShort == "FT" || m.StatusShort == "AET" || m.StatusShort == "PEN"))
                .OrderByDescending(m => m.Date)
                .Select(m => m.Season)
                .FirstOrDefaultAsync();

            var today = DateTime.UtcNow.Date;

            var matches = await _context.Matches
     .Include(m => m.HomeTeam)
     .Include(m => m.AwayTeam)
     .Where(m => m.LeagueId == leagueId &&
                 m.LeagueRound == round &&
                 m.Season == seasonAttuale &&
                 !(m.StatusShort == "NS" && m.Date < today))
     .OrderBy(m => m.Date)
     
     .Select(m => new
     {
         Id = m.Id,
         Partita = m.HomeTeam.Name + " - " + m.AwayTeam.Name,
         Data = m.Date.ToString("dd/MM/yyyy"),
         Risultato = (m.StatusShort == "FT" || m.StatusShort == "AET" || m.StatusShort == "PEN")
                     ? $"{m.HomeGoal} - {m.AwayGoal}"
                     : ""
     })
     .ToListAsync();


            return Json(matches);
        }



    }
}
