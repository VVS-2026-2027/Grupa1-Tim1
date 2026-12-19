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
                if (narudzba.UkupnaCijena == 0 && narudzba.Stavke != null && narudzba.Stavke.Any())
                {
                    narudzba.UkupnaCijena = narudzba.Stavke.Sum(s => s.CijenaStavke);
                }
            }

            return View(narudzbe);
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(DateTime datumPreuzimanja, string nacinPreuzimanjaStr)
        {
            try
            {
                // Usklađivanje sa Enumom iz baze podataka: LICNO_PREUZIMANJE ili DOSTAVA
                NacinPreuzimanja nacin = nacinPreuzimanjaStr == "DOSTAVA" ? NacinPreuzimanja.DOSTAVA : NacinPreuzimanja.LICNO_PREUZIMANJE;

                // PROŠIRENJE 1 (petlja): pekara ne radi nedjeljom i 1. januara,
                // pa se datum preuzimanja pomjera na sljedeći radni dan
                while (datumPreuzimanja.DayOfWeek == DayOfWeek.Sunday || datumPreuzimanja.DayOfYear == 1)
                {
                    datumPreuzimanja = datumPreuzimanja.AddDays(1);
                }

                // PROŠIRENJE 2 (preračunavanje): hitne narudžbe (preuzimanje za manje od 3 dana)
                // imaju veći koeficijent složenosti
                double koeficijentSlozenosti = (datumPreuzimanja - DateTime.Now).TotalDays < 3 ? 1.5 : 1.0;

                // Pokušavamo dohvatiti ID trenutno logovanog korisnika iz sesije (Identity)
                string trenutniKorisnikIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int stvarniKorisnikId = 0;

                if (!string.IsNullOrEmpty(trenutniKorisnikIdStr))
                {
                    int.TryParse(trenutniKorisnikIdStr, out stvarniKorisnikId);
                }

                // Ako sesija nije pronađena, tražimo korisnika preko emaila koji je na ekranu
                if (stvarniKorisnikId == 0)
                {
                    var korisnikPoEmailu = await _context.Users.FirstOrDefaultAsync(u => u.Email == "amerdzanic1@etf.unsa.ba");
                    if (korisnikPoEmailu != null)
                    {
                        stvarniKorisnikId = korisnikPoEmailu.Id;
                    }
                    else
                    {
                        // Sigurnosni korak - ako nema tog emaila, uzmi prvog bilo kojeg korisnika iz baze
                        var biloKojiKorisnik = await _context.Users.FirstOrDefaultAsync();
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

                // Kreiramo objekat narudžbe sa ispravnim podacima i validnim KorisnikID-om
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

                // Dodavanje i spašavanje u PostgreSQL bazu podataka
                _context.Narudzbe.Add(novaNarudzba);
                await _context.SaveChangesAsync();

                // Umjesto ispisa teksta ili greške, ovaj kod automatski vraća na listu narudžbi
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return Content($"Greška prilikom kreiranja narudžbe: {ex.Message} -> {ex.InnerException?.Message}");
            }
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
    }
}