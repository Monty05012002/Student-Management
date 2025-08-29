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
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;

        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    CourseName = c.CourseName,
                    CourseCode = c.CourseCode
                })
                .ToListAsync();
        }

        public async Task<CourseDto> GetCourseByIdAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return null;

            return new CourseDto
            {
                Id = course.Id,
                CourseName = course.CourseName,
                CourseCode = course.CourseCode
            };
        }

        public async Task<CourseDto> CreateCourseAsync(CourseDto courseDto)
        {
            var course = new Course
            {
                CourseName = courseDto.CourseName,
                CourseCode = courseDto.CourseCode
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            courseDto.Id = course.Id;
            return courseDto;
        }

        public async Task<CourseDto> UpdateCourseAsync(int id, CourseDto courseDto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return null;

            course.CourseName = courseDto.CourseName;
            course.CourseCode = courseDto.CourseCode;

            _context.Courses.Update(course);
            await _context.SaveChangesAsync();

            return courseDto;
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
