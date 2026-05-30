using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw8_s33463.DTOs;
using PJATK_APBD_Cw8_s33463.Exceptions;
using PJATK_APBD_Cw8_s33463.Services;

namespace PJATK_APBD_Cw8_s33463.Controllers;

[ApiController]
[Route("/api/patients")]
public class PatientsController(IPatientService service) : ControllerBase
{
    [HttpGet("{search}")]
    public async Task<IActionResult> Get(string search, CancellationToken cancellationToken)
    {
        return Ok(await service.GetPatients(search, cancellationToken));
    }

    [HttpPost("{pesel:length(11)}/bedassignments")]
    public async Task<IActionResult> AddBedAssigment(string pesel, CreateBedAssignmentDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.AddBedAssigment(pesel, request, cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}