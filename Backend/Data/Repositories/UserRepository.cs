using Backend.Models;
using Google.Apis.Auth;
using System;

namespace Backend.Data.Repositories
{
    public class UserRepository
    {
        //private readonly AppDbContext _context;

        //public UserRepository(AppDbContext context)
        //{
        //    _context = context;
        //}

        public async Task<User?> GetByIdAsync(int id)
        {
            return new User(); //return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return new User(); //return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return new User(); //return await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<User?> GetByEmailOrUsernameAsync(string name)
        {
            return new User(); //return await _context.Users.FirstOrDefaultAsync(u => u.Email == name || u.UserName == name);
        }

        public async Task<User> CreateAsync(User user)
        {
            //_context.Users.Add(user);
            //await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return false;
            //return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {

            return false; //return await _context.Users.AnyAsync(u => u.UserName == username);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return new List<User>();
            //return await _context.Users.ToListAsync();
        }

        public async Task<List<User>> GetUsersPagedAsync(int page, int pageSize)
        {
            return new List<User>();
            //return await _context.Users
            //    .Skip((page - 1) * pageSize)
            //    .Take(pageSize)
            //    .ToListAsync();
        }

        public async Task<int> GetUserCountAsync()
        {
            return 1;
            //return await _context.Users.CountAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            //_context.Users.Update(user);
            //await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await GetByIdAsync(id);
            if (user == null)
                return false;

            //_context.Users.Remove(user);
            //await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UserExistsAsync(int id)
        {
            return false;
            //return await _context.Users.AnyAsync(u => u.Id == id);
        }
        public async Task<User> FindOrCreateUserFromGoogleAsync(GoogleJsonWebSignature.Payload payload)
        {
            var user = await GetByEmailAsync(payload.Email);

            if (user == null)
            {
                user = new User
                {
                    UserName = payload.Name,
                    Email = payload.Email,
                    PasswordHash = "", // No password for Google users
                    Role = user_role.User, // Default role

                };

                await CreateAsync(user);
                user = await GetByEmailAsync(payload.Email); // Reload with Role if needed
            }

            return user;
        }
    }
}
