# Ines Ćurdo – Projekat 2

Verifikacija i validacija softvera – projektni zadatak II dio  
Aplikacija: BentoLab (ASP.NET Core MVC), tim Grupa1-Tim1

Odabrana metoda: `TortaController.Dekoracija(List<string> ukrasi, string slag, string dodaci, string napomena)` (POST)

Metoda je odabrana jer spaja sve što zadatak traži: grananje po okusu (`if / else if`), petlju (`foreach` po ukrasima), preračunavanje cijene (osnovna cijena + dodaci, pa množenje koeficijentom 1.25) i više složenih uslova s `&&` i `||`. Ručno izračunata kompleksnost je 20, a alat prikazuje 26, što je iznad minimuma 7, pa metodu nije bilo potrebno proširivati.

## 1. McCabe metrika i kontrolni graf

### 1.1 Ručni izračun

Ciklomatska kompleksnost V(G) je broj linearno nezavisnih putanja kroz metodu. Računa se kao V(G) = P + 1, gdje je P broj tačaka odlučivanja (`if`, `else if`, petlja, `&&`, `||`, `?:`). Svaki operator `&&` i `||` broji se posebno, jer je to zaseban uslov.

| Dio koda | Broj uslova |
|---|---|
| `ukrasi != null && ukrasi.Any() ? ... : ...` | 2 |
| `!string.IsNullOrEmpty(slag) ? ... : ...` | 1 |
| `!string.IsNullOrEmpty(dodaci) ? ... : ...` | 1 |
| `okus == "Bueno" \|\| okus == "Nutella"` | 2 |
| `else if (okus == "Raffaelo")` | 1 |
| `else if (okus == "Berry pistachio")` | 1 |
| `if (ukrasi != null)` | 1 |
| `foreach (var ukras in ukrasi)` | 1 |
| `ukras == "Perlice" \|\| ukras == "Šljokice"` | 2 |
| `else if` za Cvijeće, Mašnice i Figurica | 3 |
| `slag != "Ništa" && !string.IsNullOrEmpty(slag)` | 2 |
| `dodaci != "Ništa od ponuđenog" && !string.IsNullOrEmpty(dodaci)` | 2 |
| **Ukupno P** | **19** |

V(G) = 19 + 1 = **20**

Provjera preko grafa: V(G) = E − N + 2 = 56 − 38 + 2 = **20** (56 grana, 38 čvorova, od toga 19 čvorova odluke).

### 1.2 Kontrolni graf

Plavi čvorovi su odluke (T = uslov tačan, F = uslov netačan), a bijeli čvorovi su obične naredbe. Petlja `foreach` je čvor 22, na koji se vraćaju čvorovi 27 (F) te 28–31 nakon dodavanja cijene ukrasa.

![Kontrolni graf metode Dekoracija](kontrolni_graf.png)

| Čvor | Šta se dešava |
|---|---|
| 1 | početak, čitanje okus/oblik/boja iz TempData |
| 2 | `ukrasi != null` |
| 3 | `ukrasi.Any()` |
| 4 | IzabraniUkrasi = string.Join(...) |
| 5 | IzabraniUkrasi = "Nema ukrasa" |
| 6 | slag nije prazan (!IsNullOrEmpty) |
| 7 | IzabraniSlag = slag |
| 8 | IzabraniSlag = "Ništa" |
| 9 | dodaci nisu prazni |
| 10 | IzabraniDodaci = dodaci |
| 11 | IzabraniDodaci = "Ništa od ponuđenog" |
| 12 | Napomena = napomena; osnovnaCijena = 20 |
| 13 | `okus == "Bueno"` |
| 14 | `okus == "Nutella"` |
| 15 | `okus == "Raffaelo"` |
| 16 | `okus == "Berry pistachio"` |
| 17 | osnovnaCijena = 22 |
| 18 | osnovnaCijena = 23 |
| 19 | osnovnaCijena = 25 |
| 20 | dodatnaCijena = 0 |
| 21 | `ukrasi != null` |
| 22 | foreach: ima li još ukrasa |
| 23 | `ukras == "Perlice"` |
| 24 | `ukras == "Šljokice"` |
| 25 | `ukras == "Cvijeće"` |
| 26 | `ukras == "Mašnice"` |
| 27 | `ukras == "Figurica"` |
| 28 | dodatnaCijena += 1 |
| 29 | dodatnaCijena += 2 |
| 30 | dodatnaCijena += 3 |
| 31 | dodatnaCijena += 5 |
| 32 | `slag != "Ništa"` |
| 33 | slag nije prazan (!IsNullOrEmpty) |
| 34 | dodatnaCijena += 1 |
| 35 | `dodaci != "Ništa od ponuđenog"` |
| 36 | dodaci nisu prazni |
| 37 | dodatnaCijena += 1 |
| 38 | koeficijent, konačna cijena, upis u TempData, return |

