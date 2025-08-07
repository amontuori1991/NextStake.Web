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
                            m.Date >= today)
                .GroupBy(m => m.LeagueRound)
                .Select(g => new
                {
                    Round = g.Key,
                    FirstDate = g.Min(x => x.Date)
                })
                .OrderBy(g => g.FirstDate)
                .Select(g => g.Round)
                .ToListAsync();

            var season = await _context.Matches
                .Where(m => m.LeagueId == leagueId && m.Season != 0)
                .OrderByDescending(m => m.Date)
                .Select(m => m.Season)
                .FirstOrDefaultAsync();

            return Json(new { success = true, rounds = upcomingRounds, season = season });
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
                .OrderBy(m => m.Id)
                .Select(m => new
                {
                    Id = m.Id,
                    Partita = m.HomeTeam.Name + " - " + m.AwayTeam.Name,
                    Data = m.Date.ToString("dd/MM/yyyy"),
                    Risultato = (m.StatusShort == "FT" || m.StatusShort == "AET" || m.StatusShort == "PEN")
                                ? $"{m.HomeGoal} - {m.AwayGoal}"
                                : "",
                    HomeId = m.HomeId,
                    AwayId = m.AwayId,
                    LeagueId = m.LeagueId,
                    Season = m.Season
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
                    Id = m.Id,
                    Partita = m.HomeTeam.Name + " - " + m.AwayTeam.Name,
                    Data = m.Date.ToString("dd/MM/yyyy"),
                    Risultato = new[] { "FT", "AET", "PEN" }.Contains(m.StatusShort)
                                ? $"{m.HomeGoal} - {m.AwayGoal}"
                                : ""
                })
                .ToListAsync();

            return Json(matches);
        }

        [HttpGet]
        public IActionResult GetLast5MatchesResults(int teamId, int leagueId, int season)
        {
            var recentMatches = _context.Matches
                .Where(m => (m.HomeId == teamId || m.AwayId == teamId)
                            && m.LeagueId == leagueId
                            && m.Season == season
                            && new[] { "FT", "AET", "PEN" }.Contains(m.StatusShort))
                .OrderByDescending(m => m.Date)
                .Take(5)
                .Select(m => new
                {
                    Id = m.Id,
                    HomeId = m.HomeId,
                    AwayId = m.AwayId,
                    HomeGoal = m.HomeGoal,
                    AwayGoal = m.AwayGoal
                })
                .ToList();

            var results = recentMatches.Select(m =>
            {
                bool isHome = m.HomeId == teamId;
                int goalsFor = isHome ? (m.HomeGoal ?? 0) : (m.AwayGoal ?? 0);
                int goalsAgainst = isHome ? (m.AwayGoal ?? 0) : (m.HomeGoal ?? 0);

                string outcome;
                if (goalsFor > goalsAgainst)
                    outcome = "Won";
                else if (goalsFor < goalsAgainst)
                    outcome = "Lost";
                else
                    outcome = "Drow";

                // Restituisce un oggetto con outcome e id
                return new { Outcome = outcome, Id = m.Id };
            });

            return Json(results);
        }

        [HttpGet]
        public async Task<IActionResult> GetH2HMatches(int homeId, int awayId, int leagueId, int matchId)
        {
            var h2hMatches = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Where(m => ((m.HomeId == homeId && m.AwayId == awayId) || (m.HomeId == awayId && m.AwayId == homeId)) &&
                            m.StatusShort == "FT" &&
                            m.LeagueId == leagueId &&
                            m.Id != matchId)
                .OrderByDescending(m => m.Date)
                .Take(10)
                .Select(m => new
                {
                    Data = m.Date.ToString("dd/MM/yyyy"),
                    Partita = m.HomeTeam.Name + " - " + m.AwayTeam.Name,
                    Risultato = $"{m.HomeGoal} - {m.AwayGoal}"
                })
                .ToListAsync();

            return Json(h2hMatches);
        }

        [HttpGet]
        public async Task<IActionResult> GetMatchesByLeagueAndRound(int leagueId, string round)
        {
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
                                : "",
                    HomeId = m.HomeId,
                    AwayId = m.AwayId,
                    LeagueId = m.LeagueId,
                    Season = m.Season
                })
                .ToListAsync();

            return Json(matches);
        }

        [HttpGet]
        public async Task<IActionResult> TeamInfo(int teamId, int matchId, int leagueId, int season)
        {
            var team = await _context.Teams.FindAsync(teamId);

            // Recupera le ultime 5 partite per la squadra
            var last5Matches = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Where(m => (m.HomeId == teamId || m.AwayId == teamId)
                            && m.LeagueId == leagueId
                            && m.Season == season
                            && new[] { "FT", "AET", "PEN" }.Contains(m.StatusShort))
                .OrderByDescending(m => m.Date)
                .Take(5)
                .Select(m => new
                {
                    Id = m.Id,
                    Date = m.Date.ToString("dd/MM/yyyy"),
                    HomeTeamName = m.HomeTeam.Name,
                    AwayTeamName = m.AwayTeam.Name,
                    HomeGoal = m.HomeGoal,
                    AwayGoal = m.AwayGoal,
                    IsSelected = m.Id == matchId // Indica se questa è la partita cliccata
                })
                .ToListAsync();

            ViewBag.TeamId = teamId;
            ViewBag.TeamName = team?.Name ?? "N/A";
            ViewBag.Last5Matches = last5Matches;

            return PartialView("_TeamInfoPopup");
        }
    }
}