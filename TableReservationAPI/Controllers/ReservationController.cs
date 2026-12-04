using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TableReservationAPI.Classes;
using TableReservationAPI.NewModels;

namespace TableReservationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : Controller
    {
        private readonly Tablereservation2Context tableResContext;
        public ReservationController(Tablereservation2Context _tableContext)
        {
            tableResContext = _tableContext;
        }

        [HttpGet("Получить брони")]
        public async Task<IActionResult> GetReservations()
        {
            List<Reservation> reservations = tableResContext.Reservations.ToList();

            if (reservations == null)
            {
                return BadRequest("Броней нет");
            }

            string json = JsonConvert.SerializeObject(reservations);

            return Ok(json);
        }

        [HttpGet("Получить бронь по дате и времени")]
        public async Task<IActionResult> GetTimedReservation(int tableId, DateOnly date)
        {
            List<Reservation> reservations = tableResContext.Reservations.Where(r => r.ReservationTableId == tableId && r.ReservationDate == date).ToList();

            if (reservations == null)
            {
                return NotFound("не нашёлся");
            }

            string json = JsonConvert.SerializeObject(reservations);

            return Ok(json);
        }

        [HttpGet("Получить бронь пользователя")]
        public async Task<IActionResult> GetUserReservations(int userId)
        {
            List<Reservation> reservations = tableResContext.Reservations.Where(u => u.ReservationUserId == userId).ToList();

            if (reservations == null)
            {
                return Ok("Не найдено");
            }
            string json = JsonConvert.SerializeObject(reservations);

            return Ok(json);
        }

        [HttpGet("Получить завтрашнюю бронь")]
        public async Task<IActionResult> GetTodaysReservations()
        {
            return Ok();
        }


        [HttpPost("Добавить бронь")]
        public async Task<IActionResult> AddReservation([FromBody] ReservationAdd res)
        {

            Reservation reservation = new Reservation()
            {
                ReservationTableId = res.tableID,
                ReservationUserId = res.userId,
                ReservationStartTime = res.startTime,
                ReservationPersons = res.peoples,
                ReservationDate = res.date,
                ReservationStatus = res.status,
                ReservatoinEndTime = res.endTime,
                ReservationUserPhone = res.phone
            };

            tableResContext.Reservations.Add(reservation);
            tableResContext.SaveChanges();

            Reservation reser = tableResContext.Reservations.FirstOrDefault(r => r.ReservationStartTime == reservation.ReservationStartTime && r.ReservationStatus == "Не оплачено" && r.ReservationUserPhone == reservation.ReservationUserPhone && r.ReservationDate == reservation.ReservationDate);

            string json = JsonConvert.SerializeObject(reser);

            return Ok(reservation);
        }

        [HttpPut("Обновление статуса")]
        public async Task<IActionResult> StatusUpdate(int id, string status)
        {
            Reservation res = tableResContext.Reservations.Find(id);

            if (res == null) { return Ok("Не найдено"); }

            tableResContext.Update(res);
            res.ReservationStatus = status;
            tableResContext.SaveChanges();

            return Ok("Статус обновлён");
        }

        [HttpDelete("Удалить бронь")]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            Reservation reservation = tableResContext.Reservations.Find(id);

            if (reservation == null)
            {
                return NotFound();
            }

            tableResContext.Reservations.Update(reservation);
            reservation.ReservationStatus = "Отменён";
            tableResContext.SaveChanges();

            return Ok("удалено");
        }
    }
}
