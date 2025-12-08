using PocStar.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PocStar.Domain.Interface
{
    public interface IPocStarRepository
    {
        #region === CRUD USER
        Task<User?> GetUserLoginAsync(string mail, string password);
        Task<List<User>> GetUsersAsync();
        Task<User?> AddNewUsersAsync(User user);
        #endregion 
    }
}
