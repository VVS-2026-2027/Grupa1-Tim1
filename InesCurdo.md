# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Ines Ćurdo
* **Broj indeksa:** 19604
* **Tim / Grupa:** tim 1 - Grupa 1
* **Analizirana metoda:** `TortaController.Dekoracija(List<string> ukrasi, string slag, string dodaci, string napomena)` (POST)


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Proširenje nije bilo potrebno jer je V(G) = 20 (ručno), odnosno 26 (Code Metrics), što je ≥ 7. Metoda već sadrži `if / else if` grananje, petlju (`foreach`) i preračunavanje cijene.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `6d81204`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `20` | `26` | Razlika 6 = 3 × (`?.` + `??`) u prve tri linije (`okus`, `oblik`, `boja`); VS te operatore broji kao grane. Provjereno probnom klasom (`??` = 2, `?.` = 2, kontrola = 1). |
| **Broj linija koda (LOC)** | - | `42 (izvršnih: 29)` | - |
| **Indeks održavanja (MI)** | - | `43` | - |
| **Dubina nasljeđivanja / Coupling** | - | `Coupling: 9; dubina nasljeđivanja (klasa TortaController): 3` | - |

Ručni proračun: V(G) = P + 1 = 19 + 1 = 20, a preko grafa V(G) = E − N + 2 = 56 − 38 + 2 = 20 (19 uslova; `&&` i `||` se broje posebno).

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

Provjera razlike od 6 na probnoj klasi (obrisana nakon mjerenja):

| Metoda | Sadržaj | Cyclomatic Complexity |
|---|---|---|
| A | `return s ?? "x";` | 2 |
| B | `return o?.ToString();` | 2 |
| C | `return s;` | 1 |

![Probna klasa](dodatak_izvjestaju/Ines_Curdo/probno_metrics.png)

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG)** (T = TRUE, F = FALSE; romb je uslov, pravougaonik je naredba; graf je nacrtan na dvije stranice: čvorovi 1 do 12, pa 13 do 38):
  ![Kontrolni graf, rukom, dio 1](dodatak_izvjestaju/Ines_Curdo/kontrolnigraf_rukom1.jpg)
  ![Kontrolni graf, rukom, dio 2](dodatak_izvjestaju/Ines_Curdo/kontrolnigraf_rukom2.jpg)

  Isti graf generisan alatom Graphviz, radi preglednosti (plavi čvorovi su odluke):
  ![Kontrolni graf, Graphviz](dodatak_izvjestaju/Ines_Curdo/kontrolni_graf.png)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/Ines_Curdo/codemetrics.png)
