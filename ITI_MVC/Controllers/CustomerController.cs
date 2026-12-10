using ITI_MVC.Data;
using ITI_MVC.Models;
using ITI_MVC.Repository.IRepository;
using ITI_MVC.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ITI_MVC.Controllers
{

    [Authorize(Roles = StaticDetails.Role_Admin)]
    public class CustomerController : Controller
    {
        private readonly IRepository<ApplicationUser> _userRepo;
        private readonly ApplicationDbContext _context;

        public CustomerController(IRepository<ApplicationUser> userRepo, ApplicationDbContext context)
        {
            _userRepo = userRepo;
            _context = context;
        }

        public async Task<IActionResult> Index(string search)
        {
            var customerRoleId = _context.Roles.FirstOrDefault(r => r.Name == StaticDetails.Role_Customer)?.Id;

            var customerIds = _context.UserRoles
                .Where(ur => ur.RoleId == customerRoleId)
                .Select(ur => ur.UserId);

            var customers = _context.Users
                .Where(u => customerIds.Contains(u.Id));

            if (!string.IsNullOrEmpty(search))
            {
                customers = customers.Where(u =>
                    u.UserName.Contains(search) || u.Email.Contains(search));
            }

            return View(await customers.ToListAsync());
        }


        public IActionResult Details(string id)
        {
            var user = _userRepo.Get(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        public IActionResult Edit(string id)
        {
            var user = _userRepo.Get(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

       
        [HttpPost]
        public IActionResult Edit(ApplicationUser model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userInDb = _context.Users.FirstOrDefault(u => u.Id == model.Id);
            if (userInDb == null)
                return NotFound();

            userInDb.UserName = model.UserName;
            userInDb.Email = model.Email;
            userInDb.PhoneNumber = model.PhoneNumber;
            userInDb.Address = model.Address;

            _context.SaveChanges();
            TempData["Success"] = "Customer updated successfully!";


            return RedirectToAction("Index");
        }


        public IActionResult Delete(string id)
        {
            var user = _userRepo.Get(u => u.Id == id);
            if (user == null) return NotFound();

            return View(user);

        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            var user = _userRepo.Get(u => u.Id == id);
            if (user == null) return NotFound();

            _userRepo.Remove(user);
            _context.SaveChanges();
            TempData["Success"] = "Customer deleted successfully!";

            return RedirectToAction("Index");
        }


    }
}
