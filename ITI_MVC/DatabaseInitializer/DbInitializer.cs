using ITI_MVC.Data;
using ITI_MVC.Models;
using ITI_MVC.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ITI_MVC.DatabaseInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _configuration;

        public static bool AdminCreated = false; //  Flag 

        public DbInitializer(UserManager<ApplicationUser> userManager, RoleManager<Role> roleManager, ApplicationDbContext db, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _db = db;
            _configuration = configuration;
        }

        public void Initialize()
        {
            try
            {
                if (_db.Database.GetPendingMigrations().Any())
                {
                    _db.Database.Migrate();
                }
            }
            catch { }

            // Create roles
            if (!_roleManager.RoleExistsAsync(StaticDetails.Role_Customer).Result)
                _roleManager.CreateAsync(new Role { Name = StaticDetails.Role_Customer }).Wait();

            if (!_roleManager.RoleExistsAsync(StaticDetails.Role_Admin).Result)
                _roleManager.CreateAsync(new Role { Name = StaticDetails.Role_Admin }).Wait();

            var email = _configuration["SeedAdmin:Email"];
            var password = _configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            var userName = _configuration["SeedAdmin:UserName"];
            if (string.IsNullOrWhiteSpace(userName))
            {
                userName = email;
            }

            var user = _userManager.FindByEmailAsync(email).Result;

            if (user == null)
            {
                var createResult = _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true,
                    PhoneNumber = _configuration["SeedAdmin:PhoneNumber"],
                    Address = _configuration["SeedAdmin:Address"] ?? string.Empty
                }, password).Result;

                if (createResult.Succeeded)
                {
                    user = _userManager.FindByEmailAsync(email).Result;
                    _userManager.AddToRoleAsync(user, StaticDetails.Role_Admin).Wait();
                    AdminCreated = true;
                }
            }
        }
    }

}
