using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Models.DTO;
using StudentManagement.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagement.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentAsync(int studentId)
        {
            return await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .Select(e => new EnrollmentDto
                {
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollmentDate = e.EnrollmentDate
                })
            .ToListAsync();
        }

        public async Task<EnrollmentDto> EnrollStudentAsync(EnrollmentDto enrollmentDto)
        {
            // Ensure course exists
            var courseExists = await _context.Courses.AnyAsync(c => c.Id == enrollmentDto.CourseId);
            if (!courseExists) return null;

            // Ensure student exists
            var studentExists = await _context.Students.AnyAsync(s => s.Id == enrollmentDto.StudentId);
            if (!studentExists) return null;

            // Prevent duplicate enrollments
            var alreadyEnrolled = await _context.Enrollments
                .AnyAsync(e => e.StudentId == enrollmentDto.StudentId && e.CourseId == enrollmentDto.CourseId);
            if (alreadyEnrolled) return null;

            var enrollment = new Enrollment
            {
                StudentId = enrollmentDto.StudentId,
                CourseId = enrollmentDto.CourseId,
                EnrollmentDate = enrollmentDto.EnrollmentDate
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollmentDto;
        }

        public async Task<bool> UnenrollStudentAsync(int studentId, int courseId)
        {
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);
            if (enrollment == null) return false;

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
