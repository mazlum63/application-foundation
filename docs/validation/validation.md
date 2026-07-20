# ✅ Validierungssystem

Das Validierungssystem basiert auf den in ASP.NET Core integrierten `DataAnnotation`-Attributen.  
Alle Standardattribute wurden durch benutzerdefinierte Varianten ersetzt, bei denen die Methode `IsValid` überschrieben wurde.  
In dieser Methode wird die Fehlermeldung mithilfe des Lokalisierungssystems entsprechend der zur Laufzeit aktiven Culture generiert.

> ⚠️ Standard-`DataAnnotation`-Attribute lesen die Culture nur beim Start der Anwendung aus.  
> Ändert sich die Culture zur Laufzeit, bleiben die ursprünglichen Fehlermeldungen bestehen.  
> Daher wurden eigene Attribute entwickelt, um dynamisch lokalisierte Validierungsnachrichten zur Laufzeit bereitzustellen.


Zusätzlich wurde ein globaler `ValidationResultFilter` implementiert.  
Dieser Filter fängt alle Validierungsfehler auf und wandelt sie in ein konsistentes Result-Pattern um, bevor sie an den Client zurückgegeben werden.

---

## 🧑‍💻 UI-spezifische Validierung

Die Validierungsnachrichten werden aus der zentralen, JSON-basierten Lokalisierung geladen und sind vollständig übersetzbar.

Im UI-Teil wurden zusätzlich zwei eigene Validatoren implementiert:

- **Starkes Passwort**: Prüft, ob das Passwort den definierten Sicherheitsanforderungen entspricht.  
- **Passwort-Bestätigung**: Überprüft, ob Passwort und Bestätigung übereinstimmen.
