using System.Net;
using Dapper;
public class HabitService(ApplicationDBContext dbContext) : IHabitService
{
    private readonly ApplicationDBContext _dbContext = dbContext;



    public async Task<Response<string>> AddAsync(Habit habit)
    {
        try
        { 
            var query = "insert into habits(name,frequency) values(@name,@fr)";
             using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query,new{name = habit.Name,fr = habit.Frequency});
            return result==0? new Response<string>(HttpStatusCode.InternalServerError, "Habit data not added!") :new Response<string>(HttpStatusCode.OK, "Habit was added successfully!");
        } 

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }




    public async Task<Response<string>> DeleteAsync(int habitId)
    {
        try
        {
              var query = "delete from habits where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = habitId});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Habit data not deleted!") :new Response<string>(HttpStatusCode.OK, "Habit data successfully deleted!");
        }


        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<Habit>> GetHabitsAsync()
    {
        var query = "select * from habits";
        using var context = _dbContext.Connection();
        var companies = await context.QueryAsync<Habit>(query);
        return companies.ToList();
    }

    public async Task<Response<Habit?>> GetHabitByIdAsync(int habitId)
    {
        try
        {
              var query = "select * from habits where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.QueryFirstOrDefaultAsync<Habit>(query,new{id = habitId});
            return result==null ?new Response<Habit?>(HttpStatusCode.InternalServerError, "Habit not found!"):new Response<Habit?>(HttpStatusCode.OK, "Habit found!", result);
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<Habit?>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(Habit habit)
    {
        try
        {
                        var query = "update habits set name = @name,frequency = @fr where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{name = habit.Name,fr = habit.Frequency,id = habit.Id});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Habit data not updated!") :new Response<string>(HttpStatusCode.OK, "Habit data successfully updated!");
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }




    public async Task<Response<string>> DeactivateHabitAsync(int habitId)
    {
        try
        {             
            var query = "update habits set is_active = false where id = @id";

            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = habitId});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Habit data not updated!"):new Response<string>(HttpStatusCode.OK, "Habit data successfully updated!");
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }



    public async Task<Response<string>> ActivateHabitAsync(int habitId)
    {
        try
        { 
                        var query = "update habits set is_active = true where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = habitId});
            return result==0   ?new Response<string>(HttpStatusCode.InternalServerError, "Habit data not updated!") :new Response<string>(HttpStatusCode.OK, "Habit data successfully updated!");
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }

    }
}