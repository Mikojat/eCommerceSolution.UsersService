using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;

namespace eCommerce.Core.Services;

internal class UserService : IUserService
{
    private readonly IUserRepositoty _userRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepositoty userService, IMapper mapper)
    {
        _userRepository = userService;
        _mapper = mapper;
    }

    public async Task<AuthenticationResponce?> Login(LoginRequest loginRequest)
    {
       ApplicationUser? user = await _userRepository.GetUserByEmailAndPassword(
           loginRequest.Email, loginRequest.Password );
        if (user == null)
        {
            return null;
        }

       // return new AuthenticationResponce(user.UserID, user.Email, user.PersonName, user.Gender, "token", Success: true);
        return _mapper.Map<AuthenticationResponce>(user) with { Success = true, Token = "token" };
    }

    public async Task<AuthenticationResponce?> Register(RegisterRequest registerRequest)
    {
        ApplicationUser user = new ApplicationUser()
        {
            PersonName = registerRequest.PersonName,
            Email = registerRequest.Email,
            Password = registerRequest.Password,
            Gender = registerRequest.Gender.ToString(),
        };

       ApplicationUser? registerUser =  await _userRepository.AddUser(user);
        if (registerUser == null)
        {
            return null;
        }

        //return new AuthenticationResponce(registerUser.UserID,registerUser.Email,registerUser.PersonName, registerUser.Gender,"token",Success: true);
 
        return _mapper.Map<AuthenticationResponce>(user) with { Success = true, Token = "token" };
    }
}
