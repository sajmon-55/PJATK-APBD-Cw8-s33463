namespace PJATK_APBD_Cw8_s33463.DTOs;

public record PatientDto(
    string Pesel,
    string FirstName,
    string LastName,
    int Age,
    string Sex,
    IEnumerable<AdmisionDto> Admisions,
    IEnumerable<BedAssigmentDto>  BedAssigments
);