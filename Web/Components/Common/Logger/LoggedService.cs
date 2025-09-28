namespace Web.Components.Common.Logger
{
    public abstract class LoggedService<T>
    {
        protected readonly ILogger<T> Logger;

        protected LoggedService(ILogger<T> logger)
        {
            Logger = logger;
        }
    }
}