* **Raspisane putanje u kontrolom grafu:** 
  * Čvorovi: 1 čitanje `okus/oblik/boja` iz TempData; 2 `ukrasi != null`; 3 `ukrasi.Any()`; 4 `IzabraniUkrasi = Join`; 5 `IzabraniUkrasi = "Nema ukrasa"`; 6 `slag` nije prazan; 7 `IzabraniSlag = slag`; 8 `IzabraniSlag = "Ništa"`; 9 `dodaci` nisu prazni; 10 `IzabraniDodaci = dodaci`; 11 `IzabraniDodaci = "Ništa od ponuđenog"`; 12 `Napomena`, `osnovnaCijena = 20`; 13 `okus == "Bueno"`; 14 `okus == "Nutella"`; 15 `okus == "Raffaelo"`; 16 `okus == "Berry pistachio"`; 17, 18, 19 `osnovnaCijena = 22, 23, 25`; 20 `dodatnaCijena = 0`; 21 `ukrasi != null`; 22 `foreach`; 23 Perlice; 24 Šljokice; 25 Cvijeće; 26 Mašnice; 27 Figurica; 28–31 `dodatnaCijena += 1, 2, 3, 5`; 32 `slag != "Ništa"`; 33 `slag` nije prazan; 34 `dodatnaCijena += 1`; 35 `dodaci != "Ništa od ponuđenog"`; 36 `dodaci` nisu prazni; 37 `dodatnaCijena += 1`; 38 koeficijent, konačna cijena, upis u TempData, return.
  * P1: 1-2-5-6-8-9-11-12-13-14-15-16-20-21-32-33-35-36-38 (nepoznat okus, sve `null` (osnovna putanja))
  * P2: 1-2-5-6-7-9-10-12-13-17-20-21-32-35-38 (okus Bueno, slag i dodaci "Ništa")
  * P3: 1-2-5-6-8-9-10-12-13-17-20-21-32-33-35-38 (slag = `null`)
  * P4: 1-2-5-6-7-9-11-12-13-17-20-21-32-35-36-38 (dodaci = `null`)
  * P5: 1-2-5-6-7-9-10-12-13-14-17-20-21-32-35-38 (okus Nutella)
  * P6: 1-2-5-6-7-9-10-12-13-17-20-21-32-35-36-37-38 (dodaci = "Voće")
  * P7: 1-2-5-6-7-9-10-12-13-17-20-21-32-33-34-35-38 (slag = "Šlag")
  * P8: 1-2-3-5-6-7-9-10-12-13-17-20-21-22-32-35-38 (prazna lista ukrasa)
  * P9: 1-2-5-6-7-9-10-12-13-14-15-18-20-21-32-35-38 (okus Raffaelo)
  * P10: 1-2-5-6-7-9-10-12-13-14-15-16-19-20-21-32-35-38 (okus Berry pistachio)
  * P11: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-28-22-32-35-38 (ukras Perlice)
  * P12: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-28-22-32-35-38 (ukras Šljokice)
  * P13: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-29-22-32-35-38 (ukras Cvijeće)
  * P14: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-30-22-32-35-38 (ukras Mašnice)
  * P15: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-27-22-32-35-38 (nepoznat ukras "Balon")
  * P16: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-28-22-23-28-22-32-35-38 (dvije iteracije petlje (Perlice, Perlice))
  * P17: 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-27-31-22-32-35-38 (ukras Figurica)
  * Preostale tri nezavisne putanje (V(G) = 20) su neizvodljive jer se isti uslov provjerava dva puta: `ukrasi != null` (čvorovi 2 i 21), `slag` (6 i 33) i `dodaci` (9 i 36). Zato je izvodljivih linearno nezavisnih putanja 17.

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `Kompleksnost 26 je iznad granice od 10 i čini oko 72% kompleksnosti cijele klase TortaController (36), a MI = 43 je najniži u klasi (ostale metode imaju 59–100). Metoda miješa četiri posla (čitanje iz TempData, formatiranje tekstova, izračun cijene, upis u TempData), pa je teško čitljiva i testabilna, a zbog ponovljenih uslova izvodljivo je samo 17 od 20 nezavisnih putanja. Zato je dobar kandidat za code tuning i refaktoring.`

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `34f31db`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | WB_SC1_Bueno_SviUkrasi, WB_SC2_Raffaelo_SviUkrasi, WB_SC3_Berry_SviUkrasi |
| **Branch (Decision) coverage** | Da | Svih 14 odluka ima ishod i tačno i netačno | WB_BC1_SveOdlukeNetacne, WB_BC2_SveOdlukeTacne_Nutella, WB_BC3_Raffaelo_PrazanSpisakUkrasa, WB_BC4_BerryPistachio, WB_BC5_NepoznatUkras, WB_NC1_TempDataImaVrijednosti, WB_NC2_TempDataPrazan_KoristiPodrazumijevano |
| **Condition coverage** | Da | Složeni uslovi s `&&` i `\|\|` (C1–C5); svaki prosti uslov je bar jednom tačan i netačan | WB_MCDC1a, WB_MCDC1b, WB_MCDC1c, WB_MCDC2_Okus_BuenoIliNutella, WB_MCDC3_Ukras_PerliceIliSljokice, WB_MCDC4_Slag, WB_MCDC5_Dodaci |
| **MCDC coverage** | Da | Za svaki od 5 složenih uslova n + 1 testova (maskirani MC/DC zbog kratkog spajanja) | isti testovi kao za Condition coverage |
| **Loop coverage** | Da | `foreach`: 0 (prazna lista i `null`), 1, 2 i 10 iteracija | WB_LOOP1_NulaIteracija_PrazanSpisak, WB_LOOP2_NulaIteracija_NullLista, WB_LOOP3_JednaIteracija, WB_LOOP4_DvijeIteracije, WB_LOOP5_MnogoIteracija |
| **Data flow coverage** | Da | Varijable `osnovnaCijena` i `dodatnaCijena` (definicija-upotreba) | WB_DF1_OsnovnaCijena_SveDefinicijeDolazeDoUpotrebe, WB_DF2_DodatnaCijena_DefinicijaBezPrepravke, WB_DF3_DodatnaCijena_AkumulacijaKrozIteracije, WB_DF4_DodatnaCijena_AkumulacijaKrozNaredbe |
| **Path coverage** | Da (osnovne putanje) | Zbog petlje je broj putanja neograničen, pa je testirano svih 17 izvodljivih linearno nezavisnih putanja | WB_PATH01 … WB_PATH17 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

