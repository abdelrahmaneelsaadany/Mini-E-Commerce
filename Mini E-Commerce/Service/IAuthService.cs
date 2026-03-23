using Mini_E_Commerce.DTO;

namespace Mini_E_Commerce.Service
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterDto dto);
        Task<AuthResponseDto> Login(LoginDto dto);
    }
}
