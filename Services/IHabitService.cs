
public interface IHabitService
{
    Task<List<Habit>> GetHabitsAsync();
    
    Task<Response<Habit?>> GetHabitByIdAsync(int habitId);
    Task<Response<string>> AddAsync(Habit habit);
    Task<Response<string>> UpdateAsync(Habit habit);
    Task<Response<string>> DeleteAsync(int habitId);
    Task<Response<string>> ActivateHabitAsync(int habitId);


    Task<Response<string>> DeactivateHabitAsync(int habitId);
}