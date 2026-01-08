using System.Net;
using Dapper;


public class TaskItemService(ApplicationDBContext dbContext) : ITaskItemService
{
    private readonly ApplicationDBContext _dbContext = dbContext;

    public async Task<Response<string>> AddAsync(TaskItem taskItem)
    {
        try
        {
 var query = "insert into task_items(title,description) values(@title,@des)";

            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query,new{title = taskItem.Title,des = taskItem.Description});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Task Item data not added!"):new Response<string>(HttpStatusCode.OK, "Task Item was added successfully!");
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");

        }
    }

    public async Task<Response<string>> DeleteAsync(int taskItemId)
    {
        try
        {  var query = "delete from task_items where id = @id";

            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = taskItemId});
            return result==0  ?new Response<string>(HttpStatusCode.InternalServerError, "Task Item data not deleted!"):new Response<string>(HttpStatusCode.OK, "Task Item data successfully deleted!");
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");

        }
    }

    public async Task<List<TaskItem>> GetTaskItemsAsync()
    {
    var query = "select * from task_items";

        using var context = _dbContext.Connection();
        var taskItems = await context.QueryAsync<TaskItem>(query);
        return taskItems.ToList();
    }

    public async Task<Response<TaskItem?>> GetTaskItemByIdAsync(int taskItemId)
    {
        try
        {
         var query = "select * from task_items where id = @id";

            using var context = _dbContext.Connection();
            var result = await context.QueryFirstOrDefaultAsync<TaskItem>(query,new{id = taskItemId});
            return result==null  ?new Response<TaskItem?>(HttpStatusCode.InternalServerError, "Task Item not found!") :new Response<TaskItem?>(HttpStatusCode.OK, "Task Item found!", result);
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<TaskItem?>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(TaskItem taskItem)
    {
        try
        {
              var query = "update task_items set title = @name,description = @des where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{name = taskItem.Title,fr = taskItem.Description,id = taskItem.Id});
            return result==0
                ?new Response<string>(HttpStatusCode.InternalServerError, "Task Item data not updated!")
                :new Response<string>(HttpStatusCode.OK, "Task Item data successfully updated!");
        }


        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");

        }
    }
     public async Task<Response<string>> CompleteHabitLogAsync(int taskItemId)
    {
        try
        { 
             var query = "update habit_logs set is_completed = true where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = taskItemId});
            return result==0?new Response<string>(HttpStatusCode.InternalServerError, "Habit Log data not updated!"):new Response<string>(HttpStatusCode.OK, "Habit Log data successfully updated!");
        }
        
        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }




    public async Task<Response<string>> NotCompleteHabitLogAsync(int taskItemId)
    {
        try
        { 
            var query = "update habit_logs set is_completed = false where id = @id";
            using var context = _dbContext.Connection();
            var result = await context.ExecuteAsync(query, new{id = taskItemId});
            return result==0 ?new Response<string>(HttpStatusCode.InternalServerError, "Habit Log data not updated!"):new Response<string>(HttpStatusCode.OK, "Habit Log data successfully updated!");
        }

        catch(Exception ex)
        {
            System.Console.WriteLine(ex);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
            
        }
    }
}