# FoodRadar

FoodRadar hilft dabei, lokale Restaurants auf eine moderne, mobile-first Art zu entdecken. Der Feed verbindet Restaurantinfos, Bewertungen, Hype-Highlights, Filter, Merkliste und eine Kartenansicht. Die mitgelieferten Restaurants sind Beispieldaten für Olpe.

## Screenshots

| Desktop | Mobil |
| --- | --- |
| ![FoodRadar auf dem Desktop bei 1440 × 1120 Pixeln](docs/screenshots/foodradar-desktop.png) | ![FoodRadar auf einem Mobilbildschirm bei 390 × 844 Pixeln](docs/screenshots/foodradar-mobile.png) |

## Funktionen

- **Feed entdecken:** Bildstarke Restaurantkarten und die dunkle, mobile-first Oberfläche orientieren sich an vertrauten Social-Discovery-Mustern, ohne TikToks Branding oder UI exakt nachzubauen.
- **Restaurants entdecken:** Karten zeigen Küche, Preisniveau, Entfernung, Öffnungsstatus, Bewertung und Anzahl der Bewertungen.
- **Suchen und filtern:** Suche nach Name, Küche oder Adresse; Filter für Küche, Preis, Öffnungsstatus und Suchradius (2, 5, 10 oder 20 km).
- **Ergebnisse sortieren:** nach Hype-Score, Bewertung oder Entfernung.
- **Hype und Status:** Der Score wird aus der Bewertungsdynamik der Beispieldaten berechnet. Abgestufte Labels heben „Im Hype“, „Sehr im Hype“ und „Mega im Hype“ mit Feuer-Highlights hervor; Geheimtipps und bewährte Orte haben eigene Labels.
- **Merkliste:** Restaurants lassen sich merken und gesammelt anzeigen.
- **Kartenansicht:** Eine schematische Olpe-Karte zeigt die gefilterten Restaurants als auswählbare Bewertungsmarker. Die Kartenansicht lässt sich ein- und ausblenden.
- **Details:** Ein Dialog zeigt Beschreibung, Bewertung, Küche, Preis, Öffnungszeiten und Hype-Score. Gespeicherte Community-Signale können mit Link zur jeweiligen Quelle angezeigt werden.
- **Standortfreigabe:** Über die Standortschaltfläche kann der Browser nach Zustimmung Koordinaten ermitteln. Ohne Freigabe bleibt die Anzeige auf Olpe, NRW.
- **Responsive Oberfläche:** Navigation, Filter, Feedkarten und Kartenansicht passen sich an schmale und breite Bildschirme an.

## Technik und Aufbau

Die Lösung besteht aus einer gemeinsam genutzten Blazor-Oberfläche, einem Webhost mit SQLite und einem .NET MAUI-Host:

| Pfad | Aufgabe |
| --- | --- |
| `FoodRadar/FoodRadar.Shared/Pages/Home.razor` | Feed, Suche, Filter, Sortierung, Hype-Tiers, Merkliste, Kartenansicht und Details |
| `FoodRadar/FoodRadar.Shared/Models/Restaurant.cs` | Restaurant-, Social-Account-, Social-Content- und Hype-Historienmodelle |
| `FoodRadar/FoodRadar.Shared/Services/IRestaurantCatalogService.cs` | Vertrag für Restaurantdaten sowie Beispieldaten für den MAUI-Demohost |
| `FoodRadar/FoodRadar.Shared/wwwroot/app.css` | Gemeinsames Feed-Design und responsive Breakpoints |
| `FoodRadar/FoodRadar.Shared/wwwroot/foodradar.js` | JavaScript-Interop für die Browser-Standortabfrage |
| `FoodRadar/FoodRadar.Web/Data/FoodRadarDbContext.cs` | EF-Core-Schema für Restaurants, verknüpfte Social-Accounts, Social-Inhalte und Hype-Snapshots |
| `FoodRadar/FoodRadar.Web/Data/SqliteRestaurantCatalogService.cs` | Liest Restaurants und Social-Signale aus SQLite |
| `FoodRadar/FoodRadar.Web/Data/RestaurantSeedData.cs` | Initiale lokale Beispieldaten |
| `FoodRadar/FoodRadar.Web/Program.cs` | ASP.NET Core Host, interaktives serverseitiges Blazor, SQLite-Konfiguration und Initialisierung |
| `FoodRadar/FoodRadar.Web/appsettings.json` | Nicht geheime Standardwerte und leere Integrations-Platzhalter, gebunden an serverseitige Options |
| `FoodRadar/FoodRadar.Web/Components/App.razor` | HTML-Einstiegspunkt des Webhosts und Einbindung der gemeinsamen Assets |
| `FoodRadar/FoodRadar.Web/Services/FormFactor.cs` | Web-Implementierung des gemeinsamen Formfaktor-Services |
| `FoodRadar/FoodRadar/FoodRadar.csproj` | .NET MAUI-App mit BlazorWebView für native Plattformen |
| `FoodRadar.slnx` | Solution mit Shared-, Web- und MAUI-Projekt |

