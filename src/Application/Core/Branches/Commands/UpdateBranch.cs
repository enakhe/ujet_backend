using System.ComponentModel.DataAnnotations;
using Ujet.Application.Common.DTOs.Administrator;
using Ujet.Application.Common.Interfaces.Administrator;

namespace Ujet.Application.Core.Branches.Commands;

public record UpdateBranchCommand(CreateBranchDto Dto) : IRequest
{
    [Required]
    public required Guid Id { get; set; }
}

public class UpdateBranchCommandHandler(IBranchService branchService) : IRequestHandler<UpdateBranchCommand>
{
    private readonly IBranchService _branchService = branchService;

    public async Task Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        await _branchService.UpdateBranchAsync(request.Id, request.Dto);
    }
}
