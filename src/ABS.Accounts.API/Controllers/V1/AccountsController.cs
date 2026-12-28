using ABS.Accounts.Application.Interfaces.API.V1;
using ABS.Core.Models.Accounts;
using App.Core.AppResponse;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ABS.Accounts.API.Controllers.V1
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountsFacade _facade;

        public AccountsController(IAccountsFacade facade)
        {
            _facade = facade;
        }

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var response = await _facade.GetAllAsync(cancellationToken);
            return response.ToActionResult();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
        {
            var response = await _facade.GetAsync(id, cancellationToken);
            return response.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> Post(
            [FromBody] AccountRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _facade.AddAsync(request, cancellationToken);
            return response.ToActionResult();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            Guid id,
            [FromBody] AccountRequest request,
            CancellationToken cancellationToken)
        {
            if (request == null || !id.Equals(request.Id))
                return BadRequest();

            var response = await _facade.UpdateAsync(request, cancellationToken);
            return response.ToActionResult();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var response = await _facade.DeleteAsync(id, cancellationToken);
            return response.ToActionResult();
        }
    }
}
