using Microsoft.AspNetCore.StaticFiles;
using System.Net.Http.Json;
using System.Text;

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

var app = builder.Build();
app.UseCors();


string ollamaApiUrl = Environment.GetEnvironmentVariable("OLLAMA_API_URL") ?? "http://localhost:11434";
string mcpApiUrl = Environment.GetEnvironmentVariable("MCP_API_URL") ?? "http://localhost:8081";
string uploadPath = Environment.GetEnvironmentVariable("UPLOAD_PATH") ?? "/data/uploads";

app.MapPost("/api/ask", async (AskRequest req, IHttpClientFactory httpFactory) =>
{
    var http = httpFactory.CreateClient();
    var request = new
    {
        model = "llama3",
        prompt = req.Prompt
    };

    var response = await http.PostAsJsonAsync($"{ollamaApiUrl}/api/generate", request);
    var result = await response.Content.ReadAsStringAsync();

    return Results.Ok(new { raw = result });
});

app.MapPost("/api/ask-with-tools", async (AskRequest req, IHttpClientFactory httpFactory) =>
{
    try
    {
        var http = httpFactory.CreateClient();

        // MCP tool isteði (JSON'u string olarak alýyoruz)
        var toolRequest = new { tool = "get-recent-notes", args = new { req } };
        var toolResp = await http.PostAsJsonAsync($"{mcpApiUrl}/tools/run", toolRequest);
        var toolJson = await toolResp.Content.ReadAsStringAsync();

        // Prompt oluþturma
        var promptWithContext = $"MCP Context:\n{toolJson}\nUser Prompt:\n{req.Prompt}";

        // LLaVA modeline istek
        var llmRequest = new
        {
            model = "llava",
            prompt = promptWithContext
        };

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{ollamaApiUrl}/api/generate")
        {
            Content = JsonContent.Create(llmRequest)
        };
        using var response = await http.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);
 
        var fullResponse = new StringBuilder();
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

        return Results.Ok(new { assistant = fullResponse.ToString() });
       
        
    }
    catch (Exception ex)
    {
        return Results.Problem($"Hata oluþtu: {ex.Message}");
    }
});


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

app.MapGet("/", () => "Mini ChatGPT backend is running.");

app.Run();

record AskRequest(string Prompt);
