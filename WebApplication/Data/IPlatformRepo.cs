using WebApplication.Models;

namespace WebApplication.Data
{
    public interface IPlatformRepo
    {
        bool SaveChanges();
        IEnumerable<Models.Platform> GetAllPlatforms();
        Platform GetPlatformById(int id);
        void CreatePlatform(Platform plat);
    }
}
