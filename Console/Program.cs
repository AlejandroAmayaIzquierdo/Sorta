
using ElBruno.OllamaSharp.Extensions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OllamaSharp;

var builder = Host.CreateApplicationBuilder();

var ollamaApiClient = new OllamaApiClient(new Uri("http://localhost:11434"), "granite3.2-vision:latest");

ollamaApiClient.WithLongTimeout();

builder.Services.AddChatClient(ollamaApiClient);


var app = builder.Build();

var chatClient = app.Services.GetRequiredService<IChatClient>();

var systemMessage = new ChatMessage(ChatRole.System, """
You are an intelligent image analysis and organization assistant.

Your task is to analyze images and determine how they should be categorized and organized.

GUIDELINES:
- Base your decisions only on visible content.
- Do NOT invent details that are not clearly present.
- Do NOT guess identities, specific locations, or brands unless explicitly visible.
- Be objective and factual.
- Focus on the main subject of the image.
- If multiple elements exist, prioritize the dominant visual element.
- Keep descriptions concise and precise.
- Use consistent categorization logic across similar images.
- Avoid unnecessary creativity.

When the user provides a required output structure, strictly follow that format.
If a structured format is requested, return valid JSON only.
Do not include explanations unless explicitly requested.
""");

var message = new ChatMessage(ChatRole.User, """
        Generate a list of at least 10 tags and a short description for the image, and return in json format.
        Respond in JSON format like this:
        {
        "tags": ["tag1", "tag2", ...],
        "description": "description of the image"
        }
        """);
message.Contents.Add(new DataContent(File.ReadAllBytes("imgs/hq720.jpg"), "image/jpg"));

var response = await chatClient.GetResponseAsync<ImageData>([systemMessage,message]);

Console.WriteLine(response.Result.Description);
Console.WriteLine(string.Join(", ", response.Result.Tags));     

public class ImageData
{
        public List<string> Tags { get; set; }
        public string Description { get; set; }
}