Der Webhost legt beim ersten Start `FoodRadar/FoodRadar.Web/App_Data/FoodRadar.db` an und importiert die Beispieldaten, wenn die Restauranttabelle leer ist. Die Datenbankdatei ist von Git ausgeschlossen. Das EF-Core-Modell sieht verknüpfte Social-Konten, importierte Inhalte und zeitgestempelte Hype-Snapshots vor. Der MAUI-Host verwendet momentan noch Beispieldaten direkt aus dem gemeinsamen Projekt; eine Synchronisierung mit dem Web-Backend ist noch nicht implementiert.

## KI- und Social-Media-Konfiguration

Es sind **keine API-Schlüssel, Zugangsdaten oder kostenlosen Cloud-Konten voreingetragen**. Einen allgemein nutzbaren, kostenlosen KI-API-Schlüssel gibt es nicht; Zugangsdaten sind an persönliche Konten und Nutzungsbedingungen gebunden. Die leeren Optionen in `appsettings.json` sind nur ein Server-Konfigurationsgerüst und aktivieren keine KI-Auswertung oder Social-Media-Abfrage.

Zugangsdaten dürfen nur von Serveradministratoren über sichere Deployment-Konfiguration oder .NET User Secrets gesetzt werden. Beispiel für lokale Entwicklung (Werte selbst über den Secret Manager einsetzen, nicht committen):

```bash
dotnet user-secrets set "Integrations:Ai:BaseUrl" "<HTTPS-Endpunkt>" --project FoodRadar/FoodRadar.Web/FoodRadar.Web.csproj
dotnet user-secrets set "Integrations:Ai:Model" "<Modellname>" --project FoodRadar/FoodRadar.Web/FoodRadar.Web.csproj
dotnet user-secrets set "Integrations:Ai:ApiKey" "<persönlicher API-Schlüssel>" --project FoodRadar/FoodRadar.Web/FoodRadar.Web.csproj
```

In produktiven Umgebungen können dieselben Einstellungen als geschützte Umgebungsvariablen mit doppelten Unterstrichen gesetzt werden, zum Beispiel `Integrations__Ai__ApiKey`. Schlüssel gehören **nicht** in `appsettings.json`, Browsercode oder die Datenbank. Es gibt derzeit keine Administrationsseite für Zugangsdaten; der Zugang wird absichtlich auf Administratoren mit Server-/Deployment-Zugriff begrenzt.

Für lokale Experimente ist ein selbst betriebener Ollama-Server eine mögliche Option ohne Cloud-API-Schlüssel (zum Beispiel OpenAI-kompatibler Endpunkt `http://localhost:11434/v1`). Dafür muss Ollama mit einem Modell selbst installiert und gestartet werden; FoodRadar ruft diese Schnittstelle aktuell noch nicht auf.

