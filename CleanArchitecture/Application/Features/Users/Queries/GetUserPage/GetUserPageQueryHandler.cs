using Application.Common;
using Application.Common.Models;
using Application.DTOs;
using Application.IRepositories;
using AutoMapper;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.Users.Queries.GetUserPage
{
    public class GetUserPageQueryHandler : IRequestHandler<GetUserPageQuery, PageResult<UserDTO>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserPageQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<PageResult<UserDTO>> Handle(GetUserPageQuery request, CancellationToken cancellationToken)
        {
            // Giả định rằng IUserRepository có một phương thức GetUsersAsync
            // có khả năng xử lý các tham số này.
            var pagedUsers = await _userRepository.GetUsersAsync(
                request.PageNumber,
                request.PageSize,
                request.SearchTerm,
                request.SortColumn,
                request.SortOrder);

            // Dùng AutoMapper để chuyển đổi từ List<User> sang List<UserDTO>
            var userDtos = _mapper.Map<List<UserDTO>>(pagedUsers.Items);

            // Tạo và trả về kết quả PageResult<UserDTO>
            return new PageResult<UserDTO>
            {
                Items = userDtos,
                PageNumber = pagedUsers.PageNumber,
                PageSize = pagedUsers.PageSize,
                TotalCount = pagedUsers.TotalCount
            };
        }
    }
}
