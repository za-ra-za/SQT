using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

public interface IToolService
{
    ToolType CurrentTool { get; set; }
    void SetTool(ToolType toolType);
    bool IsToolActive(ToolType toolType);
    void ResetToDefaultTool();
}
