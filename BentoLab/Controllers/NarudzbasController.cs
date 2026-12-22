using BentoLab.Data;
using BentoLab.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims; // Omogućava prepoznavanje prijavljenog korisnika Amre
using System.Threading.Tasks;

namespace BentoLab.Controllers
{
    public class NarudzbasController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const string NacinDostava = "DOSTAVA";
        private const string EmailPodrazumijevanogKorisnika = "amerdzanic1@etf.unsa.ba";
        private const string PorukaPraznaTabelaKorisnika = "Greška: Tabela sa korisnicima (Users) je potpuno prazna u bazi!";
        private const double HitnaNarudzbaDana = 3;
        private const double KoeficijentHitneNarudzbe = 1.5;
        private const double KoeficijentObicneNarudzbe = 1.0;

        public NarudzbasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Narudzbas
        // Prikazuje tabelu sa svim narudžbama
        public async Task<IActionResult> Index()
        {
            var narudzbe = await _context.Narudzbe
                .Include(n => n.Korisnik)
                .Include(n => n.Stavke)
                .OrderByDescending(n => n.NarudzbaID)
                .ToListAsync();

            foreach (var narudzba in narudzbe)
            {
                if (narudzba.UkupnaCijena == 0 &&
                    narudzba.Stavke != null &&
                    narudzba.Stavke.Any())
                {
                    double ukupnaCijena = 0;

                    foreach (var stavka in narudzba.Stavke)
                    {
                        if (stavka.Kolicina > 0 &&
                            stavka.CijenaStavke >= 0)
                        {
                            ukupnaCijena +=
                                stavka.Kolicina * stavka.CijenaStavke;
                        }
                    }

                    narudzba.UkupnaCijena = ukupnaCijena;
                }
            }

            return View(narudzbe);
        }
        public async Task<IActionResult> Index1()
        {
            var narudzbe = await _context.Narudzbe
                .Include(n => n.Korisnik)
                .Include(n => n.Stavke)
                .OrderByDescending(n => n.NarudzbaID)
                .ToListAsync();

            foreach (var narudzba in narudzbe)
            {
                if (narudzba.UkupnaCijena == 0 &&
                    narudzba.Stavke != null)
                {
                    double ukupnaCijena = 0;

                    foreach (var stavka in narudzba.Stavke)
                    {
                        if (stavka.Kolicina > 0 &&
                            stavka.CijenaStavke >= 0)
                        {
                            ukupnaCijena +=
                                stavka.Kolicina * stavka.CijenaStavke;
                        }
                    }

                    narudzba.UkupnaCijena = ukupnaCijena;
                }
            }

            return View(narudzbe);
        }

        public async Task<IActionResult> Index2()
        {
            var narudzbe = await _context.Narudzbe
                .AsNoTracking()
                .Include(n => n.Korisnik)
                .Include(n => n.Stavke)
                .OrderByDescending(n => n.NarudzbaID)
                .ToListAsync();

            foreach (var narudzba in narudzbe)
            {
                if (narudzba.UkupnaCijena == 0 &&
                    narudzba.Stavke != null)
                {
                    double ukupnaCijena = 0;

                    foreach (var stavka in narudzba.Stavke)
                    {
                        if (stavka.Kolicina > 0 &&
                            stavka.CijenaStavke >= 0)
                        {
                            ukupnaCijena +=
                                stavka.Kolicina * stavka.CijenaStavke;
                        }
                    }

                    narudzba.UkupnaCijena = ukupnaCijena;
                }
            }

            return View(narudzbe);
        }
        public async Task<IActionResult> Index3()
        {
            var narudzbe = await _context.Narudzbe
                .AsNoTracking()
                .Include(n => n.Korisnik)
                .Include(n => n.Stavke)
                .ToListAsync();

            narudzbe.Sort((a, b) =>
                b.NarudzbaID.CompareTo(a.NarudzbaID));

            foreach (var narudzba in narudzbe)
            {
                if (narudzba.UkupnaCijena == 0 &&
                    narudzba.Stavke != null)
                {
                    double ukupnaCijena = 0;

                    foreach (var stavka in narudzba.Stavke)
                    {
                        if (stavka.Kolicina > 0 &&
                            stavka.CijenaStavke >= 0)
                        {
                            ukupnaCijena +=
                                stavka.Kolicina * stavka.CijenaStavke;
                        }
                    }

                    narudzba.UkupnaCijena = ukupnaCijena;
                }
            }

            return View(narudzbe);
        }
        public async Task<IActionResult> Index4()
        {
            var narudzbe = await _context.Narudzbe
                .AsNoTracking()
                .Include(n => n.Korisnik)
                .Include(n => n.Stavke)
                .ToListAsync();

            narudzbe.Sort((a, b) =>
                b.NarudzbaID.CompareTo(a.NarudzbaID));

            foreach (var narudzba in narudzbe)
            {
                if (narudzba.UkupnaCijena == 0 &&
                    narudzba.Stavke != null)
                {
                    narudzba.UkupnaCijena =
                        IzracunajUkupnuCijenu(narudzba.Stavke);
                }
            }

            return View(narudzbe);
        }

