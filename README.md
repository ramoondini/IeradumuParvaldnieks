# Ieradumu pārvaldnieks

## Projekta apraksts

Ieradumu pārvaldnieks ir .NET lietotne, kas ļauj lietotājam izveidot un pārvaldīt savus ikdienas ieradumus, sekot līdzi to izpildei un arhivēt ieradumus, kuri vairs nav aktuāli.

Projektā ir izveidota gan .NET MAUI lietotne, gan ASP.NET Core MVC tīmekļa lietotne. Abas izmanto vienu REST API un kopīgu SQL Server datubāzi.

Projekts izstrādāts studiju kursa mājasdarbu ietvaros.

## Izmantotās tehnoloģijas

- C# un .NET 10
- .NET MAUI – mobilās un darbvirsmas lietotnes saskarne
- ASP.NET Core Minimal API – datu apstrāde un saziņa ar klientu lietotnēm
- ASP.NET Core MVC – tīmekļa lietotne
- Razor Views – dinamisku tīmekļa lapu veidošana
- HTML un CSS – RITMS tīmekļa lietotnes dizains
- Entity Framework Core – darbam ar datubāzi
- SQL Server LocalDB – datu glabāšanai
- HTTP un REST API
- Dependency Injection

## Projekta struktūra

- **Domain** – ieradumu entītijas, atkārtošanās nosacījumi un biznesa loģika.
- **Application** – servisi ieradumu pārvaldībai.
- **Infrastructure** – datubāzes konteksts, repozitoriji un EF Core migrācijas.
- **Shared** – koplietojamie datu modeļi.
- **Api** – REST API ieradumu pārvaldībai.
- **MAUI** – lietotāja saskarne ieradumu apskatei un pārvaldībai.
- **Web** – ASP.NET Core MVC tīmekļa lietotne ieradumu pārvaldībai pārlūkā.
- **Console** – konsoles lietotne, kas izmantota projekta sākotnējā izstrādē.

## Galvenās funkcijas

Lietotnē iespējams:

- Apskatīt aktīvos un arhivētos ieradumus.
- Izveidot jaunu ieradumu.
- Labot ieraduma nosaukumu, aprakstu un atkārtošanās biežumu.
- Atzīmēt ieradumu kā izpildītu.
- Apskatīt ieraduma detaļas un izpildes statusu.
- Arhivēt ieradumu un vēlāk to atjaunot.
- Redzēt, kuri ieradumi šodien ir izpildīti.

API nodrošina arī izpildes vēstures iegūšanu un kļūdu apstrādi, piemēram, ja ieradums nav atrasts vai konkrētajā datumā jau ir atzīmēts kā izpildīts.

## Tīmekļa lietotne (5.MD)

Izveidota ASP.NET Core MVC tīmekļa lietotne, kas ļauj pārvaldīt ieradumus interneta pārlūkā.

Tīmekļa lietotnē iespējams:

- Apskatīt aktīvo ieradumu sarakstu.
- Redzēt šodienas progresu, izpildīto un vēl paveicamo ieradumu skaitu.
- Izveidot jaunus ieradumus.
- Apskatīt ieradumu detaļas.
- Labot ieradumu informāciju.
- Arhivēt un atjaunot ieradumus.
- Atzīmēt ieradumus kā izpildītus.
- Saņemt apstiprinājuma un kļūdu paziņojumus.

Tīmekļa lietotnei ir izveidots responsīvs **RITMS dizains**, izmantojot HTML, CSS un Razor Views.

Tīmekļa lietotne izmanto `HttpClient`, lai sazinātos ar esošo ASP.NET Core Minimal API. Tā nepiekļūst SQL Server datubāzei tieši.

Gan Web, gan MAUI lietotne izmanto vienu API un kopīgu datubāzi. Izmaiņas, kas veiktas vienā lietotnē, pēc datu pārlādes ir redzamas arī otrā.

## API galapunkti

| Metode | Adrese | Funkcija |
|---|---|---|
| GET | `/ieradumi` | Iegūt ieradumu sarakstu |
| GET | `/ieradumi/{id}` | Iegūt konkrētu ieradumu |
| POST | `/ieradumi` | Izveidot ieradumu |
| PUT | `/ieradumi/{id}` | Labot ieradumu |
| PUT | `/ieradumi/{id}/arhivet` | Arhivēt ieradumu |
| PUT | `/ieradumi/{id}/atjaunot` | Atjaunot ieradumu |
| POST | `/ieradumi/{id}/izpildes` | Atzīmēt izpildi |
| GET | `/ieradumi/{id}/izpildes` | Iegūt izpildes vēsturi |

Ieradumu sarakstu iespējams iegūt, norādot lietotāja identifikatoru, piemēram, `/ieradumi?lietotajaId=user1`.

## Datubāze

Projektā izmantots **SQL Server LocalDB** kopā ar **Entity Framework Core**.

Ieradumi un to izpildes vēsture tiek glabāti relāciju datubāzē `IeradumuParvaldnieksDb`.

Datubāzē ir divas galvenās tabulas:

- **Ieradumi** – glabā ieradumu informāciju, statusu, izveides un atjaunināšanas datumus.
- **IeradumuIzpildes** – glabā ieradumu izpildes ierakstus un to datumus.

