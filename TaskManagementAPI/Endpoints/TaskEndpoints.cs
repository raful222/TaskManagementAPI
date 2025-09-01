using TaskManagement.Core.DTOs;
using TaskManagement.Core.Interfaces;
using TaskManagementAPI.Middleware;

namespace TaskManagementAPI.Endpoints
{
    public static class TaskEndpoints
    {
        public static void MapTaskEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/tasks")
                .WithTags("Tasks")
                .WithOpenApi();

            // Get all tasks
            group.MapGet("/", GetAllTasks)
                .WithName("GetAllTasks")
                .WithSummary("Get all tasks")
                .Produces<IEnumerable<TaskDto>>(200);

            // Get task by ID
            group.MapGet("/{id:int}", GetTaskById)
                .WithName("GetTaskById")
                .WithSummary("Get task by ID")
                .Produces<TaskDto>(200)
                .Produces<ErrorResponse>(404);

            // Get tasks by user ID
            group.MapGet("/user/{userId:int}", GetTasksByUserId)
                .WithName("GetTasksByUserId")
                .WithSummary("Get tasks by user ID")
                .Produces<IEnumerable<TaskDto>>(200);

            // Get tasks by status
            group.MapGet("/status/{status}", GetTasksByStatus)
                .WithName("GetTasksByStatus")
                .WithSummary("Get tasks by status")
                .Produces<IEnumerable<TaskDto>>(200);

            // Get overdue tasks
            group.MapGet("/overdue", GetOverdueTasks)
                .WithName("GetOverdueTasks")
                .WithSummary("Get overdue tasks")
                .Produces<IEnumerable<TaskDto>>(200);

            // Create task
            group.MapPost("/", CreateTask)
                .WithName("CreateTask")
                .WithSummary("Create new task")
                .Accepts<CreateTaskDto>("application/json")
                .Produces<TaskDto>(201)
                .Produces<ErrorResponse>(400);

            // Update task
            group.MapPut("/{id:int}", UpdateTask)
                .WithName("UpdateTask")
                .WithSummary("Update existing task")
                .Accepts<UpdateTaskDto>("application/json")
                .Produces<TaskDto>(200)
                .Produces<ErrorResponse>(400)
                .Produces<ErrorResponse>(404);

            // Mark task as completed
            group.MapPatch("/{id:int}/complete", MarkTaskAsCompleted)
                .WithName("MarkTaskAsCompleted")
                .WithSummary("Mark task as completed")
                .Produces<TaskDto>(200)
                .Produces<ErrorResponse>(404);

            // Delete task
            group.MapDelete("/{id:int}", DeleteTask)
                .WithName("DeleteTask")
                .WithSummary("Delete task")
                .Produces(204)
                .Produces<ErrorResponse>(404);
        }

        private static async Task<IResult> GetAllTasks(ITaskService taskService)
        {
            var tasks = await taskService.GetAllTasksAsync();
            return Results.Ok(tasks);
        }

        private static async Task<IResult> GetTaskById(int id, ITaskService taskService)
        {
            var task = await taskService.GetTaskByIdAsync(id);
            return Results.Ok(task);
        }

        private static async Task<IResult> GetTasksByUserId(int userId, ITaskService taskService)
        {
            var tasks = await taskService.GetTasksByUserIdAsync(userId);
            return Results.Ok(tasks);
        }

        private static async Task<IResult> GetTasksByStatus(string status, ITaskService taskService)
        {
            if (!Enum.TryParse<TaskManagement.Core.Enums.TaskStatus>(status, true, out var taskStatus))
                throw new ArgumentException($"Invalid status: {status}");

            var tasks = await taskService.GetTasksByStatusAsync(taskStatus);
            return Results.Ok(tasks);
        }

        private static async Task<IResult> GetOverdueTasks(ITaskService taskService)
        {
            var tasks = await taskService.GetOverdueTasksAsync();
            return Results.Ok(tasks);
        }

        private static async Task<IResult> CreateTask(CreateTaskDto dto, ITaskService taskService)
        {
            var task = await taskService.CreateTaskAsync(dto);
            return Results.Created($"/api/tasks/{task.Id}", task);
        }

        private static async Task<IResult> UpdateTask(int id, UpdateTaskDto dto, ITaskService taskService)
        {
            var task = await taskService.UpdateTaskAsync(id, dto);
            return Results.Ok(task);
        }

        private static async Task<IResult> MarkTaskAsCompleted(int id, ITaskService taskService)
        {
            var task = await taskService.MarkTaskAsCompletedAsync(id);
            return Results.Ok(task);
        }

        private static async Task<IResult> DeleteTask(int id, ITaskService taskService)
        {
            await taskService.DeleteTaskAsync(id);
            return Results.NoContent();
        }
    }
}
