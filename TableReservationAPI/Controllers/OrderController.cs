using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TableReservationAPI.NewModels;

namespace TableReservationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : Controller
    {
        private readonly Tablereservation2Context context;
        public OrderController(Tablereservation2Context _context) 
        {
            context = _context;
        }

        [HttpGet("Получить заказы")]
        public IActionResult GetOrders() 
        {
            List<Order> orders = context.Orders.ToList();

            string json = JsonConvert.SerializeObject(orders);

            return Ok(json);
        }

        [HttpPost("Добавить заказ")]
        public IActionResult NewOrder(int reservation) 
        {
            Order order = new Order()
            {
                OrderReservationId = reservation,
            };
            context.Orders.Add(order);
            context.SaveChanges();

            Order ord = context.Orders.OrderByDescending(s => s.OrderId).FirstOrDefault();

            string json = JsonConvert.SerializeObject(ord);
            return Ok(json);
        }

        [HttpPost("Добавить блюдо в заказ")]
        public IActionResult DishAdd(int dishId, int orderId)
        {
            Ordercontent cont = new Ordercontent()
            {
                ContentDishId = dishId,
                ContentOrderId = orderId,
            };

            context.Ordercontents.Add(cont);
            context.SaveChanges();

            return Ok(cont);
        }

        
    }
}
