namespace HastaTakip.Backend.DTOs.Patients
{
    public class ImportResultDto
    {
        public int TotalRows { get; set; }
        public int Inserted { get; set; }
        public int Skipped { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