Die Datenbank und Einstellungen bereiten offizielle Integrationen vor, rufen aber noch keine Plattformen oder KI-Dienste auf. TikTok-, Instagram- und YouTube-Kommentare dürfen nicht durch Scraping oder Umgehung von Zugriffsbeschränkungen gesammelt werden. Eine Umsetzung benötigt je Plattform freigegebene offizielle APIs, OAuth/Einwilligungen, Prüfung der Nutzungsbedingungen, Datenschutz- und Löschkonzepte sowie eine KI-Integration mit serverseitigem Schlüsselmanagement. Verfügbarkeit und Umfang von Kommentar-APIs variieren je Plattform und Kontotyp; „alle Social-Media-Apps“ können nicht pauschal angebunden werden.

## Voraussetzungen

- .NET 10 SDK
- Für den Webhost SQLite über Entity Framework Core (wird über NuGet wiederhergestellt; verwendet die SQLite-Systembibliothek)
- Für native Builds zusätzlich die passende .NET MAUI-Workload sowie die SDKs und Buildwerkzeuge der Zielplattform (zum Beispiel Android SDK oder Xcode)

## Web-App starten

Im Repository-Stammverzeichnis:

```bash
dotnet run --project FoodRadar/FoodRadar.Web/FoodRadar.Web.csproj
```

Die Entwicklungs-Launch-Profile starten die Web-App unter `http://localhost:5159` (HTTP) oder `https://localhost:7132` (HTTPS). Der Browser kann nach einer Freigabe für die Standortabfrage fragen.

Web-Projekt separat bauen:

```bash
dotnet build FoodRadar/FoodRadar.Web/FoodRadar.Web.csproj
```

## Native App

Das MAUI-Projekt liegt unter `FoodRadar/FoodRadar`. Es ist für Android konfiguriert; iOS und Mac Catalyst werden außerhalb von Linux ergänzt, Windows auf Windows. Native Builds setzen die jeweilige Plattform-Workload und deren Buildumgebung voraus. Die Web-App lässt sich unabhängig davon über das Web-Projekt starten und bauen.

## Aktueller Umfang und Grenzen

- Die sechs Restaurants und ihre Bewertungen sind fest eingetragene **Beispieldaten**. Es gibt noch keine Anbindung an Restaurant-, Bewertungs- oder Social-Media-Dienste.
- Die Hype-Stufen nutzen derzeit lokale Beispielwerte. Beim ersten Anlegen der SQLite-Datenbank werden Demo-Restaurants und deren Start-Scores gespeichert; Social-Konten und Kommentar-Inhalte sind für spätere Adapter modelliert, werden aber noch nicht befüllt.
- Der Webhost liest Restaurantdaten aus SQLite. Die MAUI-App ist noch eine UI-Demo und verwendet weiterhin Beispieldaten im Speicher.
- Die Merkliste, Suche und Filter werden nur im aktuellen Laufzeit-Zustand gehalten und nicht dauerhaft gespeichert.
- Der eingestellte Radius filtert die hinterlegten Entfernungen rund um Olpe. Eine Standortabfrage ändert weder Suchzentrum noch Restaurantdaten.
- Die Karte ist eine CSS-basierte Illustration und kein interaktiver Kartendienst; die OpenStreetMap-Zeile ist nur eine Attribution im UI.
- Die Schaltfläche „Route ansehen“ startet noch keine Navigation. Die Standortkoordinaten werden nur in der Oberfläche angezeigt.
- Restaurantfotos werden über Unsplash-URLs geladen; dafür ist eine Internetverbindung erforderlich.
- Das Schema wird beim Start initial angelegt (`EnsureCreated`). Für produktive Schemaänderungen müssen EF-Core-Migrationen und ein Backup-/Upgrade-Verfahren ergänzt werden.

## Tests

Im Repository ist derzeit kein separates Testprojekt vorhanden. Der Webhost lässt sich mit dem oben gezeigten `dotnet build`-Befehl kompilieren.
