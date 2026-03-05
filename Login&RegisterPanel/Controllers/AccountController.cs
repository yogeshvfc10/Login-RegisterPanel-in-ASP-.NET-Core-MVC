using Login_RegisterPanel.Models;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Security.Cryptography;

namespace Login_RegisterPanel.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login page
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) )
            {
                ViewBag.Error = "Email and password are required!";
                return View();
            }

            // Find user by email
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            // Verify password
            if (!VerifyPassword(password, user.PasswordHash))
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            // Login successful → set session
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Role", user.Role);

            // Redirect to Student index
            return RedirectToAction("Index", "Students");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string email,string firstname,string lastname,string phone, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(firstname) || string.IsNullOrWhiteSpace(lastname) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "All fields are required!";
                return View();
            }

            // Check for duplicate username
            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ViewBag.Error = "Email already exists!";
                return View();
            }

            // Hash the password securely
            var hashedPassword = HashPassword(password);

            var newUser = new User
            {
                Email = email,
                FirstName = firstname,
                LastName = lastname,
                Phone = phone,
                PasswordHash = hashedPassword,
                Role = "User" // Hardcoded role
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("Email", newUser.Email);
            HttpContext.Session.SetString("FirstName", newUser.Email);
            HttpContext.Session.SetString("LastName", newUser.Email);
            HttpContext.Session.SetString("Phone", newUser.Email);
            HttpContext.Session.SetString("Role", newUser.Role);

            return RedirectToAction("Index", "Students");
        }

        // Password hashing
        private string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hashed = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32
            );

            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hashed)}";
        }

        // Password verification
        private bool VerifyPassword(string password, string storedHash)
        {
                var parts = storedHash.Split(':');
                var salt = Convert.FromBase64String(parts[0]);
                var storedPasswordHash = parts[1];

                byte[] hashed = KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 10000,
                    numBytesRequested: 32
                );

                return Convert.ToBase64String(hashed) == storedPasswordHash;
        }

    }
}