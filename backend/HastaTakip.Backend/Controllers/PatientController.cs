
/*using HastaTakip.Backend.Data;
using HastaTakip.Backend.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using System.Globalization;
using Microsoft.AspNetCore.Http;
namespace HastaTakip.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // genel koruma
    public class PatientController : ControllerBase
    {
        private readonly HastaTakipDbContext _context;

        public PatientController(HastaTakipDbContext context)
        {
            _context = context;
        }

        // 🔹 READ – Admin + Doctor
        [Authorize(Policy = "CanRead")]
        [HttpGet]
        public IActionResult GetAll()
        {
            var patients = _context.Patients.ToList();
            return Ok(patients);
        }

        // 🔹 READ by ID – Admin + Doctor
        [Authorize(Policy = "CanRead")]
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
                return NotFound();

            return Ok(patient);
        }

        // 🔹 CREATE – Admin + Doctor
       
        [Authorize(Policy = "CanWrite")]
        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            if (patient.LastVisitDate.HasValue)
                patient.LastVisitDate = DateTime.SpecifyKind(
                    patient.LastVisitDate.Value, DateTimeKind.Utc);

            if (patient.NextVisitDate.HasValue)
                patient.NextVisitDate = DateTime.SpecifyKind(
                    patient.NextVisitDate.Value, DateTimeKind.Utc);

            _context.Patients.Add(patient);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }


        // 🔹 UPDATE – Admin + Doctor
        
        [Authorize(Policy = "CanWrite")]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Patient updatedPatient)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
                return NotFound();

            patient.FirstName = updatedPatient.FirstName;
            patient.LastName = updatedPatient.LastName;
            patient.TcKimlikNo = updatedPatient.TcKimlikNo;
            patient.Diseases = updatedPatient.Diseases;

            if (updatedPatient.LastVisitDate.HasValue)
                patient.LastVisitDate = DateTime.SpecifyKind(
                    updatedPatient.LastVisitDate.Value, DateTimeKind.Utc);

            if (updatedPatient.NextVisitDate.HasValue)
                patient.NextVisitDate = DateTime.SpecifyKind(
                    updatedPatient.NextVisitDate.Value, DateTimeKind.Utc);

            patient.DoctorNotes = updatedPatient.DoctorNotes;

            _context.SaveChanges();

            return NoContent();
        }


        // 🔹 DELETE – SADECE Admin
        [Authorize(Policy = "CanDelete")]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var patient = _context.Patients.Find(id);

            if (patient == null)
                return NotFound();

            _context.Patients.Remove(patient);
            _context.SaveChanges();

            return NoContent();
        }

        // 🔹 EXCEL IMPORT – Admin + Doctor
        [Authorize(Policy = "CanWrite")]
        [HttpPost("import")]
        public IActionResult ImportExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Dosya bos.");

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Sadece .xlsx kabul edilir.");

            var errors = new List<string>();
            var inserted = 0;
            var skipped = 0;
            var totalRows = 0;

            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();

            var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
            if (lastRow < 2)
                return BadRequest("Excel bos veya sadece baslik var.");

            for (int row = 2; row <= lastRow; row++)
            {
                totalRows++;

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
                    skipped++;
                    errors.Add($"Satir {row}: Zorunlu alan eksik.");
                    continue;
                }

                if (tc.Length != 11 || !tc.All(char.IsDigit))
                {
                    skipped++;
                    errors.Add($"Satir {row}: TcKimlikNo gecersiz.");
                    continue;
                }

                if (!TryParseExcelDate(lastVisitRaw, out var lastVisitUtc) ||
                    !TryParseExcelDate(nextVisitRaw, out var nextVisitUtc))
                {
                    skipped++;
                    errors.Add($"Satir {row}: Tarih alani gecersiz.");
                    continue;
                }

                if (_context.Patients.Any(p => p.TcKimlikNo == tc))
                {
                    skipped++;
                    errors.Add($"Satir {row}: TcKimlikNo zaten var.");
                    continue;
                }

                _context.Patients.Add(new Patient
                {
                    FirstName = firstName,
                    LastName = lastName,
                    TcKimlikNo = tc,
                    Diseases = string.IsNullOrWhiteSpace(diseases) ? null : diseases,
                    LastVisitDate = lastVisitUtc,
                    NextVisitDate = nextVisitUtc,
                    DoctorNotes = string.IsNullOrWhiteSpace(notes) ? null : notes
                });

                inserted++;
            }

            _context.SaveChanges();

            return Ok(new
            {
                totalRows,
                inserted,
                skipped,
                errors
            });
        }

        private static bool TryParseExcelDate(object value, out DateTime resultUtc)
        {
            resultUtc = default;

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
}*/
/*using HastaTakip.Backend.Data;
using HastaTakip.Backend.Data.Entities;
using HastaTakip.Backend.DTOs.Patients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using System.Globalization;
using Microsoft.AspNetCore.Http;

namespace HastaTakip.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // genel koruma
    public class PatientController : ControllerBase
    {
        private readonly HastaTakipDbContext _context;

        public PatientController(HastaTakipDbContext context)
        {
            _context = context;
        }

        // =========================
        // 🔹 READ ALL – Admin + Doctor
        // =========================
        [Authorize(Policy = "CanRead")]
        [HttpGet]
        public IActionResult GetAll()
        {
            var patients = _context.Patients
                .Select(p => new PatientResponseDto
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    TcKimlikNo = p.TcKimlikNo,
                    Diseases = p.Diseases,
                    LastVisitDate = p.LastVisitDate,
                    NextVisitDate = p.NextVisitDate,
                    DoctorNotes = p.DoctorNotes
                })
                .ToList();

            return Ok(patients);
        }

        // =========================
        // 🔹 READ BY ID – Admin + Doctor
        // =========================
        [Authorize(Policy = "CanRead")]
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var patient = _context.Patients
                .Where(p => p.Id == id)
                .Select(p => new PatientResponseDto
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    TcKimlikNo = p.TcKimlikNo,
                    Diseases = p.Diseases,
                    LastVisitDate = p.LastVisitDate,
                    NextVisitDate = p.NextVisitDate,
                    DoctorNotes = p.DoctorNotes
                })
                .FirstOrDefault();

            if (patient == null)
                return NotFound();

            return Ok(patient);
        }

        // =========================
        // 🔹 CREATE – Admin + Doctor
        // =========================
        [Authorize(Policy = "CanWrite")]
        [HttpPost]
        public IActionResult Create(CreatePatientDto dto)
        {
            var patient = new Patient
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                TcKimlikNo = dto.TcKimlikNo,
                Diseases = dto.Diseases,
                DoctorNotes = dto.DoctorNotes,
                LastVisitDate = dto.LastVisitDate.HasValue
                    ? DateTime.SpecifyKind(dto.LastVisitDate.Value, DateTimeKind.Utc)
                    : null,
                NextVisitDate = dto.NextVisitDate.HasValue
                    ? DateTime.SpecifyKind(dto.NextVisitDate.Value, DateTimeKind.Utc)
                    : null
            };

            _context.Patients.Add(patient);
            _context.SaveChanges();

            return Ok(new PatientResponseDto
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                TcKimlikNo = patient.TcKimlikNo,
                Diseases = patient.Diseases,
                LastVisitDate = patient.LastVisitDate,
                NextVisitDate = patient.NextVisitDate,
                DoctorNotes = patient.DoctorNotes
            });
        }

        // =========================
        // 🔹 UPDATE – Admin + Doctor
        // =========================
        [Authorize(Policy = "CanWrite")]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdatePatientDto dto)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null)
                return NotFound();

            patient.FirstName = dto.FirstName;
            patient.LastName = dto.LastName;
            patient.Diseases = dto.Diseases;
            patient.DoctorNotes = dto.DoctorNotes;

            patient.LastVisitDate = dto.LastVisitDate.HasValue
                ? DateTime.SpecifyKind(dto.LastVisitDate.Value, DateTimeKind.Utc)
                : null;

            patient.NextVisitDate = dto.NextVisitDate.HasValue
                ? DateTime.SpecifyKind(dto.NextVisitDate.Value, DateTimeKind.Utc)
                : null;

            _context.SaveChanges();
            return NoContent();
        }

        // =========================
        // 🔹 DELETE – SADECE Admin
        // =========================
        [Authorize(Policy = "CanDelete")]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null)
                return NotFound();

            _context.Patients.Remove(patient);
            _context.SaveChanges();

            return NoContent();
        }

        // =========================
        // 🔹 EXCEL IMPORT – Admin + Doctor
        // =========================
        [Authorize(Policy = "CanWrite")]
        [HttpPost("import")]
        public IActionResult ImportExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Dosya bos.");

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Sadece .xlsx kabul edilir.");

            var errors = new List<string>();
            var inserted = 0;
            var skipped = 0;
            var totalRows = 0;

            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();

            var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
            if (lastRow < 2)
                return BadRequest("Excel bos veya sadece baslik var.");

            for (int row = 2; row <= lastRow; row++)
            {
                totalRows++;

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
                    skipped++;
                    errors.Add($"Satir {row}: Zorunlu alan eksik.");
                    continue;
                }

                if (tc.Length != 11 || !tc.All(char.IsDigit))
                {
                    skipped++;
                    errors.Add($"Satir {row}: TcKimlikNo gecersiz.");
                    continue;
                }

                if (_context.Patients.Any(p => p.TcKimlikNo == tc))
                {
                    skipped++;
                    errors.Add($"Satir {row}: TcKimlikNo zaten var.");
                    continue;
                }

                if (!TryParseExcelDate(lastVisitRaw, out var lastVisitUtc) ||
                    !TryParseExcelDate(nextVisitRaw, out var nextVisitUtc))
                {
                    skipped++;
                    errors.Add($"Satir {row}: Tarih alani gecersiz.");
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

                inserted++;
            }

            _context.SaveChanges();

            return Ok(new
            {
                totalRows,
                inserted,
                skipped,
                errors
            });
        }

        private static bool TryParseExcelDate(object value, out DateTime resultUtc)
        {
            resultUtc = default;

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

            if (DateTime.TryParse(value?.ToString(), CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var parsed))
            {
                resultUtc = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
                return true;
            }

            return false;
        }
    }
}
*/
using HastaTakip.Backend.DTOs.Patients;
using HastaTakip.Backend.Services.Patients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HastaTakip.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [Authorize(Policy = "CanRead")]
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_patientService.GetAll());
        }

        [Authorize(Policy = "CanRead")]
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var patient = _patientService.GetById(id);
            return patient == null ? NotFound() : Ok(patient);
        }

        [Authorize(Policy = "CanWrite")]
        [HttpPost]
        public IActionResult Create(CreatePatientDto dto)
        {
            var result = _patientService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [Authorize(Policy = "CanWrite")]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdatePatientDto dto)
        {
            _patientService.Update(id, dto);
            return NoContent();
        }

        [Authorize(Policy = "CanDelete")]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            _patientService.Delete(id);
            return NoContent();
        }
    }
}

