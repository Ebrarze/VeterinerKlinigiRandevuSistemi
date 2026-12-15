using VeterinerKlinigi.Web.Models.Entities;

namespace VeterinerKlinigi.Web.Models.ViewModels;

public class HomeIndexViewModel
{
    public KlinikBilgi? Klinik { get; set; }
    public List<Hizmet> Hizmetler { get; set; } = new();
    public int VeterinerSayisi { get; set; }
}
