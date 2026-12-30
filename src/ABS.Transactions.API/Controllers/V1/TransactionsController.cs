using ABS.Core.Models.Transactions;
using ABS.Transactions.Application.Interfaces.API.V1;
using App.Core.AppResponse;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ABS.Transactions.API.Controllers.V1
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionsFacade _facade;

        public TransactionsController(ITransactionsFacade facade)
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
            [FromBody] TransactionRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _facade.AddAsync(request, cancellationToken);
            return response.ToActionResult();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            Guid id,
            [FromBody] TransactionRequest request,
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
