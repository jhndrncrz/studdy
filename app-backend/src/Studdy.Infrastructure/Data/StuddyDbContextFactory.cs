using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Studdy.Infrastructure.Data;

public class StuddyDbContextFactory : IDesignTimeDbContextFactory<StuddyDbContext>
{    public StuddyDbContext CreateDbContext(string[] args)
    {
        // Get the base path for the presentation project
        var basePath = Directory.GetCurrentDirectory();
        var presentationPath = Path.Combine(basePath, "..", "Studdy.Presentation");
        
        // If we're running from the Infrastructure project, adjust the path
        if (!Directory.Exists(presentationPath))
        {
            presentationPath = Path.Combine(basePath, "..", "..", "Studdy.Presentation");
        }
        
        // If still not found, try the current directory structure
        if (!Directory.Exists(presentationPath))
        {
            presentationPath = Path.GetFullPath(Path.Combine(basePath, "..", "..", "src", "Studdy.Presentation"));
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(presentationPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<StuddyDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new StuddyDbContext(optionsBuilder.Options);
    }
}
