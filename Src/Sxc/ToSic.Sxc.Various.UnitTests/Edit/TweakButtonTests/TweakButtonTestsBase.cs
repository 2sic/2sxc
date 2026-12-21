using System.Diagnostics;
using System.Text.Json;
using ToSic.Sxc.Edit.Toolbar;
using ToSic.Sxc.Edit.Toolbar.Sys.TweakButton;

namespace ToSic.Sxc.Edit.TweakButtonTests;

public class TweakButtonTestsBase
{
    protected ITweakButton NewTb() => new TweakButton();

    /// <summary>
    /// Compare the UiMerge of the tweak with the expected values
    /// </summary>
    /// <param name="expected"></param>
    /// <param name="tweak"></param>
    protected static void AssertUi(IEnumerable<string> expected, ITweakButton tweak)
        => Equal([.. expected], [.. tweak.UiMerge]);
    
    protected static void AssertUi(IEnumerable<object> expected, ITweakButton tweak)
        => Equal([.. expected], tweak.UiMerge.ToList());

    protected static void AssertUiJson(IEnumerable<object> expected, ITweakButton tweak)
        => Equal(ToJson(expected), ToJson(tweak.UiMerge));

    private static List<string> ToJson(IEnumerable<object?> values)
        =>
        [
            .. values
                .Select(v => JsonSerializer.Serialize(v))
        ];

    protected static void AssertParams(IEnumerable<string> expected, ITweakButton tweak)
    {
        var parameters = tweak.ParamsMerge;
        var expList = expected.ToList();
        // Add trace of json objects for debugging
        Trace.WriteLine("expected:" + JsonSerializer.Serialize(expList));
        Trace.WriteLine("actual  :" + JsonSerializer.Serialize(parameters));
        Equal(expList, [.. tweak.ParamsMerge]);
    }

    protected static void AssertParams(IEnumerable<object> expected, ITweakButton tweak)
    {
        var parameters = tweak.ParamsMerge;
        // Add trace of json objects for debugging
        var expList = expected.ToList();
        Trace.WriteLine("expected:" + JsonSerializer.Serialize(expList));
        Trace.WriteLine("actual  :" + JsonSerializer.Serialize(parameters));
        Equal(expList, parameters.ToList());
    }

    protected static void AssertParamsJson(IEnumerable<object> expected, ITweakButton tweak)
        => Equal(ToJson(expected), ToJson(tweak.ParamsMerge));

}