using Azure;
using Azure.AI.OpenAI;
using UserPortal.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace UserPortal.Infrastructure.Services;

public class AIChatbotService
{
    private readonly OpenAIClient _openAiClient;
    private readonly string _deploymentName;
    private readonly ILogger<AIChatbotService> _logger;

    public AIChatbotService(
        IConfiguration configuration,
        ILogger<AIChatbotService> logger)
    {
        var endpoint = configuration["AzureOpenAI:Endpoint"];
        var apiKey = configuration["AzureOpenAI:ApiKey"];
        _deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? "gpt-4";

        _openAiClient = new OpenAIClient(
            new Uri(endpoint!),
            new AzureKeyCredential(apiKey!));

        _logger = logger;
    }

    public async Task<string> ProcessChatMessage(
        string userMessage,
        List<string>? conversationHistory = null)
    {
        try
        {
            var messages = new List<ChatRequestMessage>
            {
                new ChatRequestSystemMessage(
                    @"You are an AI assistant for an enterprise user portal. 
                    You help employees with:
                    - HR policies (leave, benefits, payroll)
                    - IT support (password reset, software requests)
                    - Facility services (room booking, parking)
                    
                    Be professional, helpful, and concise. If you need to create a ticket,
                    mention that you can do that for the user.")
            };

            // Add conversation history
            if (conversationHistory != null)
            {
                foreach (var message in conversationHistory)
                {
                    messages.Add(new ChatRequestUserMessage(message));
                }
            }

            // Add current message
            messages.Add(new ChatRequestUserMessage(userMessage));

            var chatOptions = new ChatCompletionsOptions
            {
                DeploymentName = _deploymentName,
                Messages = { },
                Temperature = 0.7f,
                MaxTokens = 500,
            };

            foreach (var message in messages)
            {
                chatOptions.Messages.Add(message);
            }

            var response = await _openAiClient.GetChatCompletionsAsync(chatOptions);
            var completion = response.Value.Choices[0].Message.Content;

            _logger.LogInformation("Chatbot response generated successfully");

            return completion;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat message");
            return "I apologize, but I'm having trouble processing your request right now. Please try again later or contact support directly.";
        }
    }

    public async Task<(string Intent, Dictionary<string, string> Entities)> AnalyzeIntent(
        string userMessage)
    {
        var systemPrompt = @"Analyze the following user message and extract:
            1. Intent (e.g., 'leave_request', 'it_support', 'policy_question')
            2. Key entities (e.g., dates, leave types, issues)
            
            Return in JSON format: {""intent"": ""...", ""entities"": { ...}
    }";

        var messages = new List<ChatRequestMessage>
        {
            new ChatRequestSystemMessage(systemPrompt),
            new ChatRequestUserMessage(userMessage)
        };

    var chatOptions = new ChatCompletionsOptions
    {
        DeploymentName = _deploymentName,
        Temperature = 0.3f,
        MaxTokens = 200,
    };

        foreach (var message in messages)
        {
            chatOptions.Messages.Add(message);
        }

        var response = await _openAiClient.GetChatCompletionsAsync(chatOptions);
    var completion = response.Value.Choices[0].Message.Content;

        // Parse JSON response (simplified)
        // In production, use proper JSON parsing
        return ("unknown", new Dictionary<string, string>());
    }
}
