using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Web.Data;
using VeterinerKlinigi.Web.Models.DTOs;
using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Services;

public class RandevuService : IRandevuService
{
    private readonly AppDbContext _context;

    public RandevuService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CakismaVarMiAsync(int veterinerId, DateTime tarih, TimeSpan baslangicSaati, int sureDakika)
    {
        var bitisSaati = baslangicSaati.Add(TimeSpan.FromMinutes(sureDakika));
        var hedefTarih = tarih.Date;

        return await _context.Randevular.AnyAsync(r =>
            r.VeterinerId == veterinerId &&
            r.RandevuTarihi.Date == hedefTarih &&
            r.Durum != RandevuDurumu.Reddedildi &&
            r.Durum != RandevuDurumu.IptalEdildi &&
            baslangicSaati < r.BitisSaati &&
            bitisSaati > r.BaslangicSaati);
    }

    public async Task<List<UygunSaatDto>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih)
    {
        var sonuc = new List<UygunSaatDto>();
        var hedefTarih = tarih.Date;

        if (hedefTarih < DateTime.Today)
            return sonuc;

        var hizmet = await _context.Hizmetler
            .FirstOrDefaultAsync(h => h.Id == hizmetId && h.AktifMi);

        if (hizmet == null)
            return sonuc;

        var gun = hedefTarih.DayOfWeek;

        var veterinerler = await _context.Veterinerler
            .Include(v => v.CalismaSaatleri)
            .Include(v => v.VeterinerHizmetler)
            .Where(v => v.AktifMi &&
                        v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId) &&
                        v.CalismaSaatleri.Any(cs => cs.Gun == gun && cs.MusaitMi))
            .ToListAsync();

        var veterinerIdleri = veterinerler.Select(v => v.Id).ToList();

        var mevcutRandevular = await _context.Randevular
            .Where(r => veterinerIdleri.Contains(r.VeterinerId) &&
                        r.RandevuTarihi.Date == hedefTarih &&
                        r.Durum != RandevuDurumu.Reddedildi &&
                        r.Durum != RandevuDurumu.IptalEdildi)
            .ToListAsync();

        var hizmetSuresi = TimeSpan.FromMinutes(hizmet.SureDakika);
        var adim = TimeSpan.FromMinutes(30);
        var simdi = DateTime.Now.TimeOfDay;

        foreach (var vet in veterinerler)
        {
            var calismaSaatleri = vet.CalismaSaatleri
                .Where(cs => cs.Gun == gun && cs.MusaitMi)
                .OrderBy(cs => cs.BaslangicSaati);

            var vetRandevulari = mevcutRandevular
                .Where(r => r.VeterinerId == vet.Id)
                .ToList();

            foreach (var cs in calismaSaatleri)
            {
                var slotBaslangic = cs.BaslangicSaati;

                while (slotBaslangic.Add(hizmetSuresi) <= cs.BitisSaati)
                {
                    var slotBitis = slotBaslangic.Add(hizmetSuresi);

                    bool gecmisSaatMi = hedefTarih == DateTime.Today && slotBaslangic <= simdi;
                    bool cakismaVar = vetRandevulari.Any(r =>
                        slotBaslangic < r.BitisSaati && slotBitis > r.BaslangicSaati);

                    if (!gecmisSaatMi && !cakismaVar)
                    {
                        sonuc.Add(new UygunSaatDto
                        {
                            VeterinerId = vet.Id,
                            VeterinerAdSoyad = vet.AdSoyad,
                            UzmanlikAlani = vet.UzmanlikAlani,
                            Tarih = hedefTarih,
                            BaslangicSaati = slotBaslangic,
                            BitisSaati = slotBitis
                        });
                    }

                    slotBaslangic = slotBaslangic.Add(adim);
                }
            }
        }

        return sonuc
            .OrderBy(s => s.BaslangicSaati)
            .ThenBy(s => s.VeterinerAdSoyad)
            .ToList();
    }

    public async Task<RandevuSonucDto> RandevuOlusturAsync(string sahipUserId, RandevuOlusturDto dto)
    {
        var hedefTarih = dto.RandevuTarihi.Date;

        if (hedefTarih < DateTime.Today || (hedefTarih == DateTime.Today && dto.BaslangicSaati <= DateTime.Now.TimeOfDay))
        {
            return new RandevuSonucDto { Basarili = false, Mesaj = "Geçmiş bir tarih veya saate randevu alınamaz." };
        }

        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == dto.EvcilHayvanId && e.SahipId == sahipUserId);

        if (hayvan == null)
        {
            return new RandevuSonucDto { Basarili = false, Mesaj = "Seçilen evcil hayvan bulunamadı veya size ait değil." };
        }

        var hizmet = await _context.Hizmetler
            .FirstOrDefaultAsync(h => h.Id == dto.HizmetId && h.AktifMi);

        if (hizmet == null)
        {
            return new RandevuSonucDto { Basarili = false, Mesaj = "Seçilen hizmet aktif değil veya bulunamadı." };
        }

        var veteriner = await _context.Veterinerler
            .Include(v => v.VeterinerHizmetler)
            .Include(v => v.CalismaSaatleri)
            .FirstOrDefaultAsync(v => v.Id == dto.VeterinerId && v.AktifMi);

        if (veteriner == null)
        {
            return new RandevuSonucDto { Basarili = false, Mesaj = "Seçilen veteriner hekim bulunamadı." };
        }

        if (!veteriner.VeterinerHizmetler.Any(vh => vh.HizmetId == dto.HizmetId))
        {
            return new RandevuSonucDto { Basarili = false, Mesaj = "Seçilen veteriner hekim bu hizmeti vermemektedir." };
        }

        var bitisSaati = dto.BaslangicSaati.Add(TimeSpan.FromMinutes(hizmet.SureDakika));
        var gun = hedefTarih.DayOfWeek;

        bool calismaSaatindeMi = veteriner.CalismaSaatleri.Any(cs =>
            cs.Gun == gun &&
            cs.MusaitMi &&
            dto.BaslangicSaati >= cs.BaslangicSaati &&
            bitisSaati <= cs.BitisSaati);

        if (!calismaSaatindeMi)
        {
            return new RandevuSonucDto { Basarili = false, Mesaj = "Seçilen saat veteriner hekimin çalışma saatleri dışındadır." };
        }

        if (await CakismaVarMiAsync(dto.VeterinerId, hedefTarih, dto.BaslangicSaati, hizmet.SureDakika))
        {
            return new RandevuSonucDto { Basarili = false, Mesaj = "Seçilen hekim bu tarih ve saat aralığında başka bir randevu ile çakışıyor." };
        }

        var randevu = new Randevu
        {
            EvcilHayvanId = dto.EvcilHayvanId,
            VeterinerId = dto.VeterinerId,
            HizmetId = dto.HizmetId,
            RandevuTarihi = hedefTarih,
            BaslangicSaati = dto.BaslangicSaati,
            BitisSaati = bitisSaati,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Durum = RandevuDurumu.Bekliyor,
            OlusturulmaTarihi = DateTime.Now
        };

        _context.Randevular.Add(randevu);
        await _context.SaveChangesAsync();

        return new RandevuSonucDto
        {
            Basarili = true,
            Mesaj = "Randevunuz 'Bekliyor' durumunda başarıyla oluşturuldu.",
            RandevuId = randevu.Id
        };
    }
}