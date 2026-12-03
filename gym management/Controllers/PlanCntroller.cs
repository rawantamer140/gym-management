using gym_management.contexts;
using gym_management.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using gym_management.Repositories.interfaces;
using gym_management.Repositories.classes;


namespace gym_management.Controllers
{
    public class PlanCntroller : Controller
    {

        /// <summary>
        private GymDbContext dbContext = new GymDbContext(new DbContextOptions<GymDbContext>());



        public IActionResult IndexTest()
        {
            return View(); // return the view associated with this action

            //views/PlanCntroller/IndexTest.cshtml
            

        }


        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
           return View(plans);

            var plansviewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price
            });
        }




        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await dbContext.Plans.FindAsync(id);
            if (plan == null)
            {
                return NotFound();
            }
            if(plan.IsActive)
            {
                return BadRequest("Cannot edit an archived plan.");
            }
            return View(plan);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Plan updatedPlan)
        {
            if (id != updatedPlan.Id)
            {
                return BadRequest();
            }
            var planToUpdate = await dbContext.Plans.FindAsync(id);
            if (planToUpdate == null)
            {
                return NotFound();
            }
            // Update the properties of the plan as needed
            planToUpdate.Name = updatedPlan.Name;
            planToUpdate.Description = updatedPlan.Description;
            planToUpdate.Price = updatedPlan.Price;
            await dbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }
    }
}
