using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common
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