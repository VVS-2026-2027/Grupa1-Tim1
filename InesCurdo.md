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


## 2. White box testiranje

White box testovi se biraju na osnovu strukture koda, a cilj im je da pokriju naredbe, grane, uslove, petlje i putanje. Testove sam napisala u MSTest-u, u projektu `UnitTestiranje`, u novom fajlu `TortaControllerDekoracijaWhiteBoxTests.cs`. Svaki test ima komentar s imenom white box metode i specifičnim slučajem koji provjerava, a imena testova počinju s `WB_`. Postojeći testovi iz prvog dijela projekta nisu mijenjani.

### 2.1 Okruženje testova

- **Okvir:** MSTest, a za parametrizovane testove `[DataRow]`.
- **TempData:** metoda čita i piše u `TempData`, pa kontroler dobija lažni `ITempDataProvider` napravljen pomoću Moq biblioteke. Tako test može unaprijed postaviti okus, a poslije provjeriti upisane vrijednosti.
- **Pomoćne metode:** `Izvrsi(okus, ukrasi, slag, dodaci)` poziva `Dekoracija` i provjerava da je rezultat preusmjeravanje na `Procjena`, a `ProvjeriCijene(...)` provjerava osnovnu cijenu, dodatnu cijenu i ukupnu cijenu.
- **Provjera cijena:** očekivane vrijednosti su izračunate ručno po formuli (osnovna + dodatna) × 1.25, pa su tek onda upisane u testove.

### 2.2 Primijenjene tehnike

| Tehnika | Primijenjena? | Kako je pokrivena |
|---|---|---|
| Pokrivenost naredbi (statement) | Da | 3 testa, svaki okus u kojem se mijenja osnovna cijena i svi ukrasi, slag i dodaci |
| Pokrivenost grana (branch) | Da | 5 testova, svaka od 14 odluka ima ishod i tačno i netačno |
| Pokrivenost uslova (condition) | Da | svaki atomarni uslov je bar jednom tačan i bar jednom netačan, kroz MC/DC testove |
| MC/DC | Da | 5 složenih uslova (C1–C5), po n + 1 testova |
| Pokrivenost višestrukih uslova (multiple condition) | Djelimično | kombinacije koje nisu moguće (npr. `okus` istovremeno Bueno i Nutella) nisu testirane |
| Testiranje petlji | Da | `foreach`: 0 (prazna lista i `null`), 1, 2 i 10 iteracija |
| Tok podataka (data flow) | Da | def-use za `osnovnaCijena` i `dodatnaCijena` |
| Testiranje bazičnih putanja | Da | 17 linearno nezavisnih izvodljivih putanja |
| Pokrivenost izuzetaka | Ne | metoda nema `try / catch` |

### 2.3 Testni slučajevi

**Pokrivenost naredbi**

| Test | Ulaz | Očekivana ukupna cijena |
|---|---|---|
| WB_SC1_Bueno_SviUkrasi | Bueno, svih 5 ukrasa, slag i dodatak | 45.00 |
| WB_SC2_Raffaelo_SviUkrasi | Raffaelo, isto | 46.25 |
| WB_SC3_Berry_SviUkrasi | Berry pistachio, isto | 48.75 |

**Pokrivenost grana**

| Test | Ulaz | Šta se pokriva |
|---|---|---|
| WB_BC1_SveOdlukeNetacne | nepoznat okus, sve `null` | sve odluke netačne (ukupno 25.00) |
| WB_BC2_SveOdlukeTacne_Nutella | Nutella, svi ukrasi, slag, dodatak | odluke o ukrasima, slagu i dodatku tačne (45.00) |
| WB_BC3_Raffaelo_PrazanSpisakUkrasa | Raffaelo, prazna lista | `ukrasi.Any()` netačno, petlja se ne izvršava (28.75) |
| WB_BC4_BerryPistachio | Berry pistachio | grana Berry pistachio (31.25) |
| WB_BC5_NepoznatUkras | ukras "Balon" | `ukras == "Figurica"` netačno (27.50) |

