using TaskManagement.Core.DTOs;
using TaskManagement.Core.Interfaces;
using TaskManagementAPI.Middleware;

namespace TaskManagementAPI.Endpoints
{
    public static class CategoryEndpoints
    {
        public static void MapCategoryEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/categories")
                .WithTags("Categories")
                .WithOpenApi();

            group.MapGet("/", GetAllCategories)
                .WithName("GetAllCategories")
                .WithSummary("Get all categories")
                .Produces<IEnumerable<CategoryDto>>(200);

            group.MapGet("/{id:int}", GetCategoryById)
                .WithName("GetCategoryById")
                .WithSummary("Get category by ID")
                .Produces<CategoryDto>(200)
                .Produces<ErrorResponse>(404);

            group.MapPost("/", CreateCategory)
                .WithName("CreateCategory")
                .WithSummary("Create new category")
                .Accepts<CreateCategoryDto>("application/json")
                .Produces<CategoryDto>(201)
                .Produces<ErrorResponse>(400);

            group.MapPut("/{id:int}", UpdateCategory)
                .WithName("UpdateCategory")
                .WithSummary("Update existing category")
                .Accepts<UpdateCategoryDto>("application/json")
                .Produces<CategoryDto>(200)
                .Produces<ErrorResponse>(400)
                .Produces<ErrorResponse>(404);

            group.MapDelete("/{id:int}", DeleteCategory)
                .WithName("DeleteCategory")
                .WithSummary("Delete category")
                .Produces(204)
                .Produces<ErrorResponse>(404);
        }

        private static async Task<IResult> GetAllCategories(ICategoryService categoryService)
        {
            var categories = await categoryService.GetAllCategoriesAsync();
            return Results.Ok(categories);
        }

        private static async Task<IResult> GetCategoryById(int id, ICategoryService categoryService)
        {
            var category = await categoryService.GetCategoryByIdAsync(id);
            return Results.Ok(category);
        }

        private static async Task<IResult> CreateCategory(CreateCategoryDto dto, ICategoryService categoryService)
        {
            var category = await categoryService.CreateCategoryAsync(dto);
            return Results.Created($"/api/categories/{category.Id}", category);
        }

        private static async Task<IResult> UpdateCategory(int id, UpdateCategoryDto dto, ICategoryService categoryService)
        {
            var category = await categoryService.UpdateCategoryAsync(id, dto);
            return Results.Ok(category);
        }

        private static async Task<IResult> DeleteCategory(int id, ICategoryService categoryService)
        {
            await categoryService.DeleteCategoryAsync(id);
            return Results.NoContent();
        }
    }
}
