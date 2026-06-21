using Microsoft.EntityFrameworkCore;
using PAW.TaskApi.Context;
using PAW.TaskApi.Repository;
using Tsk = PAW.TaskApi.Models.Task;

var builder = WebApplication.CreateBuilder(args);

// DbContext con DI (lee el connection string del appsettings)
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorio con DI
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

var app = builder.Build();

// GET: Listar todas las tareas
app.MapGet("/tasks", async (ITaskRepository repo) =>
{
    return Results.Ok(await repo.ReadAsync());
});

// GET: Obtener por id
app.MapGet("/tasks/{id}", async (int id, ITaskRepository repo) =>
{
    var task = await repo.FindAsync(id);
    return task is not null
        ? Results.Ok(task)
        : Results.NotFound($"Tarea con id {id} no encontrada");
});

// POST: Crear
app.MapPost("/tasks", async (Tsk task, ITaskRepository repo) =>
{
    var result = await repo.CreateAsync(task);
    return result
        ? Results.Ok(task)
        : Results.StatusCode(500);
});

// PUT: Actualizar
app.MapPut("/tasks/{id}", async (int id, Tsk task, ITaskRepository repo) =>
{
    if (id != task.Id)
        return Results.BadRequest("El ID de la URL no coincide con el del cuerpo");

    var result = await repo.UpdateAsync(task);
    return result
        ? Results.Ok(task)
        : Results.NotFound($"Tarea con id {id} no encontrada");
});

// DELETE: Eliminar
app.MapDelete("/tasks/{id}", async (int id, ITaskRepository repo) =>
{
    var task = await repo.FindAsync(id);
    if (task is null)
        return Results.NotFound($"Tarea con id {id} no encontrada");

    var result = await repo.DeleteAsync(task);
    return result
        ? Results.Ok("Tarea eliminada correctamente")
        : Results.StatusCode(500);
});

app.Run();