using BenchmarkDotNet.Attributes;
using BentoLab.Controllers;
using BentoLab.Data;
using BentoLab.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace BentoLab.Benchmarks
{
    [MemoryDiagnoser]
    public class NarudzbasCreateBenchmark
    {
        [Params(100, 5000)]
        public int BrojKorisnika;

        private DbContextOptions<ApplicationDbContext> _opcije = null!;
        private static readonly DateTime Datum = new DateTime(2035, 1, 10, 10, 0, 0);

        [GlobalSetup]
        public void Setup()
        {
            _opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("NarudzbasCreateBenchmark_" + BrojKorisnika)
                .Options;

            using var ctx = new ApplicationDbContext(_opcije);
            for (int i = 1; i <= BrojKorisnika; i++)
            {
                ctx.Users.Add(new Korisnik { Id = i, KorisnikID = i, Email = "korisnik" + i + "@test.ba" });
            }
            ctx.SaveChanges();
        }

        private static NarudzbasController NapraviKontroler(ApplicationDbContext ctx)
        {
            return new NarudzbasController(ctx)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
            };
        }

        [Benchmark(Baseline = true)]
        public async Task<IActionResult> Baseline()
        {
            using var ctx = new ApplicationDbContext(_opcije);
            return await NapraviKontroler(ctx).Create(Datum, "LICNO_PREUZIMANJE");
        }

        [Benchmark]
        public async Task<IActionResult> Tuning1()
        {
            using var ctx = new ApplicationDbContext(_opcije);
            return await NapraviKontroler(ctx).Create1(Datum, "LICNO_PREUZIMANJE");
        }

        [Benchmark]
        public async Task<IActionResult> Tuning2()
        {
            using var ctx = new ApplicationDbContext(_opcije);
            return await NapraviKontroler(ctx).Create2(Datum, "LICNO_PREUZIMANJE");
        }

        [Benchmark]
        public async Task<IActionResult> Tuning3()
        {
            using var ctx = new ApplicationDbContext(_opcije);
            return await NapraviKontroler(ctx).Create3(Datum, "LICNO_PREUZIMANJE");
        }
    }
}