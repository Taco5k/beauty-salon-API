namespace Stage.Core.Models.DTOs.ChatBot;

public class UserRequest
    {
        public string UserQuery { get; set; } = string.Empty;
        
        
        public Guid? ConversationId { get; set; }
    }