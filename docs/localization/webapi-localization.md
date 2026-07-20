## 🌐 Lokalisierungssystem (JSON-basiert)

Das Lokalisierungssystem wurde so konzipiert, dass es alle Lokalisierungstexte aus **JSON-Dateien** liest.  
Dazu wurden die ASP.NET Core Standarddienste durch eigene Implementierungen ersetzt:  
`IStringLocalizer` und `IStringLocalizerFactory` wurden durch benutzerdefinierte Services ersetzt und im **Dependency Injection Container** registriert.

```csharp
services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
services.AddScoped<IStringLocalizer, JsonStringLocalizer>();
```

---

### 🧠 Funktionsweise

- Das System durchsucht beim Start **alle Assemblies**, die mit `Helpdesk` beginnen.
- Es erkennt alle Klassen, die mit dem Attribut `[LocalizationResource]` markiert sind.
- Anhand dieser Ressourcenklassen werden die entsprechenden **Embedded JSON-Dateien** gefunden und geladen.
- Die Lokalisierung wird **modulbasiert** verwaltet und nach Sprache gruppiert.

---

### 📁 Struktur der JSON-Dateien

Die unterstützten Sprachen sind aktuell:

- **Deutsch (de)**
- **Englisch (en)**

Dateinamen müssen im Format `en.json`, `de.json` usw. vorliegen.  
Die Lokalisierungsdateien sollten sich im jeweiligen Modul im Ordner `Localization` befinden und als **EmbeddedResource** markiert sein.

---

### 📌 Namenskonventionen

- **Backend-only** Key (also solche, die nicht in der UI verwendet werden), sollten mit dem Prefix **`BEOnly`** beginnen.
- Die Lokalisierungsschlüssel werden im Format `ResourceName__Key` verwendet.  
  Der Begriff „Resource“ im Klassennamen wird dabei ignoriert. Beispiel:  
  `UserResource` → `User__WelcomeMessage`

---

### 🧱 Ressourcenklassen & Attribut

- Jede Lokalisierungs-JSON benötigt eine zugehörige C#-Ressourcenklasse mit dem Attribut `[LocalizationResource]`.
- Diese Klasse dient als **logische Gruppierung** für die Übersetzungen eines Moduls.
- Sie ermöglicht eine saubere Isolation, selbst wenn mehrere Ressourcen denselben Schlüssel verwenden.

---

### 🧪 Beispielhafte Schritte zur Erstellung

1. Erstelle einen Ordner `Localization` im Modul.
2. Lege dort pro Sprache eine JSON-Datei wie `en.json` oder `de.json` an.
3. Markiere die Dateien im `.csproj` als `EmbeddedResource`.
   ```csharp
   <ItemGroup>
    <EmbeddedResource Include="Localization\*.json" />
    <Content Remove="Localization\*.json" />
   </ItemGroup>
   ```
4. Erstelle eine Klasse z. B. `HelpdeskGeneralResource`, und versehe sie mit `[LocalizationResource]`.
   ```csharp
   [LocalizationResource]
   public class HelpdeskGeneralResource
   {
   }
   ```
5. Nach dem Build erkennt das System die Dateien automatisch.

---

### 🌍 Culture Middleware

Beim Wechsel von UI zu Razor-Seiten im Backend (z. B. durch Redirects) wird die aktuelle Sprache per **Query-Parameter** (`culture` oder `returnUrl`) übergeben.  
Die Middleware liest diesen Parameter aus und aktualisiert die aktuelle Kultur entsprechend.

Dadurch wird sichergestellt, dass sowohl die **UI** (z. B. über `localStorage`) als auch das **Backend** dieselbe Sprache verwenden.

---

### 🔄 Zugriff aus der UI

Ein spezieller `LocalizationController` stellt die Lokalisierungseinträge für die UI bereit.  
Er bietet einen einzigen `GET`-Endpunkt, um alle Texte der aktuellen Sprache abzurufen.  
Da Lokalisierungstexte statisch sind, ist **keine Bearbeitung oder Löschung über die API** vorgesehen.

---
