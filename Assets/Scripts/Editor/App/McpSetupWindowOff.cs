using UnityEditor;

namespace SlimesRevenge.Editor
{
    /// <summary>
    /// MCP for Unity opens its "MCP Setup" window on every new editor session until the setup is
    /// marked done or dismissed. The editor here is restarted often (scripts/play.sh), so the window
    /// kept popping up. Marking it dismissed on load keeps it closed; it is still reachable from
    /// Window → MCP for Unity. The package checks the flag on a delayCall, after this runs.
    /// </summary>
    [InitializeOnLoad]
    internal static class McpSetupWindowOff
    {
        // The package's EditorPrefs key (MCPForUnity.Editor.Constants.EditorPrefKeys.SetupDismissed).
        private const string SetupDismissedKey = "MCPForUnity.SetupDismissed";

        static McpSetupWindowOff()
        {
            if (!EditorPrefs.GetBool(SetupDismissedKey, false))
            {
                EditorPrefs.SetBool(SetupDismissedKey, true);
            }
        }
    }
}
