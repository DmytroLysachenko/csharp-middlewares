var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
    logging.RequestBodyLogLimit = 4096;
    logging.ResponseBodyLogLimit = 4096;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseAuthentication();
app.UseAuthorization();
app.UseHttpLogging();

app.Use(
    async (context, next) =>
    {
        Console.WriteLine($"Request path: {context.Request.Path}");
        await next();
        Console.WriteLine($"Response status: {context.Response.StatusCode}");
    }
);

app.Use(
    async (context, next) =>
    {
        var startTime = DateTime.UtcNow;
        await next();
        var duration = DateTime.UtcNow - startTime;
        Console.WriteLine($"Request time: {duration.TotalMilliseconds} ms");
    }
);

app.MapGet("/", () => "Hello World!");

app.Run();
