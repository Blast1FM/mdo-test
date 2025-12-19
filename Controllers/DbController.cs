using mdo_test.Models;
using mdo_test.Services;
using Microsoft.AspNetCore.Mvc;

namespace mdo_test.Controllers;

public class DbController : Controller
{
    private readonly IDbVersionService _dbVersionService;

    public DbController(IDbVersionService dbVersionService)
    {
        _dbVersionService = dbVersionService;
    }

    public IActionResult Index()
    {
        return View(new VersionViewModel());
    }

    [HttpGet]
    public IActionResult GetVersion()
    {
        var model = new VersionViewModel();

        try
        {
            model.SqlVersion = _dbVersionService.GetVersion();
        }
        catch (Exception ex)
        {
            model.ErrorMessage = $"Error retrieving version: {ex.Message}";
        }

        return View("Index", model);
    }
}