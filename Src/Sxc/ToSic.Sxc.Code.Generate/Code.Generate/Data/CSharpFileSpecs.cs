using ToSic.Sxc.Code.Generate.Sys;

namespace ToSic.Sxc.Code.Generate.Data;

/// <summary>
/// Specs to generate a single C# file for a content type
/// </summary>
internal record CSharpFileSpecs(
    CSharpCodeSpecs FileSetSpecs,
    IContentType Type,
    string BaseName
)
{
    public string ClassName => $"{FileSetSpecs.SetSpecs.Prefix}{BaseName}{ClassSuffix}";

    /// <summary>
    /// Gets the class suffix to append to the main class name (e.g., "Model" for CustomModel)
    /// </summary>
    public string ClassSuffix => FileSetSpecs.SetSpecs.Suffix ?? "";
}
