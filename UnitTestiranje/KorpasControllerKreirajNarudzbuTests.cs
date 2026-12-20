using BentoLab.Controllers;
using BentoLab.Data;
using BentoLab.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace UnitTestiranje
{
    [TestClass]
    public class KorpasControllerKreirajNarudzbuTests
    {
        private class LazniTempDataProvider : ITempDataProvider
        {
            public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
            public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
        }

        private static ApplicationDbContext NovaBaza()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        private static KorpasController NapraviKontroler(ApplicationDbContext ctx,
            string[]? nazivi, string[]? cijene, string? claimId = null)
        {
            var http = new DefaultHttpContext();
            if (claimId != null)
            {
                http.User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, claimId) }, "test"));
            }

            var kontroler = new KorpasController(ctx)
            {
                ControllerContext = new ControllerContext { HttpContext = http },
                TempData = new TempDataDictionary(http, new LazniTempDataProvider())
            };
            kontroler.TempData["NazivKreiraneTorte"] = nazivi;
            kontroler.TempData["CijenaKreiraneTorte"] = cijene;
            return kontroler;
        }

        // WHITE-BOX: Condition coverage + MC/DC + Statement + Branch
        // Slučaj: A = true (nazivi == null), ostali uslovi se ne evaluiraju. Putanja P1: 1-2-19
        [TestMethod]
        public void NaziviNull_NemaNarudzbe()
        {
            using var ctx = NovaBaza();
            var c = NapraviKontroler(ctx, null, new[] { "10.00" });

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0);

            Assert.AreEqual(0, ctx.Narudzbe.Count());
        }

        // WHITE-BOX: Condition coverage + MC/DC
        // Slučaj: A = false, B = true (cijene == null). Putanja P2: 1-2-3-19
        [TestMethod]
        public void CijeneNull_NemaNarudzbe()
        {
            using var ctx = NovaBaza();
            var c = NapraviKontroler(ctx, new[] { "Torta" }, null);

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0);

            Assert.AreEqual(0, ctx.Narudzbe.Count());
        }

        // WHITE-BOX: Condition coverage + MC/DC
        // Slučaj: A = false, B = false, C = true (nazivi.Length == 0). Putanja P3: 1-2-3-4-19
        [TestMethod]
        public void PrazanNiz_NemaNarudzbe()
        {
            using var ctx = NovaBaza();
            var c = NapraviKontroler(ctx, new string[0], new string[0]);

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0);

            Assert.AreEqual(0, ctx.Narudzbe.Count());
        }

        // WHITE-BOX: Statement + Branch + Basis path + Loop coverage (2 iteracije) + Data flow (korisnikId iz TryParse)
        // Slučaj: A = B = C = false, claim = "7", dvije stavke, ukupno 50 -> popust 2.50, dostava 5. Putanja P4
        [TestMethod]
        public void ClaimPostoji_DvijeStavke_KreiraNarudzbuISvaPolja()
        {
            using var ctx = NovaBaza();
            var c = NapraviKontroler(ctx, new[] { "A", "B" }, new[] { "20.00", "30.00" }, "7");

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.DOSTAVA, 5);

            var n = ctx.Narudzbe.Single();
            Assert.AreEqual(7, n.KorisnikID);
            Assert.AreEqual(StatusNarudzbe.KREIRANA, n.Status);
            Assert.AreEqual(NacinPreuzimanja.DOSTAVA, n.NacinPreuzimanja);
            Assert.AreEqual(1.25, n.KoeficijentSlozenosti);
            Assert.AreEqual(52.50, n.UkupnaCijena, 0.001);
            Assert.AreEqual(2, ctx.Torta.Count());
            Assert.AreEqual(2, ctx.StavkeNarudzbe.Count());
            Assert.IsNull(c.TempData["NazivKreiraneTorte"]);
            Assert.IsNull(c.TempData["CijenaKreiraneTorte"]);
        }

        // WHITE-BOX: Loop coverage
        // Slučaj: tačno 1 iteracija foreach i for petlje, iznos 10 < 50 -> bez popusta. Putanja P4
        [TestMethod]
        public void JednaStavka_BezPopusta()
        {
            using var ctx = NovaBaza();
            var c = NapraviKontroler(ctx, new[] { "A" }, new[] { "10.00" }, "7");

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0);

            Assert.AreEqual(10.00, ctx.Narudzbe.Single().UkupnaCijena, 0.001);
            Assert.AreEqual(1, ctx.StavkeNarudzbe.Count());
        }

        // WHITE-BOX: Branch + Data flow (korisnikId definisan u fallback-u)
        // Slučaj: nema claim-a, korisnikId == 0, prviKorisnik != null. Putanja P5
        [TestMethod]
        public void BezClaima_KoristiPrvogKorisnikaIzBaze()
        {
            using var ctx = NovaBaza();
            ctx.Users.Add(new Korisnik { Id = 42, KorisnikID = 42 });
            ctx.SaveChanges();
            var c = NapraviKontroler(ctx, new[] { "A" }, new[] { "10.00" });

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0);

            Assert.AreEqual(42, ctx.Narudzbe.Single().KorisnikID);
        }

        // WHITE-BOX: Branch coverage
        // Slučaj: nema claim-a, prazna tabela Users, prviKorisnik == null -> korisnikId ostaje 0. Putanja P6
        [TestMethod]
        public void BezClaima_BezKorisnika_KorisnikIdJeNula()
        {
            using var ctx = NovaBaza();
            var c = NapraviKontroler(ctx, new[] { "A" }, new[] { "10.00" });

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0);

            Assert.AreEqual(0, ctx.Narudzbe.Single().KorisnikID);
        }

        // WHITE-BOX: Data flow + Basis path
        // Slučaj: claim "abc", TryParse ne uspije, korisnikId = 0, fallback na prvog korisnika. Putanja P7
        [TestMethod]
        public void NenumerickiClaim_KoristiFallback()
        {
            using var ctx = NovaBaza();
            ctx.Users.Add(new Korisnik { Id = 42, KorisnikID = 42 });
            ctx.SaveChanges();
            var c = NapraviKontroler(ctx, new[] { "A" }, new[] { "10.00" }, "abc");

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0);

            Assert.AreEqual(42, ctx.Narudzbe.Single().KorisnikID);
        }

        // WHITE-BOX: Data flow (medjuzbir: definicija u petlji, upotreba u računanju popusta)
        // Slučaj: iznos 120 >= 100 -> popust 10% = 12, ukupno 108. Putanja P4
        [TestMethod]
        public void VelikiIznos_PrimijeniVelikiPopust()
        {
            using var ctx = NovaBaza();
            var c = NapraviKontroler(ctx, new[] { "A", "B" }, new[] { "60.00", "60.00" }, "7");

            c.KreirajNarudzbuIzKorpe4(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0);

            Assert.AreEqual(108.00, ctx.Narudzbe.Single().UkupnaCijena, 0.001);
        }

        // WHITE-BOX: Loop coverage (foreach 0 iteracija) + Basis path
        // Slučaj: cijene prazne, nazivi nisu -> IndexOutOfRangeException u for petlji. Putanja P8 (defekt)
        [TestMethod]
        public void CijenePrazne_NaziviNisu_BacaIndexOutOfRange()
        {
            using var ctx = NovaBaza();
            var c = NapraviKontroler(ctx, new[] { "A" }, new string[0], "7");

            Assert.ThrowsExactly<IndexOutOfRangeException>(() =>
                c.KreirajNarudzbuIzKorpe(DateTime.Today, NacinPreuzimanja.LICNO_PREUZIMANJE, 0));
        }
    }
}