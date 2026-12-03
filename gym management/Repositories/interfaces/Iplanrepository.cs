
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Reflection;
using gym_management.Entities;  

namespace gym_management.Repositories.interfaces
{
    public interface Iplanrepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken cancellationToken = default);


        Task<bool> UpdatePlanAsync(int id, CancellationToken cancellationToken = default);


   
        Task<Plan?> GetPlanByIdAsync(int planId, CancellationToken cancellationToken = default);


    }
}
