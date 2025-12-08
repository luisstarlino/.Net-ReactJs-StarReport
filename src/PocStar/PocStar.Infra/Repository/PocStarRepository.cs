using Microsoft.EntityFrameworkCore;
using PocStar.Domain.Interface;
using PocStar.Domain.Models;
using PocStar.Infra.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace PocStar.Infra.Repository
{
    public class PocStarRepository : IPocStarRepository
    {
        private readonly PocStarContext _context;

        public PocStarRepository(PocStarContext context)
        {
            _context = context;
        }
        public async Task<User?> AddNewUsersAsync(User user)
        {
            try
            {
                await _context.Users.AddAsync(user); 
                await _context.SaveChangesAsync();
                return user;
            }
            catch
            {
                return new User { Id = Guid.Empty};
            }
        }

        public async Task<User?> GetUserLoginAsync(string mail, string password)
        {
            try
            {
                // -- FIND USER
                var user = await _context.Users.Where(u => u.Email.Equals(mail) && u.Password.Equals(password)).ToListAsync();
                if (user == null) throw new Exception("User not found!");
                else return user.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<User>> GetUsersAsync()
        {
            return _context.Users.ToList();
        }
    }
}
