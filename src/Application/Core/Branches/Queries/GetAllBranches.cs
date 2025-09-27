using Ujet.Application.Common.DTOs.Administrator;
using Ujet.Application.Common.Interfaces.Administrator;

namespace Ujet.Application.Core.Branches.Queries;

public record GetAllBranchesQuery : IRequest<IEnumerable<BranchDto>>
{
}

public class GetAllBranchesQueryHandler(IBranchService branchService) : IRequestHandler<GetAllBranchesQuery, IEnumerable<BranchDto>>
{
    private readonly IBranchService _branchService = branchService;

    public async Task<IEnumerable<BranchDto>> Handle(GetAllBranchesQuery request, CancellationToken cancellationToken)
    {
        var branches = await _branchService.GetAllBranchesAsync();

        return branches;
    }
}
