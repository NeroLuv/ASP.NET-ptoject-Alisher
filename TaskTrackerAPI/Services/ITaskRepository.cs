using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Services;

public interface ITaskRepository
{
    IEnumerable<BaseTask> GetAll();
    BaseTask? GetById(Guid id);
    void Add(BaseTask task);
}
