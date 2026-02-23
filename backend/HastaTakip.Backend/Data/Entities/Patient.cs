using System.ComponentModel.DataAnnotations.Schema;

namespace HastaTakip.Backend.Data.Entities
{
    public class Patient
    {
       

        public int Id { get; set; }

        // Hasta adi
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        // TC
        public string TcKimlikNo { get; set; } = null!; // 11 hane string

        // Hastaliklari (simdilik tek alan)
        public string? Diseases { get; set; } // "Diyabet; Hipertansiyon" gibi

        // Kontrol tarihleri
        public DateTime? LastVisitDate { get; set; }     // Kontrole gelis tarihi
        public DateTime? NextVisitDate { get; set; }     // Sonraki kontrol tarihi

        [Column(TypeName = "text")]
        // Doktor notlari
        public string? DoctorNotes { get; set; }         // Uzun metin
    }
}

