using Constants;
using Microsoft.Extensions.AI;
using Models;

namespace Services;


public class ImagesService(IChatClient chatClient)
{
    private readonly IChatClient _chatClient = chatClient;
    
    public async Task<Image> DescribeImageAsync(Guid imageID)
    {
        var systemMessage = new ChatMessage(ChatRole.System, OllamaConstants.SYSTEM_MESSAGE);


        var message = new ChatMessage(ChatRole.User, """
                Generate a list of at least 10 tags and a short description for the image, and return in json format.
                Respond in JSON format like this:
                {
                "tags": ["tag1", "tag2", ...],
                "description": "description of the image"
                }
                """);
        message.Contents.Add(new DataContent(File.ReadAllBytes($"imgs/hq720.jpg"), "image/jpg"));

        var response = await _chatClient.GetResponseAsync<Image>([systemMessage, message]);

        var image = new Image
        {
            Id = imageID,
            Description = response.Result.Description,
            Tags = response.Result.Tags
        };

        return image;
    }
}