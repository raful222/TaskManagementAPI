using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Infrastructure.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public TaskService(
            ITaskRepository taskRepository,
            ICategoryRepository categoryRepository,
            IUserRepository userRepository,
            IMapper mapper)
        {
            _taskRepository = taskRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<TaskDto> GetTaskByIdAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new KeyNotFoundException($"Task with ID {id} not found");

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<IEnumerable<TaskDto>> GetTasksByUserIdAsync(int userId)
        {
            var tasks = await _taskRepository.GetTasksByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<IEnumerable<TaskDto>> GetTasksByStatusAsync(Core.Enums.TaskStatus status)
        {
            var tasks = await _taskRepository.GetTasksByStatusAsync(status);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Task title is required");

            // Check if category exists
            var categoryExists = await _categoryRepository.ExistsAsync(dto.CategoryId);
            if (!categoryExists)
                throw new ArgumentException($"Category with ID {dto.CategoryId} does not exist");

            // Check if user exists
            var userExists = await _userRepository.ExistsAsync(dto.UserId);
            if (!userExists)
                throw new ArgumentException($"User with ID {dto.UserId} does not exist");

            var task = _mapper.Map<TaskItem>(dto);
            task.Status = Core.Enums.TaskStatus.Todo;
            task.IsCompleted = false;

            var createdTask = await _taskRepository.AddAsync(task);
            return await GetTaskByIdAsync(createdTask.Id);
        }

        public async Task<TaskDto> UpdateTaskAsync(int id, UpdateTaskDto dto)
        {
            var existingTask = await _taskRepository.GetByIdAsync(id);
            if (existingTask == null)
                throw new KeyNotFoundException($"Task with ID {id} not found");

            // Validation
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Task title is required");

            // Check if category exists
            var categoryExists = await _categoryRepository.ExistsAsync(dto.CategoryId);
            if (!categoryExists)
                throw new ArgumentException($"Category with ID {dto.CategoryId} does not exist");

            _mapper.Map(dto, existingTask);

            // Business logic: If marked as completed, update IsCompleted
            if (existingTask.Status == Core.Enums.TaskStatus.Done)
                existingTask.IsCompleted = true;

            await _taskRepository.UpdateAsync(existingTask);
            return await GetTaskByIdAsync(id);
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new KeyNotFoundException($"Task with ID {id} not found");

            await _taskRepository.DeleteAsync(id);
        }

        public async Task<TaskDto> MarkTaskAsCompletedAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                throw new KeyNotFoundException($"Task with ID {id} not found");

            task.Status = Core.Enums.TaskStatus.Done;
            task.IsCompleted = true;

            await _taskRepository.UpdateAsync(task);
            return await GetTaskByIdAsync(id);
        }

        public async Task<IEnumerable<TaskDto>> GetOverdueTasksAsync()
        {
            var tasks = await _taskRepository.GetOverdueTasksAsync();
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }
    }
}
