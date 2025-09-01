using TaskManagement.Core.DTOs;
using TaskManagement.Core.DTOs.User;
using TaskManagement.Core.Interfaces;
using TaskManagementAPI.Middleware;

namespace TaskManagementAPI.Endpoints
{
    public static class UserEndpoints
    {
        public static void MapUserEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/users")
                .WithTags("Users")
                .WithOpenApi();

            group.MapGet("/", GetAllUsers)
                .WithName("GetAllUsers")
                .WithSummary("Get all users")
                .Produces<IEnumerable<UserDto>>(200);

            group.MapGet("/{id:int}", GetUserById)
                .WithName("GetUserById")
                .WithSummary("Get user by ID")
                .Produces<UserDto>(200)
                .Produces<ErrorResponse>(404);

            group.MapGet("/{id:int}/tasks", GetUserWithTasks)
                .WithName("GetUserWithTasks")
                .WithSummary("Get user with their tasks")
                .Produces<UserWithTasksDto>(200)
                .Produces<ErrorResponse>(404);

            group.MapGet("/email/{email}", GetUserByEmail)
                .WithName("GetUserByEmail")
                .WithSummary("Get user by email")
                .Produces<UserDto>(200)
                .Produces<ErrorResponse>(404);

            group.MapPost("/", CreateUser)
                .WithName("CreateUser")
                .WithSummary("Create new user")
                .Accepts<CreateUserDto>("application/json")
                .Produces<UserDto>(201)
                .Produces<ErrorResponse>(400);

            group.MapPut("/{id:int}", UpdateUser)
                .WithName("UpdateUser")
                .WithSummary("Update existing user")
                .Accepts<UpdateUserDto>("application/json")
                .Produces<UserDto>(200)
                .Produces<ErrorResponse>(400)
                .Produces<ErrorResponse>(404);

            group.MapDelete("/{id:int}", DeleteUser)
                .WithName("DeleteUser")
                .WithSummary("Delete user")
                .Produces(204)
                .Produces<ErrorResponse>(404);
        }
        private static async Task<IResult> GetAllUsers(IUserService userService)
        {
            var users = await userService.GetAllUsersAsync();
            return Results.Ok(users);
        }

        private static async Task<IResult> GetUserById(int id, IUserService userService)
        {
            var user = await userService.GetUserByIdAsync(id);
            return Results.Ok(user);
        }

        private static async Task<IResult> GetUserWithTasks(int id, IUserService userService)
        {
            var user = await userService.GetUserWithTasksAsync(id);
            return Results.Ok(user);
        }

        private static async Task<IResult> GetUserByEmail(string email, IUserService userService)
        {
            var user = await userService.GetUserByEmailAsync(email);
            return Results.Ok(user);
        }

        private static async Task<IResult> CreateUser(CreateUserDto dto, IUserService userService)
        {
            var user = await userService.CreateUserAsync(dto);
            return Results.Created($"/api/users/{user.Id}", user);
        }

        private static async Task<IResult> UpdateUser(int id, UpdateUserDto dto, IUserService userService)
        {
            var user = await userService.UpdateUserAsync(id, dto);
            return Results.Ok(user);
        }

        private static async Task<IResult> DeleteUser(int id, IUserService userService)
        {
            await userService.DeleteUserAsync(id);
            return Results.NoContent();
        }
    }
}