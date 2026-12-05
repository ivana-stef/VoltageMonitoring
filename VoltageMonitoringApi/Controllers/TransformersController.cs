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
    

        [HttpGet("regions")]
        [ProducesResponseType<IReadOnlyList<string>>(StatusCodes.Status200OK)]
        public Task<IReadOnlyList<string>> GetRegions([FromServices] IQueryHandler<GetRegionsQuery, IReadOnlyList<string>> handler,
            CancellationToken cancellationToken)
            => handler.HandleAsync(new GetRegionsQuery(), cancellationToken);
    }

}
