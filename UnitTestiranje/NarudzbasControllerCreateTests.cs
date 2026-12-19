using BentoLab.Controllers;
using BentoLab.Data;
using BentoLab.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace UnitTestiranje
{
	[TestClass]
	public class NarudzbasControllerCreateTests
	{
		// Email koji je tvrdo kodiran u metodi Create
		private const string EmailIzKoda = "amerdzanic1@etf.unsa.ba";

		// Kontekst koji baca izuzetak pri snimanju (za testiranje catch bloka)
		private class PukniDbContext : ApplicationDbContext
		{
			private readonly Exception _izuzetak;

			public PukniDbContext(DbContextOptions<ApplicationDbContext> options, Exception izuzetak) : base(options)
			{
				_izuzetak = izuzetak;
			}

			public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
			{
				throw _izuzetak;
			}
		}

		private static DbContextOptions<ApplicationDbContext> NoveOpcije()
		{
			return new DbContextOptionsBuilder<ApplicationDbContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString())
				.Options;
		}

		private static ApplicationDbContext NovaBaza()
		{
			return new ApplicationDbContext(NoveOpcije());
		}

		private static NarudzbasController NapraviKontroler(ApplicationDbContext ctx, string? claimId = null)
		{
			var http = new DefaultHttpContext();
			if (claimId != null)
			{
				http.User = new ClaimsPrincipal(new ClaimsIdentity(
					new[] { new Claim(ClaimTypes.NameIdentifier, claimId) }, "test"));
			}

			return new NarudzbasController(ctx)
			{
				ControllerContext = new ControllerContext { HttpContext = http }
			};
		}

		private static void DodajKorisnikaSaDrugimEmailom(ApplicationDbContext ctx)
		{
			ctx.Users.Add(new Korisnik { Id = 5, KorisnikID = 5, Email = "drugi@test.ba" });
			ctx.SaveChanges();
		}

		private static void DodajKorisnikaSaEmailomIzKoda(ApplicationDbContext ctx)
		{
			ctx.Users.Add(new Korisnik { Id = 11, KorisnikID = 11, Email = EmailIzKoda });
			ctx.SaveChanges();
		}

		// WHITE-BOX: Statement + Branch + Basis path + Loop coverage (0 iteracija) + Data flow (stvarniKorisnikId iz TryParse)
		// Slučaj: radni dan u dalekoj budućnosti, claim "7", ternary false (lično preuzimanje), koeficijent 1.0. Putanja P1
		[TestMethod]
		public async Task LicnoPreuzimanje_RadniDan_KreiraNarudzbuSaOsnovnimPoljima()
		{
			using var ctx = NovaBaza();
			var c = NapraviKontroler(ctx, "7");

			var rezultat = await c.Create2(new DateTime(2035, 1, 10, 10, 0, 0), "LICNO_PREUZIMANJE");

			var redirect = rezultat as RedirectToActionResult;
			Assert.IsNotNull(redirect);
			Assert.AreEqual("Index", redirect.ActionName);

			var n = ctx.Narudzbe.Single();
			Assert.AreEqual(7, n.KorisnikID);
			Assert.AreEqual(StatusNarudzbe.KREIRANA, n.Status);
			Assert.AreEqual(NacinPreuzimanja.LICNO_PREUZIMANJE, n.NacinPreuzimanja);
			Assert.AreEqual(0.0, n.UkupnaCijena);
			Assert.AreEqual(1.0, n.KoeficijentSlozenosti);
			Assert.AreEqual(new DateTime(2035, 1, 10), n.DatumPreuzimanja.Date);
		}

		// WHITE-BOX: Branch coverage (ternary za način preuzimanja, true grana) + Basis path
		// Slučaj: nacinPreuzimanjaStr == "DOSTAVA". Putanja P2
		[TestMethod]
		public async Task Dostava_NacinPreuzimanjaJeDostava()
		{
			using var ctx = NovaBaza();
			var c = NapraviKontroler(ctx, "7");

			await c.Create2(new DateTime(2035, 1, 10, 10, 0, 0), "DOSTAVA");

			Assert.AreEqual(NacinPreuzimanja.DOSTAVA, ctx.Narudzbe.Single().NacinPreuzimanja);
		}

		// WHITE-BOX: Condition coverage + MC/DC (uslov A: DayOfWeek == Sunday je true) + Loop coverage (1 iteracija) + Basis path
		// Slučaj: nedjelja 7.1.2035. se pomjera na ponedjeljak 8.1.2035. Putanja P3
		[TestMethod]
		public async Task Nedjelja_DatumSePomjeraNaPonedjeljak()
		{
			using var ctx = NovaBaza();
			var c = NapraviKontroler(ctx, "7");

			await c.Create2(new DateTime(2035, 1, 7, 10, 0, 0), "LICNO_PREUZIMANJE");

			Assert.AreEqual(new DateTime(2035, 1, 8), ctx.Narudzbe.Single().DatumPreuzimanja.Date);
		}

		// WHITE-BOX: Condition coverage + MC/DC (uslov B: DayOfYear == 1 je true, A je false) + Loop coverage (1 iteracija) + Basis path
		// Slučaj: 1.1.2035. je ponedjeljak (nije nedjelja), pomjera se na 2.1.2035. Putanja P4
		[TestMethod]
		public async Task PrviJanuar_DatumSePomjeraNaDrugiJanuar()
		{
			using var ctx = NovaBaza();
			var c = NapraviKontroler(ctx, "7");

			await c.Create2(new DateTime(2035, 1, 1, 10, 0, 0), "LICNO_PREUZIMANJE");

			Assert.AreEqual(new DateTime(2035, 1, 2), ctx.Narudzbe.Single().DatumPreuzimanja.Date);
		}

		// WHITE-BOX: Loop coverage (2 iteracije) + Data flow (datumPreuzimanja se dva puta redefiniše)
		// Slučaj: 1.1.2033. je subota (B true), pa 2.1. nedjelja (A true), pa 3.1. ponedjeljak. Putanja: 1-3-4-5-6-4-6-4-5-7-9-10-11-12-18-19-23
		[TestMethod]
		public async Task PrviJanuarNaSubotu_PetljaSeIzvrsiDvaPuta()
		{
			using var ctx = NovaBaza();
			var c = NapraviKontroler(ctx, "7");

			await c.Create2(new DateTime(2033, 1, 1, 10, 0, 0), "LICNO_PREUZIMANJE");

			Assert.AreEqual(new DateTime(2033, 1, 3), ctx.Narudzbe.Single().DatumPreuzimanja.Date);
		}

		// WHITE-BOX: Branch coverage (ternary za koeficijent, true grana) + Data flow (koeficijentSlozenosti)
		// Slučaj: preuzimanje za manje od 3 dana (DateTime.Now) daje koeficijent 1.5. Putanja P5
		[TestMethod]
		public async Task HitnaNarudzba_KoeficijentJeJedanIPol()
		{
			using var ctx = NovaBaza();
			var c = NapraviKontroler(ctx, "7");

			await c.Create2(DateTime.Now, "LICNO_PREUZIMANJE");

			Assert.AreEqual(1.5, ctx.Narudzbe.Single().KoeficijentSlozenosti);
		}

		// WHITE-BOX: Branch coverage (IsNullOrEmpty false, stvarniKorisnikId == 0 true, korisnikPoEmailu != null true) + Data flow
		// Slučaj: nema claim-a, u bazi postoje korisnik sa drugim emailom i korisnik sa emailom iz koda. Putanja P6
		[TestMethod]
		public async Task BezClaima_KorisnikPoEmailu_KoristiKorisnikaSaEmailom()
		{
			using var ctx = NovaBaza();
			DodajKorisnikaSaDrugimEmailom(ctx);
			DodajKorisnikaSaEmailomIzKoda(ctx);
			var c = NapraviKontroler(ctx);

			await c.Create2(new DateTime(2035, 1, 10, 10, 0, 0), "LICNO_PREUZIMANJE");

			Assert.AreEqual(11, ctx.Narudzbe.Single().KorisnikID);
		}

		// WHITE-BOX: Data flow (TryParse neuspješan, stvarniKorisnikId ostaje 0) + Basis path
		// Slučaj: claim "abc" nije broj, pa se korisnik traži po emailu. Putanja P7
		[TestMethod]
		public async Task NenumerickiClaim_KoristiKorisnikaPoEmailu()
		{
			using var ctx = NovaBaza();
			DodajKorisnikaSaDrugimEmailom(ctx);
			DodajKorisnikaSaEmailomIzKoda(ctx);
			var c = NapraviKontroler(ctx, "abc");

			await c.Create2(new DateTime(2035, 1, 10, 10, 0, 0), "LICNO_PREUZIMANJE");

			Assert.AreEqual(11, ctx.Narudzbe.Single().KorisnikID);
		}

		// WHITE-BOX: Branch coverage (korisnikPoEmailu == null, biloKojiKorisnik != null) + Data flow
		// Slučaj: nema claim-a, postoji samo korisnik sa drugim emailom, uzima se on. Putanja P8
		[TestMethod]
		public async Task BezClaimaIBezEmaila_KoristiBiloKojegKorisnika()
		{
			using var ctx = NovaBaza();
			DodajKorisnikaSaDrugimEmailom(ctx);
			var c = NapraviKontroler(ctx);

			await c.Create2(new DateTime(2035, 1, 10, 10, 0, 0), "LICNO_PREUZIMANJE");

			Assert.AreEqual(5, ctx.Narudzbe.Single().KorisnikID);
		}

		// WHITE-BOX: Branch coverage (biloKojiKorisnik == null)
		// Slučaj: nema claim-a i tabela Users je prazna, vraća se Content s greškom i ništa se ne upisuje. Putanja P9
		[TestMethod]
		public async Task PraznaTabelaKorisnika_VracaContentSaGreskom()
		{
			using var ctx = NovaBaza();
			var c = NapraviKontroler(ctx);

			var rezultat = await c.Create2(new DateTime(2035, 1, 10, 10, 0, 0), "LICNO_PREUZIMANJE");

			var content = rezultat as ContentResult;
			Assert.IsNotNull(content);
			Assert.IsTrue(content.Content.StartsWith("Greška: Tabela sa korisnicima"));
			Assert.AreEqual(0, ctx.Narudzbe.Count());
		}

		// WHITE-BOX: Branch coverage (catch blok, InnerException == null)
		// Slučaj: SaveChangesAsync baca izuzetak bez unutrašnjeg izuzetka. Putanja P10
		[TestMethod]
		public async Task IzuzetakBezUnutrasnjeg_VracaContentBezUnutrasnjePoruke()
		{
			using var ctx = new PukniDbContext(NoveOpcije(), new Exception("pao upis"));
			var c = NapraviKontroler(ctx, "7");

			var rezultat = await c.Create2(new DateTime(2035, 1, 10, 10, 0, 0), "LICNO_PREUZIMANJE");

			var content = rezultat as ContentResult;
			Assert.IsNotNull(content);
			Assert.AreEqual("Greška prilikom kreiranja narudžbe: pao upis -> ", content.Content);
		}

		// WHITE-BOX: Branch coverage (catch blok, InnerException != null)
		// Slučaj: SaveChangesAsync baca izuzetak s unutrašnjim izuzetkom. Putanja P11
		[TestMethod]
		public async Task IzuzetakSaUnutrasnjim_VracaContentSaUnutrasnjomPorukom()
		{
			using var ctx = new PukniDbContext(NoveOpcije(), new Exception("pao upis", new Exception("unutrasnja greska")));
			var c = NapraviKontroler(ctx, "7");

			var rezultat = await c.Create2(new DateTime(2035, 1, 10, 10, 0, 0), "LICNO_PREUZIMANJE");

			var content = rezultat as ContentResult;
			Assert.IsNotNull(content);
			Assert.AreEqual("Greška prilikom kreiranja narudžbe: pao upis -> unutrasnja greska", content.Content);
		}
	}
}