using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagement.Models.DTO;

namespace StudentManagement.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentAsync(int studentId);
        Task<EnrollmentDto> EnrollStudentAsync(EnrollmentDto enrollmentDto);
        Task<bool> UnenrollStudentAsync(int studentId, int courseId);
    }
}