Ukupno 43 testne metode (56 slučajeva s `DataRow`). Očekivane vrijednosti su izračunate ručno po formuli (osnovna + dodatna) × 1.25.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `WB_SC1_Bueno_SviUkrasi` | Bueno, 5 ukrasa, slag "Šlag", dodatak "Voće" | ukupno 45.00 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-28-22-23-24-28-22-23-24-25-29-22-23-24-25-26-30-22-23-24-25-26-27-31-22-32-33-34-35-36-37-38 |
| **TC-02** | `WB_SC2_Raffaelo_SviUkrasi` | Raffaelo, isto | ukupno 46.25 | 1-2-3-4-6-7-9-10-12-13-14-15-18-20-21-22-23-28-22-23-24-28-22-23-24-25-29-22-23-24-25-26-30-22-23-24-25-26-27-31-22-32-33-34-35-36-37-38 |
| **TC-03** | `WB_SC3_Berry_SviUkrasi` | Berry pistachio, isto | ukupno 48.75 | 1-2-3-4-6-7-9-10-12-13-14-15-16-19-20-21-22-23-28-22-23-24-28-22-23-24-25-29-22-23-24-25-26-30-22-23-24-25-26-27-31-22-32-33-34-35-36-37-38 |
| **TC-04** | `WB_BC1_SveOdlukeNetacne` | nepoznat okus, sve `null` | ukupno 25.00; "Nema ukrasa", "Ništa", "Ništa od ponuđenog" | 1-2-5-6-8-9-11-12-13-14-15-16-20-21-32-33-35-36-38 |
| **TC-05** | `WB_BC2_SveOdlukeTacne_Nutella` | Nutella, 5 ukrasa, slag, dodatak | ukupno 45.00 | 1-2-3-4-6-7-9-10-12-13-14-17-20-21-22-23-28-22-23-24-28-22-23-24-25-29-22-23-24-25-26-30-22-23-24-25-26-27-31-22-32-33-34-35-36-37-38 |
| **TC-06** | `WB_BC3_Raffaelo_PrazanSpisakUkrasa` | Raffaelo, prazna lista | ukupno 28.75 | 1-2-3-5-6-7-9-10-12-13-14-15-18-20-21-22-32-35-38 |
| **TC-07** | `WB_BC4_BerryPistachio` | Berry pistachio, ukrasi `null` | ukupno 31.25 | 1-2-5-6-7-9-10-12-13-14-15-16-19-20-21-32-35-38 |
| **TC-08** | `WB_BC5_NepoznatUkras` | Bueno, ukras "Balon" | ukupno 27.50 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-27-22-32-35-38 |
| **TC-09** | `WB_MCDC1a_Ukrasi_Null` | ukrasi = `null` | "Nema ukrasa" | 1-2-5-6-7-9-10-12-13-17-20-21-32-35-38 |
| **TC-10** | `WB_MCDC1b_Ukrasi_PrazanSpisak` | ukrasi = {} | "Nema ukrasa" | 1-2-3-5-6-7-9-10-12-13-17-20-21-22-32-35-38 |
| **TC-11** | `WB_MCDC1c_Ukrasi_JedanElement` | ukrasi = {Perlice} | "Perlice" | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-28-22-32-35-38 |
| **TC-12** | `WB_MCDC2_Okus_BuenoIliNutella` | Bueno / Nutella / nepoznat okus | osnovna 22.00 / 22.00 / 20.00 | 13-17; 13-14-17; 13-14-15-16-20 |
| **TC-13** | `WB_MCDC3_Ukras_PerliceIliSljokice` | Perlice / Šljokice / Cvijeće | dodatna 1.00 / 1.00 / 2.00 | 23-28; 23-24-28; 23-24-25-29 |
| **TC-14** | `WB_MCDC4_Slag` | "Šlag" / "Ništa" / "" / `null` | dodatna 1.00 / 0.00 / 0.00 / 0.00 | 32-33-34-35; 32-35; 32-33-35; 32-33-35 |
| **TC-15** | `WB_MCDC5_Dodaci` | "Voće" / "Ništa od ponuđenog" / "" / `null` | dodatna 1.00 / 0.00 / 0.00 / 0.00 | 35-36-37-38; 35-38; 35-36-38; 35-36-38 |
| **TC-16** | `WB_NC1_TempDataImaVrijednosti` | TempData: okus Raffaelo, oblik, boja | osnovna 23.00 | 1 (operatori `?.` i `??`) |
| **TC-17** | `WB_NC2_TempDataPrazan_KoristiPodrazumijevano` | prazan TempData | osnovna 22.00 (podrazumijevani Bueno) | 1 (operatori `?.` i `??`) |
| **TC-18** | `WB_LOOP1_NulaIteracija_PrazanSpisak` | ukrasi = {} | dodatna 0.00 | 1-2-3-5-6-7-9-10-12-13-17-20-21-22-32-35-38 |
| **TC-19** | `WB_LOOP2_NulaIteracija_NullLista` | ukrasi = `null` | dodatna 0.00 | 1-2-5-6-7-9-10-12-13-17-20-21-32-35-38 |
| **TC-20** | `WB_LOOP3_JednaIteracija` | {Mašnice} | dodatna 3.00 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-26-30-22-32-35-38 |
| **TC-21** | `WB_LOOP4_DvijeIteracije` | {Cvijeće, Figurica} | dodatna 7.00 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-23-24-25-29-22-23-24-25-26-27-31-22-32-35-38 |
| **TC-22** | `WB_LOOP5_MnogoIteracija` | 10 × Perlice | dodatna 10.00 | 1-2-3-4-6-7-9-10-12-13-17-20-21-22-(23-28-22) × 10 -32-35-38 |
| **TC-23** | `WB_DF1_OsnovnaCijena_SveDefinicijeDolazeDoUpotrebe` | nepoznat okus / Bueno / Raffaelo / Berry pistachio | ukupno 25.00 / 27.50 / 28.75 / 31.25 | 13-14-15-16-20; 13-17-20; 15-18-20; 16-19-20 |
| **TC-24** | `WB_DF2_DodatnaCijena_DefinicijaBezPrepravke` | Bueno, ukrasi `null`, bez slaga i dodatka | dodatna 0.00 | 1-2-5-6-7-9-10-12-13-17-20-21-32-35-38 |
| **TC-25** | `WB_DF3_DodatnaCijena_AkumulacijaKrozIteracije` | Raffaelo, {Perlice, Perlice, Cvijeće} | dodatna 4.00, ukupno 33.75 | 1-2-3-4-6-7-9-10-12-13-14-15-18-20-21-22-23-28-22-23-28-22-23-24-25-29-22-32-35-38 |
| **TC-26** | `WB_DF4_DodatnaCijena_AkumulacijaKrozNaredbe` | Nutella, {Figurica}, "Šlag", "Voće" | dodatna 7.00, ukupno 36.25 | 1-2-3-4-6-7-9-10-12-13-14-17-20-21-22-23-24-25-26-27-31-22-32-33-34-35-36-37-38 |
| **TC-27** | `WB_PATH01` | nepoznat okus, sve `null` (osnovna putanja) | ukupno 25.00 | P1 |
| **TC-28** | `WB_PATH02` | okus Bueno, slag i dodaci "Ništa" | ukupno 27.50 | P2 |
| **TC-29** | `WB_PATH03` | slag = `null` | ukupno 27.50 | P3 |
| **TC-30** | `WB_PATH04` | dodaci = `null` | ukupno 27.50 | P4 |
| **TC-31** | `WB_PATH05` | okus Nutella | ukupno 27.50 | P5 |
| **TC-32** | `WB_PATH06` | dodaci = "Voće" | ukupno 28.75 | P6 |
| **TC-33** | `WB_PATH07` | slag = "Šlag" | ukupno 28.75 | P7 |
| **TC-34** | `WB_PATH08` | prazna lista ukrasa | ukupno 27.50 | P8 |
| **TC-35** | `WB_PATH09` | okus Raffaelo | ukupno 28.75 | P9 |
| **TC-36** | `WB_PATH10` | okus Berry pistachio | ukupno 31.25 | P10 |
| **TC-37** | `WB_PATH11` | ukras Perlice | ukupno 28.75 | P11 |
| **TC-38** | `WB_PATH12` | ukras Šljokice | ukupno 28.75 | P12 |
| **TC-39** | `WB_PATH13` | ukras Cvijeće | ukupno 30.00 | P13 |
| **TC-40** | `WB_PATH14` | ukras Mašnice | ukupno 31.25 | P14 |
| **TC-41** | `WB_PATH15` | nepoznat ukras "Balon" | ukupno 27.50 | P15 |
| **TC-42** | `WB_PATH16` | dvije iteracije petlje (Perlice, Perlice) | ukupno 30.00 | P16 |
| **TC-43** | `WB_PATH17` | ukras Figurica | ukupno 33.75 | P17 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Testovi](dodatak_izvjestaju/Ines_Curdo/wb_testovi.png)
![Coverage](dodatak_izvjestaju/Ines_Curdo/coverage_dekoracija.png)

