using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;

namespace TaskManagement.Core.Interfaces
{
    public interface ITaskService
    {
        Task<TaskDto> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskDto>> GetAllTasksAsync();
        Task<IEnumerable<TaskDto>> GetTasksByUserIdAsync(int userId);
        Task<IEnumerable<TaskDto>> GetTasksByStatusAsync(Core.Enums.TaskStatus status);
        Task<TaskDto> CreateTaskAsync(CreateTaskDto dto);
        Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskDto dto);
        Task DeleteTaskAsync(int id);
        Task<TaskDto> MarkTaskAsCompletedAsync(int id);
        Task<IEnumerable<TaskDto>> GetOverdueTasksAsync();
    }
}
