using Microsoft.EntityFrameworkCore;
using Tsrc.Application.Common;
using Tsrc.Application.Infrastructure.Persistence;

namespace Tsrc.Application.Features;

public sealed record StaffMemberQueryResponseDto(
    Guid Id,
    string Name);

public sealed record GetStaffMemberQuery(
    Guid Id)
    : IRequest<StaffMemberQueryResponseDto>;

internal sealed class GetStaffMemberQueryHandler(
    AppDbContext dbContext)
    : IRequestHandler<GetStaffMemberQuery, StaffMemberQueryResponseDto?>
{
    public async Task<StaffMemberQueryResponseDto?> HandleAsync(
        GetStaffMemberQuery request,
        CancellationToken cancellationToken)
    {
        var staffMember = await dbContext
            .StaffMembers
            .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (staffMember is null) return null;

        return new StaffMemberQueryResponseDto(
            staffMember.Id,
            staffMember.Name);
    }
}