using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Repository;
using TaskManager.Api.Models;


namespace TaskManager.Api.Services

{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> FilterAsync()
        {
            try
            {
                var respueta = await _context.Users.ToListAsync();
                return respueta;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EN ObtenerEspecialidadAsync: " + ex.Message);
                throw new Exception($"Error al obtener listado de especialidad: {ex.Message}");
            }
        }

        public async Task<List<User>> ObtenerUserByIdAsync(int id)
        {
            try
            {
                var respuesta = await _context.Users
                    .Where(e => e.Id == id)
                    .ToListAsync();
                return respuesta;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EN ObtenerEspecialidadByUnegAsync: " + ex.Message);
                throw new Exception($"Error al obtener listado de especialidad por uneg: {ex.Message}");
            }
        }

        public async Task<User> CreateAsync(string username, string passwordHash)
        {
            try
            {
                var crear = new User
                {
                    Username = username,
                    PasswordHash = passwordHash
                };
                _context.Users.Add(crear);
                await _context.SaveChangesAsync();

                return new User
                {
                    Username = crear.Username,
                    PasswordHash = crear.PasswordHash
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EspecialidadRepository en CreateAsync: " + ex.Message);
                throw new Exception($"Error al crear especialidad: {ex.Message}");
            }
        }

        public async Task<User> UpdateAsync(int id, string username, string passwordHash)
        {
            try
            {
                var resultado = await _context.Users.FindAsync(id);

                #region
                if (resultado == null)
                    throw new Exception($"No existe especialidad con ID: {id}");
                #endregion

                resultado.Username = username;
                resultado.PasswordHash = passwordHash;

                _context.Users.Update(resultado);
                await _context.SaveChangesAsync();

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EspecialidadRepository en UpdateAsync: " + ex.Message);
                throw new Exception($"Error al actualizar especialidad: {ex.Message}");
            }
        }

        public async Task<User> UpdateStatusAsync(int id_especialidad, bool estado_reg, string id_usuario_token)
        {
            try
            {
                var resultado = await _context.Users.FindAsync(id_especialidad);

                #region
                if (resultado == null)
                    throw new Exception($"No existe especialidad con ID: {id_especialidad}");
                #endregion

                //resultado.Estado_reg = estado_reg;
                //resultado.User_modifica = id_usuario_token;
                //resultado.Fecha_modifica = DateTime.Now;

                _context.Users.Update(resultado);
                await _context.SaveChangesAsync();

                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR EspecialidadRepository en UpdateStatusAsync: " + ex.Message);
                throw new Exception($"Error al actualizar estado de especialidad: {ex.Message}");
            }
        }
    }
}
