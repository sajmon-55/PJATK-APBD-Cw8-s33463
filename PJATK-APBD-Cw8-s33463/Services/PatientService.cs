using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s33463.DTOs;
using PJATK_APBD_Cw8_s33463.Exceptions;
using PJATK_APBD_Cw8_s33463.Infrastructure;
using PJATK_APBD_Cw8_s33463.Models;

namespace PJATK_APBD_Cw8_s33463.Services;

public class PatientService(MasterContext db) : IPatientService
{
    public async Task<IEnumerable<PatientDto>> GetPatients(string? search, CancellationToken cancellationToken)
    {
        var query = db.Patients.AsQueryable();

        // Obsługa opcjonalnego parametru search
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = $"%{search}%";
            query = query.Where(p => EF.Functions.Like(p.FirstName, searchTerm) || 
                                     EF.Functions.Like(p.LastName, searchTerm));
        }

        return await query.Select(p => new PatientDto(
            p.Pesel,
            p.FirstName,
            p.LastName,
            p.Age,
            p.Sex ? "Male" : "Female",
            p.Admissions.Select(a => new AdmisionDto(
                a.Id,
                a.AdmissionDate,
                a.DischargeDate,
                new WardDto(
                    a.Ward.Id,
                    a.Ward.Name,
                    a.Ward.Description
                )
            )),
            p.BedAssignments.Select(b => new BedAssigmentDto(
                b.Id,
                b.From,
                b.To,
                new BedDto(
                    b.Bed.Id,
                    new BedTypeDto(
                        b.Bed.BedType.Id,
                        b.Bed.BedType.Name,
                        b.Bed.BedType.Description
                    ),
                    new RoomDto(
                        b.Bed.Room.Id,
                        b.Bed.Room.HasTv,
                        new WardDto(
                            b.Bed.Room.Ward.Id,
                            b.Bed.Room.Ward.Name,
                            b.Bed.Room.Ward.Description
                        )
                    )
                )
            ))
        )).ToListAsync<PatientDto>(cancellationToken);
    }

    public async Task<PatientDto> AddBedAssigment(string pesel, CreateBedAssignmentDto request, CancellationToken cancellationToken)
    {
        var patientExists = await db.Patients.AnyAsync(p => p.Pesel == pesel, cancellationToken);
        if (!patientExists)
        {
            throw new NotFoundException($"Pacjent o numerze PESEL {pesel} nie został znaleziony.");
        }

        var requestedTo = request.To ?? DateTime.MaxValue;

        var availableBed = await db.Beds
            .Where(b => b.BedType.Name == request.BedType && b.Room.Ward.Name == request.Ward)
            .Where(b => !b.BedAssignments.Any(ba => 
                ba.From < requestedTo && 
                (ba.To == null || ba.To > request.From)
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (availableBed is null)
        {
            throw new NotFoundException($"Brak wolnego łóżka typu '{request.BedType}' na oddziale '{request.Ward}' we wskazanym okresie czasu.");
        }

        var assignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = request.From,
            To = request.To
        };

        db.BedAssignments.Add(assignment);
        await db.SaveChangesAsync(cancellationToken);


        return await db.Patients
            .Where(p => p.Pesel == pesel)
            .Select(p => new PatientDto(
                p.Pesel,
                p.FirstName,
                p.LastName,
                p.Age,
                p.Sex ? "Male" : "Female",
                p.Admissions.Select(a => new AdmisionDto(
                    a.Id,
                    a.AdmissionDate,
                    a.DischargeDate,
                    new WardDto(a.Ward.Id, a.Ward.Name, a.Ward.Description)
                )),
                p.BedAssignments.Select(b => new BedAssigmentDto(
                    b.Id, b.From, b.To, new BedDto(
                        b.Bed.Id,
                        new BedTypeDto(b.Bed.BedType.Id, b.Bed.BedType.Name, b.Bed.BedType.Description),
                        new RoomDto(b.Bed.Room.Id, b.Bed.Room.HasTv, new WardDto(b.Bed.Room.Ward.Id, b.Bed.Room.Ward.Name, b.Bed.Room.Ward.Description))
                    )
                ))
            )).FirstAsync<PatientDto>(cancellationToken);
    }
}