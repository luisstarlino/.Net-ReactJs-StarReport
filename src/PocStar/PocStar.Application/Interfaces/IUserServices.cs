using PocStar.Application.Dto;
using PocStar.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PocStar.Application.Interfaces
{
    public interface IUserServices
    {
        Task<(User, bool)> ProcessAndSaveUser(UserDTO userRequest);
        Task<User?> LoginUser(UserLoginDTO userRequest);
        Task<List<User>> ListAllUser();
    }
}