        private static double IzracunajUkupnuCijenu(
            List<StavkaNarudzbe> stavke)
        {
            double sumaIspravnihStavki = 0;

            foreach (var stavka in stavke)
            {
                if (JeLiStavkaIspravna(stavka))
                {
                    sumaIspravnihStavki +=
                        stavka.Kolicina * stavka.CijenaStavke;
                }
            }

            return sumaIspravnihStavki;
        }

        private static bool JeLiStavkaIspravna(
            StavkaNarudzbe stavka)
        {
            return stavka.Kolicina > 0 &&
                   stavka.CijenaStavke >= 0;
        }
        // GET: Narudzbas/Create
        // Otvara formu za kreiranje nove narudžbe
        [Authorize]
        public IActionResult Create()
        {
            ViewBag.TrenutniDatum = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
            return View();
        }

        // POST: Narudzbas/Create
        // Izvršava se klikom na dugme "Potvrdi i kreiraj narudžbu"
        // POST: Narudzbas/Create
        // Izvršava se klikom na dugme "Potvrdi i kreiraj narudžbu"
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(DateTime datumPreuzimanja, string nacinPreuzimanjaStr)
        {
            return await Create4(datumPreuzimanja, nacinPreuzimanjaStr);
        }
        // TUNING 1: AsNoTracking() na upitima za korisnike (entiteti se ne prate u change trackeru)
        internal async Task<IActionResult> Create1(DateTime datumPreuzimanja, string nacinPreuzimanjaStr)
        {
            try
            {
                NacinPreuzimanja nacin = nacinPreuzimanjaStr == "DOSTAVA" ? NacinPreuzimanja.DOSTAVA : NacinPreuzimanja.LICNO_PREUZIMANJE;

                while (datumPreuzimanja.DayOfWeek == DayOfWeek.Sunday || datumPreuzimanja.DayOfYear == 1)
                {
                    datumPreuzimanja = datumPreuzimanja.AddDays(1);
                }

                double koeficijentSlozenosti = (datumPreuzimanja - DateTime.Now).TotalDays < 3 ? 1.5 : 1.0;

                string trenutniKorisnikIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int stvarniKorisnikId = 0;

                if (!string.IsNullOrEmpty(trenutniKorisnikIdStr))
                {
                    int.TryParse(trenutniKorisnikIdStr, out stvarniKorisnikId);
                }

                if (stvarniKorisnikId == 0)
                {
                    var korisnikPoEmailu = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == "amerdzanic1@etf.unsa.ba");
                    if (korisnikPoEmailu != null)
                    {
                        stvarniKorisnikId = korisnikPoEmailu.Id;
                    }
                    else
                    {
                        var biloKojiKorisnik = await _context.Users.AsNoTracking().FirstOrDefaultAsync();
                        if (biloKojiKorisnik != null)
                        {
                            stvarniKorisnikId = biloKojiKorisnik.Id;
                        }
                        else
                        {
                            return Content("Greška: Tabela sa korisnicima (Users) je potpuno prazna u bazi!");
                        }
                    }
                }

                var novaNarudzba = new Narudzba
                {
                    KorisnikID = stvarniKorisnikId,
                    DatumNarudzbe = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                    DatumPreuzimanja = DateTime.SpecifyKind(datumPreuzimanja, DateTimeKind.Utc),
                    NacinPreuzimanja = nacin,
                    Status = StatusNarudzbe.KREIRANA,
                    UkupnaCijena = 0,
                    KoeficijentSlozenosti = koeficijentSlozenosti
                };

                _context.Narudzbe.Add(novaNarudzba);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return Content($"Greška prilikom kreiranja narudžbe: {ex.Message} -> {ex.InnerException?.Message}");
            }
        }
        // TUNING 2: projekcija Select(u => u.Id) (dohvata se samo Id, a ne cijeli korisnik)
        internal async Task<IActionResult> Create2(DateTime datumPreuzimanja, string nacinPreuzimanjaStr)
        {
            try
            {
                NacinPreuzimanja nacin = nacinPreuzimanjaStr == "DOSTAVA" ? NacinPreuzimanja.DOSTAVA : NacinPreuzimanja.LICNO_PREUZIMANJE;

                while (datumPreuzimanja.DayOfWeek == DayOfWeek.Sunday || datumPreuzimanja.DayOfYear == 1)
                {
                    datumPreuzimanja = datumPreuzimanja.AddDays(1);
                }

                double koeficijentSlozenosti = (datumPreuzimanja - DateTime.Now).TotalDays < 3 ? 1.5 : 1.0;

                string trenutniKorisnikIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int stvarniKorisnikId = 0;

                if (!string.IsNullOrEmpty(trenutniKorisnikIdStr))
                {
                    int.TryParse(trenutniKorisnikIdStr, out stvarniKorisnikId);
                }

                if (stvarniKorisnikId == 0)
                {
                    int idPoEmailu = await _context.Users.AsNoTracking()
                        .Where(u => u.Email == "amerdzanic1@etf.unsa.ba")
                        .Select(u => u.Id)
                        .FirstOrDefaultAsync();

                    if (idPoEmailu != 0)
                    {
                        stvarniKorisnikId = idPoEmailu;
                    }
                    else
                    {
                        int idBilokojeg = await _context.Users.AsNoTracking()
                            .Select(u => u.Id)
                            .FirstOrDefaultAsync();

                        if (idBilokojeg != 0)
                        {
                            stvarniKorisnikId = idBilokojeg;
                        }
                        else
                        {
                            return Content("Greška: Tabela sa korisnicima (Users) je potpuno prazna u bazi!");
                        }
                    }
                }

                var novaNarudzba = new Narudzba
                {
                    KorisnikID = stvarniKorisnikId,
                    DatumNarudzbe = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                    DatumPreuzimanja = DateTime.SpecifyKind(datumPreuzimanja, DateTimeKind.Utc),
                    NacinPreuzimanja = nacin,
                    Status = StatusNarudzbe.KREIRANA,
                    UkupnaCijena = 0,
                    KoeficijentSlozenosti = koeficijentSlozenosti
                };

                _context.Narudzbe.Add(novaNarudzba);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return Content($"Greška prilikom kreiranja narudžbe: {ex.Message} -> {ex.InnerException?.Message}");
            }
        }
        // TUNING 3: jedan upit umjesto dva (korisnik s emailom je prvi, inače bilo koji)
        internal async Task<IActionResult> Create3(DateTime datumPreuzimanja, string nacinPreuzimanjaStr)
        {
            try
            {
                NacinPreuzimanja nacin = nacinPreuzimanjaStr == "DOSTAVA" ? NacinPreuzimanja.DOSTAVA : NacinPreuzimanja.LICNO_PREUZIMANJE;

                while (datumPreuzimanja.DayOfWeek == DayOfWeek.Sunday || datumPreuzimanja.DayOfYear == 1)
                {
                    datumPreuzimanja = datumPreuzimanja.AddDays(1);
                }

                double koeficijentSlozenosti = (datumPreuzimanja - DateTime.Now).TotalDays < 3 ? 1.5 : 1.0;

                string trenutniKorisnikIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int stvarniKorisnikId = 0;

                if (!string.IsNullOrEmpty(trenutniKorisnikIdStr))
                {
                    int.TryParse(trenutniKorisnikIdStr, out stvarniKorisnikId);
                }

                if (stvarniKorisnikId == 0)
                {
                    stvarniKorisnikId = await _context.Users.AsNoTracking()
                        .OrderByDescending(u => u.Email == "amerdzanic1@etf.unsa.ba")
                        .Select(u => u.Id)
                        .FirstOrDefaultAsync();

                    if (stvarniKorisnikId == 0)
                    {
                        return Content("Greška: Tabela sa korisnicima (Users) je potpuno prazna u bazi!");
                    }
                }

                var novaNarudzba = new Narudzba
                {
                    KorisnikID = stvarniKorisnikId,
                    DatumNarudzbe = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                    DatumPreuzimanja = DateTime.SpecifyKind(datumPreuzimanja, DateTimeKind.Utc),
                    NacinPreuzimanja = nacin,
                    Status = StatusNarudzbe.KREIRANA,
                    UkupnaCijena = 0,
                    KoeficijentSlozenosti = koeficijentSlozenosti
                };

                _context.Narudzbe.Add(novaNarudzba);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return Content($"Greška prilikom kreiranja narudžbe: {ex.Message} -> {ex.InnerException?.Message}");
            }
        }
        // REFAKTORING: finalna verzija, kratka glavna metoda + pomoćne metode
        internal async Task<IActionResult> Create4(DateTime datumPreuzimanja, string nacinPreuzimanjaStr)
        {
            try
            {
                NacinPreuzimanja nacin = OdrediNacinPreuzimanja(nacinPreuzimanjaStr);
                datumPreuzimanja = PomjeriNaRadniDan(datumPreuzimanja);
                double koeficijentSlozenosti = IzracunajKoeficijentSlozenosti(datumPreuzimanja);

                int korisnikId = await OdrediKorisnikIdAsync();
                if (korisnikId == 0)
                    return Content(PorukaPraznaTabelaKorisnika);

                await SnimiNarudzbuAsync(korisnikId, datumPreuzimanja, nacin, koeficijentSlozenosti);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return Content($"Greška prilikom kreiranja narudžbe: {ex.Message} -> {ex.InnerException?.Message}");
            }
        }

        private static NacinPreuzimanja OdrediNacinPreuzimanja(string nacinPreuzimanjaStr)
        {
            return nacinPreuzimanjaStr == NacinDostava ? NacinPreuzimanja.DOSTAVA : NacinPreuzimanja.LICNO_PREUZIMANJE;
        }

        private static bool JeNeradniDan(DateTime datum)
        {
            return datum.DayOfWeek == DayOfWeek.Sunday || datum.DayOfYear == 1;
        }

        private static DateTime PomjeriNaRadniDan(DateTime datum)
        {
            while (JeNeradniDan(datum))
            {
                datum = datum.AddDays(1);
            }

            return datum;
        }

        private static double IzracunajKoeficijentSlozenosti(DateTime datumPreuzimanja)
        {
            bool jeHitna = (datumPreuzimanja - DateTime.Now).TotalDays < HitnaNarudzbaDana;
            return jeHitna ? KoeficijentHitneNarudzbe : KoeficijentObicneNarudzbe;
        }

        private async Task<int> OdrediKorisnikIdAsync()
        {
            string claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int korisnikId = 0;

            if (!string.IsNullOrEmpty(claimId))
            {
                int.TryParse(claimId, out korisnikId);
            }

            if (korisnikId == 0)
            {
                korisnikId = await _context.Users.AsNoTracking()
                    .OrderByDescending(u => u.Email == EmailPodrazumijevanogKorisnika)
                    .Select(u => u.Id)
                    .FirstOrDefaultAsync();
            }

            return korisnikId;
        }

        private async Task SnimiNarudzbuAsync(int korisnikId, DateTime datumPreuzimanja, NacinPreuzimanja nacin, double koeficijentSlozenosti)
        {
            var novaNarudzba = new Narudzba
            {
                KorisnikID = korisnikId,
                DatumNarudzbe = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                DatumPreuzimanja = DateTime.SpecifyKind(datumPreuzimanja, DateTimeKind.Utc),
                NacinPreuzimanja = nacin,
                Status = StatusNarudzbe.KREIRANA,
                UkupnaCijena = 0,
                KoeficijentSlozenosti = koeficijentSlozenosti
            };

            _context.Narudzbe.Add(novaNarudzba);
            await _context.SaveChangesAsync();
        }
    }
}