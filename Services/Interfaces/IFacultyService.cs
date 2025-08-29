using StudentManagement.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagement.Services.Interfaces
{
    public interface IFacultyService
    {
        Task<IEnumerable<FacultyDto>> GetAllFacultyAsync();
        Task<FacultyDto> GetFacultyByIdAsync(int id);
        Task<FacultyDto> CreateFacultyAsync(CreateFacultyDto dto);
        Task<FacultyDto> UpdateFacultyAsync(int id, UpdateFacultyDto dto);
        Task<bool> DeleteFacultyAsync(int id);
    }
}
