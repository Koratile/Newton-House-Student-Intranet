#nullable disable
using NewtonHouse.Core.Dtos.TeacherComment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface ITeacherCommentService
{
    Task<IEnumerable<TeacherCommentDto>> GetByStudentAsync(int studentId);
    Task<TeacherCommentDto> GetByIdAsync(int id);
    Task<TeacherCommentDto> CreateAsync(CreateTeacherCommentDto dto);
    Task<bool> UpdateAsync(UpdateTeacherCommentDto dto);
    Task<bool> DeleteAsync(int id);
}