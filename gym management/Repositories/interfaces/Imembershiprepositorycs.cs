using gym_management.Entities;

namespace gym_management.Repositories.interfaces
{
    public interface Imembershiprepositorycs
    {
        Task<bool> UpdateMembershipAsync(int id, CancellationToken cancellationToken = default);
        Task<Member?> GetMembershipByIdAsync(int membershipId, CancellationToken cancellationToken = default);

        Task<bool> AnyAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<Member>> GetAllMembershipsAsync(CancellationToken cancellationToken = default);


    }
}
