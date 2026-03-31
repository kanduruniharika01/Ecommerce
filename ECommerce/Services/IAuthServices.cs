using ECommerce.Models;
using System.Data;
using ECommerce.Entities;

namespace ECommerce.Services
{
    public interface IAuthServices
    {
        Task<User?> RegisterCustomerAsync(RegDto request);
        Task<string?> LoginAsync(UserDto request);

    }
}

