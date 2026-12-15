
using Property.Application.Models;

namespace Property.Application.Contract.Identity;

public interface IAuthService
{
    Task<LoginResponse> Login(LoginRequest request);
    //Task<RegisterResponse> Register(RegisterRequest request);

}
