# Izvještaj: domaća zadaća 1

Dražen Barić. Zadaci: P5 Svojstva niza, C Ograničeni spremnik.

Računalo: Apple M3 Pro, 11 logičkih jezgri. Program radi u Dockeru (.NET 10, Linux, 11 jezgri).
Release, svako mjerenje 3 puta, navedeno najkraće.

---

## P5. Svojstva niza

Biblioteka LIB radi samo s nizom duljine potencije broja 2.
Niz nadopunjujem novim nizom, a LIB ga mijenja na mjestu.
Prazan niz (n = 1, niz b) postaje niz s jednim neutralnim elementom.

| Svojstvo | Niz za Reduce | Operacija | Nadopuna |
|---|---|---|---|
| sortiran | b[i] = a[i] ≤ a[i+1] | AND | true |
| postoji a[i] = i | a[i] = i | OR | false |
| paran broj negativnih | a[i] < 0 | XOR | false |
| sortirani početak | i ako je a[i] > a[i+1], inače int.MaxValue | min | int.MaxValue |

Početak je min + 1, a najviše n. Broj negativnih (za ispis) je Reduce sa zbrajanjem.
Tri provjere i početak rade istodobno, svaki u svom tasku.
Točnost: `isto: da` za primjere, za sve n od 1 do 300 i za sve nizove mjerenja.

### Zamka: nadopuna vrijednošću false

| Nadopuna | Operacija | Ispis za a = 1 3 5 7 9 11 |
|---|---|---|
| false | AND | sortiran: ne (kriva) |
| true | AND | sortiran: da |

Nadopuna mora biti neutralni element: x ⊕ e = x. Za AND je to true, za OR i XOR false.
Lažni element false mijenja AND u false, pa sortirani niz izgleda nesortiran.
Slično pokvare OR s true (uvijek da) i XOR s true (okrene paritet).

### Mjerenja, N = 11 (broj taskova bira biblioteka)

| Niz | n | Slijedno ms | LIB ms | S | E |
|---|---|---|---|---|---|
| 2i + 1 | 1.000 | 0,005 | 1,6 | 0,0033 | 0,00030 |
| zamijenjena zadnja dva | 1.000 | 0,005 | 1,9 | 0,0029 | 0,00026 |
| slučajni | 1.000 | 0,015 | 1,4 | 0,0105 | 0,00096 |
| 2i + 1 | 2^20 | 0,806 | 2.269,5 | 0,0004 | 0,00003 |
| zamijenjena zadnja dva | 2^20 | 0,825 | 2.424,4 | 0,0003 | 0,00003 |
| slučajni | 2^20 | 0,808 | 2.226,9 | 0,0004 | 0,00003 |
| 2i + 1 | 10^6 | 0,802 | 2.505,4 | 0,0003 | 0,00003 |
| zamijenjena zadnja dva | 10^6 | 0,772 | 2.899,3 | 0,0003 | 0,00002 |
| slučajni | 10^6 | 0,861 | 2.527,9 | 0,0003 | 0,00002 |

### Suma prefiksa: LIB Scan i slijedna

| n | Slijedno ms | LIB ms | S | E |
|---|---|---|---|---|
| 2^12 | 0,012 | 2,4 | 0,00498 | 0,000452 |
| 2^16 | 0,110 | 43,9 | 0,00250 | 0,000228 |
| 2^20 | 1,014 | 1.378,7 | 0,00074 | 0,000067 |

### Zašto je LIB sporija

LIB stvara jedan task po paru elemenata na svakoj razini, uz WaitAll.
Za n = 2^20 to je oko dva milijuna taskova za Reduce i još toliko za DownSweep.
Posao po tasku je jedno zbrajanje, pa trošak taska (stvaranje, raspoređivanje) nadmašuje posao.
Slijedna petlja radi n zbrajanja bez troška, uz dobar redoslijed pristupa memoriji.
LIB model pretpostavlja n procesora, a računalo ima 11 jezgri.

### Kako ubrzati

Podijeliti niz u N blokova, jedan po jezgri.
Svaki task slijedno računa sumu prefiksa svog bloka.
Zatim slijedno izračunati pomake blokova (N brojeva).
Na kraju svaki task paralelno doda pomak svom bloku.
Tako je taskova N, a ne n, i posao po tasku je velik.

---

## C. Ograničeni spremnik i narudžbe

Spremnik je `BlockingCollection<Narudzba>(K)`. M producenata i M potrošača su zasebni taskovi.
Iznos narudžbe je iz [100, 10^5] centi. U tekstu zadatka piše »105«, ali su u primjerima zbrojevi oko 50.000 po narudžbi.
Broj narudžbe daje `Interlocked.Increment`.
Producent čeka u `Add` kad je spremnik pun. Potrošač čeka u `GetConsumingEnumerable` kad je prazan.
Gašenje: zastavica zaustavlja producente, glavna dretva čeka da završe i tek tada zove `CompleteAdding`.
Potrošači obrade ostatak i završe.
Najveća popunjenost je `Count` odmah nakon `Add`. Nikad ne prelazi K.
Bez tipkovnice (Docker) program zaustavlja producente nakon 10 s.

### Korak 3: 10 s

| M | K | Stvoreno = obrađeno | Obrađenih u sekundi | Najviše u spremniku |
|---|---|---|---|---|
| 2 | 1 | 5.258 | 525 | 1 |
| 2 | 50 | 5.316 | 526 | 50 |
| 4 | 1 | 10.784 | 1.077 | 1 |
| 4 | 50 | 10.971 | 1.092 | 50 |

U svim pokretanjima: zbrojevi jednaki, obrađenih više puta 0, nijednom 0.
Propusnost raste s M, a ne s K. Potrošači su usko grlo: obrada traje u prosjeku 3 ms, a stvaranje 2 ms.
Zato je spremnik uglavnom pun, pa K = 50 ne daje više.

### Korak 4: M = 4, K = 1, 5 s

| Inačica | Stvoreno | Obrađeno | Nijednom | Najviše u spremniku |
|---|---|---|---|---|
| a) bez ograničenja + Count < K | 5.540 | 5.540 | 0 | 4 (K = 1) |
| b) potrošač završi na praznom spremniku | 5 | 0 | 5 | 1 |

**a)** Provjera i `Add` nisu jedna nedjeljiva radnja. Producenti čekaju na `Count >= K`.
Kad potrošač uzme narudžbu, svi vide mjesto i svi stave. Popunjenost je do K + M − 1.
Brojevi i zbrojevi ostaju točni, pokvaren je samo uvjet popunjenosti.

**b)** Potrošači krenu prije prve narudžbe, vide prazan spremnik i odmah završe.
Prazan spremnik ne znači da je posla gotovo, producenti još rade.
Spremnik od K mjesta se napuni i ništa ga ne prazni. Producenti odustaju na zaustavljanju.
Obrađeno je 0, a sve stvorene narudžbe su neobrađene.
