using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Authentication;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

var todoListConnectionString = builder.Configuration.GetConnectionString("TodoListDb")
    ?? throw new InvalidOperationException("Connection string 'TodoListDb' was not found.");

builder.Services.AddDbContext<TodoListDbContext>(options => options.UseSqlServer(todoListConnectionString));

builder.Services.AddScoped<ITodoListDatabaseService, TodoListDatabaseService>();
builder.Services.AddScoped<ITodoTaskDatabaseService, TodoTaskDatabaseService>();
builder.Services.AddScoped<ITagDatabaseService, TagDatabaseService>();
builder.Services.AddScoped<ICommentDatabaseService, CommentDatabaseService>();
builder.Services.AddScoped<ITodoListAccessDatabaseService, TodoListAccessDatabaseService>();

builder.Services.AddControllers();

builder.Services
    .AddAuthentication("Bearer")
    .AddScheme<AuthenticationSchemeOptions, ApiTokenAuthenticationHandler>("Bearer", options => { });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            error = "An unexpected server error occurred.",
        });
    });
});

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
