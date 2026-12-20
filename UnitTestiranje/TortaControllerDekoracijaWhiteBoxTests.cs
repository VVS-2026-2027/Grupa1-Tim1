using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BentoLab.Controllers;

namespace UnitTestiranje
{
    /// <summary>
    /// White box testovi za TortaController.Dekoracija (POST).
    /// Ručni McCabe V(G) = 20, Visual Studio Cyclomatic Complexity = 26.
    /// Svaki test ima komentar s white box metodom i specifičnim slučajem.
    /// </summary>
    [TestClass]
    public class TortaControllerDekoracijaWhiteBoxTests
    {
        // ---------- pomoćne metode ----------

        private static TortaController KreirajController(Dictionary<string, object>? pocetniPodaci = null)
        {
            var httpContext = new DefaultHttpContext();
            var provider = new Mock<ITempDataProvider>();

            provider.Setup(p => p.LoadTempData(It.IsAny<HttpContext>()))
                .Returns(pocetniPodaci ?? new Dictionary<string, object>());

            return new TortaController
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, provider.Object)
            };
        }

        // Poziva testiranu metodu. Izvedene klase (testovi za Dekoraciju1, 2, 3, 4) ovo preklapaju
        // i tako pokreću ISTE testove nad novom verzijom metode.
        protected virtual IActionResult Pozovi(TortaController controller, List<string>? ukrasi, string? slag, string? dodaci)
        {
            return controller.Dekoracija(ukrasi!, slag!, dodaci!, "");
        }

        // Poziva Dekoraciju (POST) s datim okusom (null = TempData bez okusa) i vraća kontroler za provjeru TempData.
        private TortaController Izvrsi(string? okus, List<string>? ukrasi, string? slag, string? dodaci)
        {
            var podaci = new Dictionary<string, object>();
            if (okus != null) podaci["IzabraniOkus"] = okus;

            var controller = KreirajController(podaci);

            var rezultat = Pozovi(controller, ukrasi, slag, dodaci);

            Assert.IsInstanceOfType(rezultat, typeof(RedirectToActionResult));
            Assert.AreEqual("Procjena", ((RedirectToActionResult)rezultat).ActionName);

            return controller;
        }

        private static void ProvjeriCijene(TortaController controller, string osnovna, string dodatna, string ukupno)
        {
            Assert.AreEqual(osnovna, controller.TempData["OsnovnaCijena"]);
            Assert.AreEqual(dodatna, controller.TempData["DodatnoCijena"]);
            Assert.AreEqual(ukupno, controller.TempData["UkupnaCijenaKonacna"]);
        }

        // ======================================================================
        // 1. POKRIVENOST NAREDBI (statement coverage)
        // Cilj: svaka naredba u metodi se izvrši bar jednom. Dovoljna su 3 testa.
        // ======================================================================

        // WB metoda: Pokrivenost naredbi
        // Slučaj: okus = Bueno (osnovna 22), svih 5 ukrasa, slag i dodatak -> izvršavaju se naredbe svih ukrasa, slaga i dodatka
        [TestMethod]
        public void WB_SC1_Bueno_SviUkrasi()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Perlice", "Šljokice", "Cvijeće", "Mašnice", "Figurica" }, "Šlag", "Voće");

            ProvjeriCijene(controller, "22.00", "14.00", "45.00");
        }

        // WB metoda: Pokrivenost naredbi
        // Slučaj: okus = Raffaelo (osnovna 23), svih 5 ukrasa, slag i dodatak -> izvršava se naredba osnovnaCijena za ovaj okus
        [TestMethod]
        public void WB_SC2_Raffaelo_SviUkrasi()
        {
            var controller = Izvrsi("Raffaelo", new List<string> { "Perlice", "Šljokice", "Cvijeće", "Mašnice", "Figurica" }, "Šlag", "Voće");

            ProvjeriCijene(controller, "23.00", "14.00", "46.25");
        }

        // WB metoda: Pokrivenost naredbi
        // Slučaj: okus = Berry pistachio (osnovna 25), svih 5 ukrasa, slag i dodatak -> izvršava se naredba osnovnaCijena za ovaj okus
        [TestMethod]
        public void WB_SC3_Berry_SviUkrasi()
        {
            var controller = Izvrsi("Berry pistachio", new List<string> { "Perlice", "Šljokice", "Cvijeće", "Mašnice", "Figurica" }, "Šlag", "Voće");

            ProvjeriCijene(controller, "25.00", "14.00", "48.75");
        }

        // ======================================================================
        // 2. POKRIVENOST GRANA (branch / decision coverage)
        // Cilj: svaka odluka (if, ?:, petlja) bar jednom ima ishod TAČNO i bar jednom NETAČNO. Dovoljno je 5 testa.
        // ======================================================================

        // WB metoda: Pokrivenost grana
        // Slučaj: nepoznat okus, ukrasi = null, slag = null, dodaci = null -> sve odluke idu na NETAČNO (podrazumijevane vrijednosti, osnovna 20)
        [TestMethod]
        public void WB_BC1_SveOdlukeNetacne()
        {
            var controller = Izvrsi("Nepoznat okus", null, null, null);

            ProvjeriCijene(controller, "20.00", "0.00", "25.00");
            Assert.AreEqual("Nema ukrasa", controller.TempData["IzabraniUkrasi"]);
            Assert.AreEqual("Ništa", controller.TempData["IzabraniSlag"]);
            Assert.AreEqual("Ništa od ponuđenog", controller.TempData["IzabraniDodaci"]);
        }

        // WB metoda: Pokrivenost grana
        // Slučaj: okus = Nutella, svi ukrasi, slag i dodatak -> odluke za ukrase, petlju, slag i dodatak idu na TAČNO (a unutar petlje i na NETAČNO za ostale ukrase)
        [TestMethod]
        public void WB_BC2_SveOdlukeTacne_Nutella()
        {
            var controller = Izvrsi("Nutella", new List<string> { "Perlice", "Šljokice", "Cvijeće", "Mašnice", "Figurica" }, "Šlag", "Voće");

            ProvjeriCijene(controller, "22.00", "14.00", "45.00");
        }

        // WB metoda: Pokrivenost grana
        // Slučaj: okus = Raffaelo, prazna lista ukrasa -> grana Raffaelo TAČNO, ukrasi.Any() NETAČNO, petlja se ne izvršava
        [TestMethod]
        public void WB_BC3_Raffaelo_PrazanSpisakUkrasa()
        {
            var controller = Izvrsi("Raffaelo", new List<string>(), "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "23.00", "0.00", "28.75");
        }

        // WB metoda: Pokrivenost grana
        // Slučaj: okus = Berry pistachio -> grana Berry pistachio TAČNO (osnovna 25)
        [TestMethod]
        public void WB_BC4_BerryPistachio()
        {
            var controller = Izvrsi("Berry pistachio", null, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "25.00", "0.00", "31.25");
        }

        // WB metoda: Pokrivenost grana
        // Slučaj: ukras 'Balon' koji ne odgovara nijednom uslovu -> odluka ukras == Figurica ima ishod NETAČNO (nema dodatka na cijenu)
        [TestMethod]
        public void WB_BC5_NepoznatUkras()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Balon" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // ======================================================================
        // 3. POKRIVENOST USLOVA i MC/DC
        // Složeni uslovi u metodi:
        //   C1: ukrasi != null && ukrasi.Any()
        //   C2: okus == "Bueno" || okus == "Nutella"
        //   C3: ukras == "Perlice" || ukras == "Šljokice"
        //   C4: slag != "Ništa" && !string.IsNullOrEmpty(slag)
        //   C5: dodaci != "Ništa od ponuđenog" && !string.IsNullOrEmpty(dodaci)
        // Za svaki uslov je potrebno n+1 testova (n = broj atomarnih uslova) tako da svaki atomarni uslov
        // sam promijeni ishod cijele odluke. Zbog kratkog spajanja (&&, ||) radi se o maskiranom MC/DC.
        // Ovim testovima je pokrivena i obična uslovna pokrivenost (svaki atomarni uslov je bar jednom T i F).
        // ======================================================================

        // WB metoda: MC/DC za C1 (ukrasi != null && ukrasi.Any())
        // Slučaj: ukrasi = null -> A = NETAČNO (B se ne evaluira), odluka NETAČNO
        [TestMethod]
        public void WB_MCDC1a_Ukrasi_Null()
        {
            var controller = Izvrsi("Bueno", null, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
            Assert.AreEqual("Nema ukrasa", controller.TempData["IzabraniUkrasi"]);
        }

        // WB metoda: MC/DC za C1 (ukrasi != null && ukrasi.Any())
        // Slučaj: ukrasi = prazna lista -> A = TAČNO, B = NETAČNO, odluka NETAČNO
        [TestMethod]
        public void WB_MCDC1b_Ukrasi_PrazanSpisak()
        {
            var controller = Izvrsi("Bueno", new List<string>(), "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
            Assert.AreEqual("Nema ukrasa", controller.TempData["IzabraniUkrasi"]);
        }

        // WB metoda: MC/DC za C1 (ukrasi != null && ukrasi.Any())
        // Slučaj: ukrasi = { Perlice } -> A = TAČNO, B = TAČNO, odluka TAČNO
        [TestMethod]
        public void WB_MCDC1c_Ukrasi_JedanElement()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Perlice" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "1.00", "28.75");
            Assert.AreEqual("Perlice", controller.TempData["IzabraniUkrasi"]);
        }

        // WB metoda: MC/DC za C2 (okus == "Bueno" || okus == "Nutella")
        // Slučajevi: Bueno (A=T, odluka T), Nutella (A=F, B=T, odluka T), nepoznat okus (A=F, B=F, odluka F)
        [TestMethod]
        [DataRow("Bueno", "22.00")]
        [DataRow("Nutella", "22.00")]
        [DataRow("Nepoznat okus", "20.00")]
        public void WB_MCDC2_Okus_BuenoIliNutella(string okus, string ocekivanaOsnovna)
        {
            var controller = Izvrsi(okus, new List<string>(), "Ništa", "Ništa od ponuđenog");

            Assert.AreEqual(ocekivanaOsnovna, controller.TempData["OsnovnaCijena"]);
        }

        // WB metoda: MC/DC za C3 (ukras == "Perlice" || ukras == "Šljokice")
        // Slučajevi: Perlice (A=T, odluka T), Šljokice (A=F, B=T, odluka T), Cvijeće (A=F, B=F, odluka F -> ide u sljedeći else if)
        [TestMethod]
        [DataRow("Perlice", "1.00")]
        [DataRow("Šljokice", "1.00")]
        [DataRow("Cvijeće", "2.00")]
        public void WB_MCDC3_Ukras_PerliceIliSljokice(string ukras, string ocekivanaDodatna)
        {
            var controller = Izvrsi("Bueno", new List<string> { ukras }, "Ništa", "Ništa od ponuđenog");

            Assert.AreEqual(ocekivanaDodatna, controller.TempData["DodatnoCijena"]);
        }

        // WB metoda: MC/DC za C4 (slag != "Ništa" && !string.IsNullOrEmpty(slag))
        // Slučajevi: "Šlag" (A=T, B=T, odluka T), "Ništa" (A=F, odluka F), "" i null (A=T, B=F, odluka F)
        [TestMethod]
        [DataRow("Šlag", "1.00")]
        [DataRow("Ništa", "0.00")]
        [DataRow("", "0.00")]
        [DataRow(null, "0.00")]
        public void WB_MCDC4_Slag(string? slag, string ocekivanaDodatna)
        {
            var controller = Izvrsi("Bueno", new List<string>(), slag, "Ništa od ponuđenog");

            Assert.AreEqual(ocekivanaDodatna, controller.TempData["DodatnoCijena"]);
        }

        // WB metoda: MC/DC za C5 (dodaci != "Ništa od ponuđenog" && !string.IsNullOrEmpty(dodaci))
        // Slučajevi: "Voće" (A=T, B=T, odluka T), "Ništa od ponuđenog" (A=F, odluka F), "" i null (A=T, B=F, odluka F)
        [TestMethod]
        [DataRow("Voće", "1.00")]
        [DataRow("Ništa od ponuđenog", "0.00")]
        [DataRow("", "0.00")]
        [DataRow(null, "0.00")]
        public void WB_MCDC5_Dodaci(string? dodaci, string ocekivanaDodatna)
        {
            var controller = Izvrsi("Bueno", new List<string>(), "Ništa", dodaci);

            Assert.AreEqual(ocekivanaDodatna, controller.TempData["DodatnoCijena"]);
        }

        // ======================================================================
        // 4. PODRAZUMIJEVANE VRIJEDNOSTI IZ TEMPDATA (operatori ?. i ??)
        // Visual Studio ove operatore broji kao grane (zato je McCabe 26, a ne 20).
        // ======================================================================

        // WB metoda: Pokrivenost grana (operatori ?. i ??)
        // Slučaj: TempData sadrži okus, oblik i boju -> koristi se vrijednost iz TempData (Raffaelo, osnovna 23)
        [TestMethod]
        public void WB_NC1_TempDataImaVrijednosti()
        {
            var podaci = new Dictionary<string, object>
            {
                ["IzabraniOkus"] = "Raffaelo",
                ["IzabraniOblik"] = "Srce",
                ["IzabranaBoja"] = "Roza"
            };
            var controller = KreirajController(podaci);

            Pozovi(controller, new List<string>(), "Ništa", "Ništa od ponuđenog");

            Assert.AreEqual("23.00", controller.TempData["OsnovnaCijena"]);
        }

        // WB metoda: Pokrivenost grana (operatori ?. i ??)
        // Slučaj: TempData je prazan -> koriste se podrazumijevane vrijednosti (okus Bueno, osnovna 22)
        [TestMethod]
        public void WB_NC2_TempDataPrazan_KoristiPodrazumijevano()
        {
            var controller = KreirajController(new Dictionary<string, object>());

            Pozovi(controller, new List<string>(), "Ništa", "Ništa od ponuđenog");

            Assert.AreEqual("22.00", controller.TempData["OsnovnaCijena"]);
        }

        // ======================================================================
        // 5. TESTIRANJE PETLJI (foreach po ukrasima)
        // Petlja nema fiksnu gornju granicu, pa se testira: 0, 1, 2 i mnogo iteracija.
        // ======================================================================

        // WB metoda: Testiranje petlji
        // Slučaj: 0 iteracija (prazna lista, petlja se ulazi ali odmah izlazi)
        [TestMethod]
        public void WB_LOOP1_NulaIteracija_PrazanSpisak()
        {
            var controller = Izvrsi("Bueno", new List<string>(), "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje petlji
        // Slučaj: petlja se preskače u cijelosti (ukrasi = null)
        [TestMethod]
        public void WB_LOOP2_NulaIteracija_NullLista()
        {
            var controller = Izvrsi("Bueno", null, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje petlji
        // Slučaj: tačno 1 iteracija (Mašnice, +3)
        [TestMethod]
        public void WB_LOOP3_JednaIteracija()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Mašnice" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "3.00", "31.25");
        }

        // WB metoda: Testiranje petlji
        // Slučaj: 2 iteracije (Cvijeće +2, Figurica +5)
        [TestMethod]
        public void WB_LOOP4_DvijeIteracije()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Cvijeće", "Figurica" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "7.00", "36.25");
        }

        // WB metoda: Testiranje petlji
        // Slučaj: 10 iteracija (10 puta Perlice, +10)
        [TestMethod]
        public void WB_LOOP5_MnogoIteracija()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Perlice", "Perlice", "Perlice", "Perlice", "Perlice", "Perlice", "Perlice", "Perlice", "Perlice", "Perlice" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "10.00", "40.00");
        }

        // ======================================================================
        // 6. TESTIRANJE BAZIČNIH PUTANJA (basis path testing)
        // Ručno V(G) = 20. Zbog ponovljenih uslova (ukrasi != null provjerava se dva puta, a slag i dodaci po dva puta)
        // nemoguće je izvršiti sve 20 putanja, pa je maksimalan broj linearno nezavisnih IZVODLJIVIH putanja 17.
        // Brojevi čvorova odgovaraju numeraciji u kontrolnom grafu u izvještaju (1.2).
        // ======================================================================

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 1 od 17 - osnovna (bazna) putanja: nepoznat okus, sve null
        // Čvorovi: 1-2-5-6-8-9-11-12-13-14-15-16-20-21-32-33-35-36-38
        [TestMethod]
        public void WB_PATH01()
        {
            var controller = Izvrsi("X", null, null, null);

            ProvjeriCijene(controller, "20.00", "0.00", "25.00");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 2 od 17 - okus Bueno; slag i dodaci = 'Ništa'
        // Čvorovi: 1-2-5-6-7-9-10-12-13-17-20-21-32-35-38
        [TestMethod]
        public void WB_PATH02()
        {
            var controller = Izvrsi("Bueno", null, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 3 od 17 - slag = null (ternarni operator za slag ide na NETAČNO)
        // Čvorovi: 1-2-5-6-8-9-10-12-13-17-20-21-32-33-35-38
        [TestMethod]
        public void WB_PATH03()
        {
            var controller = Izvrsi("Bueno", null, null, "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 4 od 17 - dodaci = null (ternarni operator za dodatke ide na NETAČNO)
        // Čvorovi: 1-2-5-6-7-9-11-12-13-17-20-21-32-35-36-38
        [TestMethod]
        public void WB_PATH04()
        {
            var controller = Izvrsi("Bueno", null, "Ništa", null);

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 5 od 17 - okus Nutella (drugi operand uslova C2)
        // Čvorovi: 1-2-5-6-7-9-10-12-13-14-17-20-21-32-35-38
        [TestMethod]
        public void WB_PATH05()
        {
            var controller = Izvrsi("Nutella", null, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 6 od 17 - dodaci = 'Voće' (dodatak se naplaćuje)
        // Čvorovi: 1-2-5-6-7-9-10-12-13-17-20-21-32-35-36-37-38
        [TestMethod]
        public void WB_PATH06()
        {
            var controller = Izvrsi("Bueno", null, "Ništa", "Voće");

            ProvjeriCijene(controller, "22.00", "1.00", "28.75");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 7 od 17 - slag = 'Šlag' (slag se naplaćuje)
        // Čvorovi: 1-2-5-6-7-9-10-12-13-17-20-21-32-33-34-35-38
        [TestMethod]
        public void WB_PATH07()
        {
            var controller = Izvrsi("Bueno", null, "Šlag", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "1.00", "28.75");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 8 od 17 - prazna lista ukrasa (Any() = NETAČNO, petlja se preskače)
        // Čvorovi: 1-2-3-5-6-7-9-10-12-13-17-20-21-22-32-35-38
        [TestMethod]
        public void WB_PATH08()
        {
            var controller = Izvrsi("Bueno", new List<string>(), "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 9 od 17 - okus Raffaelo
        // Čvorovi: 1-2-5-6-7-9-10-12-13-14-15-18-20-21-32-35-38
        [TestMethod]
        public void WB_PATH09()
        {
            var controller = Izvrsi("Raffaelo", null, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "23.00", "0.00", "28.75");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 10 od 17 - okus Berry pistachio
        // Čvorovi: 1-2-5-6-7-9-10-12-13-14-15-16-19-20-21-32-35-38
        [TestMethod]
        public void WB_PATH10()
        {
            var controller = Izvrsi("Berry pistachio", null, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "25.00", "0.00", "31.25");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 11 od 17 - ukras Perlice
        // Čvorovi: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-28-22-32-35-38
        [TestMethod]
        public void WB_PATH11()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Perlice" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "1.00", "28.75");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 12 od 17 - ukras Šljokice
        // Čvorovi: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-28-22-32-35-38
        [TestMethod]
        public void WB_PATH12()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Šljokice" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "1.00", "28.75");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 13 od 17 - ukras Cvijeće
        // Čvorovi: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-29-22-32-35-38
        [TestMethod]
        public void WB_PATH13()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Cvijeće" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "2.00", "30.00");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 14 od 17 - ukras Mašnice
        // Čvorovi: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-30-22-32-35-38
        [TestMethod]
        public void WB_PATH14()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Mašnice" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "3.00", "31.25");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 15 od 17 - nepoznat ukras (nijedan uslov ne važi)
        // Čvorovi: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-27-22-32-35-38
        [TestMethod]
        public void WB_PATH15()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Balon" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 16 od 17 - dvije iteracije petlje (povratna grana)
        // Čvorovi: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-28-22-23-28-22-32-35-38
        [TestMethod]
        public void WB_PATH16()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Perlice", "Perlice" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "2.00", "30.00");
        }

        // WB metoda: Testiranje bazičnih putanja
        // Slučaj: putanja 17 od 17 - ukras Figurica
        // Čvorovi: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-27-31-22-32-35-38
        [TestMethod]
        public void WB_PATH17()
        {
            var controller = Izvrsi("Bueno", new List<string> { "Figurica" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "5.00", "33.75");
        }

        // ======================================================================
        // 7. TESTIRANJE TOKA PODATAKA (data flow, def-use)
        // Varijable: osnovnaCijena (def: =20, =22, =23, =25; use: izračun konačne cijene i upis u TempData)
        //           dodatnaCijena (def: =0, +=1, +=2, +=3, +=5 u petlji, +=1 za slag, +=1 za dodatke; use: konačna cijena i TempData)
        // ======================================================================

        // WB metoda: Testiranje toka podataka (all-defs za osnovnaCijena)
        // Slučaj: svaka definicija osnovnaCijena (=20 podrazumijevano, =22, =23, =25) dolazi do upotrebe u izračunu konačne cijene
        [TestMethod]
        [DataRow("Nepoznat okus", "20.00", "25.00")]
        [DataRow("Bueno", "22.00", "27.50")]
        [DataRow("Raffaelo", "23.00", "28.75")]
        [DataRow("Berry pistachio", "25.00", "31.25")]
        public void WB_DF1_OsnovnaCijena_SveDefinicijeDolazeDoUpotrebe(string okus, string osnovna, string ukupno)
        {
            var controller = Izvrsi(okus, new List<string>(), "Ništa", "Ništa od ponuđenog");

            Assert.AreEqual(osnovna, controller.TempData["OsnovnaCijena"]);
            Assert.AreEqual(ukupno, controller.TempData["UkupnaCijenaKonacna"]);
        }

        // WB metoda: Testiranje toka podataka (def-clear putanja)
        // Slučaj: dodatnaCijena = 0 dolazi do upotrebe bez ijedne redefinicije (nema ukrasa, slaga ni dodatka)
        [TestMethod]
        public void WB_DF2_DodatnaCijena_DefinicijaBezPrepravke()
        {
            var controller = Izvrsi("Bueno", null, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "22.00", "0.00", "27.50");
        }

        // WB metoda: Testiranje toka podataka (def-use kroz petlju)
        // Slučaj: vrijednost dodatnaCijena definisana u jednoj iteraciji koristi se u sljedećoj (Perlice +1, Perlice +1, Cvijeće +2)
        [TestMethod]
        public void WB_DF3_DodatnaCijena_AkumulacijaKrozIteracije()
        {
            var controller = Izvrsi("Raffaelo", new List<string> { "Perlice", "Perlice", "Cvijeće" }, "Ništa", "Ništa od ponuđenog");

            ProvjeriCijene(controller, "23.00", "4.00", "33.75");
        }

        // WB metoda: Testiranje toka podataka (def-use kroz naredbe)
        // Slučaj: vrijednost iz petlje (Figurica +5) koristi se u naredbi za slag (+1), pa u naredbi za dodatke (+1), pa u konačnoj cijeni
        [TestMethod]
        public void WB_DF4_DodatnaCijena_AkumulacijaKrozNaredbe()
        {
            var controller = Izvrsi("Nutella", new List<string> { "Figurica" }, "Šlag", "Voće");

            ProvjeriCijene(controller, "22.00", "7.00", "36.25");
        }
    }
}
