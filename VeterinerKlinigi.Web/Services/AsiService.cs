using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.DTOs;

namespace VeterinerKlinigi.Web.Services;

public class AsiService : IAsiService
{
    private readonly AppDbContext _context;

    public AsiService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AsiTakvimiDto>> AsiTakviminiGetirAsync(string sahipUserId, string hayvanAdi)
    {
        var bugun = DateTime.Today;

        var sorgu = _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .Where(a => a.EvcilHayvan != null && a.EvcilHayvan.SahipId == sahipUserId);

        if (!string.IsNullOrWhiteSpace(hayvanAdi))
        {
            var aranan = hayvanAdi.Trim().ToLower();
            sorgu = sorgu.Where(a => a.EvcilHayvan!.Ad.ToLower().Contains(aranan));
        }

        return await sorgu
            .OrderByDescending(a => a.YapildigiTarih)
            .Select(a => new AsiTakvimiDto
            {
                AsiKaydiId = a.Id,
                EvcilHayvanAdi = a.EvcilHayvan!.Ad,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                YaklasanMi = a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value.Date >= bugun,
                Notlar = a.Notlar
            })
            .ToListAsync();
    }
}