using System.Threading.Tasks;

public class TaskCheck
{
    public async Task<string> GetTextAsync()
    {
        await Task.Delay(100);
        return "ok";
    }
}