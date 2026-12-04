using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TableReservationAPI.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using TableReservationAPI.NewModels;

namespace TableReservationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableReservationMainController : Controller
    {
        private readonly Tablereservation2Context tableResContext;

        public TableReservationMainController(Tablereservation2Context _tableContext)
        {
            tableResContext = _tableContext;
        }

        [HttpGet("Получить столы")]
        public async Task<IActionResult> GetTables()
        {
            List<Table> tables = tableResContext.Tables.ToList();
            
            if (tables == null)
            {
                return BadRequest("Столов нет");
            }
            string json = JsonConvert.SerializeObject(tables);

            return Ok(tables);  
        }


        [HttpPost("Новый стол")]
        public IActionResult NewTable([FromBody] TableAdd table) 
        {
            Table tbl = new Table()
            {
                TableCapacity = table.tableCapacity,
                TableTypeId = table.tableTypeId,
                TablePlace = table.tablePlace,
                TableStatus = "В зале"
            };

            tableResContext.Tables.Add(tbl);
            tableResContext.SaveChanges();

            return Ok();
        }

        [HttpPut("Удалить стол")]
        public IActionResult DeleteTable(int id) 
        {
            Table table = tableResContext.Tables.Find(id);

            if (table == null)
            {
                return NotFound();
            }
            tableResContext.Tables.Update(table);

            if (table.TableStatus == "В зале")
            {
                table.TableStatus = "В запасе";
            }
            else
            {
                table.TableStatus = "В зале";
            }

            tableResContext.SaveChanges();

            return Ok("Изменено");
        }

        [HttpGet("Получить типы")]
        public IActionResult GetTypes(int id) 
        {
            List<Tabletype> types = tableResContext.Tabletypes.ToList();

            if (types == null || types.Count == 0)
            {

            return NotFound(); 
            }
            string json = JsonConvert.SerializeObject(types);

            return Ok(json);
        }
        [HttpGet("Получить тип по идентификатору")]
        public IActionResult GetType(int id) 
        {
            Tabletype type = tableResContext.Tabletypes.Find(id);

            if (type == null)
            {
                return NotFound();
            }

            string json = JsonConvert.SerializeObject(type);
            return Ok(json);
        }

        [HttpGet("Получить роли")]
        public IActionResult GetRoles() 
        {
            List<Role> roles = tableResContext.Roles.ToList();

            if (roles == null)
            {
                return BadRequest();
            }

            string json = JsonConvert.SerializeObject(roles);


            return Ok(json);
        }
    }
}