**Pokrivenost uslova i MC/DC**

| Test | Uslov | Slučajevi |
|---|---|---|
| WB_MCDC1a, 1b, 1c | C1: `ukrasi != null && ukrasi.Any()` | `null`, prazna lista, jedan element |
| WB_MCDC2_Okus_BuenoIliNutella | C2: `okus == "Bueno" \|\| okus == "Nutella"` | Bueno, Nutella, nepoznat okus |
| WB_MCDC3_Ukras_PerliceIliSljokice | C3: `ukras == "Perlice" \|\| ukras == "Šljokice"` | Perlice, Šljokice, Cvijeće |
| WB_MCDC4_Slag | C4: `slag != "Ništa" && !string.IsNullOrEmpty(slag)` | "Šlag", "Ništa", "", `null` |
| WB_MCDC5_Dodaci | C5: `dodaci != "Ništa od ponuđenog" && !string.IsNullOrEmpty(dodaci)` | "Voće", "Ništa od ponuđenog", "", `null` |

Za uslov oblika A && B potrebna su n + 1 = 3 testa: (T, T) daje tačno, (F, ·) daje netačno i (T, F) daje netačno, pa svaki atomarni uslov sam mijenja ishod cijele odluke. Zbog kratkog spajanja (`&&`, `||`) drugi operand se ne evaluira kad je ishod već poznat, pa se radi o maskiranom MC/DC.

**Operatori `?.` i `??` (dodatne grane koje Visual Studio broji)**

| Test | Ulaz | Očekivano |
|---|---|---|
| WB_NC1_TempDataImaVrijednosti | TempData sadrži okus Raffaelo | osnovna cijena 23.00 |
| WB_NC2_TempDataPrazan_KoristiPodrazumijevano | prazan TempData | podrazumijevani okus Bueno, osnovna 22.00 |

**Testiranje petlji (`foreach`)**

| Test | Broj iteracija | Ulaz | Dodatna cijena |
|---|---|---|---|
| WB_LOOP1_NulaIteracija_PrazanSpisak | 0 | prazna lista | 0.00 |
| WB_LOOP2_NulaIteracija_NullLista | petlja se preskače | `null` | 0.00 |
| WB_LOOP3_JednaIteracija | 1 | Mašnice | 3.00 |
| WB_LOOP4_DvijeIteracije | 2 | Cvijeće, Figurica | 7.00 |
| WB_LOOP5_MnogoIteracija | 10 | 10 × Perlice | 10.00 |

Petlja nema fiksnu gornju granicu (broj ukrasa nije ograničen), pa se testiraju 0, 1, 2 i "mnogo" iteracija.

**Tok podataka (def-use)**

Varijable: `osnovnaCijena` (definicije: `= 20`, `= 22`, `= 23`, `= 25`) i `dodatnaCijena` (definicije: `= 0`, `+= 1`, `+= 2`, `+= 3`, `+= 5` u petlji, `+= 1` za slag i `+= 1` za dodatak). Obje se koriste u izračunu konačne cijene i pri upisu u `TempData`.

| Test | Šta provjerava |
|---|---|
| WB_DF1_OsnovnaCijena_SveDefinicijeDolazeDoUpotrebe | svaka definicija `osnovnaCijena` (20, 22, 23, 25) dolazi do upotrebe |
| WB_DF2_DodatnaCijena_DefinicijaBezPrepravke | `dodatnaCijena = 0` dolazi do upotrebe bez redefinicije |
| WB_DF3_DodatnaCijena_AkumulacijaKrozIteracije | vrijednost iz jedne iteracije koristi se u sljedećoj (Perlice, Perlice, Cvijeće) |
| WB_DF4_DodatnaCijena_AkumulacijaKrozNaredbe | vrijednost iz petlje prelazi u naredbu za slag, pa za dodatke |

