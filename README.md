# FoodRadar

FoodRadar hilft dabei, Restaurants in der Umgebung zu entdecken. Die App verbindet Suche und Filter mit Bewertungen, einem berechneten Hype-Score und einer Merkliste. Die aktuelle Oberfläche ist ein responsiver Prototyp mit Beispieldaten für Olpe.

## Screenshots

| Desktop | Mobil |
| --- | --- |
| ![FoodRadar auf dem Desktop bei 1440 × 1120 Pixeln](docs/screenshots/foodradar-desktop.png) | ![FoodRadar auf einem Mobilbildschirm bei 390 × 844 Pixeln](docs/screenshots/foodradar-mobile.png) |

## Funktionen

- **Restaurants entdecken:** Restaurantkarten zeigen Küche, Preisniveau, Entfernung, Öffnungsstatus, Bewertung und Anzahl der Bewertungen.
- **Suchen und filtern:** Suche nach Name, Küche oder Adresse; Filter für Küche, Preis, Öffnungsstatus und Suchradius (2, 5, 10 oder 20 km).
- **Ergebnisse sortieren:** nach Hype-Score, Bewertung oder Entfernung.
- **Hype und Status:** Der Hype-Score wird aus den lokalen Beispieldaten zu Bewertungszuwachs, Bewertungsentwicklung und Gesamtbewertungen berechnet. Statuslabels heben etwa angesagte Restaurants, Geheimtipps und etablierte Orte hervor.
- **Merkliste:** Restaurants lassen sich merken und gesammelt anzeigen.
- **Kartenansicht:** Eine schematische Olpe-Karte zeigt die gefilterten Restaurants als auswählbare Bewertungsmarker. Die Kartenansicht lässt sich ein- und ausblenden.
- **Details:** Ein Dialog zeigt Beschreibung, Bewertung, Küche, Preis, Öffnungszeiten und Bewertungsentwicklung des ausgewählten Restaurants.
- **Standortfreigabe:** Über die Standortschaltfläche kann der Browser nach Zustimmung Koordinaten ermitteln. Ohne Freigabe bleibt die Anzeige auf Olpe, NRW.
- **Responsive Oberfläche:** Navigation, Filter, Restaurantkarten und Kartenansicht passen sich an schmale und breite Bildschirme an.

## Technik und Aufbau

Die Lösung besteht aus einer gemeinsam genutzten Blazor-Oberfläche, einem Webhost und einem .NET MAUI-Host:

| Pfad | Aufgabe |
| --- | --- |
| `FoodRadar/FoodRadar.Shared/Pages/Home.razor` | Startseite, Restaurantdarstellung, Suche, Filter, Sortierung, Merkliste, Kartenansicht und Details |
| `FoodRadar/FoodRadar.Shared/wwwroot/app.css` | Gemeinsames Styling und responsive Breakpoints |
| `FoodRadar/FoodRadar.Shared/wwwroot/foodradar.js` | JavaScript-Interop für die Browser-Standortabfrage |
| `FoodRadar/FoodRadar.Shared/Services/IFormFactor.cs` | Gemeinsamer Vertrag für gerätespezifische Informationen |
| `FoodRadar/FoodRadar.Web/Program.cs` | ASP.NET Core Host mit interaktivem serverseitigem Blazor-Rendering |
| `FoodRadar/FoodRadar.Web/Components/App.razor` | HTML-Einstiegspunkt des Webhosts und Einbindung der gemeinsamen Assets |
| `FoodRadar/FoodRadar.Web/Services/FormFactor.cs` | Web-Implementierung des gemeinsamen Formfaktor-Services |
| `FoodRadar/FoodRadar/FoodRadar.csproj` | .NET MAUI-App mit BlazorWebView für native Plattformen |
| `FoodRadar.slnx` | Solution mit Shared-, Web- und MAUI-Projekt |

Die Restaurantdaten und der Filterzustand befinden sich derzeit in `Home.razor`. Die Oberfläche benötigt daher noch kein Backend, speichert Merkliste und Filter aber auch nicht dauerhaft.

## Voraussetzungen

- .NET 10 SDK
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
- Der eingestellte Radius filtert die hinterlegten Entfernungen rund um Olpe. Eine Standortabfrage ändert weder Suchzentrum noch Restaurantdaten.
- Die Karte ist eine CSS-basierte Illustration und kein interaktiver Kartendienst; die OpenStreetMap-Zeile ist nur eine Attribution im UI.
- Die Schaltfläche „Route ansehen“ startet noch keine Navigation. Die Standortkoordinaten werden nur in der Oberfläche angezeigt.
- Merkliste, Suche und Filter werden nur im aktuellen Laufzeit-Zustand gehalten und nicht persistent gespeichert.
- Restaurantfotos werden über Unsplash-URLs geladen; dafür ist eine Internetverbindung erforderlich.

## Tests

Im Repository ist derzeit kein separates Testprojekt vorhanden. Der Webhost lässt sich mit dem oben gezeigten `dotnet build`-Befehl kompilieren.
