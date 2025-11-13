using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Application.Features.Users.Queries.GetUserPage;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize("Admin")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUserPageQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
