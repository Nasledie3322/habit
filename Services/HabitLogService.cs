using System.Net;
using Dapper;


public class HabitLogService(ApplicationDBContext dbContext) : IHabitLogService
{
    
    private readonly ApplicationDBContext _dbContext = dbContext;

    public async Task<Response<string>> AddAsync(HabitLog habitLog)
    {
        try
        {
             var query = "insert into habit_logs(habit_id,date) values(@id,@date)";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query,new{id = habitLog.HabitId,date = habitLog.Date});
            return result==0  ?new Response<string>(HttpStatusCode.InternalServerError, "Habit Log data not added!"):new Response<string>(HttpStatusCode.OK, "Habit Log was added successfully!");
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int habitLogId)
    {
        try
        {
           var query = "delete from habit_logs where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = habitLogId});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Habit Log data not deleted!"):new Response<string>(HttpStatusCode.OK, "Habit Log data successfully deleted!");
        }
        
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<HabitLog>> GetHabitLogsAsync()
    {
                var query = "select * from habit_logs";
        using var context = _dbContext.Connection();
        var companies = await context.QueryAsync<HabitLog>(query);
        return companies.ToList();
    }

    public async Task<Response<HabitLog?>> GetHabitLogByIdAsync(int habitLogId)
    {
        try
        {
              var query = "select * from habit_logs where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.QueryFirstOrDefaultAsync<HabitLog>(query,new{id = habitLogId});
            return result==null ?new Response<HabitLog?>(HttpStatusCode.InternalServerError, "Habit Log not found!") :new Response<HabitLog?>(HttpStatusCode.OK, "Habit Log found!", result);
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<HabitLog?>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }


    public async Task<Response<string>> UpdateAsync(HabitLog habitLog)
    {
        try
        { 
          var query = "update habit_logs set habit_id = @Hid,date = @date where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{Hid = habitLog.HabitId,date = habitLog.Date,id = habitLog.Id});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Habit Log data not updated!") :new Response<string>(HttpStatusCode.OK, "Habit Log data successfully updated!");
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }


    public async Task<Response<string>> CompleteHabitLogAsync(int habitLogId)
    {
        try
        { 
             var query = "update habit_logs set is_completed = true where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = habitLogId});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Habit Log data not updated!") :new Response<string>(HttpStatusCode.OK, "Habit Log data successfully updated!");
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }



    public async Task<Response<string>> NotCompleteHabitLogAsync(int habitLogId)
    {
        try
        { 
         var query = "update habit_logs set is_completed = false where id = @id";

            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = habitLogId});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Habit Log data not updated!"):new Response<string>(HttpStatusCode.OK, "Habit Log data successfully updated!");
        }



        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}