### 2.4 Bazične putanje

Ručno izračunati V(G) je 20, pa bi trebalo 20 bazičnih putanja. Međutim, **linearno nezavisnih izvodljivih putanja ima samo 17**. Razlog je što metoda isti uslov provjerava dva puta: `ukrasi != null` (čvorovi 2 i 21), `slag` (čvorovi 6 i 33) i `dodaci` (čvorovi 9 i 36). Zbog toga se tri putanje ne mogu izvršiti (npr. ne može biti `ukrasi == null` u čvoru 2, a `ukrasi != null` u čvoru 21). Broj 17 je dobijen programskom provjerom: sve izvodljive putanje zapisane su kao vektori po granama grafa (koliko puta putanja prolazi svaku granu) i izračunat je rang tog skupa vektora, tj. najveći broj međusobno nezavisnih putanja. Dakle V(G) je gornja granica broja testova, a ne tačan broj.

Brojevi čvorova odgovaraju kontrolnom grafu u dijelu 1.2.

| Test | Putanja (čvorovi) | Opis | Ukupna cijena |
|---|---|---|---|
| WB_PATH01 | 1-2-5-6-8-9-11-12-13-14-15-16-20-21-32-33-35-36-38 | nepoznat okus, sve `null` (osnovna putanja) | 25.00 |
| WB_PATH02 | 1-2-5-6-7-9-10-12-13-17-20-21-32-35-38 | okus Bueno, slag i dodaci "Ništa" | 27.50 |
| WB_PATH03 | 1-2-5-6-8-9-10-12-13-17-20-21-32-33-35-38 | slag = `null` | 27.50 |
| WB_PATH04 | 1-2-5-6-7-9-11-12-13-17-20-21-32-35-36-38 | dodaci = `null` | 27.50 |
| WB_PATH05 | 1-2-5-6-7-9-10-12-13-14-17-20-21-32-35-38 | okus Nutella | 27.50 |
| WB_PATH06 | 1-2-5-6-7-9-10-12-13-17-20-21-32-35-36-37-38 | dodaci = "Voće" | 28.75 |
| WB_PATH07 | 1-2-5-6-7-9-10-12-13-17-20-21-32-33-34-35-38 | slag = "Šlag" | 28.75 |
| WB_PATH08 | 1-2-3-5-6-7-9-10-12-13-17-20-21-22-32-35-38 | prazna lista ukrasa | 27.50 |
| WB_PATH09 | 1-2-5-6-7-9-10-12-13-14-15-18-20-21-32-35-38 | okus Raffaelo | 28.75 |
| WB_PATH10 | 1-2-5-6-7-9-10-12-13-14-15-16-19-20-21-32-35-38 | okus Berry pistachio | 31.25 |
| WB_PATH11 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-28-22-32-35-38 | ukras Perlice | 28.75 |
| WB_PATH12 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-28-22-32-35-38 | ukras Šljokice | 28.75 |
| WB_PATH13 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-29-22-32-35-38 | ukras Cvijeće | 30.00 |
| WB_PATH14 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-30-22-32-35-38 | ukras Mašnice | 31.25 |
| WB_PATH15 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-27-22-32-35-38 | nepoznat ukras "Balon" | 27.50 |
| WB_PATH16 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-28-22-23-28-22-32-35-38 | dvije iteracije petlje (Perlice, Perlice) | 30.00 |
| WB_PATH17 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-27-31-22-32-35-38 | ukras Figurica | 33.75 |

### 2.5 Rezultati

Svi testovi prolaze: **56 od 56** slučajeva (43 testne metode, od kojih 5 ima više `DataRow` slučajeva).

![Rezultati testova](wb_testovi.png)

