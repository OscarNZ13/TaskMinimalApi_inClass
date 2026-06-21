using PAW.TaskApi.Context;
using Tsk = PAW.TaskApi.Models.Task;

namespace PAW.TaskApi.Repository;

public interface ITaskRepository
{
    Task<bool> UpsertAsync(Tsk entity, bool isUpdating);
    Task<bool> CreateAsync(Tsk entity);
    Task<bool> DeleteAsync(Tsk entity);
    Task<IEnumerable<Tsk>> ReadAsync();
    Task<Tsk?> FindAsync(int id);
    Task<bool> UpdateAsync(Tsk entity);
    Task<bool> UpdateManyAsync(IEnumerable<Tsk> entities);
    Task<bool> ExistsAsync(Tsk entity);
}

public class TaskRepository(ProductDbContext context) : RepositoryBase<Tsk>(context), ITaskRepository
{
}