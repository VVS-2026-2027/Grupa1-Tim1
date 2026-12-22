# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Lamija Čobo (Alajbegović)
* **Broj indeksa:** 19609
* **Tim / Grupa:** Tim 1 / Grupa 1
* **Analizirana metoda:** `NarudzbasController.Index()`

---

## 0. Proširenje metode

Originalna metoda imala je ciklomatsku kompleksnost 5. Proširena je unutrašnjom `foreach` petljom i provjerama pozitivne količine i nenegativne jedinične cijene stavke, tako da se za narudžbe s ukupnom cijenom 0 sabiraju proizvodi količine i cijene ispravnih stavki, dok se neispravne stavke preskaču. Nakon proširenja ciklomatska kompleksnost iznosi 8, a metoda se uspješno kompajlira.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `d0a54a6`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 8 | 8 | Identično |
| **Broj linija koda (LOC)** | - | 34 | Lines of Source Code |
| **Indeks održavanja (MI)** | - | 57 | - |
| **Dubina nasljeđivanja / Coupling** | - | N/P / 19 | Dubina nasljeđivanja nije primjenjiva na metodu |

Ručni proračun: metoda sadrži dvije petlje, dva `if` iskaza i tri operatora `&&`, odnosno sedam predikatskih čvorova zbog short-circuit evaluacije.

- $V(G)=7+1=8$
- $V(G)=E-N+2P=20-14+2\cdot 1=8$, gdje je $E=20$ broj grana, $N=14$ broj čvorova i $P=1$ broj povezanih komponenti.

### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**

  ![Rukom nacrtan kontrolni graf](dodatak_izvjestaju/LamijaCobo/CFG.jpg)

* **Screenshot IDE Code Metrics alata:**

  ![Code Metrics – baseline](dodatak_izvjestaju/LamijaCobo/prvi_metrike.png)

* **Raspisane putanje u kontrolom grafu:**

| Putanja | Čvorovi | Slučaj |
| :--- | :--- | :--- |
| P1 | 1 → 2 → 3 → 13 → 14 | Nema narudžbi |
| P2 | 1 → 2 → 3 → 4 → 3 → 13 → 14 | Postojeća ukupna cijena nije 0 |
| P3 | 1 → 2 → 3 → 4 → 5 → 3 → 13 → 14 | Kolekcija stavki je null |
| P4 | 1 → 2 → 3 → 4 → 5 → 6 → 3 → 13 → 14 | Kolekcija stavki je prazna |
| P5 | 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 12 → 3 → 13 → 14 | Unutrašnja petlja bez iteracija |
| P6 | 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 8 → 12 → 3 → 13 → 14 | Nepozitivna količina |
| P7 | 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 8 → 12 → 3 → 13 → 14 | Negativna cijena |
| P8 | 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 8 → 12 → 3 → 13 → 14 | Ispravna stavka |

Navedeno je osam strukturno nezavisnih putanja. P5 nije ostvariva u normalnom izvršavanju jer provjera `Any()` prethodi unutrašnjoj petlji; P3 nije zasebno ostvarena testovima jer EF Core pri učitavanju kolekcije pomoću `Include()` inicijalizira kolekciju.

Sve dodatne putanje mogu se dobiti ponavljanjem vanjske i unutrašnje petlje: od čvora 3 moguće je završiti putem 13 → 14, vratiti se u 3 preko neispunjenog vanjskog uslova ili ući u obračun preko 4 → 5 → 6 → 7 → 8. Unutrašnja petlja ponavlja jedan od prolaza 8 → 9 → 8, 8 → 9 → 10 → 8 ili 8 → 9 → 10 → 11 → 8, a zatim se izlazi putem 8 → 12 → 3. Zbog promjenljivog broja narudžbi i stavki, broj kompletnih putanja nije unaprijed ograničen.

### 1.3. Diskusija kvaliteta koda

**Kratka analiza:** Ciklomatska kompleksnost 8 ukazuje na umjerenu kompleksnost i potrebu za testiranjem različitih putanja, posebno zbog ugniježđenih petlji i složenih uslova. Indeks održavanja 57 pripada zelenoj kategoriji, ali postoji prostor za pojednostavljivanje strukture metode. Class Coupling 19 pokazuje zavisnost od više drugih tipova, uključujući modele i EF Core funkcionalnosti.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `7d3fb68`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

