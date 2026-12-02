using DotNetNuke.Entities.Modules;
using DotNetNuke.Security;
using DotNetNuke.Security.Permissions;
using ToSic.Eav.Environment.Sys.Permissions;
using ToSic.Sxc.Context.Sys;
using ToSic.Sys.Security.Permissions;
using ToSic.Sys.Wrappers;

namespace ToSic.Sxc.Dnn.Run;

internal class DnnEnvironmentPermission()
    : ServiceWithSetup<EnvironmentPermissionOptions>(DnnConstants.LogName),
        IEnvironmentPermission
{
    public string CustomPermissionKey = ""; // "CONTENT";

    public void Setup(EnvironmentPermissionOptionsBase options)
        => base.Setup(options as EnvironmentPermissionOptions ?? throw new InvalidCastException("Must convert the options, but not compatible."));

    /// <inheritdoc/>
    public PermissionCheckInfo EnvironmentAllows(List<Grants> grants)
    {
        var ok = new EnvironmentPermissionsLogic(parentLog: Log)
            .EnvironmentAllows(grants: grants, options: MyOptions, userIsModuleAdmin: UserIsModuleAdmin, userIsModuleEditor: UserIsModuleEditor);
        return new(ok, ok ? Conditions.EnvironmentGlobal : Conditions.Undefined);
    }


    /// <summary>
    /// The DNN module on the container
    /// </summary>
    /// <remarks>
    /// In some cases the container is a ContainerNull object without ModuleInfo, so we must really do null-checks
    /// </remarks>
    private ModuleInfo Module => _module.Get(
        () => ((MyOptions?.ContextOfSiteOrBlock as IContextOfModule)?.Module as IWrapper<ModuleInfo>)?.GetContents());
    private readonly LazyGet<ModuleInfo> _module = new();

    public bool VerifyConditionOfEnvironment(string condition)
    {
        var l = Log.Fn<bool>($"condition: {condition}");
        var fullPrefix = (EnvironmentPermissionConstants.SalPrefix + ".").ToLowerInvariant();
        if (!condition.StartsWith(fullPrefix, StringComparison.InvariantCultureIgnoreCase))
            return l.ReturnFalse("unknown condition: false");

        var salWord = condition.Substring(fullPrefix.Length);
        var sal = (SecurityAccessLevel)Enum.Parse(typeof(SecurityAccessLevel), salWord);
        // check anonymous - this is always valid, even if not in a module context
        if (sal == SecurityAccessLevel.Anonymous)
            return l.ReturnTrue("anonymous, always true");

        // check within module context
        if (Module != null)
        {
            var result = ModulePermissionController.HasModuleAccess(sal, CustomPermissionKey, Module);
            return l.Return(result, $"module: {result}");
        }

        l.A($"trying to check permission {fullPrefix}, but don't have module in context");
        return l.ReturnFalse("can't verify: false");
    }

    private bool UserIsModuleAdmin()
    {
        var l = Log.Fn<bool>();

        // If no module context, only check if user is content-admin on the whole site, otherwise return false
        if (Module == null)
            return MyOptions.User.IsContentAdmin
                ? l.ReturnTrue("no module, but user is content-admin")
                : l.ReturnFalse("no module, user is not content-admin");

        var canAdminModule = ModulePermissionController.CanAdminModule(Module);
        return l.Return(canAdminModule, $"canAdminModule: {canAdminModule}");
    }
 

    private bool UserIsModuleEditor()
    {
        var l = Log.Fn<bool>();

        // If no module context, only check if user is content-editor on the whole site, otherwise return false
        if (Module == null)
            return MyOptions.User.IsContentEditor
                ? l.ReturnTrue("no module, but user is content-editor")
                : l.ReturnFalse("no module, user is not content-editor");

        // This seems to throw errors during search :(
        try
        {
            // skip during search (usual HttpContext is missing for search)
            if (System.Web.HttpContext.Current == null)
                return l.ReturnFalse("no HttpContext");

            var isEditor = ModulePermissionController.HasModuleAccess(SecurityAccessLevel.Edit, "", Module)
                           || ModulePermissionController.CanEditModuleContent(Module);
            return l.Return(isEditor, $"isEditor: {isEditor}");
        }
        catch (Exception e)
        {
            l.Ex(e);
            return l.ReturnFalse("error");
        }
    }
}