public class TaskItem : BaseEntity
{
    public string? Title{get;set;}

    public string? Description{get;set;}=null;

    public bool IsCompleted{get;set;}=false;
    public DateTime DueDate{get;set;}
}