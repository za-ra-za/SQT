using System.Threading.Tasks;
using TacticalSketcherApp.Models;

namespace TacticalSketcherApp.Services;

public interface IFileService
{
    Task SaveProjectAsync(SlideProjectState project, string filePath);
    Task<SlideProjectState?> LoadProjectAsync(string filePath);
    Task SaveRosterAsync(RosterData roster, string filePath);
    Task<RosterData?> LoadRosterAsync(string filePath);
    Task ExportToPngAsync(string outputPath, int width, int height);
}
