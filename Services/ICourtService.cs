using BadmintonApp.Models;

namespace BadmintonApp.Services;

public interface ICourtService
{
    Task<List<Court>> GetFeaturedCourtsAsync();
    Task<List<Court>> GetNearbyCourtsAsync();
    Task<List<Court>> SearchCourtsAsync(string query);
    Task<Court?> GetCourtByIdAsync(int id);
}
