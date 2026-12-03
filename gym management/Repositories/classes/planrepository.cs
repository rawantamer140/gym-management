
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Reflection;
using gym_management.Entities;
using gym_management.contexts;
using gym_management.Repositories.interfaces;
using gym_management.Repositories.classes;


namespace gym_management.Repositories.classes
{
    public class planrepository : Iplanrepository
    {
        private readonly GymDbContext _context;

        public planrepository( GymDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Plans.ToListAsync(cancellationToken);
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


        public async Task<Plan?> GetPlanByIdAsync(int planId, CancellationToken cancellationToken = default)
        {
            var plan = await _context.Plans.FindAsync(new object[] { planId }, cancellationToken);
            if (plan == null || plan.IsActive)
            {
                return null;
            }
            return plan;
        }
        //public async Task<UpdatePlanViewModel> GetPlanByIdAsync(int planId, CancellationToken cancellationToken = default)
        //{
        //    var plan = await _context.Plans.FindAsync(new object[] { planId }, cancellationToken);
        //    if (plan == null || plan.IsArchived)
        //    {
        //        return null;
        //    }
        //    return new UpdatePlanViewModel
        //    {
        //        Id = plan.Id,
        //        Name = plan.Name,
        //        Description = plan.Description,
        //        Price = plan.Price
        //    };
        //}

        //private readonly ApplicationDbContext _context;
        //public planrepository(ApplicationDbContext context)
        //{
        //    _context = context;
        //}
        //public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken cancellationToken = default)
        //{
        //    return await _context.Plans.ToListAsync(cancellationToken);
        //}
        //public async Task<UpdatePlanViewModel> GetPlanByIdAsync(int planId, CancellationToken cancellationToken = default)
        //{
        //    var plan = await _context.Plans.FindAsync(new object[] { planId }, cancellationToken);
        //    if (plan == null || plan.IsArchived)
        //    {
        //        return null;
        //    }
        //    return new UpdatePlanViewModel
        //    {
        //        Id = plan.Id,
        //        Name = plan.Name,
        //        Description = plan.Description,
        //        Price = plan.Price
        //    };
        //}
        //public async Task<bool> UpdatePlanAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    var planToUpdate = await _context.Plans.FindAsync(new object[] { id }, cancellationToken);
        //    if (planToUpdate == null)
        //    {
        //        return false;
        //    }
        //    // Update the properties of the plan as needed
        //    // For example:
        //    // planToUpdate.Name = updatedPlan.Name;
        //    // planToUpdate.Description = updatedPlan.Description;
        //    // planToUpdate.Price = updatedPlan.Price;
        //    await _context.SaveChangesAsync(cancellationToken);
        ////    return true;
        //}

    }
}