Svih 56 slučajeva prolazi; metoda `Dekoracija(List<string>, string, string, string)` ima 100% pokrivenost blokova i 100% pokrivenost linija.

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `Stopwatch (vrijeme) i GC.GetAllocatedBytesForCurrentThread() (alocirana memorija), 200.000 poziva × 7 rundi (medijana), Release konfiguracija, scenarij "tipičan slučaj" (3 ukrasa, slag i dodatak). Mjerenje je manje rigorozno od BenchmarkDotNet-a.`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `6d81204` | Početno stanje metode `Dekoracija` | 3.02 µs | 312 B | 26 | 43 |
| **1. Eliminacija zajedničkih podizraza** | `f2a9e29` | Uslovi za `slag`, `dodaci` i `ukrasi != null` računaju se jednom (bool varijable) umjesto dva puta. | 2.97 µs | 312 B | 26 | 42 |
| **2. Jeftinija operacija umjesto skuplje** | `f2a9e29` | `ukrasi.Any()` zamijenjeno s `ukrasi.Count > 0`, a `foreach` petljom `for`. | 2.92 µs | 312 B | 26 | 41 |
| **3. `switch` umjesto lanca `if / else if`** | `f2a9e29` | `switch` izraz za osnovnu cijenu okusa i dodatne cijene ukrasa. | 3.00 µs | 312 B | 17 | 45 |

