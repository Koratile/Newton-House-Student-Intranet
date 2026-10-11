#nullable disable
using NewtonHouse.Core.Dtos.SignedForm;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface ISignedFormService
{
    Task<IEnumerable<SignedFormDto>> GetAllAsync();
    Task<SignedFormDto> GetByIdAsync(int id);
    Task<IEnumerable<SignedFormDto>> GetByStudentAsync(int studentId);
    Task<IEnumerable<SignedFormDto>> GetByParentAsync(int parentId);
    Task<SignedFormDto> CreateAsync(CreateSignedFormDto dto);
    Task<bool> DeleteAsync(int id);
}