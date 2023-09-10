using DigitalPIR.Server.Models;
using System.IO;

namespace DigitalPIR.Server.Services.DirectoryService
{
    public static class DirectoyService
    {
        public static IServiceCollection createDirectories(this IServiceCollection services, IWebHostEnvironment _env)
        {
            string[] mainDirs = { "uploads", "wwwroot" };
            string[] directories = { };

            foreach(string main in mainDirs)
            {
                switch(main)
                {
                    case "uploads":
                        directories = new string[]{ "8Dattachments", "attachents", "documentation", "NGTickets", "PSFiles"};
                        break;
                    case "wwwroot":
                        directories = new string[] { "NgTicketsMedia", "Resources" };
                        break;
                }
                var path = Path.Combine(_env.ContentRootPath, main);

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                foreach (string dir in directories)
                {
                    var subpath = Path.Combine(path, dir);
                    if (!Directory.Exists(subpath))
                    {
                        Directory.CreateDirectory(subpath);
                    }
                }

            }
            return services;
        }
    }
}
