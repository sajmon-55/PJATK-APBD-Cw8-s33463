using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw8_s33463.DTOs;

public record CreateBedAssignmentDto(
    DateTime From,
    DateTime? To,
    [MaxLength(300)]
    string BedType,
    [MaxLength(300)]
    string Ward
);