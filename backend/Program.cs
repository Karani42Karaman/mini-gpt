using Microsoft.AspNetCore.StaticFiles;
using System.Net.Http.Json;
using System.Text;
using MiniChatGPT.Services;
using MiniChatGPT.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// Services
builder.Services.AddSingleton<MongoDBService>();
builder.Services.AddSingleton<ModelService>();

var app = builder.Build();
app.UseCors();

string ollamaApiUrl = Environment.GetEnvironmentVariable("OLLAMA_API_URL") ?? "http://localhost:11434";
string mcpApiUrl = Environment.GetEnvironmentVariable("MCP_API_URL") ?? "http://localhost:8081";
string uploadPath = Environment.GetEnvironmentVariable("UPLOAD_PATH") ?? "/data/uploads";

// Image upload endpoint
app.MapPost("/api/upload-image", async (HttpRequest request) =>
{
    if (!request.HasFormContentType) return Results.BadRequest("Expected form-data");
    var form = await request.ReadFormAsync();
    var file = form.Files.GetFile("image");
    if (file == null) return Results.BadRequest("No file");

    var fileName = System.IO.Path.GetFileName(file.FileName);
    var savePath = System.IO.Path.Combine(uploadPath, fileName);

    Directory.CreateDirectory(uploadPath);
    await using (var stream = System.IO.File.Create(savePath))
    {
        await file.CopyToAsync(stream);
    }

    // Build prompt referencing path inside Ollama container
    var imagePathInOllama = savePath; // shared volume mounted at same path
    var prompt = $"Describe the following image: {imagePathInOllama}";

    var http = new HttpClient();
    var llmRequest = new { model = "llava", prompt = prompt };

    var llmResp = await http.PostAsJsonAsync($"{ollamaApiUrl}/api/generate", llmRequest);
    var llmResult = await llmResp.Content.ReadAsStringAsync();

    return Results.Ok(new { path = savePath, assistant = llmResult });
});

// Model management endpoints
app.MapGet("/api/models", (ModelService modelService) =>
{
    return Results.Ok(modelService.GetAvailableModels());
});

app.MapPost("/api/models", (AvailableModel model, ModelService modelService) =>
{
    modelService.AddModel(model);
    return Results.Ok(modelService.GetAvailableModels());
});

// Session management endpoints
app.MapGet("/api/sessions", async (MongoDBService mongoService) =>
{
    var sessions = await mongoService.GetAllSessionsAsync();
    return Results.Ok(sessions);
});

app.MapGet("/api/sessions/{sessionId}/messages", async (string sessionId, MongoDBService mongoService) =>
{
    var messages = await mongoService.GetMessagesBySessionIdAsync(sessionId);
    return Results.Ok(messages);
});

app.MapDelete("/api/sessions/{sessionId}", async (string sessionId, MongoDBService mongoService) =>
{
    await mongoService.DeleteSessionAsync(sessionId);
    return Results.Ok();
});

// Enhanced chat endpoint with session management
app.MapPost("/api/chat", async (ChatRequest req, IHttpClientFactory httpFactory, MongoDBService mongoService, ModelService modelService) =>
{
    try
    {
        var http = httpFactory.CreateClient();
        var model = modelService.GetModelByName(req.Model);
        
        if (model == null)
        {
            return Results.BadRequest($"Model '{req.Model}' not found");
        }

        // Create or get session
        var session = await mongoService.GetSessionByIdAsync(req.SessionId);
        if (session == null)
        {
            session = new ChatSession
            {
                SessionId = req.SessionId,
                Title = req.Prompt.Length > 50 ? req.Prompt.Substring(0, 50) + "..." : req.Prompt,
                Model = req.Model,
                CreatedAt = DateTime.UtcNow,
                LastActivity = DateTime.UtcNow,
                MessageCount = 0
            };
            await mongoService.CreateSessionAsync(session);
        }

        // Save user message
        var userMessage = new ChatMessage
        {
            SessionId = req.SessionId,
            Role = "user",
            Content = req.Prompt,
            Model = req.Model,
            Timestamp = DateTime.UtcNow
        };
        await mongoService.SaveMessageAsync(userMessage);

        // Get chat history for context
        var history = await mongoService.GetMessagesBySessionIdAsync(req.SessionId);
        var context = string.Join("\n", history.TakeLast(10).Select(m => $"{m.Role}: {m.Content}"));

        // Prepare prompt with context
        var fullPrompt = $"{context}\n\nUser: {req.Prompt}\nAssistant:";

        // Call Ollama
        var llmRequest = new { model = req.Model, prompt = fullPrompt };
        var response = await http.PostAsJsonAsync($"{ollamaApiUrl}/api/generate", llmRequest);
        
        var fullResponse = new StringBuilder();
        using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);
        
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (!string.IsNullOrWhiteSpace(line))
            {
                var json = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(line);
                if (json != null && json.ContainsKey("response"))
                {
                    fullResponse.Append(json["response"]);
                }
            }
        }

        var assistantResponse = fullResponse.ToString();

        // Save assistant message
        var assistantMessage = new ChatMessage
        {
            SessionId = req.SessionId,
            Role = "assistant",
            Content = assistantResponse,
            Model = req.Model,
            Timestamp = DateTime.UtcNow
        };
        await mongoService.SaveMessageAsync(assistantMessage);

        // Update session
        session.LastActivity = DateTime.UtcNow;
        session.MessageCount = history.Count + 2;
        await mongoService.UpdateSessionAsync(session);

        return Results.Ok(new { 
            response = assistantResponse,
            sessionId = req.SessionId,
            model = req.Model
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Hata oluştu: {ex.Message}");
    }
});

app.MapGet("/", () => "Mini ChatGPT backend is running.");

app.Run();

record ChatRequest(string SessionId, string Model, string Prompt);
