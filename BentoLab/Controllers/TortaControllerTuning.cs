using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace BentoLab.Controllers
{
    // Code tuning metode Dekoracija (POST). Svaka verzija je kopija prethodne s JEDNOM promjenom.
    // [NonAction] znači da ove metode nisu web akcije (ne mogu se pozvati preko URL-a), služe samo za mjerenje.
    public partial class TortaController
    {
        // TUNING 1: eliminacija zajedničkih podizraza (common subexpression elimination).
        // Uslovi !IsNullOrEmpty(slag), !IsNullOrEmpty(dodaci) i (ukrasi != null) su se računali dva puta.
        // Sada se svaki izračuna jednom, u bool varijablu, i ta vrijednost se koristi na oba mjesta.
        [NonAction]
        public IActionResult Dekoracija1(List<string> ukrasi, string slag, string dodaci, string napomena)
        {
            string okus = TempData["IzabraniOkus"]?.ToString() ?? "Bueno";
            string oblik = TempData["IzabraniOblik"]?.ToString() ?? "Krug";
            string boja = TempData["IzabranaBoja"]?.ToString() ?? "Preporuka slastičara";

            bool imaUkrase = ukrasi != null && ukrasi.Any();
            bool imaSlag = !string.IsNullOrEmpty(slag);
            bool imaDodatke = !string.IsNullOrEmpty(dodaci);

            TempData["IzabraniUkrasi"] = imaUkrase ? string.Join(", ", ukrasi) : "Nema ukrasa";
            TempData["IzabraniSlag"] = imaSlag ? slag : "Ništa";
            TempData["IzabraniDodaci"] = imaDodatke ? dodaci : "Ništa od ponuđenog";
            TempData["Napomena"] = napomena;

            double osnovnaCijena = 20.0;
            if (okus == "Bueno" || okus == "Nutella") osnovnaCijena = 22.0;
            else if (okus == "Raffaelo") osnovnaCijena = 23.0;
            else if (okus == "Berry pistachio") osnovnaCijena = 25.0;

            double dodatnaCijena = 0;
            if (imaUkrase)
            {
                foreach (var ukras in ukrasi)
                {
                    if (ukras == "Perlice" || ukras == "Šljokice") dodatnaCijena += 1.0;
                    else if (ukras == "Cvijeće") dodatnaCijena += 2.0;
                    else if (ukras == "Mašnice") dodatnaCijena += 3.0;
                    else if (ukras == "Figurica") dodatnaCijena += 5.0;
                }
            }
            if (imaSlag && slag != "Ništa") dodatnaCijena += 1.0;
            if (imaDodatke && dodaci != "Ništa od ponuđenog") dodatnaCijena += 1.0;

            double koeficijent = 1.25;
            double konacnaCijena = (osnovnaCijena + dodatnaCijena) * koeficijent;

            TempData["OsnovnaCijena"] = osnovnaCijena.ToString("F2", CultureInfo.InvariantCulture);
            TempData["DodatnoCijena"] = dodatnaCijena.ToString("F2", CultureInfo.InvariantCulture);
            TempData["Koeficijent"] = koeficijent.ToString("F2", CultureInfo.InvariantCulture);
            TempData["UkupnaCijenaKonacna"] = konacnaCijena.ToString("F2", CultureInfo.InvariantCulture);

            TempData.Keep();
            return RedirectToAction(nameof(Procjena));
        }

        // TUNING 2: zamjena skupe operacije jeftinijom.
        // LINQ metoda ukrasi.Any() pravi enumerator, a ukrasi.Count > 0 samo čita broj elemenata.
        // foreach je zamijenjen petljom for s indeksom (nema enumeratora ni provjere izmjene liste).
        [NonAction]
        public IActionResult Dekoracija2(List<string> ukrasi, string slag, string dodaci, string napomena)
        {
            string okus = TempData["IzabraniOkus"]?.ToString() ?? "Bueno";
            string oblik = TempData["IzabraniOblik"]?.ToString() ?? "Krug";
            string boja = TempData["IzabranaBoja"]?.ToString() ?? "Preporuka slastičara";

            bool imaUkrase = ukrasi != null && ukrasi.Count > 0;
            bool imaSlag = !string.IsNullOrEmpty(slag);
            bool imaDodatke = !string.IsNullOrEmpty(dodaci);

            TempData["IzabraniUkrasi"] = imaUkrase ? string.Join(", ", ukrasi) : "Nema ukrasa";
            TempData["IzabraniSlag"] = imaSlag ? slag : "Ništa";
            TempData["IzabraniDodaci"] = imaDodatke ? dodaci : "Ništa od ponuđenog";
            TempData["Napomena"] = napomena;

            double osnovnaCijena = 20.0;
            if (okus == "Bueno" || okus == "Nutella") osnovnaCijena = 22.0;
            else if (okus == "Raffaelo") osnovnaCijena = 23.0;
            else if (okus == "Berry pistachio") osnovnaCijena = 25.0;

            double dodatnaCijena = 0;
            if (imaUkrase)
            {
                for (int i = 0; i < ukrasi.Count; i++)
                {
                    string ukras = ukrasi[i];
                    if (ukras == "Perlice" || ukras == "Šljokice") dodatnaCijena += 1.0;
                    else if (ukras == "Cvijeće") dodatnaCijena += 2.0;
                    else if (ukras == "Mašnice") dodatnaCijena += 3.0;
                    else if (ukras == "Figurica") dodatnaCijena += 5.0;
                }
            }
            if (imaSlag && slag != "Ništa") dodatnaCijena += 1.0;
            if (imaDodatke && dodaci != "Ništa od ponuđenog") dodatnaCijena += 1.0;

            double koeficijent = 1.25;
            double konacnaCijena = (osnovnaCijena + dodatnaCijena) * koeficijent;

            TempData["OsnovnaCijena"] = osnovnaCijena.ToString("F2", CultureInfo.InvariantCulture);
            TempData["DodatnoCijena"] = dodatnaCijena.ToString("F2", CultureInfo.InvariantCulture);
            TempData["Koeficijent"] = koeficijent.ToString("F2", CultureInfo.InvariantCulture);
            TempData["UkupnaCijenaKonacna"] = konacnaCijena.ToString("F2", CultureInfo.InvariantCulture);

            TempData.Keep();
            return RedirectToAction(nameof(Procjena));
        }

        // TUNING 3: lanac if / else if zamijenjen switch izrazom.
        // Kompajler switch nad stringovima pretvara u jedno poređenje po hash vrijednosti, umjesto
        // da string poredi redom s jednom po jednom konstantom.
        [NonAction]
        public IActionResult Dekoracija3(List<string> ukrasi, string slag, string dodaci, string napomena)
        {
            string okus = TempData["IzabraniOkus"]?.ToString() ?? "Bueno";
            string oblik = TempData["IzabraniOblik"]?.ToString() ?? "Krug";
            string boja = TempData["IzabranaBoja"]?.ToString() ?? "Preporuka slastičara";

            bool imaUkrase = ukrasi != null && ukrasi.Count > 0;
            bool imaSlag = !string.IsNullOrEmpty(slag);
            bool imaDodatke = !string.IsNullOrEmpty(dodaci);

            TempData["IzabraniUkrasi"] = imaUkrase ? string.Join(", ", ukrasi) : "Nema ukrasa";
            TempData["IzabraniSlag"] = imaSlag ? slag : "Ništa";
            TempData["IzabraniDodaci"] = imaDodatke ? dodaci : "Ništa od ponuđenog";
            TempData["Napomena"] = napomena;

            double osnovnaCijena = okus switch
            {
                "Bueno" or "Nutella" => 22.0,
                "Raffaelo" => 23.0,
                "Berry pistachio" => 25.0,
                _ => 20.0
            };

            double dodatnaCijena = 0;
            if (imaUkrase)
            {
                for (int i = 0; i < ukrasi.Count; i++)
                {
                    dodatnaCijena += ukrasi[i] switch
                    {
                        "Perlice" or "Šljokice" => 1.0,
                        "Cvijeće" => 2.0,
                        "Mašnice" => 3.0,
                        "Figurica" => 5.0,
                        _ => 0.0
                    };
                }
            }
            if (imaSlag && slag != "Ništa") dodatnaCijena += 1.0;
            if (imaDodatke && dodaci != "Ništa od ponuđenog") dodatnaCijena += 1.0;

            double koeficijent = 1.25;
            double konacnaCijena = (osnovnaCijena + dodatnaCijena) * koeficijent;

            TempData["OsnovnaCijena"] = osnovnaCijena.ToString("F2", CultureInfo.InvariantCulture);
            TempData["DodatnoCijena"] = dodatnaCijena.ToString("F2", CultureInfo.InvariantCulture);
            TempData["Koeficijent"] = koeficijent.ToString("F2", CultureInfo.InvariantCulture);
            TempData["UkupnaCijenaKonacna"] = konacnaCijena.ToString("F2", CultureInfo.InvariantCulture);

            TempData.Keep();
            return RedirectToAction(nameof(Procjena));
        }
    
        private const double PodrazumijevanaOsnovnaCijena = 20.0;
        private const double CijenaSlaga = 1.0;
        private const double CijenaDodatka = 1.0;
        private const double KoeficijentCijene = 1.25;

        private static readonly Dictionary<string, double> CijeneOkusa = new()
        {
            ["Bueno"] = 22.0,
            ["Nutella"] = 22.0,
            ["Raffaelo"] = 23.0,
            ["Berry pistachio"] = 25.0
        };

        private static readonly Dictionary<string, double> CijeneUkrasa = new()
        {
            ["Perlice"] = 1.0,
            ["Šljokice"] = 1.0,
            ["Cvijeće"] = 2.0,
            ["Mašnice"] = 3.0,
            ["Figurica"] = 5.0
        };

        [NonAction]
        public IActionResult DekoracijaRefaktorisano(
            List<string> ukrasi,
            string slag,
            string dodaci,
            string napomena)
        {
            string okus = TempData["IzabraniOkus"]?.ToString() ?? "Bueno";

            bool imaUkrase = ukrasi != null && ukrasi.Count > 0;
            bool imaSlag = !string.IsNullOrEmpty(slag);
            bool imaDodatke = !string.IsNullOrEmpty(dodaci);

            TempData["IzabraniUkrasi"] = imaUkrase ? string.Join(", ", ukrasi) : "Nema ukrasa";
            TempData["IzabraniSlag"] = imaSlag ? slag : "Ništa";
            TempData["IzabraniDodaci"] = imaDodatke ? dodaci : "Ništa od ponuđenog";
            TempData["Napomena"] = napomena;

            double osnovnaCijena = IzracunajOsnovnuCijenu(okus);
            double dodatnaCijena = IzracunajDodatnuCijenu(
                ukrasi,
                imaUkrase,
                imaSlag && slag != "Ništa",
                imaDodatke && dodaci != "Ništa od ponuđenog");
            double konacnaCijena = (osnovnaCijena + dodatnaCijena) * KoeficijentCijene;

            UpisiCijene(osnovnaCijena, dodatnaCijena, konacnaCijena);

            TempData.Keep();
            return RedirectToAction(nameof(Procjena));
        }

        private static double IzracunajOsnovnuCijenu(string okus) =>
            CijeneOkusa.TryGetValue(okus, out double cijena)
                ? cijena
                : PodrazumijevanaOsnovnaCijena;

        private static double IzracunajDodatnuCijenu(
            List<string> ukrasi,
            bool imaUkrase,
            bool dodatiSlag,
            bool dodatiDodatak)
        {
            double dodatna = 0.0;

            if (imaUkrase)
            {
                for (int i = 0; i < ukrasi.Count; i++)
                {
                    if (CijeneUkrasa.TryGetValue(ukrasi[i], out double cijenaUkrasa))
                    {
                        dodatna += cijenaUkrasa;
                    }
                }
            }

            if (dodatiSlag) dodatna += CijenaSlaga;
            if (dodatiDodatak) dodatna += CijenaDodatka;

            return dodatna;
        }

        private void UpisiCijene(double osnovnaCijena, double dodatnaCijena, double konacnaCijena)
        {
            TempData["OsnovnaCijena"] = osnovnaCijena.ToString("F2", CultureInfo.InvariantCulture);
            TempData["DodatnoCijena"] = dodatnaCijena.ToString("F2", CultureInfo.InvariantCulture);
            TempData["Koeficijent"] = KoeficijentCijene.ToString("F2", CultureInfo.InvariantCulture);
            TempData["UkupnaCijenaKonacna"] = konacnaCijena.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}