Pokrivenost je izmjerena alatom Code Coverage u Visual Studiju, pokretanjem samo white box testova (`WB_`). Metoda `Dekoracija(List<string>, string, string, string)` ima **100% pokrivenost blokova i 100% pokrivenost linija**. Ostale metode u `TortaController` pokazuju 0% jer u ovom mjerenju nisu pokretani njihovi testovi.

![Pokrivenost metode Dekoracija](coverage_dekoracija.png)

Pokrivenost od 100% znači da je svaka linija izvršena bar jednom, a ne da u metodi nema grešaka. Zato su pored pokrivenosti naredbi primijenjene i strože tehnike (pokrivenost grana, MC/DC, testiranje petlji i putanja).

### 2.6 Zapažanja o metodi za tuning i refaktoring

- **Nekorišteni podaci:** metoda čita `oblik` i `boju` iz `TempData`, ali ih nigdje ne koristi pri izračunu ni upisu.
- **Nepoznat ukras se ignoriše:** ukras koji ne odgovara nijednom uslovu (npr. "Balon") ne dodaje ništa na cijenu, a ne javlja ni grešku (test `WB_BC5_NepoznatUkras`). Ponašanje nisam mijenjala.
- **Ponovljeni uslovi:** `ukrasi != null`, `slag` i `dodaci` provjeravaju se po dva puta, što povećava kompleksnost i čini 3 putanje neizvodljivima.
- **Magični brojevi:** cijene (20, 22, 23, 25, 1.0, 2.0, 3.0, 5.0) i koeficijent 1.25 su upisani direktno u kod.

## 3. Code tuning

Originalna metoda `Dekoracija` ostala je nepromijenjena, a svaka tehnika tuninga je implementirana u novoj metodi (`Dekoracija1`, `Dekoracija2`, `Dekoracija3`) kao iterativna izmjena prethodne.

### 3.1 Primijenjene tehnike

| Metoda | Tehnika | Šta je promijenjeno |
|---|---|---|
| `Dekoracija1` | Eliminacija zajedničkih podizraza | Uslovi za `slag`, `dodaci` i `ukrasi != null` računaju se jednom umjesto dva puta |
| `Dekoracija2` | Jeftinija operacija umjesto skuplje | `ukrasi.Any()` (LINQ) zamijenjeno s `ukrasi.Count > 0`, a `foreach` s `for` |
| `Dekoracija3` | Zamjena lanca `if / else if` sa `switch` | `switch` za osnovnu cijenu okusa i dodatne cijene ukrasa |

### 3.2 Provjera ispravnosti (regresijski testovi)

Svih 56 white box slučajeva pokrenuto je nad originalnom metodom i sve tri nove verzije u projektu `UnitTestiranje` (`TortaControllerDekoracijaTuningTests.cs`). Svih **224/224 testa prolaze** (4 × 56).

### 3.3 Mjerenje vremena i memorije

Mjerenje je izvršeno u **Release** konfiguraciji pomoću `Stopwatch` (vrijeme) i `GC.GetAllocatedBytesForCurrentThread()` (alocirana memorija), uz **200.000 poziva × 7 rundi** (medijana).

*Napomena:* Ovakvo mjerenje je manje rigorozno od `BenchmarkDotNet` alata (testovi su se izvršavali paralelno), pa su male razlike od 1–3% unutar uobičajenog šuma mjerenja.

