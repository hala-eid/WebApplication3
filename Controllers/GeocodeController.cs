

using Microsoft.AspNetCore.Mvc;

using sprinklrGcs.Models;

using System.Threading.Tasks;

[ApiController]

[Route("api/[controller]")]

public class GeocodeController : ControllerBase

{

    private readonly IGeocoderClient _geocoderClient;

    public GeocodeController(IGeocoderClient geocoderClient)

    {

        _geocoderClient = geocoderClient;

    }

    [HttpPost("forward")]

    public async Task<ActionResult> Forward([FromBody] ExternalRequest request)

    {

        var jsonResult = await _geocoderClient.ForwardRequestAsync(request);

        return Content(jsonResult, "application/json");

    }

}
