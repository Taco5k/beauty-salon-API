using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using Stage.Core.Extensions;
using Stage.Core.Models.Entities;

namespace Stage.Core.Models.DTOs;

public class NotificationDTO : BaseDTO
{
     #region Auto
     public Guid? ActorId { get; set; }
     public string? ActorName { get; set; }
     
     public Guid? NotifierId { get; set; }
     public string? NotifierName { get; set; }
     
     public string? Title { get; set; }
     public string? Msg { get; set; }
     
     public Guid? HelperId { get; set; }   
     #endregion

     #region Manual
     #endregion
}
public class NotificationForm : BaseFormDTO
{
     //TODO-FINISH
     [JsonIgnore]
     [BindNever]
     public Guid? ActorId { get; set; }

     
     [JsonIgnore]
     [BindNever]
     public NotificationType Type { get; set; }

     [JsonIgnore]
     [BindNever]
     public List<NotificationTag> Tags { get; set; } = new();


     [Required]
     [StringLength(256, MinimumLength = 4)]
     public string Title { get; set; }
     
     [MaxLength(512)]
     public string? Content { get; set; }

     [JsonIgnore]
     [BindNever]
     public Guid? HelperId { get; set; }


     public List<Guid> NotifiersIds { get; set; } = new();
     public List<Guid> NotifiersIdsToExclude { get; set; } = new();
}

public class NotificationsFilter : BaseFilter
{
     public Guid? ActorId { get; set; }
     public Guid? NotifierId { get; set; }

     public NotificationType? Type { get; set; }
     public NotificationTag? Tag { get; set; }

     public bool? IsSeen { get; set; }
     public bool? IsOpened { get; set; }

     public string? Title { get; set; }
     public string? Content { get; set; }

     public Guid? HelperId { get; set; }
}