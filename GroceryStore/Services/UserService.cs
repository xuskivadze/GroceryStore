using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using GroceryStore.Dto;
using GroceryStore.Entities;
using GroceryStore.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GroceryStore.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public UserService(IUnitOfWork uow, IMapper mapper, IConfiguration config)
        {
            _uow = uow;
            _mapper = mapper;
            _config = config;
        }

        public async Task RegisterAsync(RegisterUserDto dto)
        {
            var users = await _uow.Users.GetAllAsync();
            if (users.Any(x => x.Email == dto.Email))
                throw new Exception("A user with this email address already exists!");

            var user = _mapper.Map<User>(dto);

            user.PasswordHash = dto.Password;
            user.Role = "User";

            await _uow.Users.AddAsync(user);
            await _uow.SaveAsync();

            var cart = new Cart { UserId = user.Id };
            await _uow.Carts.AddAsync(cart);
            await _uow.SaveAsync();
        }

        public async Task<string> LoginAsync(LoginUserDto dto)
        {
            var users = await _uow.Users.GetAllAsync();
            var user = users.FirstOrDefault(x => x.Email == dto.Email);

            if (user == null || user.PasswordHash != dto.Password)
                throw new Exception("Email or password is incorrect!");

            return GenerateJwtToken(user);
        }

        public async Task<UserDto> GetByIdAsync(int id)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null) throw new Exception("User not found!");

            return _mapper.Map<UserDto>(user);
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:DurationInMinutes"])),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}