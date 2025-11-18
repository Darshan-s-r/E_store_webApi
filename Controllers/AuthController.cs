using E_commerce.Data;
using E_commerce.Models;
using E_commerce.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _dbContext;

        public AuthController(
          UserManager<User> userManager,
          RoleManager<IdentityRole<Guid>> roleManager,
          IConfiguration configuration,
          AppDbContext dbContext)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _dbContext = dbContext;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> AuthMe()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("User ID not found in token.");

            var userId = Guid.Parse(userIdString);

            // Now fetch the user from DB using userId
            var user = await _dbContext.Users.FindAsync(userId);

            if (user == null)
                return NotFound("User not found.");
            var roles = await _userManager.GetRolesAsync(user);
            var response = new AuthMeResponceDto
            {
                Name = user.Name,
                Role = roles.FirstOrDefault() ?? "User"
            };
            return Ok(response);

        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _userManager.FindByEmailAsync(model.email);
            if (existing != null) return BadRequest(new { error = "Email already registered" });

            var user = new User
            {
                Name = model.name,
                UserName = model.email,
                Email = model.email,        
            };

            var result = await _userManager.CreateAsync(user, model.password);
            if (!result.Succeeded) return BadRequest(result.Errors);

            // Ensure default role 'User' exists and assign
            var userRole = "User";
            if (!await _roleManager.RoleExistsAsync(userRole))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(userRole));

            await _userManager.AddToRoleAsync(user, userRole);

            // Optionally generate email confirmation token and send email here.

            return Ok(new { message = "Registration successful login to continue" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LogInDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _userManager.FindByEmailAsync(model.email);
            if (user == null) return Unauthorized(new { error = "Invalid credentials" });

            if (!await _userManager.CheckPasswordAsync(user, model.password))
                return Unauthorized(new { error = "Invalid credentials" });

            // Optionally check email confirmed:
            // if (!await _userManager.IsEmailConfirmedAsync(user)) return Forbid("Email not confirmed");

            var roles = await _userManager.GetRolesAsync(user);
            var token = GenerateJwtToken(user, roles);

            // 4. Store JWT in HttpOnly cookie
            Response.Cookies.Append("jwt", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            var response = new AuthResponseDto
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:ExpiresInMinutes"] ?? "60")),
                Email = user.Email,
                Name = user.Name,
                Role = roles.FirstOrDefault() ?? "User"
            };

            return Ok(response);
        }

        // Admin-only: assign role to a user
        [Authorize(Roles = "Admin")]
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.email);
            if (user == null) return NotFound("User not found");

            if (!await _roleManager.RoleExistsAsync(model.Role))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(model.Role));

            await _userManager.AddToRoleAsync(user, model.Role);
            return Ok();
        }

        private string GenerateJwtToken(User user, IList<string> roles)
        {
            var jwt = _configuration.GetSection("Jwt");
            var key = jwt["Key"];
            var issuer = jwt["Issuer"];
            var audience = jwt["Audience"];
            var expiresMinutes = double.Parse(jwt["ExpiresInMinutes"] ?? "60");

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name ?? ""),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? "")
            };

            // Add role claims
            foreach (var r in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, r));
            }

            var keyBytes = Encoding.UTF8.GetBytes(key);
            var securityKey = new SymmetricSecurityKey(keyBytes);
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
