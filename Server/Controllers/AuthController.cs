using Application.Dto;
using Application.Interface;
using Domain;
using Infrastructure.Persistance.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ServerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        private readonly IPasswordHasher _passwordHasher;

        private readonly IUserRepository _repository;

        private readonly ILogger<AuthController> _logger;

        public AuthController(ITokenService tokenService, IPasswordHasher passwordHasher, IUserRepository repository, ILogger<AuthController> logger)
        {
            _repository = repository;
            _logger = logger;
            _tokenService=tokenService;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            
            var existed = await _repository.GetByEmail(dto.Email);

            if(existed is null)
            {
                return NotFound(new { 
                   Message = $"Email {dto.Email} not existed"
                });
            }

            if (!_passwordHasher.VerifyPassword(existed.HashedPassword, dto.Password))
            {
                return StatusCode(401, new { 
                Error = "Invalid Password"
                });
            }

            var token = _tokenService.GenerateToken(existed);

            return StatusCode(200, new {
            Token = token,
            });

        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto, CancellationToken cts)
        {
            _logger.LogInformation("Заход в регистрицию!");
            var existed = await _repository.GetByEmail(dto.Email);

            if (existed is not null)
            {
                return StatusCode(400, new {
                    Error = "Email is already exists!"
                });
            }
            var hashedPassword = _passwordHasher.HashPassword(dto.Password);
            var newUser = new User(dto.Name, dto.Email, hashedPassword);

            await _repository.AddAsync(newUser, cts);

            var token = _tokenService.GenerateToken(newUser);

            return StatusCode(201, new
            {
                Token = token
            });
        }
    }
}
