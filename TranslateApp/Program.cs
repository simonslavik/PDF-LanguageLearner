using TranslateApp.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS — allow the frontend (React/Vite dev server) to call the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",   // React default
                "http://localhost:5173",   // Vite default
                "http://localhost:4200")   // Angular default
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// PDF extraction
builder.Services.AddScoped<IPdfExtractionService, PdfExtractionService>();

// Document storage (in-memory singleton — replace with DB in production)
builder.Services.AddSingleton<DocumentStore>();

// Translation service — pick one:
//   • MockTranslationService  — works without API key (for development)
//   • DeepLTranslationService — real translations via DeepL API
var useRealTranslation = !string.IsNullOrEmpty(
    builder.Configuration["DeepL:ApiKey"]);

if (useRealTranslation)
{
    builder.Services.AddHttpClient<ITranslationService, DeepLTranslationService>();
}
else
{
    builder.Services.AddScoped<ITranslationService, MockTranslationService>();
}

// Increase max request body size for large PDFs
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 50 * 1024 * 1024; // 50 MB
});

var app = builder.Build();

// --- Middleware Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.MapControllers();

// Log startup info
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("TranslateApp API started");
logger.LogInformation("Translation service: {Service}",
    useRealTranslation ? "DeepL (live)" : "Mock (development)");
logger.LogInformation("Swagger UI: http://localhost:5000/swagger");

app.Run();
