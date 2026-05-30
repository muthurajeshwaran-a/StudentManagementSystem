using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System.Security.Claims;

namespace StudentManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly ILogger<AccountController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public AccountController(
            ApplicationDbContext context,
            ILogger<AccountController> logger,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;

            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Login()
        {
            _logger.LogInformation("Login page opened.");

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            _logger.LogInformation("Login attempt started for user: {UserName}", model.UserName);

            try
            {
                
                if (string.IsNullOrWhiteSpace(model.UserName))
                {
                    ModelState.AddModelError("UserName","Username is required.");
                }

                if (string.IsNullOrWhiteSpace(model.Password))
                {
                    ModelState.AddModelError("Password", "Password is required.");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Login validation failed.");

                    return View();
                }

                var user = _context.Users.FirstOrDefault(x => x.UserName == model.UserName && x.Password == model.Password);
                if (user == null)
                {
                    _logger.LogWarning("Invalid login attempt for user: {UserName}", model.UserName);

                    ViewBag.Error = "Invalid username or password.";

                    return View();
                }
                if (user != null)
                {
                    _logger.LogInformation("User authenticated successfully: {UserName}", model.UserName);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name,user.UserName),

                        new Claim(ClaimTypes.Role,user.Role)
                    };

                    var identity = new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal);
                    /* PROFILE IMAGE SAVE */

                    string imageName = "default-user.png";

                    if (model.ProfileImage != null)
                    {
                        string folderPath = Path.Combine(_webHostEnvironment.WebRootPath,"profilepics");

                        imageName = Guid.NewGuid().ToString()+ Path.GetExtension(model.ProfileImage.FileName);

                        string filePath = Path.Combine(folderPath,imageName);

                        using (var stream = new FileStream(filePath,FileMode.Create))
                        {
                            await model.ProfileImage.CopyToAsync(stream);
                        }
                    }

                    HttpContext.Session.SetString("ProfileImage",imageName);

                    _logger.LogInformation("User logged in successfully: {UserName}",model.UserName);

                    return RedirectToAction("Index", "Dashboard");
                }

                _logger.LogWarning("Invalid login attempt for user: {UserName}", model.UserName);

                ViewBag.Error = "Invalid username or password";

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Error occurred during login for user: {UserName}",model.UserName);

                ViewBag.Error = "An error occurred during login.";

                return View();
            }
        }

        public async Task<IActionResult> Logout()
        {
            try
            {
                var userName = User.Identity?.Name;

                _logger.LogInformation("Logout initiated for user: {UserName}",userName);

                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                _logger.LogInformation("User logged out successfully: {UserName}",  userName);

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Error occurred during logout.");

                return RedirectToAction("Login");
            }
        }
    }
}