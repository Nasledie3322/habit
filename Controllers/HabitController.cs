using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("/lesson2/habits/")]
public class HabitsController(IHabitService habitService) : ControllerBase
{
    private readonly IHabitService _habitService = habitService;

    [HttpGet]
    public async Task<List<Habit>> GetHabitsAsync()
    {
        return await _habitService.GetHabitsAsync();
    }

    [HttpGet("{habitId}")]
    public async Task<Response<Habit?>> GetHabitByIdAsync(int habitId)
    {
        return await _habitService.GetHabitByIdAsync(habitId);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(Habit habit)
    {
        return await _habitService.AddAsync(habit);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(Habit habit)
    {
        return await _habitService.UpdateAsync(habit);
    }

    [HttpPut("{habitId}")]
    public async Task<Response<string>> DeactivateHabitAsync(int habitId)
    {
        return await _habitService.DeactivateHabitAsync(habitId);
    }

    [HttpDelete("{habitId}")]
    public async Task<Response<string>> DeleteAsync(int habitId)
    {
        return await _habitService.DeleteAsync(habitId);
    }
}