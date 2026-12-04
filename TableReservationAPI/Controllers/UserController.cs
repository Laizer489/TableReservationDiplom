using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TableReservationAPI.Classes;
using TableReservationAPI.NewModels;

namespace TableReservationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly Tablereservation2Context context;
        public UserController(Tablereservation2Context _tableContext)
        {
            context = _tableContext;
        }

        [HttpGet("Получить пользователей")]
        public async Task<IActionResult> GetUsers()
        {
            List<User> users = context.Users.ToList();

            if (users == null)
            {
                return BadRequest();
            }

            string json = JsonConvert.SerializeObject(users);

            return Ok(json);
        }

        [HttpGet("Получить пользователя по ID")]
        public IActionResult GetUser(int id)
        {
            User user = context.Users.Find(id);

            if (user == null)
            {
                return Ok("Не найден");
            }

            string json = JsonConvert.SerializeObject(user);

            return Ok(json);
        }

        [HttpPost("Новый пользователь")]
        public async Task<IActionResult> NewUser([FromBody] UserAdd usr)
        {
            User us = context.Users.FirstOrDefault(u => u.UserMail == usr.email || u.UserPhone == usr.phone);

            if (us != null)
            {
                return BadRequest("Пользователь с таким имейлом существует");
            }

            User user = new User()
            {
                UserName = usr.name,
                UserSurname = usr.surname,
                UserPatronomic = usr.patronomic,
                UserMail = usr.email,
                UserPassword = usr.password,
                UserPhone = usr.phone,
                UserRoleId = usr.roleId,
            };

            context.Users.Add(user);
            context.SaveChanges();

            return Ok("добавлено");
        }

        [HttpDelete("Удалить пользователя")]
        public IActionResult DeleteUser(int id)
        {
            User user = context.Users.Find(id);

            if (user == null)
            {
                return NotFound();
            }

            context.Users.Update(user);

            if (user.UserStatus == "Не активен")
            {
                user.UserStatus = "Активен";
            }
            else
            {
                user.UserStatus = "Не активен";
            }

            context.SaveChanges();

            return Ok();
        }

        [HttpPost("Авторизация пользователя")]
        public IActionResult LoginUser([FromBody] UserLogin usr)
        {
            List<User> users = context.Users.ToList();

            User user = users.FirstOrDefault(u => u.UserMail == usr.NameEmail && u.UserPassword == usr.Password);
            if (user == null)
            {
                return BadRequest("Пользователь не найден");
            }

            string json = JsonConvert.SerializeObject(user);

            return Ok(json);
        }

        [HttpPost("Регистрация пользователя")]
        public IActionResult RegistrationUser([FromBody] User user)
        {
            User us = context.Users.FirstOrDefault(u => u.UserMail == user.UserMail || u.UserPhone == user.UserPhone);

            if (us != null)
            {
                return BadRequest("Пользователь с таким имейлом существует");
            }

            User usr = new User()
            {
                UserRoleId = user.UserRoleId,
                UserName = user.UserName,
                UserSurname = user.UserSurname,
                UserPassword = user.UserPassword,
                UserPatronomic = user.UserPatronomic,
                UserMail = user.UserMail,
                UserPhone = user.UserPhone,
                UserStatus = "Активен",
            };

            if (usr == null)
            {
                return BadRequest("Ошибка");
            }


            context.Users.Add(usr);
            context.SaveChanges();

            string json = JsonConvert.SerializeObject(usr);

            return Ok(json);
        }
    }
}
