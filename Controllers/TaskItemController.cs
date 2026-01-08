using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("/lesson2/task_items/")]


public class TaskItemsController(ITaskItemService taskItemService) : ControllerBase
{
    private readonly ITaskItemService _taskItemService = taskItemService;
    
    [HttpGet]
    public async Task<List<TaskItem>> GetTaskItemsAsync()
    {
        return await _taskItemService.GetTaskItemsAsync();
    }


    [HttpGet("{taskItemId}")]
    public async Task<Response<TaskItem?>> GetTaskItemByIdAsync(int taskItemId)
    {
        return await _taskItemService.GetTaskItemByIdAsync(taskItemId);
    }


    [HttpPost]
    public async Task<Response<string>> AddAsync(TaskItem taskItem)
    {
        return await _taskItemService.AddAsync(taskItem);
    }


    [HttpPut]
    public async Task<Response<string>> UpdateAsync(TaskItem taskItem)
    {
        return await _taskItemService.UpdateAsync(taskItem);
    }


    [HttpDelete("{taskItemId}")]
    public async Task<Response<string>> DeleteAsync(int taskItemId)
    {
        return await _taskItemService.DeleteAsync(taskItemId);


    }
}