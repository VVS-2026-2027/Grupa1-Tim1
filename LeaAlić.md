# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Lea Alić
* **Broj indeksa:** 19923
* **Tim / Grupa:** Grupa 1/Tim 1
* **Analizirana metoda:** `NarudzbasController.Create()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Metoda `NarudzbasController.Create` (POST) prije proširenja imala je V(G) = 7, ali nema petlju ni preračunavanje
(ukupna cijena je 0, koeficijent složenosti je konstanta 1.0), pa bi loop coverage, data flow i code tuning bili neprimjenjivi. Zato je proširena:
1. **Petlja:** pekara ne radi nedjeljom i 1. januara, pa se datum preuzimanja pomjera na sljedeći radni dan (`while` s uslovom `DayOfWeek == Sunday || DayOfYear == 1`).
2. **Preračunavanje:** koeficijent složenosti zavisi od hitnosti: 1.5 ako je preuzimanje za manje od 3 dana, inače 1.0.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `1021fa3`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `11` | `10` | Ručno: 10 predikata + 1 = 11, tj. E − N + 2 = 32 − 23 + 2 = 11. Razlika od 1 nastaje jer ja `?.` u `ex.InnerException?.Message` brojim kao granu (čvor 20), a VS ga ne broji. Bez njega ručni proračun također daje 10. |
| **Broj linija koda (LOC)** | - | `79` (izvršnih: 26) | - |
| **Indeks održavanja (MI)** | - | `47` | - |
| **Dubina nasljeđivanja / Coupling** | - | `Coupling: 27; dubina nasljeđivanja (klasa NarudzbasController): 3` | Dubina nasljeđivanja se prikazuje samo na nivou klase. |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![Kontrolni graf](dodatak_izvjestaju/Lea_Alić/kontrolni_graf.jpg)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/Lea_Alić/metrike_baseline.PNG)
* **Raspisane putanje u kontrolom grafu:**
* Čvorovi: 1 provjera načina preuzimanja; 2 nacin = DOSTAVA; 3 nacin = LICNO_PREUZIMANJE; 4 petlja: nedjelja; 5 petlja: 1. januar; 6 pomjeranje datuma za 1 dan; 7 provjera hitnosti; 8 koeficijent 1.5; 9 koeficijent 1.0; 10 čitanje claim-a i provjera da li je prazan; 11 TryParse; 12 ID == 0; 13 upit po emailu; 14 ID iz emaila; 15 upit za bilo kojeg korisnika; 16 ID prvog korisnika; 17 return (tabela prazna); 18 kreiranje i snimanje narudžbe; 19 return Redirect; 20 catch: unutrašnji izuzetak; 21 return s unutrašnjom porukom; 22 return bez nje; 23 kraj.
  * P1: 1-3-4-5-7-9-10-11-12-18-19-23
  * P2: 1-2-4-5-7-9-10-11-12-18-19-23
  * P3: 1-3-4-6-4-5-7-9-10-11-12-18-19-23
  * P4: 1-3-4-5-6-4-5-7-9-10-11-12-18-19-23
  * P5: 1-3-4-5-7-8-10-11-12-18-19-23
  * P6: 1-3-4-5-7-9-10-12-13-14-18-19-23
  * P7: 1-3-4-5-7-9-10-11-12-13-14-18-19-23
  * P8: 1-3-4-5-7-9-10-12-13-15-16-18-19-23
  * P9: 1-3-4-5-7-9-10-12-13-15-17-23
  * P10: 1-3-4-5-7-9-10-11-12-18-20-22-23
  * P11: 1-3-4-5-7-9-10-11-12-18-20-21-23
  * Dodatna putanja za loop coverage (petlja se izvrši dva puta, 1. januar pada na subotu): 1-3-4-5-6-4-6-4-5-7-9-10-11-12-18-19-23

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `V(G) = 10 je na gornjoj granici prihvatljivog,
 a MI = 47 je u zelenoj zoni, ali nizak za metodu od 79 linija. Metoda miješa više odgovornosti (normalizacija datuma, 
 računanje koeficijenta, trostepeno određivanje korisnika, upis u bazu i obrada grešaka), a coupling 27 pokazuje jaku zavisnost od DbContext-a, 
 korisnika i modela. Svih 11 putanja je izvodljivo, pa je potrebno najmanje 11 testova, a za dio njih treba simulirati praznu bazu i izuzetak pri
 snimanju.`

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `7616a5f`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | LicnoPreuzimanje_RadniDan_KreiraNarudzbuSaOsnovnimPoljima, BezClaima_KorisnikPoEmailu_KoristiKorisnikaSaEmailom, BezClaimaIBezEmaila_KoristiBiloKojegKorisnika, PraznaTabelaKorisnika_VracaContentSaGreskom, IzuzetakBezUnutrasnjeg_VracaContentBezUnutrasnjePoruke, Nedjelja_DatumSePomjeraNaPonedjeljak |
| **Branch (Decision) coverage** | Da | / | svi testovi iz tabele 2.2 (svaki uslov je bio i tačan i netačan) |
| **Condition coverage** | Da | Uslov petlje `DayOfWeek == Sunday \|\| DayOfYear == 1` | LicnoPreuzimanje_RadniDan_..., Nedjelja_DatumSePomjeraNaPonedjeljak, PrviJanuar_DatumSePomjeraNaDrugiJanuar |
| **MCDC coverage** | Da | Isti uslov (A \|\| B): tri testa (FF, TF, FT), u svakom paru jedan uslov sam mijenja ishod | LicnoPreuzimanje_RadniDan_..., Nedjelja_DatumSePomjeraNaPonedjeljak, PrviJanuar_DatumSePomjeraNaDrugiJanuar |
| **Loop coverage** | Da | petlja se izvrši 0, 1 i 2 puta; tri ili više iteracija je neizvodljivo jer nakon najviše dva pomjeranja datum postaje radni dan | LicnoPreuzimanje_RadniDan_..., Nedjelja_..., PrviJanuar_..., PrviJanuarNaSubotu_PetljaSeIzvrsiDvaPuta |
| **Data flow coverage** | Da | Varijable `datumPreuzimanja`, `koeficijentSlozenosti` i `stvarniKorisnikId` (definicija-upotreba) | PrviJanuarNaSubotu_..., HitnaNarudzba_..., NenumerickiClaim_KoristiKorisnikaPoEmailu, BezClaimaIBezEmaila_... |
| **Path coverage** | Ne (potpuno) | Zbog petlje i većeg broja grana broj putanja je prevelik; testiran je skup osnovnih (basis) putanja P1-P11 i dodatna putanja za petlju | svi testovi iz tabele 2.2 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `LicnoPreuzimanje_RadniDan_KreiraNarudzbuSaOsnovnimPoljima` | 10.1.2035., "LICNO_PREUZIMANJE", claim "7" | redirect na Index, KorisnikID = 7, status KREIRANA, ukupna cijena 0, koeficijent 1.0, datum nepromijenjen | 1-3-4-5-7-9-10-11-12-18-19-23 |
| **TC-02** | `Dostava_NacinPreuzimanjaJeDostava` | 10.1.2035., "DOSTAVA", claim "7" | NacinPreuzimanja = DOSTAVA | 1-2-4-5-7-9-10-11-12-18-19-23 |
| **TC-03** | `Nedjelja_DatumSePomjeraNaPonedjeljak` | 7.1.2035. (nedjelja) | datum preuzimanja 8.1.2035. | 1-3-4-6-4-5-7-9-10-11-12-18-19-23 |
| **TC-04** | `PrviJanuar_DatumSePomjeraNaDrugiJanuar` | 1.1.2035. (ponedjeljak) | datum preuzimanja 2.1.2035. | 1-3-4-5-6-4-5-7-9-10-11-12-18-19-23 |
| **TC-05** | `PrviJanuarNaSubotu_PetljaSeIzvrsiDvaPuta` | 1.1.2033. (subota) | datum preuzimanja 3.1.2033. | 1-3-4-5-6-4-6-4-5-7-9-10-11-12-18-19-23 |
| **TC-06** | `HitnaNarudzba_KoeficijentJeJedanIPol` | DateTime.Now | koeficijent 1.5 | 1-3-4-5-7-8-10-11-12-18-19-23 |
| **TC-07** | `BezClaima_KorisnikPoEmailu_KoristiKorisnikaSaEmailom` | bez claim-a, korisnici Id 5 (drugi email) i Id 11 (email iz koda) | KorisnikID = 11 | 1-3-4-5-7-9-10-12-13-14-18-19-23 |
| **TC-08** | `NenumerickiClaim_KoristiKorisnikaPoEmailu` | claim "abc", isti korisnici | KorisnikID = 11 | 1-3-4-5-7-9-10-11-12-13-14-18-19-23 |
| **TC-09** | `BezClaimaIBezEmaila_KoristiBiloKojegKorisnika` | bez claim-a, samo korisnik Id 5 | KorisnikID = 5 | 1-3-4-5-7-9-10-12-13-15-16-18-19-23 |
| **TC-10** | `PraznaTabelaKorisnika_VracaContentSaGreskom` | bez claim-a, prazna tabela Users | Content s greškom, nema narudžbe | 1-3-4-5-7-9-10-12-13-15-17-23 |
| **TC-11** | `IzuzetakBezUnutrasnjeg_VracaContentBezUnutrasnjePoruke` | SaveChangesAsync baca izuzetak bez unutrašnjeg | Content "…pao upis -> " | 1-3-4-5-7-9-10-11-12-18-20-22-23 |
| **TC-12** | `IzuzetakSaUnutrasnjim_VracaContentSaUnutrasnjomPorukom` | SaveChangesAsync baca izuzetak s unutrašnjim | Content "…pao upis -> unutrasnja greska" | 1-3-4-5-7-9-10-11-12-18-20-21-23 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Testovi](dodatak_izvjestaju/Lea_Alić/testovi.PNG)
![Coverage](dodatak_izvjestaju/Lea_Alić/coverage.PNG)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `BenchmarkDotNet s MemoryDiagnoser-om (broj iteracija i pokretanja određuje alat automatski), Release konfiguracija, InMemory baza, scenarij bez prijavljenog korisnika i bez korisnika s traženim emailom (izvršavaju se oba upita), mjereno za 100 i 5000 korisnika. Priprema konteksta i kontrolera je ista u svim verzijama i ulazi u mjerenje.
`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

Vrijeme i memorija su navedeni za 5000 korisnika (u zagradi za 100 korisnika).

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `1021fa3` | Početno stanje metode | 2,550.8 µs (254.7 µs) | 2462.73 KB (88.97 KB) | 10 | 47 |
| **1. AsNoTracking** | `ea4c3bc` | Upiti za korisnike se izvršavaju s `AsNoTracking()`, pa se entiteti ne prate. | 2,721.5 µs (198.9 µs) | 2461.79 KB (88.07 KB) | 10 | 48 |
| **2. Projekcija na Id** | `6ee0901` | Umjesto cijelog korisnika dohvata se samo `Id` (`Select(u => u.Id)`). | 2,997.2 µs (215.9 µs) | 2466.92 KB (93.14 KB) | 10 | 47 |
| **3. Jedan upit umjesto dva** | `a427246` | Jedan upit s `OrderByDescending(email == ...)` zamjenjuje dva uzastopna upita. | 1,579.8 µs (165.0 µs) | 1249.04 KB (62.15 KB) | 9 | 50 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `ae2c572`
 **Kratka analiza (maksimalno 4 rečenice):** `Tuning 1 (AsNoTracking) i tuning 2 (projekcija na Id) nisu dali mjerljivo poboljšanje,
 jer su razlike unutar greške mjerenja (pri 5000 korisnika su čak nešto sporije, uz veliko standardno odstupanje), a upit vraća samo
 jednog korisnika pa je ušteda na praćenju i kolonama zanemariva. Tuning 3 (jedan upit umjesto dva) je jedini s jasnim efektom:
 pri 5000 korisnika je oko 38% brži (1,579.8 µs) i troši skoro upola manje memorije (1249.04 KB naspram 2462.73 KB),
 a pri 100 korisnika oko 35% brži i 30% manje memorije. Tuning 3 je ujedno smanjio V(G) sa 10 na 9 (nestaje jedna grana) i 
 povećao MI sa 47 na 50, dok tuning 1 i 2 ne mijenjaju V(G) jer mijenjaju samo način upita. Mjerenje je rađeno na InMemory bazi, 
 a u pravoj bazi `OrderByDescending` sortira tabelu, pa jedan upit ne mora biti brži od dva upita po indeksu.`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `bfda9a8`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract a routine | Routine Level Refactorings: *Extract a routine* (smell: *A routine is too long*) | Iz duge metode izdvojeno pet metoda: `OdrediNacinPreuzimanja`, `PomjeriNaRadniDan`, `IzracunajKoeficijentSlozenosti`, `OdrediKorisnikIdAsync`, `SnimiNarudzbuAsync`. |
| **2.** | Move a complex boolean expression into a well-named boolean function | Statement Level Refactorings | Uslov petlje `DayOfWeek == Sunday \|\| DayOfYear == 1` izdvojen u `JeNeradniDan(datum)`. |
| **3.** | Replace a magic number with a named constant | Data Level Refactorings | Literali `"DOSTAVA"`, email, `3`, `1.5`, `1.0` i tekst greške zamijenjeni konstantama (`NacinDostava`, `EmailPodrazumijevanogKorisnika`, `HitnaNarudzbaDana`, `KoeficijentHitneNarudzbe`, `KoeficijentObicneNarudzbe`, `PorukaPraznaTabelaKorisnika`). |
| **4.** | Rename a variable with a clearer or more informative name | Data Level Refactorings | `trenutniKorisnikIdStr` preimenovano u `claimId`, `stvarniKorisnikId` u `korisnikId`. |
| **5.** | Return as soon as you know the answer instead of assigning a return value within nested if-then-else statements | Statement Level Refactorings | Provjera prazne tabele korisnika (`korisnikId == 0`) više nije ugniježđena unutar bloka za dohvat korisnika, nego je rani `return Content(...)` na vrhu glavne metode. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `9` | `3` | `-6` |
| **Broj linija koda (LOC)** | `56` | `22` | `-34` |
| **Indeks održavanja (MI)** | `50` | `62` | `+12` |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Metrike refaktoring](dodatak_izvjestaju/Lea_Alić/metrike_refaktoring.PNG)


### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `Glavna metoda `Create4` je sada kratak slijed poziva s V(G) = 3 i MI = 62 (ranije 9 i 50),
 pa se čita kao opis toka kreiranja narudžbe. Kompleksnost je raspoređena na šest pomoćnih metoda, od kojih nijedna nema V(G) veći od 3, 
 tako da se svaka može testirati i mijenjati zasebno, a imenovane konstante i metoda `JeNeradniDan` jasno izražavaju poslovna pravila.
 Ukupan broj linija je porastao (`Create4` 22 + pomoćne metode 58 = 80, naspram 56 prije), što je cijena jasnijeg razdvajanja odgovornosti.`
