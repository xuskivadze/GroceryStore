using GroceryStore.Dto;

namespace GroceryStore.Interfaces
{
    public interface IUserService
    {
        Task RegisterAsync(RegisterUserDto dto);
        Task<string> LoginAsync(LoginUserDto dto); 
        Task<UserDto> GetByIdAsync(int id);
    }
}
