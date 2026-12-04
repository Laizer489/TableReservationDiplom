using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using TableReservationAPI.NewModels;

namespace TableReservationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : Controller
    {
        private readonly Tablereservation2Context context;
        public AnalyticsController(Tablereservation2Context _context)
        {
            context = _context;
        }

        [HttpGet("table-distribution")]
        public async Task<IActionResult> GetTableDistribution()
        {
            try
            {
                var data = await context.Reservations
                    .GroupBy(r => r.ReservationTableId)
                    .Select(g => new
                    {
                        tableId = g.Key,
                        count = g.Count()
                    })
                    .ToListAsync();

                string json = JsonConvert.SerializeObject(data);

                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("table-distribution-range")]
        public async Task<IActionResult> GetTableDistributionByDate([FromQuery] string start, [FromQuery] string end)
        {
            try
            {
                if (!DateOnly.TryParse(start, out DateOnly startDate) ||
                    !DateOnly.TryParse(end, out DateOnly endDate))
                {
                    return BadRequest(new { error = "Invalid date format. Please use YYYY-MM-DD." });
                }

                var data = await context.Reservations
                    .Where(r => r.ReservationDate.HasValue &&
                                r.ReservationDate.Value >= startDate &&
                                r.ReservationDate.Value <= endDate)
                    .GroupBy(r => r.ReservationTableId)
                    .Select(g => new
                    {
                        tableId = g.Key,
                        count = g.Count()
                    })
                    .ToListAsync();

                string json = JsonConvert.SerializeObject(data);

                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("yearly-trend")]
        public async Task<IActionResult> GetYearlyTrend()
        {
            try
            {
                var currentYear = DateTime.Now.Year;
                var rawData = await context.Reservations
                    .Where(r => r.ReservationDate.Value.Year == currentYear)
                    .Select(r => new { r.ReservationDate.Value.Month })
                    .ToListAsync();

                var trendData = rawData
                    .GroupBy(r => r.Month)
                    .Select(g => new
                    {
                        month = new DateTime(currentYear, g.Key, 1).ToString("MMM", System.Globalization.CultureInfo.InvariantCulture),
                        count = g.Count()
                    })
                    .OrderBy(x => x.month)
                    .ToList();

                string json = JsonConvert.SerializeObject(trendData);

                return Ok(json);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("get-dishAnalytics")]
        public async Task<IActionResult> GetDishAnalytics([FromQuery] string start, [FromQuery] string end)
        {
            if (!DateOnly.TryParse(start, out DateOnly startDate) ||
                !DateOnly.TryParse(end, out DateOnly endDate))
            {
                return BadRequest(new { error = "Неправильный формат даты. Пожалуйста, введите даты по формату: YYYY-MM-DD." });
            }

            var report = await (from d in context.Dishes
                                join oc in context.Ordercontents on d.DishId equals oc.ContentDishId
                                join o in context.Orders on oc.ContentOrderId equals o.OrderId
                                join r in context.Reservations on o.OrderReservationId equals r.ReservationId 
                                where r.ReservationDate >= startDate && r.ReservationDate <= endDate
                                group d by d.DishName into grouped
                                select new
                                {
                                    DishName = grouped.Key,
                                    OrderCount = grouped.Count(),
                                    TotalRevenue = grouped.Sum(x => x.DishPrice)
                                })
                               .OrderByDescending(res => res.OrderCount)
                               .ToListAsync();

            string json = JsonConvert.SerializeObject(report);

            return Ok(report);
        }

    }
}
