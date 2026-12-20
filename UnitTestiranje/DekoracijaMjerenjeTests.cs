using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BentoLab.Controllers;

namespace UnitTestiranje
{
    // Mjerenje vremena i alocirane memorije za sve verzije metode Dekoracija.
    // POKRENUTI U RELEASE konfiguraciji (u Debug-u kompajler ne optimizuje kod, pa su rezultati nepouzdani).
    [TestClass]
    public class DekoracijaMjerenjeTests
    {
        public TestContext TestContext { get; set; } = null!;

        private const int Ponavljanja = 200_000;   // poziva po rundi
        private const int Runde = 7;               // broj mjerenih rundi (uzima se medijana)
        private const int Zagrijavanje = 20_000;   // pozivi prije mjerenja (JIT kompajliranje)

        private static TortaController NapraviController()
        {
            var httpContext = new DefaultHttpContext();
            var provider = new Mock<ITempDataProvider>();
            provider.Setup(p => p.LoadTempData(It.IsAny<HttpContext>()))
                .Returns(new Dictionary<string, object> { ["IzabraniOkus"] = "Raffaelo" });

            return new TortaController
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, provider.Object)
            };
        }

        private void Izmjeri(string scenario, List<string> ukrasi, string slag, string dodaci)
        {
            var varijante = new (string Naziv, Func<TortaController, IActionResult> Poziv)[]
            {
                ("Dekoracija  (original)", c => c.Dekoracija(ukrasi, slag, dodaci, "napomena")),
                ("Dekoracija1 (zajednicki podizrazi)", c => c.Dekoracija1(ukrasi, slag, dodaci, "napomena")),
                ("Dekoracija2 (Count, for)", c => c.Dekoracija2(ukrasi, slag, dodaci, "napomena")),
                ("Dekoracija3 (switch)", c => c.Dekoracija3(ukrasi, slag, dodaci, "napomena")),
            };

            var controlleri = new TortaController[varijante.Length];
            var vremena = new double[varijante.Length][];
            var memorija = new long[varijante.Length][];

            for (int v = 0; v < varijante.Length; v++)
            {
                controlleri[v] = NapraviController();
                vremena[v] = new double[Runde];
                memorija[v] = new long[Runde];
                for (int i = 0; i < Zagrijavanje; i++) varijante[v].Poziv(controlleri[v]);
            }

            // Runde su vanjska petlja, a verzije unutrašnja, pa sve verzije dijele iste uslove (npr. opterećenje računara).
            for (int r = 0; r < Runde; r++)
            {
                for (int v = 0; v < varijante.Length; v++)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    long prije = GC.GetAllocatedBytesForCurrentThread();
                    var sat = Stopwatch.StartNew();
                    for (int i = 0; i < Ponavljanja; i++) varijante[v].Poziv(controlleri[v]);
                    sat.Stop();
                    long poslije = GC.GetAllocatedBytesForCurrentThread();

                    vremena[v][r] = sat.Elapsed.TotalMilliseconds * 1_000_000.0 / Ponavljanja; // ns po pozivu
                    memorija[v][r] = (poslije - prije) / Ponavljanja;                          // bajta po pozivu
                }
            }

            TestContext.WriteLine($"=== {scenario} ({Ponavljanja} poziva x {Runde} rundi, medijana) ===");
            for (int v = 0; v < varijante.Length; v++)
            {
                Array.Sort(vremena[v]);
                Array.Sort(memorija[v]);
                double osnovno = vremena[0][Runde / 2];
                double omjer = vremena[v][Runde / 2] / osnovno;
                TestContext.WriteLine(
                    $"{varijante[v].Naziv,-38} {vremena[v][Runde / 2],9:F1} ns/poziv   {memorija[v][Runde / 2],6} B/poziv   omjer {omjer:F2}");
            }
        }

        [TestMethod]
        [TestCategory("Mjerenje")]
        public void Mjerenje_Tipican_TriUkrasa_SlagIDodatak()
        {
            Izmjeri("Tipican slucaj: 3 ukrasa, slag i dodatak",
                new List<string> { "Perlice", "Cvijeće", "Figurica" }, "Šlag", "Voće");
        }

        [TestMethod]
        [TestCategory("Mjerenje")]
        public void Mjerenje_Najgori_PetUkrasa()
        {
            Izmjeri("Najgori slucaj: 5 ukrasa (Figurica je zadnja u lancu), slag i dodatak",
                new List<string> { "Perlice", "Šljokice", "Cvijeće", "Mašnice", "Figurica" }, "Šlag", "Voće");
        }

        [TestMethod]
        [TestCategory("Mjerenje")]
        public void Mjerenje_BezUkrasa()
        {
            Izmjeri("Bez ukrasa, slaga i dodataka",
                new List<string>(), "Ništa", "Ništa od ponuđenog");
        }
    }
}
