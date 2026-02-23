using System.ComponentModel.DataAnnotations;

namespace HastaTakip.Backend.DTOs.Patients
{
    public class CreatePatientDto
    {
        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        [Required]
        [StringLength(11, MinimumLength = 11)]
        public string TcKimlikNo { get; set; } = null!;

        public string? Diseases { get; set; }

        public DateTime? LastVisitDate { get; set; }

        public DateTime? NextVisitDate { get; set; }

        public string? DoctorNotes { get; set; }

    }
}
