using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Upload multiple attachments
/// </summary>
[TypeFilter(typeof(FileSizeValidationActionFilter))]
public class AttachmentsController : BaseController
{
    private readonly IAttachmentsService _attachmentsService;

    public AttachmentsController(IAttachmentsService attachmentsService)
    {
        _attachmentsService = attachmentsService;
    }

    /// <summary>
    /// Uploads multiple files
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// 
    /// Notes:
    /// - Max file size = `10MB`
    /// </remarks>
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<string>> UploadBulk([Required] IFormFileCollection files)
    {
        // The public demo doesn't accept uploads (they would be served to everyone)
        if (DemoGuard.IsDemoMode)
            ErrResponseThrower.BadRequest("Uploads are disabled in the demo");

        return Ok(new Response<IEnumerable<string>>(await _attachmentsService.Upload(files), null, 200));
    }
}