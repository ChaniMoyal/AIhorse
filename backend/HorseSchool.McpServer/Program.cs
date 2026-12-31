using HorseSchool.Data;
using HorseSchool.McpServer.Tools;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// לוגים ל-stderr כדי לא לזהם את תעלת ה-stdio של MCP
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

var dbPath = Environment.GetEnvironmentVariable("HORSESCHOOL_DB")
             ?? Path.Combine(AppContext.BaseDirectory, "horseschool.db");

builder.Services.AddDbContext<HorseSchoolDbContext>(o => o.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
