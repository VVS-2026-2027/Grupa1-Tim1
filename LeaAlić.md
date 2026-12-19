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