### 1.3 Poređenje s Code Metrics alatom

![Code Metrics rezultati](codemetrics.png)

| Metrika | Ručni izračun | Visual Studio |
|---|---|---|
| Cyclomatic Complexity | 20 | 26 |
| Maintainability Index | – | 43 |
| Class Coupling | – | 9 |
| Lines of Source code | – | 42 |
| Lines of Executable code | – | 29 |

Ručno izračunata kompleksnost je 20, a alat prikazuje 26. Razlika od 6 nastaje jer Visual Studio kao tačke grananja broji i operatore `?.` (null-conditional) i `??` (null-coalescing). Svaki od njih ima dva moguća ishoda: ili je vrijednost `null` ili nije. U prve tri linije metode (`okus`, `oblik`, `boja`) koristi se izraz oblika `TempData[...]?.ToString() ?? "..."`, koji sadrži po jedan `?.` i jedan `??`. To je 3 × 2 = 6 dodatnih grana, pa je 20 + 6 = 26.

Ovu tvrdnju sam provjerila na probnoj klasi s tri metode: `A` koristi samo operator `??`, `B` samo `?.`, a `C` ne koristi nijedan od njih (kontrola). Code Metrics je za A i B pokazao Cyclomatic Complexity 2, a za C 1, što potvrđuje da Visual Studio svaki od ova dva operatora broji kao jednu dodatnu granu. Probna klasa nije dio projekta i obrisana je nakon mjerenja.

| Metoda | Sadržaj | Cyclomatic Complexity |
|---|---|---|
| A | `return s ?? "x";` | 2 |
| B | `return o?.ToString();` | 2 |
| C | `return s;` | 1 |

![Probna klasa u Code Metrics](probno_metrics.png)

U ručnom izračunu nisam brojala ove operatore jer se klasična McCabeova definicija odnosi na naredbe grananja (`if`, petlje, `case`, logičke operatore i ternarni operator). Oba rezultata su ispravna, samo se razlikuju u tome šta smatraju tačkom odlučivanja.

### 1.4 Kvalitet koda kroz metrike

- **Cyclomatic Complexity = 26.** Opća preporuka je da kompleksnost metode ne prelazi 10, a vrijednosti iznad 20 smatraju se visokim rizikom, jer je metodu teško razumjeti, izmijeniti i temeljito testirati. Cijela klasa `TortaController` ima kompleksnost 36, pa ova jedna metoda čini oko 72% kompleksnosti klase.
- **Maintainability Index = 43.** Skala je 0–100 (zeleno je od 20 naviše). Vrijednost je u zelenoj zoni, ali je najniža u klasi, jer ostale metode imaju od 59 do 100. Indeks se računa iz Halsteadovog volumena, ciklomatske kompleksnosti i broja linija koda.
- **Lines of Source code = 42** (29 izvršnih linija). To je dugačka metoda, a radi četiri stvari odjednom: čita podatke iz `TempData`, formatira tekstove, računa cijenu i upisuje rezultate nazad u `TempData`.
- **Class Coupling = 9.** Metoda zavisi od devet tipova, što je prihvatljivo, ali pokazuje da je previše povezana s infrastrukturom (`TempData`, `CultureInfo`, `List`).

V(G) je gornja granica broja testova, a ne tačan broj. Zbog ponovljenih uslova (`ukrasi != null` se provjerava dva puta, a `slag` i `dodaci` po dva puta) nije moguće izvršiti svih 20 putanja, pa je izvodljivo najviše 17 linearno nezavisnih (detalji u dijelu o testiranju putanja).

**Zaključak:** metoda je funkcionalno ispravna, ali je preopterećena. Ima previše odgovornosti, dugačke lance `if / else if` i magične brojeve (cijene i koeficijent 1.25). Zbog toga je kandidat za code tuning i refaktoring.
