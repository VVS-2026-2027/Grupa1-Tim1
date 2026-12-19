# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Amra Merdžanić
* **Broj indeksa:** 19721
* **Tim / Grupa:** tim 1 - Grupa 1
* **Analizirana metoda:** `KorpasController.KreirajNarudzbuIzKorpe()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Proširenje nije bilo potrebno jer je V(G) = 9 ≥ 7

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `472dea3 `

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `9` | `9` | `Identično: 8 prostih uslova + 1; složeni uslov s `\|\|` se broji kao 3 uslova.` |
| **Broj linija koda (LOC)** | - | `83 (izvršnih: 32)` | - |
| **Indeks održavanja (MI)** | - | `44` | - |
| **Dubina nasljeđivanja / Coupling** | - | `Coupling: 20; dubina nasljeđivanja (klasa KorpasController): 3` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![Kontrolni graf](dodatak_izvjestaju/Amra_Merdzanic/kontrolni_graf.jpg)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/Amra_Merdzanic/code_metrics.png)
* **Raspisane putanje u kontrolom grafu:** 
* Čvorovi: 1 čitanje TempData; 2 `nazivi == null`; 3 `cijene == null`; 4 `nazivi.Length == 0`; 5 inicijalizacija `korisnikId` i čitanje claim-a; 6 claim nije prazan; 7 `int.TryParse`; 8 `korisnikId == 0`; 9 dohvat prvog korisnika; 10 `prviKorisnik != null`; 11 `korisnikId = prviKorisnik.Id`; 12 `medjuzbir = 0`; 13 `foreach`; 14 sabiranje cijene; 15 kreiranje i snimanje narudžbe; 16 `for`; 17 kreiranje torte i stavke; 18 `SaveChanges` i čišćenje TempData; 19 izlaz.
  * P1: 1-2-19
  * P2: 1-2-3-19
  * P3: 1-2-3-4-19
  * P4: 1-2-3-4-5-6-7-8-12-13-14-13-15-16-17-16-18-19
  * P5: 1-2-3-4-5-6-8-9-10-11-12-13-14-13-15-16-17-16-18-19
  * P6: 1-2-3-4-5-6-8-9-10-12-13-14-13-15-16-17-16-18-19
  * P7: 1-2-3-4-5-6-7-8-9-10-11-12-13-14-13-15-16-17-16-18-19
  * P8: 1-2-3-4-5-6-7-8-12-13-15-16-17 (`foreach` 0 puta, pa `IndexOutOfRangeException` u `for` petlji)
  * Deveta nezavisna putanja (`for` 0 puta, čvorovi …15-16-18) je neizvodljiva jer `nazivi.Length == 0` završava već u čvoru 4. Zato je V(G) = 9, a izvodljivih nezavisnih putanja je 8.

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `V(G) = 9 je blizu praga od 10 iznad kojeg se metoda smatra rizičnom,
 a MI = 44 je nizak za metodu od 83 linija. Metoda miješa više odgovornosti (određivanje korisnika, računanje cijene,
 upis u bazu) i zavisi od TempData, User i DbContext (coupling 20), pa je testiranje teško i traži pripremu okruženja.
 Osam izvodljivih putanja znači da je potrebno najmanje osam testova.`

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `[unijeti hash]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `[Da/Ne]` | `[npr. /]` |  
| **Branch (Decision) coverage** | `[Da/Ne]` | `[npr. /]` |  |
| **Condition coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **MCDC coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Loop coverage** | `[Da/Ne]` | `[npr. Nema petlji]` | |
| **Data flow coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Path coverage** | `[Da/Ne]` | `[npr. Beskonačan broj puteva zbog petlje]` |  |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NazivTesta_1` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 4 -> 8]` |
| **TC-02** | `NazivTesta_2` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 3 -> 5 -> 8]` |
| **TC-03** | `[...]` | `[...]` | `[...]` | `[...]` |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  `(slika)`

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[npr. BenchmarkDotNet / Stopwatch (navesti broj iteracija)]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[hash]` | Početno stanje metode | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **1. [Naziv tehnike 1]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **2. [Naziv tehnike 2]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **3. [Naziv tehnike 3]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[unijeti hash]`
 **Kratka analiza (maksimalno 4 rečenice):** `[Prokomentarisati utjecaj tuninga na brzinu/memoriju i objasniti zašto je došlo do promjene McCabe metrike i Indeksa održavanja.]`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `[npr. Extract Method]` | `[npr. Stavka 4 - Preduga metoda]` | `[Izdvojen blok za validaciju u zasebnu metodu]` |
| **2.** | `[npr. Replace Magic Number]` | `[npr. Stavka 12 - Magični brojevi]` | `[Uvedene konstante za koeficijente]` |
| **3.** | `[...]` | `[...]` | `[...]` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[broj]` | `[broj]` | `[npr. -4]` |
| **Broj linija koda (LOC)** | `[broj]` | `[broj]` | `[npr. -12]` |
| **Indeks održavanja (MI)** | `[broj]` | `[broj]` | `[npr. +15]` |

 **Screenshot finalnog stanja Code Metrics alata:**
  `(slika)`

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[Kako je refaktoring utjecao na čitljivost i metrike?]`
