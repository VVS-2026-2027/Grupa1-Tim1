using BenchmarkDotNet.Attributes;
using BentoLab.Controllers;
using BentoLab.Data;
using BentoLab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BentoLab.Benchmarks
{
    [MemoryDiagnoser]
    [ShortRunJob]
    public class NarudzbasIndexBenchmark
    {
        [Params(100, 500)]
        public int BrojNarudzbi;

        private DbContextOptions<ApplicationDbContext> _opcije = null!;

        [GlobalSetup]
        public void Setup()
        {
            _opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(
                    "IndexBenchmark_" + Guid.NewGuid().ToString())
                .Options;

            using var ctx = new ApplicationDbContext(_opcije);

            for (int i = 1; i <= BrojNarudzbi; i++)
            {
                var korisnik = new Korisnik
                {
                    Id = i,
                    KorisnikID = i,
                    Email = "korisnik" + i + "@test.ba"
                };

                var narudzba = new Narudzba
                {
                    NarudzbaID = i,
                    KorisnikID = i,
                    Korisnik = korisnik,
                    UkupnaCijena = i % 2 == 0 ? 100 : 0,
                    DatumNarudzbe = new DateTime(2026, 12, 22),
                    DatumPreuzimanja = new DateTime(2026, 12, 27),
                    KoeficijentSlozenosti = 1,
                    Status = StatusNarudzbe.KREIRANA,

                    Stavke = new List<StavkaNarudzbe>
                    {
                        new StavkaNarudzbe
                        {
                            Kolicina = 2,
                            CijenaStavke = 30
                        },
                        new StavkaNarudzbe
                        {
                            Kolicina = 3,
                            CijenaStavke = 20
                        },
                        new StavkaNarudzbe
                        {
                            Kolicina = 1,
                            CijenaStavke = 40
                        },
                        new StavkaNarudzbe
                        {
                            Kolicina = 0,
                            CijenaStavke = 50
                        },
                        new StavkaNarudzbe
                        {
                            Kolicina = 2,
                            CijenaStavke = -10
                        }
                    }
                };

                ctx.Narudzbe.Add(narudzba);
            }

            ctx.SaveChanges();
        }

        [Benchmark(Baseline = true)]
        public async Task<IActionResult> Baseline()
        {
            using var ctx = new ApplicationDbContext(_opcije);

            var kontroler = new NarudzbasController(ctx);

            return await kontroler.Index();
        }

        [Benchmark]
        public async Task<IActionResult> Tuning1()
        {
            using var ctx = new ApplicationDbContext(_opcije);

            var kontroler = new NarudzbasController(ctx);

            return await kontroler.Index1();
        }
        [Benchmark]
        public async Task<IActionResult> Tuning2()
        {
            using var ctx = new ApplicationDbContext(_opcije);

            var kontroler = new NarudzbasController(ctx);

            return await kontroler.Index2();
        }
        [Benchmark]
        public async Task<IActionResult> Tuning3()
        {
            using var ctx = new ApplicationDbContext(_opcije);

            var kontroler = new NarudzbasController(ctx);

            return await kontroler.Index3();
        }
    }
}