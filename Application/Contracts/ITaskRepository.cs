// Removed 'using Core;' and 'using System.Threading.Tasks;' to avoid all ambiguity.
using System.Collections.Generic;

namespace Application.Contracts;

public interface ITaskRepository
{
    System.Threading.Tasks.Task<IEnumerable<Core.Task>> GetAllAsync();
    System.Threading.Tasks.Task<Core.Task?> GetByIdAsync(int id);
    System.Threading.Tasks.Task AddAsync(Core.Task task);
    System.Threading.Tasks.Task UpdateAsync(Core.Task task);
    System.Threading.Tasks.Task DeleteAsync(int id);
}
