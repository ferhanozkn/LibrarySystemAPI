using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.StudentDtos;
using LibraryAPI.Application.Repositories.StudentRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Repositories.BookRepos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : Controller
    {
        private readonly IWriteStudentRepo writeStudentRepo;
        private readonly IReadStudentRepo readStudentRepo;
        private readonly IMapper mapper;

        public StudentController(IWriteStudentRepo writeStudentRepo, IReadStudentRepo readStudentRepo, IMapper mapper)
        {
            this.writeStudentRepo = writeStudentRepo;
            this.readStudentRepo = readStudentRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllStudents")]
        public async Task<List<Student>> GetAll()
        {
            return await readStudentRepo.Table.Include(a => a.BorrowRecords).ToListAsync();
        }

        [HttpGet("GetStudentById")]
        public async Task<ActionResult<Student>> GetStudentById(Guid id)
        {
            var book = await readStudentRepo.Table.Where(a => a.Id == id).FirstOrDefaultAsync();

            if (book == null)
                return NotFound(new { message = "Student not found" });
            return Ok(book);
        }

        [HttpPost("AddStudent")]
        public async Task<ActionResult<StudentDto>> AddStudent([FromBody] CreateStudentDto model)
        {
            var entity = mapper.Map<Student>(model);
            await writeStudentRepo.AddAsync(entity);

            var createdDto = await readStudentRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<StudentDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetStudentById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("UpdateStudent/{id:guid}")]
        public async Task<ActionResult<StudentDto>> UpdateStudent(Guid id, [FromBody] UpdateStudentDto model)
        {
            var existingStudent = await readStudentRepo.GetByIdAsync(id);
            if (existingStudent == null)
                return NotFound(new { Message = "Student not found" });
            mapper.Map(model, existingStudent);
            await writeStudentRepo.UpdateAsync(existingStudent);
            var updatedDto = mapper.Map<StudentDto>(existingStudent);
            return Ok(new { message = "Student updated successfully", data = updatedDto });
        }

        [HttpDelete("DeleteStudent")]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            var deleteStudent = await readStudentRepo.GetByIdAsync(id);

            if (deleteStudent != null)
            {
                var removed = writeStudentRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete Student" });
                else
                    return Ok(new { message = "Student deleted successfully" });
            }
            return BadRequest();
        }
    }
}
