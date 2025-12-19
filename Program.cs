var builder = WebApplication.CreateBuilder(args);

// Services add 
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware Pipeline  Order (Activity 3, Step 5)

// 1. Error Handling 
app.Use(async (context, next) => {
    try {
        await next();
    }
    catch (Exception) {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new { error = "Internal Server Error" });
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2. Logging (Request aur Response ko record karne ke liye)
app.Use(async (context, next) => {
    Console.WriteLine($"[LOG] Request: {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"[LOG] Response Status: {context.Response.StatusCode}");
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();