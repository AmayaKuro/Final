using Backend.Controllers.ViewModel;
using System.Security.Claims;
using System.Text;
using Google.Apis.Auth;
using Backend.Services.Models;
using Backend.Data.Repositories;
using Backend.Models;
using System.Security.Cryptography;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserService(UserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<Auth> GoogleLoginAsync(GoogleRequest googleAuthDto)
        {
            try
            {
                // Verify Google ID token
                var payload = await GoogleJsonWebSignature.ValidateAsync(
                    googleAuthDto.IdToken,
                    new GoogleJsonWebSignature.ValidationSettings
                    {
                        Audience = new[] { _configuration["GoogleAuth:ClientId"] } // Assuming IConfiguration is injected
                    });

                // Find or create user
                var user = await _userRepository.FindOrCreateUserFromGoogleAsync(payload);

                // Generate JWT token
                var token = GenerateJwtToken(user);

                var auth = new Auth
                {
                    Token = token,
                    User = user
                };
                return auth;
            }
            catch (Exception)
            {
                throw new Exception("Invalid Google token");
            }
        }
        public async Task<Auth> RegisterAsync(string username, string email, string password, string? phoneNumber, DateOnly DateOfBirth)
        {
            // Validate inputs
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            //if (await _userRepository.EmailExistsAsync(email))
            //{
            //    return Auth.FailureResponse("Email already in use");
            //}

            //if (await _userRepository.UsernameExistsAsync(username))
            //{
            //    return Auth.FailureResponse("Username already in use");
            //}

            // Create new user
            var user = new User
            {
                UserName = username,
                Email = email,
                PasswordHash = HashPassword(password),
                PhoneNumber = phoneNumber,
                DateOfBirth = DateOfBirth,
                Role = user_role.User,
            };

            // Save user to database
            await _userRepository.CreateAsync(user);

            // Generate JWT token
            var token = GenerateJwtToken(user);

            // Create Auth object
            var auth = new Auth
            {
                User = user,
                Token = token
            };

            return auth;
        }

        public async Task<Auth> LoginAsync(string username, string password)
        {
            var user = await _userRepository.GetByEmailOrUsernameAsync(username);
            if (user == null)
            {
                //return Auth.FailureResponse("Invalid email or password");
            }

            if (!VerifyPassword(password, user.PasswordHash))
            {
                //return Auth.FailureResponse("Invalid email or password");
            }

            // Generate JWT token
            var token = GenerateJwtToken(user);

            // Create Auth object
            var auth = new Auth
            {
                User = user,
                Token = token
            };

            return auth;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            var hashedInput = HashPassword(password);
            return hashedInput == hashedPassword;
        }

        private string GenerateJwtToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "DefaultKeyForDevelopmentPurposesOnly12345678901234";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, Enum.GetName(typeof(user_role), user.Role)),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "exeapi",
                claims: claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
