using Microsoft.AspNetCore.Mvc;
using VoltageMonitoringApi.Common;
using VoltageMonitoringApi.Features;

namespace VoltageMonitoringApi.Controllers
{
    [Route("api/readings")]
    [ApiController]
    public class ReadingsController : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType<ReadingsResult>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public Task<ReadingsResult> Get(
           [FromQuery] GetReadingsQuery query,
           [FromServices] IQueryHandler<GetReadingsQuery, ReadingsResult> handler,
           CancellationToken cancellationToken)
           => handler.HandleAsync(query, cancellationToken);
    }
}
