using LMSystem.Data;
using LMSystem.Models;
using LMSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LMSystem.Controllers;

public class LoginController : Controller
{
    private readonly ApplicationDbContext _context;
    public LoginController(ApplicationDbContext context) { _context = context; }

    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Verify(LoginModel usr)
    {
        var user = _context.Users.FirstOrDefault(u => u.Username == usr.username);
        if (user != null && PasswordHasher.Verify(usr.password ?? "", user.PasswordHash ?? ""))
        {
            HttpContext.Session.SetString("Username", user.Username!);
            TempData["message"] = "Login Success";
            return RedirectToAction("Index", "Dashboard");
        }
        ViewBag.message = "Invalid username or password.";
        return View("Index");
    }

    // ---- Sign Up ----
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (_context.Users.Any(u => u.Email == model.Email))
            ModelState.AddModelError("Email", "An account with this email already exists.");
        if (_context.Users.Any(u => u.Username == model.Username))
            ModelState.AddModelError("Username", "This username is already taken.");

        if (!ModelState.IsValid) return View(model);

        _context.Users.Add(new AppUser
        {
            Email = model.Email,
            Username = model.Username,
            PasswordHash = PasswordHasher.Hash(model.Password!)
        });
        _context.SaveChanges();

        TempData["SuccessMessage"] = "Account created. Please sign in.";
        return RedirectToAction(nameof(Index));
    }

    // ---- Forgot Password (direct reset; no mail server) ----
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = _context.Users.FirstOrDefault(u => u.Email == model.Email);
        if (user == null)
        {
            ModelState.AddModelError("Email", "No account found with that email.");
            return View(model);
        }

        user.PasswordHash = PasswordHasher.Hash(model.NewPassword!);
        _context.SaveChanges();

        TempData["SuccessMessage"] = "Password updated. Please sign in.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Login");
    }
}