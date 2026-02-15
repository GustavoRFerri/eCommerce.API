using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;

namespace eCommerce.Core.Services;


internal class UsersService : IUsersService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UsersService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }


    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        ApplicationUser? user = await _userRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);  

        if (user == null)        
            return null;

            return _mapper.Map<AuthenticationResponse>(user) with 
            {
                Token = "token",
                Sucess = true   
            };

            // return new AuthenticationResponse(          
            //      user.UserId,
            //     user.Email,
            //     user.PersonName, user.Gender,"token",Sucess: true);
    }

    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        ApplicationUser? user = new ApplicationUser()
        {
            Email = registerRequest.Email,
            Password = registerRequest.Password,
            PersonName = registerRequest.PersonName,
            Gender = registerRequest.Gender.ToString()
        };

        ApplicationUser? registeredUser =  await _userRepository.AddUser(user); 

        if (registeredUser == null)        
            return null;


        return _mapper.Map<AuthenticationResponse>(registeredUser) with 
        {             
            Token = "token",    
            Sucess = true   
        };
        
        // return new AuthenticationResponse(          
        //          registerUser.UserId,
        //         registerUser.Email,
        //         registerUser.PersonName, 
        //         registerUser.Gender,"token",Sucess: true);

    }
}

