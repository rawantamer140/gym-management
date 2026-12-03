
using System;
using System.Collections.Generic;
using System.Linq;
using gym_management.services.Interfaces;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using Microsoft.AspNetCore.Mvc;

namespace gym_management.services.classes
{
    public class planservice : Iplanservicecs
    {
        private readonly ApplicationDbContext _context;
        public planservice(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _context.Plans.ToListAsync(cancellationToken);
            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price
            });
        }
        public async Task<UpdatePlanViewModel> GetPlanByIdAsync(int planId, CancellationToken cancellationToken = default)
        {

            var plan = await _context.Plans.FindAsync(new object[] { planId }, cancellationToken);
            if (plan == null || plan.IsArchived)
            {
                return null;
            }
            return new UpdatePlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price
            };
        }
        public async Task<bool> UpdatePlanAsync(int id, CancellationToken cancellationToken = default)
        {
            var planToUpdate = await _context.Plans.FindAsync(new object[] { id }, cancellationToken);
            if (planToUpdate == null)
            {
                return false;
            }
            // Update the properties of the plan as needed
            // For example:
            // planToUpdate.Name = updatedPlan.Name;
            // planToUpdate.Description = updatedPlan.Description;
            // planToUpdate.Price = updatedPlan.Price;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }


        private Task<bool> updatePlanAysnc(int id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

    }
}
