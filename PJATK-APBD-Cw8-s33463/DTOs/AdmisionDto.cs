namespace PJATK_APBD_Cw8_s33463.DTOs;

public record AdmisionDto(
    int Id,
    DateTime AdmisionDate,
    DateTime? DischargeDate,
    WardDto Ward
);