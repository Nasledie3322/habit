using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("/lesson2/habit_logs/")]
public class HabitLogsController(IHabitLogService habitLogService) : ControllerBase
{
    private readonly IHabitLogService _habitLogService = habitLogService;

    [HttpGet]
    public async Task<List<HabitLog>> GetHabitLogsAsync()
    {
        return await _habitLogService.GetHabitLogsAsync();
    }

    [HttpGet("{habitLogId}")]
    public async Task<Response<HabitLog?>> GetHabitLogByIdAsync(int habitLogId)
    {
        return await _habitLogService.GetHabitLogByIdAsync(habitLogId);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(HabitLog habitLog)
    {
        return await _habitLogService.AddAsync(habitLog);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(HabitLog habitLog)
    {
        return await _habitLogService.UpdateAsync(habitLog);
    }

    [HttpPut("{habitLogId}")]
    public async Task<Response<string>> CompleteHabitLogAsync(int habitLogId)
    {
        return await _habitLogService.CompleteHabitLogAsync(habitLogId);
    }

    [HttpDelete("{habitLogId}")]
    public async Task<Response<string>> DeleteAsync(int habitLogId)
    {
        return await _habitLogService.DeleteAsync(habitLogId);
    }
}