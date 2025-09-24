using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Repository;
using TaskManager.Api.Models;
using TaskManager.Api.Utils;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _repository;

        public UsersController(IUserService repository)
        {
            _repository = repository;
        }

        // GET: api/users
        [HttpGet("listar")]
        public async Task<IActionResult> ListarEspecialidad()
        {
            try
            {
                var respuesta = await _repository.FilterAsync();
                return Ok(new ApiResponse<List<User>>(respuesta, true, "200", "Listado de especialidad obtenidos correctamente"));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EN CONTROLLER ListarEspecialidad: " + ex.Message);
                return StatusCode(500, new ApiResponse<string>("ERROR", false, "500", "Error al listar ListarEspecialidad:" + ex.Message));
            }
        }

        // GET: api/users/5
        [HttpGet("list-by-id")]
        public async Task<IActionResult> ObtenerUserByIdAsync([FromQuery] int id)
        {
            try
            {
                var respuesta = await _repository.ObtenerUserByIdAsync(id);
                return Ok(new ApiResponse<List<User>>(respuesta, true, "200", "Listado de especialidad obtenidos correctamente"));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EN CONTROLLER ListarEspecialidad: " + ex.Message);
                return StatusCode(500, new ApiResponse<string>("ERROR", false, "500", "Error al listar ObtenerEspecialidadByUnegAsync:" + ex.Message));
            }
        }

        // POST: api/users
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync([FromBody] User data)
        {
            try
            {
                string username = data.Username;
                string passwordHash = data.PasswordHash;
        

                var create = await _repository.CreateAsync(username, passwordHash);

                return Ok(new ApiResponse<User>(create, true, "200", "Especialidad creada correctamente"));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EspecialidadController en CreateAsync: " + ex.Message);
                return StatusCode(500, new ApiResponse<string>("ERROR", false, "500", "Error al crear especialidad: " + ex.Message));
            }
        }

        // PUT: api/users/5
        [HttpPost("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] User data)
        {
            try
            {
                int id = data.Id;
                string username = data.Username;
                string passwordHash = data.PasswordHash;

                var id_user_token = User.FindFirst("UserId")?.Value;
                var resultado = await _repository.UpdateAsync(id, username, passwordHash);
                return Ok(new ApiResponse<User>(resultado, true, "200", "Especialidad actualizado correctamente"));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EspecialidadController en UpdateAsync: " + ex.Message);
                return StatusCode(500, new ApiResponse<string>("ERROR", false, "500", "Error actualizar en especialidad: " + ex.Message));
            }
        }

        // DELETE: api/users/5
        [HttpPost("status")]
        public async Task<IActionResult> UpdateStatusAsync([FromBody] dynamic data)
        {
            try
            {
                int id_especialidad = data.id_especialidad;
                bool estado_reg = data.estado_reg;

                var id_user_token = User.FindFirst("UserId")?.Value;
                var resultado = await _repository.UpdateStatusAsync(id_especialidad, estado_reg, id_user_token);
                return Ok(new ApiResponse<User>(resultado, true, "200", "Especialidad actualizado su estado correctamente"));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EspecialidadController en UpdateAsync: " + ex.Message);
                return StatusCode(500, new ApiResponse<string>("ERROR", false, "500", "Error actualizar en especialidad: " + ex.Message));
            }
        }
    }
}
