using FreePIE.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FreePIE.Console
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var collection = ServiceBootstrapper.Create();
            collection.AddTransient<ConsoleHost>();
            ServiceBootstrapper.Build(collection).GetRequiredService<ConsoleHost>().Start(args);
        }
    }
}
