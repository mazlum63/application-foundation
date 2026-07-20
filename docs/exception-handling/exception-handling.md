# ❗ Fehlerbehandlungssystem (Exception Handling)

Das Exception-Handling-System der Anwendung ist einfach aufgebaut und basiert auf einer zentralen `ExceptionHandlingMiddleware`.  
Diese Middleware fängt alle Ausnahmen ab und wandelt sie – je nach Typ – in eine standardisierte `ResponseInfo`-Struktur um, die als HTTP-Response zurückgegeben wird.  
Die `ResponseInfo`-Nachrichten sind vollständig in das Lokalisierungssystem integriert und liefern kulturspezifische Ausgaben. Siehe [Result Pattern](../result-pattern/result-pattern.md)

---

## ⚠️ Unterstützte Exception-Typen

Drei benutzerdefinierte Ausnahmeklassen sind definiert:

### 🔐 `AuthorizationException`

- Wird ausgelöst, wenn ein Benutzer nicht über ausreichende Berechtigungen verfügt.
- Wenn der Benutzer **angemeldet** ist, wird `ForbidAsync()` verwendet.  
  → Eine lokalisierte Fehlermeldung wird zurückgegeben.
- Wenn der Benutzer **nicht angemeldet** ist, wird `ChallengeAsync()` ausgelöst.  
  → Der Benutzer wird zur Authentifizierung aufgefordert.

### 🔄 `ConcurrencyException`

- Wird ausgelöst, wenn ein gleichzeitiger Änderungsversuch erkannt wird (z. B. bei veralteten Datenständen).
- Gibt eine fest definierte, lokalisierte Standardfehlermeldung zurück.

### 🧩 `DomainException`

- Die vielseitigste benutzerdefinierte Ausnahme.
- Alle Felder werden lokalisiert.
- Ermöglicht strukturierte Fehlermeldungen mit den folgenden Feldern:
  - `code`: Fehlercode oder Titel
  - `message`: Hauptfehlermeldung
  - `details`: Optionale Zusatzinformationen
- Über die Methode `WithData(...)` können dynamische Werte in die Fehlermeldungen eingefügt werden.

> 🔸 **Hinweis:** Obwohl `DomainException` für benutzerdefinierte Nachrichten gut geeignet ist, sollte sie **nicht für erwartbare Fehlzustände** (wie Validierungsfehler oder logische Prüfungen) verwendet werden.  
> Dafür wird die Verwendung des **Result-Pattern** empfohlen, da Exceptions aus Performance-Gründen ausschließlich für **unerwartete Fehler** gedacht sind.

---
