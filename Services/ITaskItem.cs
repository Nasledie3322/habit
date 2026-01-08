



public interface ITaskItemService
{
    Task<List<TaskItem>> GetTaskItemsAsync();
    Task<Response<TaskItem?>> GetTaskItemByIdAsync(int taskItemId);
    Task<Response<string>> AddAsync(TaskItem taskItem);

    Task<Response<string>> UpdateAsync(TaskItem taskItem);
    Task<Response<string>> DeleteAsync(int taskItemId);
    Task<Response<string>> NotCompleteHabitLogAsync(int taskItemId);
    
    Task<Response<string>> CompleteHabitLogAsync(int taskItemId);
}