| Scenarij | Verzija | Vrijeme (ns/poziv) | Memorija (B/poziv) | Omjer |
|---|---|---:|---:|---:|
| Bez ukrasa | `Dekoracija` (original) | 2674.9 | 232 | 1.00 |
| Bez ukrasa | `Dekoracija1` | 2703.2 | 232 | 1.01 |
| Bez ukrasa | `Dekoracija2` | 2707.7 | 232 | 1.01 |
| Bez ukrasa | `Dekoracija3` | 2731.5 | 232 | 1.02 |
| Najgori (5 ukrasa) | `Dekoracija` (original) | 2936.5 | 344 | 1.00 |
| Najgori (5 ukrasa) | `Dekoracija1` | 2841.4 | 344 | 0.97 |
| Najgori (5 ukrasa) | `Dekoracija2` | 2933.6 | 344 | 1.00 |
| Najgori (5 ukrasa) | `Dekoracija3` | 2948.8 | 344 | 1.00 |
| Tipičan (3 ukrasa) | `Dekoracija` (original) | 3017.7 | 312 | 1.00 |
| Tipičan (3 ukrasa) | `Dekoracija1` | 2974.3 | 312 | 0.99 |
| Tipičan (3 ukrasa) | `Dekoracija2` | 2922.0 | 312 | 0.97 |
| Tipičan (3 ukrasa) | `Dekoracija3` | 2997.6 | 312 | 0.99 |

**Diskusija performansi:** Alocirana memorija je identična u svim verzijama (232 B / 312 B / 344 B po pozivu) jer najveći dio alokacija i vremena troše `TempData` i formatiranje stringova, a ne samo grananje i petlja. Vremenske razlike su minimalne (±1–3%): u najgorem slučaju je najbrža `Dekoracija1` (0.97×), a u tipičnom `Dekoracija2` (0.97×).

### 3.4 Code Metrics prije i poslije tuninga

| Metoda | Maintainability Index | Cyclomatic Complexity | Class Coupling | Lines of Source code | Lines of Executable code |
|---|---:|---:|---:|---:|---:|
| `Dekoracija` (original) | 43 | 26 | 9 | 42 | 29 |
| `Dekoracija1` | 42 | 26 | 9 | 49 | 32 |
| `Dekoracija2` | 41 | 26 | 8 | 50 | 33 |
| `Dekoracija3` | **45** | **17** | **8** | 56 | **26** |

Uvođenje `switch` konstrukcije u `Dekoracija3` smanjilo je ciklomatsku kompleksnost s **26 na 17** i broj izvršnih linija s **29 na 26**, čime je indeks održavanja porastao s **43 na 45**.

![Svi white box i tuning testovi](tuning_testovi.png)
![Code Metrics poslije tuninga](codemetrics_tuning.png)

## 4. Refaktoring

Nakon završenog code tuninga, metoda `Dekoracija3` je i dalje imala nizak indeks održavanja (45), ciklomatsku kompleksnost 17 i 56 izvornih linija koda, jer je na jednom mjestu obavljala više različitih zadataka: čitanje podataka iz `TempData`, formatiranje tekstova, računanje osnovne i dodatne cijene te upis rezultata nazad u `TempData`. Refaktoringom je metoda razbijena na manje, jasno imenovane cjeline, a magični brojevi i ponovljena logika izdvojeni su u konstante, rječnike i pomoćne metode.

### 4.1 Primijenjene promjene i mapiranje na checklistu

Svaka promjena povezana je sa stavkom iz kontrolne liste *CHECKLIST: Reasons to Refactor*:

| Primijenjena promjena | Stavka iz checkliste | Obrazloženje |
|---|---|---|
| Razdvajanje metode na `IzracunajOsnovnuCijenu`, `IzracunajDodatnuCijenu` i `UpisiCijene` | *A routine is too long* / *A class has poor cohesion* | Metoda je imala 42–56 linija i kombinirala četiri odgovornosti odjednom (čitanje, formatiranje, izračun i upis). |
| Uklanjanje čitanja nekorištenih varijabli `oblik` i `boja` iz `TempData` | *A program contains code that seems like it might be needed someday* | Podaci su se čitali iz `TempData`, a nigdje se nisu koristili, što je ujedno dodavalo 4 suvišne grane (`?.` i `??`) u Visual Studio metrici. |
| Zamjena `switch` grananja za okuse i ukrase s `Dictionary` mapiranjem | *Code is duplicated* / *A routine is too long* | Ponovljene grane poređenja stringova zamijenjene su jednostavnim pregledom u tabeli cijena (`TryGetValue`). |
| Zamjena magičnih brojeva (`20`, `22`, `23`, `25`, `1.0`, `2.0`, `3.0`, `5.0`, `1.25`) imenskim konstantama | *Comments are used to explain difficult code* / *A primitive data type is overloaded* | Umjesto sirovih brojeva, nazivi konstanti sami objašnjavaju značenje svake vrijednosti. |
| Jasno imenovanje pomoćnih metoda (`IzracunajOsnovnuCijenu`, `IzracunajDodatnuCijenu`, `UpisiCijene`) | *A routine has a poor name* | Svaka metoda imenom precizno opisuje jednu stvar koju radi, za razliku od općeg naziva `Dekoracija3`. |