Testovi su implementirani u klasi `NarudzbasControllerIndexTests` korištenjem MSTest okvira i EF Core InMemory baze. U tabeli oznake TC odgovaraju tačnim nazivima testnih metoda u tački 2.2.

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | Izvršeni svi instrumentirani redovi (27/27). | `Index_JednaIspravnaStavka_RacunaCijenu` (TC-04), TC-10 |
| **Branch (Decision) coverage** | Da | Coverlet evidentira 14/14 pokrivenih grana. | `Index_PraznaBaza_VracaPraznuListu` (TC-01), TC-02, TC-03, TC-04, TC-05, TC-07 |
| **Condition coverage** | Da | Testirani pojedinačni uslovi; slučaj null kolekcije nije zasebno izazvan. | `Index_PostojecaCijena_OstajeIsta` (TC-02), TC-03, TC-04, TC-05, TC-06, TC-07, TC-08 |
| **MCDC coverage** | Da | Djelimično ostvarena; nezavisan utjecaj uslova B nije zasebno potvrđen. | `Index_JednaIspravnaStavka_RacunaCijenu` (TC-04), TC-02, TC-03, TC-05, TC-07 |
| **Loop coverage** | Da | Testirano 0, 1, 2 i više iteracija vanjske petlje te 1, 2 i više iteracija unutrašnje; njen nulti prolaz nakon ulaska u petlju nije ostvariv zbog `Any()`. | `Index_PraznaBaza_VracaPraznuListu` (TC-01), TC-04, TC-09, TC-10, TC-11, TC-12, TC-13 |
| **Data flow coverage** | Da | Provjereni ključni tokovi definisanja, korištenja i ažuriranja akumulatora cijene. | `Index_ViseIspravnihStavki_SabiraCijene` (TC-09), TC-02, TC-04, TC-06, TC-07, TC-10, TC-11, TC-12, TC-13 |
| **Path coverage** | Da (djelimično) | Potpuna pokrivenost putanja nije praktično ostvariva zbog petlji; testirane ostvarive bazne putanje i dodatne kombinacije. | `Index_PraznaBaza_VracaPraznuListu` (TC-01), TC-02, TC-03, TC-04, TC-05, TC-06, TC-07, TC-08, TC-09, TC-10, TC-11, TC-12, TC-13 |

Za MCDC posmatrane su odluke $A\land B\land C$ i $D\land E$, gdje su A: `UkupnaCijena == 0`, B: `Stavke != null`, C: `Stavke.Any()`, D: `Kolicina > 0` i E: `CijenaStavke >= 0`.

| Uslov čiji se utjecaj ispituje | Par testova | Rezultat |
| :--- | :--- | :--- |
| A | TC-04, TC-02 | Promjena ishoda vanjskog uslova uz istu nepraznu kolekciju |
| B | — | Nije zasebno potvrđen; C se ne evaluira ako je B netačan |
| C | TC-04, TC-03 | Promjena ishoda vanjskog uslova |
| D | TC-04, TC-05 | Promjena ishoda unutrašnjeg uslova |
| E | TC-04, TC-07 | Promjena ishoda unutrašnjeg uslova |

Kod Data Flow testiranja lokalna varijabla `ukupnaCijena` definiše se u čvoru 7, koristi i redefiniše u čvoru 11, a konačna vrijednost koristi se u čvoru 12. TC-05, TC-06 i TC-07 obuhvataju tok od definicije do dodjele bez sabiranja, TC-04 jednu redefiniciju, TC-09, TC-10 i TC-12 više redefinicija, a TC-11 i TC-13 provjeravaju nezavisnost akumulatora između narudžbi.

### 2.2. Dizajnirani testni slučajevi (Pregled)