Napomena: tehnike 1, 2 i 3 su commitovane zajedno (`f2a9e29`), ali je svaka zasebna metoda u kodu (`Dekoracija1`, `Dekoracija2`, `Dekoracija3`), pa se verzije mogu uporediti u kodu.

Ostali scenariji (vrijeme u ns po pozivu, omjer prema originalu):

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

Isti white box testovi (56 slučajeva) pokrenuti su nad svakom novom verzijom: 224 od 224 prolaze, pa je ponašanje ostalo isto.

![Testovi nakon tuninga](dodatak_izvjestaju/Ines_Curdo/tuning_testovi.png)
![Code Metrics poslije tuninga](dodatak_izvjestaju/Ines_Curdo/codemetrics_tuning.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `f2a9e29`
 **Kratka analiza (maksimalno 4 rečenice):** `Alocirana memorija je identična u svim verzijama, a vremenske razlike (±1–3%) su unutar šuma mjerenja, jer najveći dio vremena i alokacija troši TempData i formatiranje stringova, a ne grananje i petlja. Jedini jasan učinak je na metrike: switch u Dekoracija3 smanjuje V(G) s 26 na 17 i broj izvršnih linija s 29 na 26, pa MI raste s 43 na 45. Tuning 1 i 2 ne mijenjaju V(G) (ostaje 26), a dodaju linije koda (42 na 49 i 50), zato MI pada na 42 i 41.`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `6da6610`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract a routine | Routine Level Refactorings: *Extract a routine* (smell: *A routine is too long*) | Iz `Dekoracija3` izdvojene metode `IzracunajOsnovnuCijenu`, `IzracunajDodatnuCijenu` i `UpisiCijene`. |
| **2.** | Replace a magic number with a named constant | Data Level Refactorings (smell: *A primitive data type is overloaded*) | Brojevi `20`, `22`, `23`, `25`, `1.0`, `2.0`, `3.0`, `5.0` i `1.25` zamijenjeni imenovanim konstantama. |
| **3.** | Substitute a simple algorithm for a complex algorithm | Routine Level Refactorings (smell: *Code is duplicated*) | Ponovljena poređenja stringova u `switch` zamijenjena pregledom u tabelama cijena (`CijeneOkusa`, `CijeneUkrasa`, `TryGetValue`). |
| **4.** | Ukloniti kod koji nije potreban | *A program contains code that seems like it might be needed someday* | Uklonjeno čitanje nekorištenih varijabli `oblik` i `boja` iz `TempData`. |
| **5.** | Preimenovanje metoda | *A routine has a poor name* | Pomoćne metode imaju imena koja opisuju jednu stvar koju rade. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `17` | `9` | `-8` |
| **Broj linija koda (LOC)** | `56` | `31` | `-25` |
| **Indeks održavanja (MI)** | `45` | `54` | `+9` |

Pomoćne metode: `IzracunajOsnovnuCijenu` (MI 91, V(G) 2, 4 linije), `IzracunajDodatnuCijenu` (MI 64, V(G) 6, 24 linije), `UpisiCijene` (MI 71, V(G) 1, 7 linija). Svi testovi (512 od 512) prolaze i nad refaktorisanom metodom `DekoracijaRefaktorisano`.

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Metrike refaktoring](dodatak_izvjestaju/Ines_Curdo/codemetrics_refaktoring.png)
![Testovi refaktoring](dodatak_izvjestaju/Ines_Curdo/testovi_refaktoring.png)


### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `Glavna metoda je poslije refaktoringa imala V(G) 9 i MI 54 (ranije 17 i 45) uz skraćenje s 56 na 31 liniju, a pomoćne metode imaju V(G) najviše 6 i MI od 64 do 91. Kompleksnost nije nestala nego je raspoređena, pa se izračun cijene može čitati i testirati odvojeno od upisa u TempData. Cijena je veći ukupan broj linija, zbog pomoćnih metoda i tabela cijena.`

**Napomena o korištenju AI alata:** za pomoć pri izradi testova i izvještaja korišten je AI alat (Claude). Sve što je predano sam provjerila i razumijem.
