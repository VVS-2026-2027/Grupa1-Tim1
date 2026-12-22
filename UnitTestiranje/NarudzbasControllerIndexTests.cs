
using BentoLab.Controllers;
using BentoLab.Data;
using BentoLab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UnitTestiranje
{
    [TestClass]
    public class NarudzbasControllerIndexTests
    {
        private static ApplicationDbContext NovaBaza()
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static StavkaNarudzbe Stavka(
            int kolicina, double cijena)
        {
            return new StavkaNarudzbe
            {
                Kolicina = kolicina,
                CijenaStavke = cijena
            };
        }

        private static void DodajNarudzbu(
            ApplicationDbContext ctx,
            int id,
            double ukupnaCijena,
            params StavkaNarudzbe[] stavke)
        {
            var korisnik = new Korisnik
            {
                Id = id,
                KorisnikID = id,
                Email = $"korisnik{id}@test.ba"
            };

            var narudzba = new Narudzba
            {
                NarudzbaID = id,
                KorisnikID = id,
                Korisnik = korisnik,
                UkupnaCijena = ukupnaCijena,
                DatumNarudzbe = DateTime.Now,
                DatumPreuzimanja = DateTime.Now.AddDays(5),
                KoeficijentSlozenosti = 1,
                Status = StatusNarudzbe.KREIRANA,
                Stavke = stavke.ToList()
            };

            ctx.Narudzbe.Add(narudzba);
            ctx.SaveChanges();
            ctx.ChangeTracker.Clear();
        }

        private static async Task<List<Narudzba>> IzvrsiIndex(
            ApplicationDbContext ctx)
        {
            var kontroler = new NarudzbasController(ctx);

            var rezultat = await kontroler.Index();

            Assert.IsInstanceOfType(rezultat, typeof(ViewResult));

            var view = (ViewResult)rezultat;

            Assert.IsNotNull(view.Model);

            return ((IEnumerable<Narudzba>)view.Model).ToList();
        }

        // WHITE-BOX: Branch + Basis path + Loop coverage
        // Slučaj TC-01: vanjska petlja ima 0 iteracija.
        // Putanja P1: 1-2-3-13-14.
        [TestMethod]
        public async Task Index_PraznaBaza_VracaPraznuListu()
        {
            using var ctx = NovaBaza();

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(0, rezultat.Count);
        }

        // WHITE-BOX: Branch + Condition + MC/DC + Basis path
        // Slučaj TC-02: uslov A je false.
        // Putanja P2: 1-2-3-4-3-13-14.
        [TestMethod]
        public async Task Index_PostojecaCijena_OstajeIsta()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 100,
                Stavka(2, 30));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(100.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Branch + Condition + MC/DC + Basis path
        // Slučaj TC-03: A i B su true, C je false.
        // Putanja P4: 1-2-3-4-5-6-3-13-14.
        [TestMethod]
        public async Task Index_PrazneStavke_CijenaOstajeNula()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0);

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(0.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Statement + Branch + Condition + MC/DC
        // + Basis path + Loop coverage + Data flow
        // Slučaj TC-04: svi uslovi su true, jedna iteracija.
        // Putanja P8.
        [TestMethod]
        public async Task Index_JednaIspravnaStavka_RacunaCijenu()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(2, 30));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(60.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Condition + Branch + MC/DC + Basis path
        // Slučaj TC-05: D je false, količina je 0.
        // Putanja P6.
        [TestMethod]
        public async Task Index_NultaKolicina_PreskaceStavku()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(0, 30));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(0.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Condition + Branch + Basis path + Data flow
        // Slučaj TC-06: negativna količina, D je false.
        // Putanja P6.
        [TestMethod]
        public async Task Index_NegativnaKolicina_PreskaceStavku()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(-2, 30));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(0.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Condition + Branch + MC/DC + Basis path
        // Slučaj TC-07: D je true, E je false.
        // Putanja P7.
        [TestMethod]
        public async Task Index_NegativnaCijena_PreskaceStavku()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(2, -30));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(0.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Condition + Statement + Basis path
        // Slučaj TC-08: cijena je 0, uslov E je true.
        // Putanja P8.
        [TestMethod]
        public async Task Index_NultaCijenaStavke_DozvoljenaStavka()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(2, 0));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(0.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Loop coverage + Data flow + Statement
        // Slučaj TC-09: unutrašnja petlja ima više iteracija.
        // ukupnaCijena se više puta redefiniše.
        [TestMethod]
        public async Task Index_ViseIspravnihStavki_SabiraCijene()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(2, 30),
                Stavka(3, 20),
                Stavka(1, 40));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(160.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Branch + Condition + Loop coverage + Data flow
        // Slučaj TC-10: kombinacija ispravnih i neispravnih stavki.
        [TestMethod]
        public async Task Index_MijesaneStavke_SabiraSamoIspravne()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(2, 30),
                Stavka(-2, 15),
                Stavka(1, -10),
                Stavka(3, 20),
                Stavka(0, 50));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(120.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Loop coverage + Data flow + Branch
        // Slučaj TC-11: vanjska petlja ima više iteracija.
        // Provjerava resetovanje ukupnaCijena za svaku narudžbu
        // i sortiranje narudžbi po ID-u opadajuće.
        [TestMethod]
        public async Task Index_ViseNarudzbi_IspravanObracunISortiranje()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(2, 30));

            DodajNarudzbu(ctx, 2, 100,
                Stavka(1, 50));

            DodajNarudzbu(ctx, 3, 0,
                Stavka(3, 20),
                Stavka(1, 40));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(3, rezultat.Count);

            CollectionAssert.AreEqual(
                new[] { 3, 2, 1 },
                rezultat.Select(n => n.NarudzbaID).ToArray());

            Assert.AreEqual(100.0, rezultat[0].UkupnaCijena);
            Assert.AreEqual(100.0, rezultat[1].UkupnaCijena);
            Assert.AreEqual(60.0, rezultat[2].UkupnaCijena);
        }
    
    // WHITE-BOX: Loop coverage (2 iteracije unutrasnje petlje)
    // + Data flow coverage.
   // Slucaj TC-12: dvije ispravne stavke.
  [TestMethod]
        public async Task Index_DvijeStavke_IspravnoSabiraCijene()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(2, 30),
                Stavka(3, 20));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(120.0,
                rezultat.Single().UkupnaCijena);
        }

        // WHITE-BOX: Loop coverage (2 iteracije vanjske petlje)
        // + Data flow coverage.
        // Slucaj TC-13: dvije narudzbe sa neobracunatim cijenama.
        [TestMethod]
        public async Task Index_DvijeNarudzbe_NezavisnoRacunaCijene()
        {
            using var ctx = NovaBaza();

            DodajNarudzbu(ctx, 1, 0,
                Stavka(2, 30));

            DodajNarudzbu(ctx, 2, 0,
                Stavka(3, 40));

            var rezultat = await IzvrsiIndex(ctx);

            Assert.AreEqual(2, rezultat.Count);
            Assert.AreEqual(2, rezultat[0].NarudzbaID);
            Assert.AreEqual(1, rezultat[1].NarudzbaID);
            Assert.AreEqual(120.0, rezultat[0].UkupnaCijena);
            Assert.AreEqual(60.0, rezultat[1].UkupnaCijena);
        }
    }
}