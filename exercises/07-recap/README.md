# Vježba 7

Početni projekti za studente. Zadaci su opisani u `../Vjezba7_upute.html`.

## Struktura

Svaki zadatak je zaseban projekt u rješenju `Vjezba7.sln`, pa se pokreće samostalno, bez izbornika. Cijeli zadatak, zajedno s početnim naredbama, nalazi se u jednoj datoteci.

| Zadatak | Mapa projekta | Datoteka |
|---|---|---|
| 1 | `Zadatak1_Filozofi/` | `Zadatak1_Filozofi/Zadatak1_Filozofi.cs` |
| 2 | `Zadatak2_Parkiraliste/` | `Zadatak2_Parkiraliste/Zadatak2_Parkiraliste.cs` |
| 3 | `Zadatak3_RedPoruka/` | `Zadatak3_RedPoruka/Zadatak3_RedPoruka.cs` |
| 4 | `Zadatak4_PetGresaka/` | `Zadatak4_PetGresaka/Zadatak4_PetGresaka.cs` |

## Otvaranje i pokretanje

- **Visual Studio:** otvorite `Vjezba7.sln`. Desni klik na projekt zadatka > *Set as Startup Project*, zatim F5 (ili Ctrl+F5).
- **JetBrains Rider:** File > Open i odaberite `Vjezba7.sln`. U popisu konfiguracija pokretanja (gore desno) odaberite projekt zadatka i pokrenite ga.
- **Visual Studio Code:** File > Open Folder i odaberite ovu mapu. Instalirajte predloženo proširenje C# Dev Kit (ili C#). Pokretanje: F5, konfiguracija »Vježba 7: zadatak N (Debug)«. Za mjerenje vremena odaberite konfiguraciju **Release**.
- **Naredbeni redak:** svaki zadatak pokreće se iz svoje mape, samo s `dotnet run`, npr. `cd Zadatak1_Filozofi` pa `dotnet run`. Za mjerenja: `dotnet run -c Release`. Iz ove mape radi i `dotnet run --project Zadatak1_Filozofi`.

Projekti ciljaju .NET 10. Ako imate samo Visual Studio 2022, u datoteci `.csproj` svakog zadatka (`<TargetFramework>`) promijenite `net10.0` u `net8.0`, a u `.vscode/launch.json` isto u putanjama programa.

Zadatak 1 namjerno zaglavi u zadanoj inačici: `Main` čeka najviše 5 s, ispiše stanje i nastavi.
