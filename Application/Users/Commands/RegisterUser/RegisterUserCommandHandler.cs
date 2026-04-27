using Ecommerce.Domain.Entities;
using MediatR;
using Ecommerce.Application.Common.Interfaces;

public class RegisterUserCommandHandler
    : IRequestHandler<RegisterUserCommand, UserDto>
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;

    public RegisterUserCommandHandler(
        IUserRepository userRepo,
        ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<UserDto> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await _userRepo.GetByUsernameAsync(request.Username);

        if (existing != null)
            throw new Exception("Username already exists.");

        var user = new User
        {
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "User"
        };

        await _userRepo.AddAsync(user);

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role
        };
    }
}
