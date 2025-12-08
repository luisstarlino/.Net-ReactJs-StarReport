using PocStar.Application.Dto;
using PocStar.Application.Interfaces;
using PocStar.Domain.Interface;
using PocStar.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PocStar.Application.Services
{
    public class UserServices : IUserServices
    {
        // private readonly IMemorableRepository _repository;
        private readonly IPocStarRepository _repository;

        public UserServices(IPocStarRepository repository)
        {
            _repository = repository;
        }

        public Task<List<User>> ListAllUser()
        {
            throw new NotImplementedException();
        }

        public async Task<User?> LoginUser(UserLoginDTO userRequest)
        {
            try
            {
                // ------------------------------------
                // --- R1. Validate Params
                // ------------------------------------
                if(userRequest == null) throw new ArgumentNullException(nameof(userRequest));
                else if(string.IsNullOrEmpty(userRequest.Password) || string.IsNullOrEmpty(userRequest.Email)) throw new Exception("Parametros Inválidos");
                

                // ------------------------------------
                // --- R2. Get user
                // ------------------------------------
                var user = await _repository.GetUserLoginAsync(userRequest.Email, userRequest.Password);
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"***** LoginUser:ERROR:{ex.Message}");
                return null;
            }
            
        }

        public async Task<(User, bool)> ProcessAndSaveUser(UserDTO userRequest)
        {
            try
            {
                // ------------------------------------
                // --- R1. Validate Params
                // ------------------------------------
                if (userRequest == null) throw new ArgumentNullException(nameof(userRequest));

                // ------------------------------------
                // --- R2. DTO <-> Model
                // ------------------------------------
                var userDb = new User
                {
                    Email = userRequest.Email,
                    Password = userRequest.Password,
                    Name = userRequest.Name,
                };

                // ------------------------------------
                // --- R3. Register user
                // ------------------------------------
                var user = await _repository.AddNewUsersAsync(userDb);

                // ------------------------------------
                // --- R4. Check results
                // ------------------------------------
                if (user is null) throw new Exception("Usuario inválido");

                return (user,true);
            }
            catch (Exception ex)
            {
                var emptyUser = new User { Id = Guid.Empty };
                return (emptyUser, false);
            }
        }
    }
}
