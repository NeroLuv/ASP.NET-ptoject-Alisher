namespace TaskTrackerAPI.Models;

public delegate void TaskCompletedHandler(BaseTask task);

public abstract class BaseTask
{
    public Guid Id { get; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; }
    public bool IsCompleted { get; private set; }

    public event TaskCompletedHandler? OnTaskCompleted;

    protected BaseTask()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    protected BaseTask(Guid id, DateTime createdAt)
    {
        Id = id;
        CreatedAt = createdAt;
    }

    public void CompleteTask()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            OnTaskCompleted?.Invoke(this);
        }
    }
}
