using Ujet.Application.Common.DTOs.Administrator;
using Ujet.Application.Common.Interfaces.Administrator;

namespace Ujet.Application.Core.Users.Commands;

public record CreateUserCommand(CreateUserDto Dto) : IRequest<Guid> { }

public class CreateUserCommandHandler(IUserService userService) : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUserService _userService = userService;

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var id = await _userService.CreateUserAsync(request.Dto);
        return id;
    }
}