Izpildes ieraksti ir sasaistīti ar ieradumiem, izmantojot ārējo atslēgu.

Datubāzē ir arī ierobežojums, kas nepieļauj divus viena ieraduma izpildes ierakstus vienā datumā.

Dati saglabājas arī pēc API aizvēršanas un atkārtotas palaišanas.

### Datubāzes izveide

Lai projektu palaistu citā datorā, nepieciešams:

1. Instalēt .NET 10 SDK, Visual Studio ar nepieciešamajiem .NET un MAUI komponentiem un SQL Server LocalDB.
2. Atvērt Solution failu Visual Studio.
3. Atvērt **Tools → NuGet Package Manager → Package Manager Console**.
4. Izpildīt komandu:

`Update-Database -Project IeradumuParvaldnieks.Infrastructure -StartupProject IeradumuParvaldnieks.Api -Context IeradumuDbContext`

Komanda izveido datubāzi un tās tabulas, izmantojot projektā iekļauto `InitialCreate` migrāciju.

Datubāzes savienojums ir norādīts API projekta `appsettings.json` failā.

## Projekta palaišana

1. Atvērt Solution failu Visual Studio vidē.
2. Pārliecināties, ka SQL Server LocalDB ir pieejams un datubāzes migrācija ir izpildīta.
3. Izvēlēties **Configure Startup Projects**.
4. Iestatīt **Multiple startup projects**.
5. Izvēlēties nepieciešamos projektus palaišanai.

| Projekts | MAUI testēšana | Web testēšana |
|---|---|---|
| `IeradumuParvaldnieks.Api` | Start | Start |
| `IeradumuParvaldnieks` (MAUI) | Start | None |
| `IeradumuParvaldnieks.Web` | None | Start |

Lai pārbaudītu abu klientu sinhronizāciju, var vienlaikus palaist visus trīs projektus.

Palaist projektus ar **F5**.

### Lokālās adreses

**API:**

`https://localhost:7239/`

**Tīmekļa lietotne:**

`https://localhost:7287/Ieradumi`

Porti norādīti atbilstoši pašreizējai izstrādes konfigurācijai un citā datorā var atšķirties.

## Datu glabāšana un sinhronizācija

Datu glabāšanai tiek izmantots `SqlIeradumuRepository`, kas darbojas ar SQL Server datubāzi.

Iepriekš izmantotais `AtminasIeradumuRepository` ir saglabāts projektā, bet API datu glabāšanai vairs netiek izmantots.

MAUI un Web lietotnes izmanto vienu API, tāpēc ieradumu izveide, labošana, arhivēšana un izpildes atzīmēšana tiek saglabāta kopīgajā datubāzē.

Testēšanai tiek izmantots lietotājs `user1`. Autentifikācija šajā projektā vēl nav ieviesta.

## MAUI Aplikācijas Attēli
<img width="1919" height="1079" alt="Screenshot 2026-11-02 175739" src="https://github.com/user-attachments/assets/ee1189e1-4173-4869-9dc4-4b3a038c6bf3" />
<img width="1919" height="1079" alt="Screenshot 2026-11-02 175746" src="https://github.com/user-attachments/assets/286cb5a7-6ff7-4c90-9432-5db11e40400f" />
<img width="1919" height="1079" alt="Screenshot 2026-11-03 155833" src="https://github.com/user-attachments/assets/3ce1b68b-0316-4306-adc7-41c8951eb146" />
<img width="1919" height="1079" alt="Screenshot 2026-11-03 155829" src="https://github.com/user-attachments/assets/fb4879ca-f77d-4e4e-bc4a-09411024647f" />
<img width="1919" height="1079" alt="Screenshot 2026-11-02 175749" src="https://github.com/user-attachments/assets/09a1a684-d620-4535-ba45-c2191e2a77d8" />

## Web Attēli
<img width="1875" height="993" alt="Screenshot 2026-11-24 165219" src="https://github.com/user-attachments/assets/63f86eec-dfb9-4e57-a2df-dd8415433163" />
<img width="1877" height="994" alt="Screenshot 2026-11-24 165209" src="https://github.com/user-attachments/assets/6a3bd795-7ec8-4e29-a90c-8f1dce3948d5" />
<img width="1875" height="991" alt="Screenshot 2026-11-24 165204" src="https://github.com/user-attachments/assets/8b7c854a-d80a-440f-bcb3-a2edfac02d33" />
<img width="1874" height="992" alt="Screenshot 2026-11-24 165156" src="https://github.com/user-attachments/assets/d9d013d5-6df0-4501-834c-6446acfcc274" />
<img width="1874" height="992" alt="Screenshot 2026-11-24 165149" src="https://github.com/user-attachments/assets/a235a610-782a-4f7a-a015-72d83c97f60a" />
<img width="1876" height="993" alt="Screenshot 2026-11-24 165225" src="https://github.com/user-attachments/assets/977d55c3-8b94-4295-bb05-472926c0d0b5" />

## Izmantotie avoti

Projekta izstrādes laikā izmantoti studiju kursa lekciju materiāli un Microsoft .NET dokumentācija.

GitHub Copilot un ChatGPT tika izmantoti programmēšanas konsultācijām, koda piemēru sagatavošanai, lietotāja saskarnes izstrādei un kļūdu novēršanai.
