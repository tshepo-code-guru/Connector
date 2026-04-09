using Connect.Core.Enums;
using Connect.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/analytics")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "AdminOnly")]
public class AnalyticsController(ConnectDbContext db) : ControllerBase
{
    /// <summary>Platform-wide summary stats.</summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken ct)
    {
        var now   = DateTime.UtcNow;
        var day   = now.AddDays(-1);
        var week  = now.AddDays(-7);
        var month = now.AddDays(-30);

        var totalUsers    = await db.Users.CountAsync(ct);
        var totalHosts    = await db.Users.CountAsync(u => u.Role == UserRole.Host, ct);
        var totalSessions = await db.Sessions.CountAsync(ct);
        var activeSessions = await db.Sessions.CountAsync(s => s.Status == SessionStatus.Active, ct);

        var sessionsToday  = await db.Sessions.CountAsync(s => s.StartedAt >= day, ct);
        var sessionsWeek   = await db.Sessions.CountAsync(s => s.StartedAt >= week, ct);
        var sessionsMonth  = await db.Sessions.CountAsync(s => s.StartedAt >= month, ct);

        var tokensSpentTotal = await db.Sessions.SumAsync(s => (long)s.TokensSpent, ct);
        var tokensSpentMonth = await db.Sessions.Where(s => s.StartedAt >= month).SumAsync(s => (long)s.TokensSpent, ct);

        var totalWithdrawn = await db.WithdrawalRequests
            .Where(w => w.Status == WithdrawalStatus.Paid)
            .SumAsync(w => (double)w.AmountZAR, ct);

        return Ok(new
        {
            totalUsers,
            totalHosts,
            totalSessions,
            activeSessions,
            sessionsToday,
            sessionsWeek,
            sessionsMonth,
            tokensSpentTotal,
            tokensSpentMonth,
            totalWithdrawnZAR = Math.Round(totalWithdrawn, 2)
        });
    }

    /// <summary>Session and user counts grouped by country — for map plotting.</summary>
    [HttpGet("by-region")]
    public async Task<IActionResult> GetByRegion(CancellationToken ct)
    {
        // User registrations by country
        var usersByCountry = await db.Users
            .GroupBy(u => u.CountryCode)
            .Select(g => new { CountryCode = g.Key, UserCount = g.Count() })
            .ToListAsync(ct);

        // Sessions by viewer's country
        var sessionsByCountry = await db.Sessions
            .Join(db.Users, s => s.ViewerUserId, u => u.UserId, (s, u) => new { s.SessionId, u.CountryCode, s.TokensSpent })
            .GroupBy(x => x.CountryCode)
            .Select(g => new
            {
                CountryCode    = g.Key,
                SessionCount   = g.Count(),
                TokensSpent    = g.Sum(x => (long)x.TokensSpent)
            })
            .ToListAsync(ct);

        // Merge
        var allCodes = usersByCountry.Select(x => x.CountryCode)
            .Union(sessionsByCountry.Select(x => x.CountryCode))
            .Distinct();

        var result = allCodes.Select(code => new
        {
            countryCode  = code,
            userCount    = usersByCountry.FirstOrDefault(x => x.CountryCode == code)?.UserCount ?? 0,
            sessionCount = sessionsByCountry.FirstOrDefault(x => x.CountryCode == code)?.SessionCount ?? 0,
            tokensSpent  = sessionsByCountry.FirstOrDefault(x => x.CountryCode == code)?.TokensSpent ?? 0
        })
        .OrderByDescending(x => x.sessionCount)
        .ToList();

        return Ok(result);
    }

    /// <summary>Sessions per day for the last N days — for time-series chart.</summary>
    [HttpGet("sessions-over-time")]
    public async Task<IActionResult> GetSessionsOverTime([FromQuery] int days = 30, CancellationToken ct = default)
    {
        var from = DateTime.UtcNow.Date.AddDays(-days);

        var data = await db.Sessions
            .Where(s => s.StartedAt >= from)
            .GroupBy(s => s.StartedAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count(), TokensSpent = g.Sum(s => (long)s.TokensSpent) })
            .OrderBy(x => x.Date)
            .ToListAsync(ct);

        return Ok(data.Select(x => new { date = x.Date.ToString("yyyy-MM-dd"), x.Count, x.TokensSpent }));
    }

    /// <summary>Top 10 most active hosts by session count.</summary>
    [HttpGet("top-hosts")]
    public async Task<IActionResult> GetTopHosts(CancellationToken ct)
    {
        var data = await db.Sessions
            .GroupBy(s => s.HostUserId)
            .Select(g => new
            {
                HostUserId   = g.Key,
                SessionCount = g.Count(),
                TokensEarned = g.Sum(s => (long)s.TokensSpent)
            })
            .OrderByDescending(x => x.SessionCount)
            .Take(10)
            .Join(db.Users, x => x.HostUserId, u => u.UserId, (x, u) => new
            {
                x.HostUserId,
                u.DisplayName,
                u.CountryCode,
                x.SessionCount,
                x.TokensEarned
            })
            .ToListAsync(ct);

        return Ok(data);
    }
}
