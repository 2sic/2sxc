using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oqtane.Shared;
using ToSic.Eav.ImportExport.Sys;
using ToSic.Eav.ImportExport.Sys.Options;
using ToSic.Eav.WebApi.Admin.Sys;
using ToSic.Eav.WebApi.Sys.ImportExport;
using ToSic.Sxc.Oqt.Server.Controllers;
using ToSic.Sxc.WebApi.Sys.ActionFilters;
using RealController = ToSic.Eav.WebApi.Admin.Sys.EntityControllerReal;

namespace ToSic.Sxc.Oqt.Server.WebApi.Admin;

/// <summary>
/// Proxy Class to the EAV EntitiesController (Web API Controller)
/// </summary>
/// <remarks>
/// Because the JSON call is made in a new window, they won't contain any http-headers like module-id or security token.
/// So we can't use the classic protection attributes like:
/// - [SupportedModules("2sxc,2sxc-app")]
/// - [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Admin)]
/// - [ValidateAntiForgeryToken]
/// Instead, the method itself must do additional security checking.
/// Security checking is possible, because the cookie still contains user information
/// </remarks>
//[DnnLogExceptions]

// Release routes
[Route(OqtWebApiConstants.ApiRootNoLanguage + $"/{AreaRoutes.Admin}")]
[Route(OqtWebApiConstants.ApiRootPathOrLang + $"/{AreaRoutes.Admin}")]
[Route(OqtWebApiConstants.ApiRootPathAndLang + $"/{AreaRoutes.Admin}")]

[OqtLogWebApi, OqtInitializeAlias, NoContentForEmptyAction]
[SystemTextJsonFormatter, ServiceFilter(typeof(OptionalBodyFilter)), ServiceFilter(typeof(HttpResponseExceptionFilter))]
[ShowApiWhenReleased(ShowApiMode.Never)]
public class EntityController : ControllerBase, IHasLog, IEntityController
{
    /// <inheritdoc />
    public ILog Log => field ??= LogFactory.Create($"Api.{RealController.LogSuffix}", null, GetType().Name);

    private RealController Real => this.GetApiService<RealController>();


    /// <inheritdoc/>
    [HttpDelete]
    [ValidateAntiForgeryToken]
    //[DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Edit)]
    [Authorize(Roles = RoleNames.Admin)]
    public void Delete([FromQuery] string contentType,
        [FromQuery] int appId,
        [FromQuery] int? id = null,
        [FromQuery] Guid? guid = null,
        [FromQuery] bool force = false,
        [FromQuery] int? parentId = null,
        [FromQuery] string parentField = null)
    {
        this.PrepareRequestBlock();
        Real.Delete(contentType, appId, id, guid, force, parentId, parentField);
    }


    /// <inheritdoc/>
    [HttpGet]
    [AllowAnonymous] // will do security check internally
    public IActionResult Json(int appId, int id, string prefix, bool withMetadata)
        => Real.Json(appId, id, prefix, withMetadata).ToHttpResponse(this);


    /// <inheritdoc/>
    [HttpGet]
    [AllowAnonymous] // will do security check internally
    public IActionResult Download(
        int appId,
        string language,
        string defaultLanguage,
        string contentType,
        ExportSelection recordExport, 
        ExportResourceReferenceMode resourcesReferences,
        ExportLanguageResolution languageReferences, 
        string selectedIds = null)
        => Real.Download(appId, language, defaultLanguage, contentType, recordExport, resourcesReferences,
            languageReferences, selectedIds).ToHttpResponse(this);


    /// <inheritdoc/>
    [HttpPost]
    [ValidateAntiForgeryToken]
    //[DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Edit)]
    [Authorize(Roles = RoleNames.Admin)]
    public ContentImportResult XmlPreview(ContentFileImportOptions args) => Real.XmlPreview(args);


    /// <inheritdoc/>
    [HttpPost]
    [ValidateAntiForgeryToken]
    //[DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Edit)]
    [Authorize(Roles = RoleNames.Admin)]
    public ContentImportResult XmlUpload(ContentFileImportOptions args) => Real.XmlUpload(args);


    /// <inheritdoc/>
    [HttpPost]
    [ValidateAntiForgeryToken]
    //[DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Edit)]
    [Authorize(Roles = RoleNames.Admin)]
    public bool Upload(DataFileImportOptions args) => Real.Upload(args);
}
