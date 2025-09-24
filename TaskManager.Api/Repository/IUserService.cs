using TaskManager.Api.Models;
using Microsoft.AspNetCore.Mvc;

using TaskManager.Api.Utils;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TaskManager.Api.Repository
{
    public interface IUserService
    {
        Task<List<User>> FilterAsync();
        Task<List<User>> ObtenerUserByIdAsync(int idUneg);
        Task<User> CreateAsync(string username, string passwordHash);
        Task<User> UpdateAsync(int id, string username, string passwordHash);
        Task<User> UpdateStatusAsync(int id, bool estado_reg, string id_usuario_token);

    }
}
