using PJATK_APBD_Cw8_s33463.DTOs;

namespace PJATK_APBD_Cw8_s33463.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientDto>> GetPatients(string? search, CancellationToken cancellationToken);
    Task<PatientDto> AddBedAssigment(string pesel, CreateBedAssignmentDto request,  CancellationToken cancellationToken);
}