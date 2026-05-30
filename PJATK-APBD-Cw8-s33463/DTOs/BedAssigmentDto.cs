namespace PJATK_APBD_Cw8_s33463.DTOs;

public record BedAssigmentDto(
    int Id,
    DateTime From,
    DateTime? To,
    BedDto Bed
);