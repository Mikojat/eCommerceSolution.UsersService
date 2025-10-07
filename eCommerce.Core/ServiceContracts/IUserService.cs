using eCommerce.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.ServiceContracts;

public interface IUserService
{
    /// <summary>
    /// Method to handle user login use case and return an 
    /// AuthenticationResponse object that contains status of login
    /// </summary>
    /// <param name="loginRequest"></param>
    /// <returns></returns>
   Task<AuthenticationResponce?> Login(LoginRequest loginRequest);

    /// <summary>
    /// Method to handle user registration use case and return an 
    /// AuthenticationResponse object that contaions status of registration 
    /// </summary>
    /// <param name="registerRequest"></param>
    /// <returns></returns>
    Task<AuthenticationResponce?> Register(RegisterRequest registerRequest);
}