### 4.2 Verifikacija ispravnosti

Pokrenuti su svi testovi u projektu `UnitTestiranje`, uključujući 56 white box slučajeva nad `DekoracijaRefaktorisano`. Svi testovi prolaze: **512 od 512** (0 palih, 0 preskočenih) za 40.5 sekundi, što potvrđuje da refaktoring nije promijenio ponašanje metode.

![Svi testovi nakon refaktoringa](testovi_refaktoring.png)

### 4.3 Code Metrics prije i poslije refaktoringa

| Metoda / član | Maintainability Index | Cyclomatic Complexity | Class Coupling | Lines of Source code | Lines of Executable code |
|---|---:|---:|---:|---:|---:|
| `Dekoracija` (original) | 43 | 26 | 9 | 42 | 29 |
| `Dekoracija3` (poslije tuninga) | 45 | 17 | 8 | 56 | 26 |
| `DekoracijaRefaktorisano` | **54** | **9** | **6** | **31** | **15** |
| `IzracunajOsnovnuCijenu` | **91** | **2** | **1** | **4** | **1** |
| `IzracunajDodatnuCijenu` | **64** | **6** | **2** | **24** | **8** |
| `UpisiCijene` | **71** | **1** | **3** | **7** | **4** |
| Konstante (4 × `const double`) | 93 | 0 | 0 | 1 | 1 |
| `CijeneOkusa` (`Dictionary`) | 81 | 0 | 1 | 6 | 1 |
| `CijeneUkrasa` (`Dictionary`) | 80 | 0 | 1 | 7 | 1 |

![Code Metrics poslije refaktoringa](codemetrics_refaktoring.png)

### 4.4 Diskusija utjecaja na Code Metrics

- **Cyclomatic Complexity (McCabe):** U glavnoj metodi pala je s **26** (original) i **17** (poslije tuninga) na **9**, što je ispod preporučene granice od 10. Sve pomoćne metode imaju vrlo nisku kompleksnost: `IzracunajOsnovnuCijenu` ima 2, `UpisiCijene` 1, a `IzracunajDodatnuCijenu` 6.
- **Maintainability Index:** Porastao je u glavnoj metodi s **43** (original) i **45** (`Dekoracija3`) na **54**, dok su izdvojene pomoćne metode dostigle znatno više vrijednosti (**64**, **71** i **91**).
- **Lines of Source / Executable code:** Glavna metoda je skraćena s 42 izvorne (29 izvršnih) linije na **31 izvornu (15 izvršnih)** liniju koda, a u odnosu na `Dekoracija3` (56 izvornih linija) to je gotovo dvostruko manje.
- **Class Coupling:** Povezanost glavne metode pala je s **9** (original) i **8** (`Dekoracija3`) na **6**. Pomoćne metode za izračun cijene (`IzracunajOsnovnuCijenu` i `IzracunajDodatnuCijenu`) imaju coupling samo **1** i **2** jer više ne ovise o `TempData` ni o `CultureInfo`, što ih čini jednostavnim za održavanje i testiranje.
- 
**Napomena o korištenju AI alata:** za pomoć pri izradi testova i izvještaja korišten je AI alat (Claude). Sve što je predano sam provjerila i razumijem.