using Tsrc.Application.Common;
using Tsrc.Application.Domain;
using Tsrc.Application.Infrastructure.Persistence;

namespace Tsrc.Application.Features;

public sealed record AddStaffMemberCommand(
    string Name)
    : IRequest<Guid>;

internal sealed class AddStaffMemberCommandHandler(
    AppDbContext dbContext)
    : IRequestHandler<AddStaffMemberCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        AddStaffMemberCommand request,
        CancellationToken cancellationToken)
    {
        var newStaffMember = new StaffMember
        {
            Id = Guid.NewGuid(),
            Name = request.Name
        };

        dbContext.StaffMembers.Add(newStaffMember);

        await dbContext.SaveChangesAsync(cancellationToken);

        return newStaffMember.Id;
    }
}