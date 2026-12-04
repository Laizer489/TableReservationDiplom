using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TableReservationAPI.Classes;
using TableReservationAPI.NewModels;

namespace TableReservationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodReservationController : Controller
    {
        private readonly Tablereservation2Context foodContext;

        public FoodReservationController(Tablereservation2Context _foodContext)
        {
            foodContext = _foodContext;
        }

        [HttpGet("Все блюда")]
        public IActionResult GetFood() 
        {
            List<Dish> dishes = foodContext.Dishes.ToList();

            if (dishes == null)
            {
                return BadRequest("Блюда не нашлись");
            }

            string json = JsonConvert.SerializeObject(dishes);

            return Ok(json);
        }

        [HttpPost("Добавить блюдо")]
        public IActionResult NewDish([FromBody] DishAdd dsh)
        {
            Dish dish = new Dish()
            {
                DishName = dsh.name,
                DishPhoto = dsh.photo,
                DishPrice = dsh.price,
                DishTypeId = dsh.typeId,
                DishContent = dsh.content,
                DishDescription = dsh.description,
                DishStatus = "В меню"
            };

            foodContext.Dishes.Add(dish);
            foodContext.SaveChanges();

            return Ok("Добавлено");
        }

        [HttpPut("Изменить статус")]
        public IActionResult StatusDishUpdate(int id)
        {
            Dish dish = foodContext.Dishes.Find(id);

            if (dish == null)
            {
                return BadRequest("не найдено");
            }
            foodContext.Dishes.Update(dish);

            if (dish.DishStatus == "В меню")
            {
                dish.DishStatus = "Не в меню";
            }
            else
            {
                dish.DishStatus = "В меню";
            }
            foodContext.SaveChanges();
            return Ok();
        }

        [HttpGet("Получить типы блюд")]
        public IActionResult GetDishTypes()
        {
            List<Dishtype> types = foodContext.Dishtypes.ToList();

            string json = JsonConvert.SerializeObject(types);

            return Ok(json);
        }

    }
}
