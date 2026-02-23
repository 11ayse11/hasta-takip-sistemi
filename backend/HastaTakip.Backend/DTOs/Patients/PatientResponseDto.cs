namespace HastaTakip.Backend.DTOs.Patients
{
    public class PatientResponseDto
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string TcKimlikNo { get; set; } = null!;

        public string? Diseases { get; set; }

        public DateTime? LastVisitDate { get; set; }

        public DateTime? NextVisitDate { get; set; }

        public string? DoctorNotes { get; set; }
    }
}
   