public interface IHabitLogService
{
    Task<List<HabitLog>> GetHabitLogsAsync();

    Task<Response<HabitLog?>> GetHabitLogByIdAsync(int habitLogId);
    Task<Response<string>> AddAsync(HabitLog habitLog);
    Task<Response<string>> UpdateAsync(HabitLog habitLog);
    Task<Response<string>> DeleteAsync(int habitLogId);
    Task<Response<string>> CompleteHabitLogAsync(int habitLogId);
    Task<Response<string>> NotCompleteHabitLogAsync(int habitLogId);
}