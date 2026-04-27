using BCrypt.Net;
using MediatR;
using Ecommerce.Application.Common.Interfaces;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, LoginResultDto>
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        IUserRepository userRepo,
        ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<LoginResultDto> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByUsernameAsync(request.Username);

        if (user == null)
            throw new Exception("Invalid username or password.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new Exception("Invalid username or password.");

        var token = _tokenService.GenerateToken(
            user.Id,
            user.Username,
            user.Role
        );

        return new LoginResultDto { Token = token };
    }
}
