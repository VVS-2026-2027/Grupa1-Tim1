using BenchmarkDotNet.Attributes;
using BentoLab.Controllers;
using BentoLab.Data;
using BentoLab.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BentoLab.Benchmarks
{
    public class LazniTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    [MemoryDiagnoser]
    public class KreirajNarudzbuBenchmark
    {
        [Params(5, 50)]
        public int BrojStavki;

        private KorpasController Priprema()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var ctx = new ApplicationDbContext(options);
            ctx.Users.Add(new Korisnik { Id = 42, KorisnikID = 42 });
            ctx.SaveChanges();

            var http = new DefaultHttpContext();
            var kontroler = new KorpasController(ctx)
            {
                ControllerContext = new ControllerContext { HttpContext = http },
                TempData = new TempDataDictionary(http, new LazniTempDataProvider())
            };

            kontroler.TempData["NazivKreiraneTorte"] = Enumerable.Range(0, BrojStavki).Select(i => "Torta" + i).ToArray();
            kontroler.TempData["CijenaKreiraneTorte"] = Enumerable.Range(0, BrojStavki).Select(i => "12.50").ToArray();
            return kontroler;
        }

        [Benchmark(Baseline = true)]
        public void Baseline() => Priprema().KreirajNarudzbuIzKorpe(DateTime.Today, NacinPreuzimanja.DOSTAVA, 5);

        [Benchmark]
        public void Tuning1() => Priprema().KreirajNarudzbuIzKorpe1(DateTime.Today, NacinPreuzimanja.DOSTAVA, 5);

        [Benchmark]
        public void Tuning2() => Priprema().KreirajNarudzbuIzKorpe2(DateTime.Today, NacinPreuzimanja.DOSTAVA, 5);

        [Benchmark]
        public void Tuning3() => Priprema().KreirajNarudzbuIzKorpe3(DateTime.Today, NacinPreuzimanja.DOSTAVA, 5);
    }
}