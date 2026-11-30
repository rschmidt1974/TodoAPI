using AutoMapper;
using Todo.Application.Contracts;
using Todo.Application.DTOs.Request;
using Todo.Domain.DomainEntities;
using Todo.Domain.RepositoryInterface;

namespace Todo.Application.Implementation
{
    public class UserService(IUserRepository _userRepository, IMapper _mapper) : IUserService
    {
        public async Task<bool> CreateUserAsync(CreateUserDto userDto)
        {
            var userDomain = _mapper.Map<UserDomain>(userDto);

            userDomain.PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDomain.PasswordHash);

            await _userRepository.AddAsync(userDomain);

            var response = await _userRepository.CommitAsync();

            return response > 0;
        }
    }
}
