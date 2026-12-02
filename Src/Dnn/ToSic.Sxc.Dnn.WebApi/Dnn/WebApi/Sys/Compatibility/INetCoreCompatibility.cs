namespace ToSic.Sxc.Dnn.WebApi.Sys.Compatibility;

[ShowApiWhenReleased(ShowApiMode.Never)]
public interface INetCoreCompatibility
{
    /// <inheritdoc cref="WebApiCoreShim.Ok()"/>
    object Ok();

    /// <inheritdoc cref="WebApiCoreShim.Ok(object)"/>
    object Ok(object value);

    /// <inheritdoc cref="WebApiCoreShim.NoContent()"/>
    object NoContent();

    /// <inheritdoc cref="WebApiCoreShim.Redirect"/>
    object Redirect(string url);

    /// <inheritdoc cref="WebApiCoreShim.RedirectPermanent"/>
    object RedirectPermanent(string url);

    /// <inheritdoc cref="WebApiCoreShim.StatusCode(int)"/>
    object StatusCode(int statusCode);

    /// <inheritdoc cref="WebApiCoreShim.StatusCode(int, object)"/>
    object StatusCode(int statusCode, object value);

    /// <inheritdoc cref="WebApiCoreShim.Unauthorized()"/>
    object Unauthorized();

    /// <inheritdoc cref="WebApiCoreShim.Unauthorized(object)"/>
    object Unauthorized(object value);

    /// <inheritdoc cref="WebApiCoreShim.NotFound()"/>
    object NotFound();

    /// <inheritdoc cref="WebApiCoreShim.NotFound(object)"/>
    object NotFound(object value);

    /// <inheritdoc cref="WebApiCoreShim.BadRequest()"/>
    object BadRequest();

    /// <inheritdoc cref="WebApiCoreShim.Conflict()"/>
    object Conflict();

    /// <inheritdoc cref="WebApiCoreShim.Conflict(object)"/>
    object Conflict(object error);

    /// <inheritdoc cref="WebApiCoreShim.Accepted()"/>
    object Accepted();

    /// <inheritdoc cref="WebApiCoreShim.Forbid()"/>
    object Forbid();
}