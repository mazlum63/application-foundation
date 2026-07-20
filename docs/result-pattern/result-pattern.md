# 📊 Result Pattern

Das Result-Pattern stellt sicher, dass alle API-Antworten in einem einheitlichen Format an das UI zurückgegeben werden.  
Es ist so konzipiert, dass es nicht nur bei erfolgreichen Antworten, sondern auch für **Exceptions** und **Validierungsfehler** verwendet wird.

---

## 🏗️ Struktur

### 🧾 `Result<TValue>` und `Result`

- Zwei Varianten:
  - `Result<TValue>` für Rückgaben mit Daten.
  - `Result` für Rückgaben ohne Daten.
- Beide Varianten enthalten ein gemeinsames Feld `ResultInfo` zur strukturierten Benutzerbenachrichtigung.

---

## ⚙️ Verarbeitung und Erweiterung

### 🧪 `ResultExtension`

- Wandelt `Result`-Objekte schnell in passende `HttpResponse`-Ergebnisse um.
- Bestimmt automatisch den `StatusCode` basierend auf dem Ergebnis.
- Wichtige Methoden:
  - `ToIActionResult()` für einfache Ergebnisse.
  - `ToActionResult()` für Ergebnisse mit Daten.
  - `Match(...)` zur Verzweigung der Logik basierend auf `IsSuccess`.

### 🏭 `ResultFactory`

- Statische Hilfsklasse zur einfachen Erstellung von `Result`-Objekten.
- Methoden:
  - `Success(...)`
  - `Failure(...)`

---

## 🌐 Lokalisierung: `ResultHandlingFilter`

- Wird in der Middleware ausgeführt und verarbeitet alle Rückgaben vom Typ `Result`.
- Wenn `code`, `message` oder `details` enthalten sind:
  - Erfolgt die Übersetzung zur Laufzeit anhand der aktiven Culture.
  - Platzhalter in `data` werden entsprechend ersetzt.

---

## 🧱 Erweiterbarkeit

Wenn `Result` als Basisklasse verwendet wird, können benutzerdefinierte Typen wie `NotFoundResult` oder `UserUpdatedResult` ohne zusätzlichen Aufwand erstellt und verarbeitet werden. Ein Beispiel:

```csharp
public class NotFoundResult : Result
{
    public NotFoundResult() : base(false)
    {
        StatusCode = HttpStatusCode.NotFound;
        ResponseInfo = new ResponseInfo(GeneralErrorCodes.NotFound);
    }

    public NotFoundResult(ResponseInfo responseInfo) : base(false)
    {
        StatusCode = HttpStatusCode.NotFound;
        ResponseInfo = responseInfo;
    }

    public NotFoundResult(string message) : base(false)
    {
        StatusCode = HttpStatusCode.NotFound;
        ResponseInfo = new ResponseInfo(message);
    }
}
```

---

## 🧾 Standardisiertes Fehlerformat: `ResponseInfo`

Das Objekt `ResponseInfo` stellt eine einheitliche Struktur für alle Rückmeldungen bereit – egal ob Erfolg oder Fehler:

| Feld      | Beschreibung                                        |
| --------- | --------------------------------------------------- |
| `code`    | Titel oder Schlüssel der Nachricht                  |
| `message` | Lokalisierte Hauptnachricht                         |
| `details` | Erweiterte optionale Informationen                  |
| `data`    | Platzhalterdaten für dynamische Lokalisierungstexte |

Die `ExceptionHandlingMiddleware` fängt alle geworfenen Ausnahmen ab  
und wandelt sie in lokalisierte `ResponseInfo`-Objekte um – inkl. Culture-Anpassung und Platzhalterersetzung.  
Wenn keine Lokalisierung gefunden wird, wird ein Fallback-Text für die aktuelle Sprache verwendet.

---

## 🧩 UI-Integration mit `ResponseInfoInterceptor`

Im Frontend wird der HTTP-Response durch den **ResponseInfoInterceptor** verarbeitet.  
Wenn die API ein `ResponseInfo`-Objekt zurückgibt, wird dieses analysiert  
und dem Benutzer eine strukturierte Rückmeldung (z. B. Fehler, Warnung oder Erfolg) angezeigt.
