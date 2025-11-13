using Application.Common.Models;
using Application.DTOs;
using MediatR;

namespace Application.Features.Users.Queries.GetUserPage
{
    public class GetUserPageQuery : QueryParameters, IRequest<PageResult<UserDTO>>
    {
        // Lớp này kế thừa tất cả các thuộc tính phân trang và lọc.
        // Bạn có thể thêm các thuộc tính lọc cụ thể cho User ở đây nếu cần.
    }
}
