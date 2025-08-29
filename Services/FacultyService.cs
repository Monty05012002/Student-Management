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
    public class FacultyService : IFacultyService
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public FacultyService(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<IEnumerable<FacultyDto>> GetAllFacultyAsync()
        {
            return await _context.Faculties
                .Include(s => s.User)
                .Select(s => new FacultyDto
                {
                    Id = s.Id,
                    FullName = s.User.FullName,
                    Email = s.User.Email
                })
                .ToListAsync();
        }

        public async Task<FacultyDto> GetFacultyByIdAsync(int id)
        {
            var faculty = await _context.Faculties
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (faculty == null) return null;

            return new FacultyDto
            {
                Id = faculty.Id,
                FullName = faculty.User.FullName,
                Email = faculty.User.Email
            };
        }

        public async Task<FacultyDto> CreateFacultyAsync(CreateFacultyDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Role = "Faculty"
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            var faculty = new Faculty { User = user };
            _context.Users.Add(user);
            _context.Faculties.Add(faculty);

            await _context.SaveChangesAsync();

            return new FacultyDto
            {
                Id = faculty.Id,
                FullName = user.FullName,
                Email = user.Email
            };
        }

        public async Task<FacultyDto> UpdateFacultyAsync(int id, UpdateFacultyDto dto)
        {
            var faculty = await _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
            if (faculty == null) return null;

            faculty.User.FullName = dto.FullName;
            await _context.SaveChangesAsync();

            return new FacultyDto
            {
                Id = faculty.Id,
                FullName = faculty.User.FullName,
                Email = faculty.User.Email
            };
        }

        public async Task<bool> DeleteFacultyAsync(int id)
        {
            var faculty = await _context.Faculties.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
            if (faculty == null) return false;

            _context.Users.Remove(faculty.User);
            _context.Faculties.Remove(faculty);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
