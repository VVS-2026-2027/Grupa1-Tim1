# Ines Ćurdo – Projekat 2

Odabrana metoda: `TortaController.Dekoracija(List<string> ukrasi, string slag, string dodaci, string napomena)` (POST)

## 1. McCabe metrika i kontrolni graf

### 1.1 Ručni izračun
Formula: V(G) = P + 1, gdje je P broj tačaka odlučivanja (if, else if, petlja, &&, ||, ?:).

| Dio koda | Broj uslova |
|---|---|
| ukrasi != null && ukrasi.Any() ? ... | 2 |
| slag ? ... | 1 |
| dodaci ? ... | 1 |
| okus == "Bueno" \|\| okus == "Nutella" | 2 |
| okus == "Raffaelo" | 1 |
| okus == "Berry pistachio" | 1 |
| if (ukrasi != null) | 1 |
| foreach | 1 |
| Perlice \|\| Šljokice | 2 |
| Cvijeće, Mašnice, Figurica | 3 |
| slag != "Ništa" && ... | 2 |
| dodaci != "Ništa od ponuđenog" && ... | 2 |
| **Ukupno P** | **19** |

V(G) = 19 + 1 = **20**

Provjera preko grafa: V(G) = E − N + 2 = 56 − 38 + 2 = **20**.

### 1.2 Kontrolni graf
```mermaid
flowchart TD
    n1["1: početak, čitanje TempData"] --> n2
    n2{"2: ukrasi != null"}
    n2 -->|da| n3
    n2 -->|ne| n5
    n3{"3: ukrasi.Any()"}
    n3 -->|da| n4
    n3 -->|ne| n5
    n4["4: ukrasi = join"] --> n6
    n5["5: Nema ukrasa"] --> n6
    n6{"6: slag nije prazan"}
    n6 -->|da| n7
    n6 -->|ne| n8
    n7["7: slag = vrijednost"] --> n9
    n8["8: slag = Ništa"] --> n9
    n9{"9: dodaci nisu prazni"}
    n9 -->|da| n10
    n9 -->|ne| n11
    n10["10: dodaci = vrijednost"] --> n12
    n11["11: dodaci = Ništa od ponuđenog"] --> n12
    n12["12: napomena, osnovna = 20"] --> n13
    n13{"13: okus == Bueno"}
    n13 -->|da| n17
    n13 -->|ne| n14
    n14{"14: okus == Nutella"}
    n14 -->|da| n17
    n14 -->|ne| n15
    n15{"15: okus == Raffaelo"}
    n15 -->|da| n18
    n15 -->|ne| n16
    n16{"16: okus == Berry pistachio"}
    n16 -->|da| n19
    n16 -->|ne| n20
    n17["17: osnovna = 22"] --> n20
    n18["18: osnovna = 23"] --> n20
    n19["19: osnovna = 25"] --> n20
    n20["20: dodatna = 0"] --> n21
    n21{"21: ukrasi != null"}
    n21 -->|da| n22
    n21 -->|ne| n32
    n22{"22: foreach, ima sljedeći ukras"}
    n22 -->|da| n23
    n22 -->|ne| n32
    n23{"23: Perlice"}
    n23 -->|da| n28
    n23 -->|ne| n24
    n24{"24: Šljokice"}
    n24 -->|da| n28
    n24 -->|ne| n25
    n25{"25: Cvijeće"}
    n25 -->|da| n29
    n25 -->|ne| n26
    n26{"26: Mašnice"}
    n26 -->|da| n30
    n26 -->|ne| n27
    n27{"27: Figurica"}
    n27 -->|da| n31
    n27 -->|ne| n22
    n28["28: dodatna += 1"] --> n22
    n29["29: dodatna += 2"] --> n22
    n30["30: dodatna += 3"] --> n22
    n31["31: dodatna += 5"] --> n22
    n32{"32: slag != Ništa"}
    n32 -->|da| n33
    n32 -->|ne| n35
    n33{"33: slag nije prazan"}
    n33 -->|da| n34
    n33 -->|ne| n35
    n34["34: dodatna += 1"] --> n35
    n35{"35: dodaci != Ništa od ponuđenog"}
    n35 -->|da| n36
    n35 -->|ne| n38
    n36{"36: dodaci nisu prazni"}
    n36 -->|da| n37
    n36 -->|ne| n38
    n37["37: dodatna += 1"] --> n38
    n38["38: koeficijent, konačna cijena, TempData, return"]
```

### 1.3 Poređenje s Code Metrics alatom

![Code Metrics](slike/codemetrics.png)

| Metrika | Ručni izračun | Visual Studio |
|---|---|---|
| Cyclomatic Complexity | 20 | 26 |
| Maintainability Index | – | 43 |
| Class Coupling | – | 9 |
| Lines of Source code | – | 42 |

Ručno izračunata ciklomatska kompleksnost je 20, a alat prikazuje 26. Razlika od 6 nastaje jer Visual Studio kao tačke grananja broji i operatore `?.` (null-conditional) i `??` (null-coalescing). Svaki od njih ima dva moguća ishoda: ili je vrijednost `null` ili nije. U prve tri linije metode (`okus`, `oblik`, `boja`) koristi se izraz oblika `TempData[...]?.ToString() ?? "..."`, koji sadrži po jedan `?.` i jedan `??`. To je 3 × 2 = 6 dodatnih grana, pa je 20 + 6 = 26.

U ručnom izračunu nisam brojala ove operatore jer se klasična McCabeova definicija odnosi na naredbe grananja (`if`, petlje, `case`, logičke operatore i ternarni operator). Oba rezultata su ispravna, samo se razlikuju u tome šta smatraju tačkom odlučivanja.

### 1.4 Kvalitet koda kroz metrike

- **Cyclomatic Complexity = 26.** Opća preporuka je da kompleksnost metode ne prelazi 10. Vrijednosti iznad 20 smatraju se visokim rizikom, jer je metodu teško razumjeti, izmijeniti i temeljito testirati. U teoriji bi bilo potrebno 26 testova da se pokriju svi nezavisni putevi. Cijela klasa `TortaController` ima kompleksnost 36, pa ova metoda čini oko 72% kompleksnosti klase.
- **Maintainability Index = 43.** Skala je 0–100 (zeleno je od 20 naviše). Vrijednost je i dalje u zelenoj zoni, ali je najniža u klasi, jer ostale metode imaju od 59 do 100. Indeks se računa iz Halsteadovog volumena, ciklomatske kompleksnosti i broja linija koda.
- **Lines of Source code = 42** (29 izvršnih linija). To je dugačka metoda, a radi četiri stvari odjednom: čita podatke iz `TempData`, formatira tekstove, računa cijenu i upisuje rezultate nazad u `TempData`.
- **Class Coupling = 9.** Metoda zavisi od devet tipova, što je prihvatljivo, ali pokazuje da je previše povezana s infrastrukturom (`TempData`, `CultureInfo`, `List`).

**Zaključak:** metoda je funkcionalno ispravna, ali je preopterećena. Ima previše odgovornosti, dugačke lance `if / else if` i magične brojeve (cijene i koeficijent 1.25). Zbog toga je kandidat za code tuning i refaktoring.