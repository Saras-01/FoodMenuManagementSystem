using FoodMenuAPI.DTOs;

namespace FoodMenuAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);
    }
}