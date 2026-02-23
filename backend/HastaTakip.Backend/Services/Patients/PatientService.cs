using HastaTakip.Backend.Data;
using HastaTakip.Backend.Data.Entities;
using HastaTakip.Backend.DTOs.Patients;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using System.Globalization;

namespace HastaTakip.Backend.Services.Patients
{
    public class PatientService : IPatientService
    {
        private readonly HastaTakipDbContext _context;

        public PatientService(HastaTakipDbContext context) {
            _context = context;
        }

        public List<PatientResponseDto> GetAll()
        {
            return _context.Patients
                .Select(p => MapToResponseDto(p))
                .ToList();
        }

        public PatientResponseDto GetById(int id)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
                throw new KeyNotFoundException("Hasta bulunamadi");

            return MapToResponseDto(patient);
        }

        public PatientResponseDto Create(CreatePatientDto dto)
        {
            if (_context.Patients.Any(p => p.TcKimlikNo == dto.TcKimlikNo))
                throw new ArgumentException("TcKimlikNo zaten mevcut");

            var patient = new Patient
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                TcKimlikNo = dto.TcKimlikNo,
                Diseases = dto.Diseases,
                DoctorNotes = dto.DoctorNotes,
                LastVisitDate = ToUtc(dto.LastVisitDate),
                NextVisitDate = ToUtc(dto.NextVisitDate)
            };

            _context.Patients.Add(patient);
            _context.SaveChanges();

            return MapToResponseDto(patient);
        }

        public void Update(int id, UpdatePatientDto dto)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
                throw new KeyNotFoundException("Hasta bulunamadi");

            patient.FirstName = dto.FirstName;
            patient.LastName = dto.LastName;
            patient.Diseases = dto.Diseases;
            patient.DoctorNotes = dto.DoctorNotes;
            patient.LastVisitDate = ToUtc(dto.LastVisitDate);
            patient.NextVisitDate = ToUtc(dto.NextVisitDate);

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
                throw new KeyNotFoundException("Hasta bulunamadi");

            _context.Patients.Remove(patient);
            _context.SaveChanges();
        }

        // Import implementation
        public ImportResultDto ImportFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Dosya bos.");

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Sadece .xlsx kabul edilir.");

            var result = new ImportResultDto();
            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();
            var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
            if (lastRow < 2)
                throw new ArgumentException("Excel bos veya sadece baslik var.");

            for (int row = 2; row <= lastRow; row++)
            {
                result.TotalRows++;

                var firstName = worksheet.Cell(row, 1).GetString().Trim();
                var lastName = worksheet.Cell(row, 2).GetString().Trim();
                var tc = worksheet.Cell(row, 3).GetString().Trim();
                var diseases = worksheet.Cell(row, 4).GetString().Trim();
                var lastVisitRaw = worksheet.Cell(row, 5).Value;
                var nextVisitRaw = worksheet.Cell(row, 6).Value;
                var notes = worksheet.Cell(row, 7).GetString().Trim();

                if (string.IsNullOrWhiteSpace(firstName) ||
                    string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(tc))
                {
                    result.Skipped++;
                    result.Errors.Add($"Satir {row}: Zorunlu alan eksik.");
                    continue;
                }

                if (tc.Length != 11 || !tc.All(char.IsDigit))
                {
                    result.Skipped++;
                    result.Errors.Add($"Satir {row}: TcKimlikNo gecersiz.");
                    continue;
                }

                if (_context.Patients.Any(p => p.TcKimlikNo == tc))
                {
                    result.Skipped++;
                    result.Errors.Add($"Satir {row}: TcKimlikNo zaten var.");
                    continue;
                }

                if (!TryParseExcelDate(lastVisitRaw, out var lastVisitUtc) ||
                    !TryParseExcelDate(nextVisitRaw, out var nextVisitUtc))
                {
                    result.Skipped++;
                    result.Errors.Add($"Satir {row}: Tarih alani gecersiz.");
                    continue;
                }

                _context.Patients.Add(new Patient
                {
                    FirstName = firstName,
                    LastName = lastName,
                    TcKimlikNo = tc,
                    Diseases = string.IsNullOrWhiteSpace(diseases) ? null : diseases,
                    DoctorNotes = string.IsNullOrWhiteSpace(notes) ? null : notes,
                    LastVisitDate = lastVisitUtc,
                    NextVisitDate = nextVisitUtc
                });

                result.Inserted++;
            }

            _context.SaveChanges();
            return result;
        }

        // 🔹 Helpers
        private static DateTime? ToUtc(DateTime? date)
        {
            return date.HasValue
                ? DateTime.SpecifyKind(date.Value, DateTimeKind.Utc)
                : null;
        }

        private static PatientResponseDto MapToResponseDto(Patient p)
        {
            return new PatientResponseDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                TcKimlikNo = p.TcKimlikNo,
                Diseases = p.Diseases,
                LastVisitDate = p.LastVisitDate,
                NextVisitDate = p.NextVisitDate,
                DoctorNotes = p.DoctorNotes
            };
        }

        private static bool TryParseExcelDate(object value, out DateTime? resultUtc)
        {
            resultUtc = null;

            if (value is DateTime dt)
            {
                resultUtc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                return true;
            }

            if (value is double d)
            {
                var dt2 = DateTime.FromOADate(d);
                resultUtc = DateTime.SpecifyKind(dt2, DateTimeKind.Utc);
                return true;
            }

            var s = value?.ToString();
            if (string.IsNullOrWhiteSpace(s))
                return false;

            if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                resultUtc = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
                return true;
            }

            return false;
        }
    }
}