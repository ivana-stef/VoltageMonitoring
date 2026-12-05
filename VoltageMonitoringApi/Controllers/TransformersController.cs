using Microsoft.AspNetCore.Mvc;
using VoltageMonitoringApi.Common;
using VoltageMonitoringApi.Features;

namespace VoltageMonitoringApi.Controllers
{
    [Route("api/transformers")]
    [ApiController]
    public class TransformersController : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType<PagedResult<TransformerDTO>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public Task<PagedResult<TransformerDTO>> Get([FromQuery ] GetTransformersQuery query, [FromServices] IQueryHandler<GetTransformersQuery, PagedResult<TransformerDTO>> handler,
        CancellationToken cancellationToken)
        => handler.HandleAsync(query, cancellationToken);
    }
}
