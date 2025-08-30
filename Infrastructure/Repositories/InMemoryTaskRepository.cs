using Application.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private static readonly List<Core.Task> _tasks = new();
    private static int _nextId = 1;

    public System.Threading.Tasks.Task AddAsync(Core.Task task)
    {
        task.Id = _nextId++;
        _tasks.Add(task);
        return System.Threading.Tasks.Task.CompletedTask;
    }

    public System.Threading.Tasks.Task DeleteAsync(int id)
    {
        var taskToRemove = _tasks.FirstOrDefault(t => t.Id == id);
        if (taskToRemove != null)
        {
            _tasks.Remove(taskToRemove);
        }
        return System.Threading.Tasks.Task.CompletedTask;
    }

    public System.Threading.Tasks.Task<IEnumerable<Core.Task>> GetAllAsync()
    {
        return System.Threading.Tasks.Task.FromResult(_tasks.AsEnumerable());
    }

    public System.Threading.Tasks.Task<Core.Task?> GetByIdAsync(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        return System.Threading.Tasks.Task.FromResult(task);
    }

    public System.Threading.Tasks.Task UpdateAsync(Core.Task task)
    {
        var existingTask = _tasks.FirstOrDefault(t => t.Id == task.Id);
        if (existingTask != null)
        {
            existingTask.Title = task.Title;
            existingTask.IsCompleted = task.IsCompleted;
        }
        return System.Threading.Tasks.Task.CompletedTask;
    }
}