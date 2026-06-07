namespace WebApplication.Profiles
{
    public class PlatformsProfile : AutoMapper.Profile
    {
       public PlatformsProfile() 
        {
            // Source -> Target
            CreateMap<Models.Platform, DTOs.PlatformReadDTO>();
            CreateMap<DTOs.PlatformCreateDTO, Models.Platform>();
        }
    }
}
