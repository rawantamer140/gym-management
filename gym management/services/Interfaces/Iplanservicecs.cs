using System;
using System.Collections.Generic;
using System.Linq;
using gym_management.services.Interfaces;
using System.Threading.Tasks;

namespace gym_management.services.Interfaces
{
    public interface Iplanservicecs
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cancellationToken = default);

        Task<UpdatePlanViewModel> GetPlanByIdAsync(int planId, CancellationToken cancellationToken = default);

        Task<bool> UpdatePlanAsync(int id, CancellationToken cancellationToken = default);


    }
}
