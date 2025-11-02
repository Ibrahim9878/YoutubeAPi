using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

// --- Swagger əlavə et ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- CORS icazəsi ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:5175") // React portu
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// --- SignalR ---
builder.Services.AddSignalR();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();

// --- Swagger aktiv et ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --- CORS aktivləşdir ---
app.UseCors("AllowReactApp");


// --- Statik fayllar üçün ---
app.UseStaticFiles();

// --- Hub qoş ---
app.MapHub<VideoHub>("/videoHub");

// --- Run ---
app.Run("http://localhost:5266");
