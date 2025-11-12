using Microsoft.AspNetCore.Mvc;
using ErrorOr;
using Resume.Shared.Abstractions.Interfaces.Bus;
using Resume.Domain.Contract.Commands.Resume.Create;
using Resume.Application.Contracts.Commands.Create;
using Resume.Domain.Contract.Commands.Resume.Update;
using Resume.Application.Contracts.Commands.Update;
using Resume.Application.Contracts.Queries.Resume.GetResumeByEmail;
using Resume.Application.Contracts.Queries.Resume.GetResumeById;
using Resume.Application.Contracts.Commands.Delete;
using Resume.Domain.Contract.Commands.Resume.Delete;
using Microsoft.AspNetCore.Authorization;
using Resume.Presentation.Api.Authentication;

namespace Resume.Presentation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
     
    public class ResumesController : ControllerBase
    {
        private readonly ICommandBus _commandBus;
        private readonly IQueryBus _queryBus;

        public ResumesController(ICommandBus commandBus, IQueryBus queryBus)
        {
            _commandBus = commandBus;
            _queryBus = queryBus;
        }

       
        [HttpPost]
       // [AuthorizePermission("Admin")]
        public async Task<IActionResult> Create([FromBody] CreateResumeCommand command)
        {
            var result = await _commandBus.SendAsync<CreateResumeCommand, CreateResumeCommandResult>(command);

            if (result.IsError)
                return BadRequest(result.FirstError.Description);

            return Ok(result.Value);
        }

        
        [HttpPost]
       // [AuthorizePermission("Admin")]
        public async Task<IActionResult> Update([FromBody] UpdateResumeCommand command)
        {
            if (command.ResumeId == Guid.Empty)
                return BadRequest("ResumeId is required.");

            var result = await _commandBus.SendAsync<UpdateResumeCommand, UpdateResumeCommandResult>(command);

            if (result.IsError)
                return BadRequest(result.FirstError.Description);

            return Ok(result.Value);
        }

       
        [HttpPost]
       // [AuthorizePermission("User", "Admin")]
        public async Task<IActionResult> GetByEmail([FromBody] GetResumeByEmailQuery query)
        {
            var result = await _queryBus.QueryAsync<GetResumeByEmailQuery, GetResumeByEmailQueryResult>(query);

            if (result.IsError)
                return NotFound(result.FirstError.Description);

            return Ok(result.Value.Resume);
        }

        
        [HttpPost]
       // [AuthorizePermission("Admin")]
        public async Task<IActionResult> GetById([FromBody] GetResumeByIdQuery query)
        {
            var result = await _queryBus.QueryAsync<GetResumeByIdQuery, GetResumeByIdQueryResult>(query);

            if (result.IsError)
                return NotFound(result.FirstError.Description);

            return Ok(result.Value.Resume);
        }

       
        [HttpPost]
       // [AuthorizePermission("Admin")]
        public async Task<IActionResult> Delete([FromBody] DeleteResumeCommand command)
        {
            var result = await _commandBus.SendAsync<DeleteResumeCommand, DeleteResumeCommandResult>(command);

            if (result.IsError)
                return BadRequest(result.FirstError.Description);

            return Ok(result.Value);
        }


    }
}
