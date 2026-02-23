using HastaTakip.Backend.DTOs.Patients;
namespace HastaTakip.Backend.Services.Patients
{
    public interface IPatientService
    {
        List<PatientResponseDto> GetAll();
        PatientResponseDto? GetById(int id);
        PatientResponseDto Create(CreatePatientDto dto);
        void Update(int id, UpdatePatientDto dto);
        void Delete(int id);
    }
}
