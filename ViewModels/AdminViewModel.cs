using Projet_Bloc4.Services.Interfaces;

public class AdminViewModel
{
    private readonly IServiceService _serviceService;
    private readonly ISiteService _siteService;

    public AdminViewModel(IServiceService serviceService, ISiteService siteService)
    {
        _serviceService = serviceService;
        _siteService = siteService;
    }
}