using Swashbuckle.AspNetCore.Annotations;

namespace Stage.Core.Models.DTOs.ChatBot;


public class ChatResponse
{
    
    public string ResponseText { get; set; } = string.Empty;
    
  
    

    public object? DataForChart { get; set; }
    
    
  
    public List<Dictionary<string, object>>? DetailedData { get; set; }
    
   
    public string ConversationId { get; set; } = string.Empty;
    
   
    public int MessageCount { get; set; }
    
   
  
    public string? ExecutedQuery { get; set; }
}