Oznaka stavke `(k, c)` predstavlja količinu i jediničnu cijenu; oznaka narudžbe `(ID, U, stavke)` predstavlja ID, početnu ukupnu cijenu i listu stavki.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Index_PraznaBaza_VracaPraznuListu` | Prazna baza | Prazna lista | P1 |
| **TC-02** | `Index_PostojecaCijena_OstajeIsta` | (1, 100, [(2, 30)]) | Cijena = 100 | P2, 4 → 3 |
| **TC-03** | `Index_PrazneStavke_CijenaOstajeNula` | (1, 0, []) | Cijena = 0 | P4, 6 → 3 |
| **TC-04** | `Index_JednaIspravnaStavka_RacunaCijenu` | (1, 0, [(2, 30)]) | Cijena = 60 | P8 |
| **TC-05** | `Index_NultaKolicina_PreskaceStavku` | (1, 0, [(0, 30)]) | Cijena = 0 | P6, 9 → 8 |
| **TC-06** | `Index_NegativnaKolicina_PreskaceStavku` | (1, 0, [(-2, 30)]) | Cijena = 0 | P6, 9 → 8 |
| **TC-07** | `Index_NegativnaCijena_PreskaceStavku` | (1, 0, [(2, -30)]) | Cijena = 0 | P7, 10 → 8 |
| **TC-08** | `Index_NultaCijenaStavke_DozvoljenaStavka` | (1, 0, [(2, 0)]) | Cijena = 0 | P8, 10 → 11 |
| **TC-09** | `Index_ViseIspravnihStavki_SabiraCijene` | (1, 0, [(2, 30), (3, 20), (1, 40)]) | Cijena = 160 | P8 s tri prolaza 8 → 9 → 10 → 11 → 8 |
| **TC-10** | `Index_MijesaneStavke_SabiraSamoIspravne` | (1, 0, [(2, 30), (-2, 15), (1, -10), (3, 20), (0, 50)]) | Cijena = 120 | Kombinacija grana 9 → 8, 10 → 8 i 10 → 11 → 8 |
| **TC-11** | `Index_ViseNarudzbi_IspravanObracunISortiranje` | (1, 0, [(2, 30)]); (2, 100, [(1, 50)]); (3, 0, [(3, 20), (1, 40)]) | ID: 3, 2, 1; cijene: 100, 100, 60 | Tri iteracije vanjske petlje: P8, P2, P8 (uz dodatnu stavku) |
| **TC-12** | `Index_DvijeStavke_IspravnoSabiraCijene` | (1, 0, [(2, 30), (3, 20)]) | Cijena = 120 | P8 s dva prolaza 8 → 9 → 10 → 11 → 8 |
| **TC-13** | `Index_DvijeNarudzbe_NezavisnoRacunaCijene` | (1, 0, [(2, 30)]); (2, 0, [(3, 40)]) | ID: 2, 1; cijene: 120, 60 | Dvije iteracije vanjske petlje, obje s obračunom P8 |

P3 i P5 predstavljaju ograničenja praktično ostvarive pokrivenosti. Ponavljanja putanja u tabeli označavaju iteracije unutar jednog izvršavanja metode, a ne odvojene pozive metode.

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a i Code Coverage alata:**

![Rezultati izvršavanja testova](dodatak_izvjestaju/LamijaCobo/drugi_testovi.png)

![Pokrivenost metode Index](dodatak_izvjestaju/LamijaCobo/drugi_coverage.png)

Svih **13/13 testova** uspješno je izvršeno (0 neuspješnih, 0 preskočenih; trajanje 2,5 s).

| Metrika za metodu Index() | Rezultat |
| :--- | :---: |
| Line Coverage | 100% (27/27) |
| Branch Coverage | 100% (14/14) |

Rezultat je dobijen Coverlet alatom; grafički prikaz generisan je pomoću ReportGeneratora iz [filtriranog XML izvještaja za metodu Index()](dodatak_izvjestaju/LamijaCobo/coverage.Index.xml), izdvojenog iz originalnog [Cobertura izvještaja](dodatak_izvjestaju/LamijaCobo/coverage.cobertura.xml). Postotci se odnose isključivo na instrumentirane linije i grane posmatrane metode, a ne na cijeli kontroler niti predstavljaju dokaz potpune MCDC ili Path pokrivenosti.

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** BenchmarkDotNet 0.15.8, `MemoryDiagnoser`, Release konfiguracija, `ShortRunJob` (3 iteracije zagrijavanja i 3 mjerne iteracije, broj operacija po iteraciji određuje alat). Korištena je InMemory baza sa 100 odnosno 500 narudžbi, po pet stavki svake narudžbe i novim kontekstom pri svakom pozivu; prethodna mjerenja sa 5000 narudžbi bila su preliminarna i nisu uključena u konačno poređenje zbog različite konfiguracije i dugog trajanja.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

Vrijednosti u kolonama vremena i memorije navedene su redoslijedom **100 / 500 narudžbi** iz posljednjeg zajedničkog mjerenja svih verzija. Alocirana memorija (po operaciji) prikazana je približno u KB, preračunata iz zaokruženih MB koje prikazuje alat (1 MB = 1024 KB).

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja (ms) | Alocirana memorija (KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** – `Index()` | `d0a54a6` | Početno stanje proširene metode. | 2,485 / 44,780 | ≈ 3574 / 64492 | 8 | 57 |
| **1. Uklanjanje redundantne provjere** – `Index1()` | `f0877be` | Uklonjena je provjera `Any()` jer foreach petlja sama preskače praznu listu. | 2,309 / 45,788 | ≈ 3574 / 64492 | 7 | 58 |
| **2. Optimizacija praćenja entiteta** – `Index2()` | `0f38b28` | Dodat je `AsNoTracking()` jer metoda ne zapisuje promjene u bazu. | 1,634 / 34,441 | ≈ 3174 / 62577 | 7 | 57 |
| **3. Optimizacija sortiranja** – `Index3()` | `85a9e37` | Sortiranje unutar upita zamijenjeno je sortiranjem postojeće liste pomoću `Sort()`. | 1,634 / 34,501 | ≈ 3164 / 62566 | 7 | 56 |

**Dokaz mjerenja – konačno zajedničko poređenje:**

![Benchmark svih verzija](dodatak_izvjestaju/LamijaCobo/benchmark_Index3.png)

**Ostali dokazi po iteracijama:**

| Faza | Benchmark | Code Metrics | Regresijski testovi |
| :--- | :--- | :--- | :--- |
| Baseline | [Preliminarno mjerenje](dodatak_izvjestaju/LamijaCobo/benchmark_baseline.png) | [Metrike](dodatak_izvjestaju/LamijaCobo/prvi_metrike.png) | [13/13](dodatak_izvjestaju/LamijaCobo/drugi_testovi.png) |
| Index1 | [Mjerenje](dodatak_izvjestaju/LamijaCobo/benchmark_Index1.png) | [Metrike](dodatak_izvjestaju/LamijaCobo/codemetrix_index1.png) | [13/13](dodatak_izvjestaju/LamijaCobo/testrunner_Index1.png) |
| Index2 | [Mjerenje](dodatak_izvjestaju/LamijaCobo/benchmark_index2.png) | [Metrike](dodatak_izvjestaju/LamijaCobo/codemetrix_index2.png) | [13/13](dodatak_izvjestaju/LamijaCobo/testrunner_index2.png) |
| Index3 | [Mjerenje](dodatak_izvjestaju/LamijaCobo/benchmark_Index3.png) | [Metrike](dodatak_izvjestaju/LamijaCobo/codemetrix_index3.png) | [13/13](dodatak_izvjestaju/LamijaCobo/testrunner_index3.png) |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `85a9e3736602759452367008d7f37146e8d94968`

**Kratka analiza:** Uklanjanje provjere `Any()` smanjilo je McCabe metriku sa 8 na 7 i povećalo MI sa 57 na 58, ali nije pokazalo dosljedno ubrzanje niti smanjenje memorije. Najveće poboljšanje izmjereno je nakon uvođenja `AsNoTracking()`, dok sortiranje liste nije donijelo dodatno značajno ubrzanje, a MI je u tim fazama smanjen na 57 i 56. U odnosu na baseline, konačna verzija `Index3()` imala je približno 34,25% i 22,95% niže prosječno vrijeme te 11,46% i 2,98% manje alocirane memorije za 100 i 500 narudžbi. Zbog skraćene benchmark konfiguracije, varijabilnosti mjerenja i InMemory baze, rezultati predstavljaju izmjerene razlike u testnom okruženju, a ne garantovano ubrzanje u produkciji.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `9bcb2ccbee214ed6da420c81bf9dedab7813406c`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Routine Level: *Extract a routine* (slajd 24) | Unutrašnja petlja i obračun izdvojeni su u metodu `IzracunajUkupnuCijenu()`, čime su smanjene dužina i ugniježđenost glavne metode. |
| **2.** | Extract Boolean Function | Statement Level: *Move a complex boolean expression into a well-named boolean function* (slajdovi 21–22) | Provjera količine i cijene izdvojena je u metodu `JeLiStavkaIspravna()`. |
| **3.** | Rename Variable | Data Level: *Rename a variable with a clearer or more informative name* (slajdovi 18–19) | Promjenjiva `ukupnaCijena` preimenovana je u `sumaIspravnihStavki` radi jasnijeg značenja. |
| **4.** | Encapsulation | Class Interface: *Hide routines that are not intended to be used outside the class* (slajd 28) | Izdvojene pomoćne metode definisane su kao `private static` jer su interni detalji implementacije i ne koriste stanje kontrolera. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) – Index3() | Poslije Refaktoringa (Faza 4) – Index4() | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 7 | 4 | -3 |
| **Broj linija koda (LOC)** | 34 | 23 | -11 |
| **Indeks održavanja (MI)** | 56 | 62 | +6 |

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics – poslije refaktoringa](dodatak_izvjestaju/LamijaCobo/codemetrix_index4.png)

Pomoćna metoda `IzracunajUkupnuCijenu()` ima MI 72, McCabe 3, LOC 16 i Coupling 2; Coupling glavne metode ostao je 16. Ciklomatska kompleksnost glavne metode je smanjena raspodjelom logike među metodama, pa smanjenje njene kompleksnosti ne znači uklanjanje ukupne poslovne logike.

### 4.3. Zaključak o refaktoringu

**Kratka analiza:** Izdvajanjem obračuna i provjere ispravnosti stavke smanjeni su ugniježđenost i broj odgovornosti glavne metode, čime je kod postao čitljiviji. McCabe glavne metode smanjen je sa 7 na 4, LOC sa 34 na 23, a MI povećan sa 56 na 62. Nakon refaktoringa ponovljen je postojeći skup testova i svih 13 testova je uspješno izvršeno, što potvrđuje zadržavanje očekivanog ponašanja u provjerenim scenarijima.

![Regresijsko testiranje refaktorisane metode](dodatak_izvjestaju/LamijaCobo/testrunner_Index4.png)
