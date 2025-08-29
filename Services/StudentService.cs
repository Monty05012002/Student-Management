using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Models;
using StudentManagement.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagement.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            return await _context.Students
                .Include(s => s.User)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.User.FullName,
                    Email = s.User.Email
                })
                .ToListAsync();
        }

        public async Task<StudentDto> GetStudentByIdAsync(int id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return null;

            return new StudentDto
            {
                Id = student.Id,
                FullName = student.User.FullName,
                Email = student.User.Email
            };
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Role = "Student"
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            var student = new Student { User = user };
            _context.Users.Add(user);
            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            return new StudentDto
            {
                Id = student.Id,
                FullName = user.FullName,
                Email = user.Email
            };
        }

        public async Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            var student = await _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return null;

            student.User.FullName = dto.FullName;
            await _context.SaveChangesAsync();

            return new StudentDto
            {
                Id = student.Id,
                FullName = student.User.FullName,
                Email = student.User.Email
            };
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return false;

            _context.Users.Remove(student.User);
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
