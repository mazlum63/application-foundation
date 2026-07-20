## 🔐 Identity-Modul (mit DDD, ASP.NET Core Identity & OpenIddict)

Dieses Modul wurde gemäß den Prinzipien von **Domain-Driven Design (DDD)** aufgebaut.  
Für die Authentifizierungsstruktur wurden **ASP.NET Core Identity** und **OpenIddict** verwendet.

Neben den grundlegenden Profilfunktionen, die ASP.NET Core Identity bereitstellt, bietet das Modul auch eine **Benutzer- und Rollenverwaltung**.

### 🔑 OpenIddict Clients

Es wurden drei Clients für OpenIddict definiert:

- `angular`
- `swagger`
- `postman`

Dank OpenIddict können **nur diese definierten Clients** Anfragen an die API stellen.  
Der Client `postman` wurde speziell erstellt, um Testanfragen mit Postman zu ermöglichen.

---

## 🖼️ Präsentationsschicht

Die Präsentationsschicht besteht aus zwei gleichrangigen Komponenten:

- **WebAPI**  
- **WebUI**

### 🌐 WebAPI

Die WebAPI-Schicht stellt Controller für Benutzeraktionen bereit:

- `ProfileController`
- `UserController`
- `RoleController`

Diese Schicht wurde als **Class Library** implementiert.

### 💻 WebUI

Die WebUI-Schicht enthält die für Identity notwendigen Benutzeroberflächen.  
Sie wurde mit **Razor Pages** in einer **Razor Class Library (RCL)** umgesetzt.

Alle Seiten funktionieren fehlerfrei – **mit Ausnahme der `ExternalLogin`-Seite**, die derzeit keine Funktion erfüllt.  
Diese Seite wurde jedoch bewusst nicht entfernt, da in Zukunft eine Erweiterung geplant ist (Stand der Dokumentation: unverändert).

---

## ⚙️ Razor Class Library – Routing und Layoutstruktur

ASP.NET Core durchsucht automatisch alle **Class Libraries** und **Razor Class Libraries**, die im Hauptprojekt als Referenz eingebunden sind, und übernimmt dabei auch die zugehörigen Routing-Konfigurationen.

Bei **Razor Class Libraries** erfolgt die Verarbeitung **von außen nach innen**, beginnend beim Hauptprojekt.  
Dies gilt ebenfalls für Layout- und Konfigurationsdateien wie:

- `_ViewStart.cshtml`
- `_ViewImports.cshtml`
- `_ValidationScriptsPartial.cshtml`
- `_Layout.cshtml`

Da im Projekt – abgesehen vom Identity-Modul – **keine weiteren Razor Pages benötigt werden**, reicht es aus, diese Dateien **nur innerhalb des Identity-Moduls** zu definieren.


---