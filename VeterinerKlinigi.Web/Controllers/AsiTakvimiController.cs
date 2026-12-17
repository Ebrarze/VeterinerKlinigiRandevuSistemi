using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Web.Services;

namespace VeterinerKlinigi.Web.Controllers;

[Authorize(Roles = VeterinerKlinigi.Web.Data.Roller.Uye)]
public class AsiTakvimiController : Controller
{
    private readonly IAsiService _asiService;

    public AsiTakvimiController(IAsiService asiService)
    {
        _asiService = asiService;
    }

    // GET: /AsiTakvimi?hayvanAdi=Pamuk
    public async Task<IActionResult> Index(string? hayvanAdi)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        ViewBag.ArananHayvan = hayvanAdi;
        var asilar = await _asiService.AsiTakviminiGetirAsync(userId, hayvanAdi ?? string.Empty);

        return View(asilar);
    }
}