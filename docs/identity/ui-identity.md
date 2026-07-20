## 🔐 Benutzeroberfläche & Identity-Integration

Die Benutzeroberfläche (UI) enthält Login- und Logout-Schaltflächen, die den Benutzer auf die entsprechenden **ASP.NET Core Identity-Seiten im Backend** weiterleiten.  
Dort werden über **OpenIddict** die erforderlichen **Authentifizierungs- und Autorisierungsprozesse** durchgeführt.  
Nach erfolgreicher An- oder Abmeldung wird der Benutzer automatisch zurück zur UI weitergeleitet.

### 👤 Profilverwaltung

Profilbezogene Aktionen werden direkt in der UI durchgeführt.  
Die tatsächliche Verarbeitung der Daten erfolgt über entsprechende **Controller im WebAPI-Projekt**.

### 🛠️ Rollen- & Benutzerverwaltung

In der UI gibt es zwei Verwaltungsseiten:

- **Benutzerverwaltung**
- **Rollenverwaltung**

Beide Bereiche unterstützen grundlegende **CRUD-Funktionen** (Erstellen, Bearbeiten, Löschen, Anzeigen).  
Zusätzlich ist eine **Rechteverwaltung (Permissions)** integriert, mit der spezifische Berechtigungen **erteilt oder entzogen** werden können.

