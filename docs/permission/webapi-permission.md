# 🛡️ Berechtigungssystem (Permissions)

Das Berechtigungssystem basiert auf einem benutzerdefinierten [`IAuthorizationPolicyProvider`][link-1] und ermöglicht eine flexible, dynamische Verwaltung von Zugriffsrechten (Permissions).

---

## 🔧 Architektur

### `PermissionRequirement`
- Implementiert das Interface `IAuthorizationRequirement` (Marker).
- Enthält den Namen der erforderlichen Berechtigung (`PermissionName`), der während des Zugriffs geprüft wird.

### `PermissionPolicyProvider`
- Erbt von `DefaultAuthorizationPolicyProvider`.
- Überschreibt die Methode `GetPolicyAsync`, um Policies zur Laufzeit dynamisch zu erstellen.
- Fügt jeder Policy das entsprechende `PermissionRequirement` hinzu.
- Wird im DI-Container als `IAuthorizationPolicyProvider` registriert.

### `PermissionAuthorizationHandler`
- Erbt von `AuthorizationHandler<PermissionRequirement>`.
- Implementiert die Zugriffsprüfung über `HandleRequirementAsync(...)`.
- Verwendet `IPermissionChecker`, um zu prüfen, ob der aktuelle Benutzer die angeforderte Berechtigung besitzt.

---

## ⚙️ Ablauf der Autorisierung

```text
1. HTTP-Request wird gesendet.
2. Die Authorization-Middleware wird aktiviert.
   → z. B. durch `[Authorize]` oder `[Authorize("SomePermission")]`
3. Der Policy-Provider liefert die entsprechende Policy.
4. `AuthorizationService` validiert die Policy.
5. Der passende `AuthorizationHandler` wird ausgewählt:
   → `AuthorizationHandler<PermissionRequirement>`
6. Die Methode `HandleRequirementAsync(...)` wird aufgerufen.
7. Wenn alle Anforderungen erfüllt sind, wird der Zugriff gewährt.
```
---

### 🔍 Verwaltung von Permissions

Permissions können nicht gelöscht oder direkt bearbeitet werden. Stattdessen wird zentral verwaltet, welche Benutzer welche Rechte besitzen.

PermissionManagementController bietet zwei Methoden:  
Alle verfügbaren Permissions abrufen  
Benutzerberechtigungen aktualisieren  

---

### ⚠️ Hinweis
In der Anfangsphase wurde eine statische Klasse zur Definition von Permissions verwendet.
Diese wurde entfernt, da zukünftig ein automatischer Mechanismus zur Erkennung und Registrierung von Permissions vorgesehen ist.
Sobald dieses Feature implementiert ist, wird die Dokumentation entsprechend erweitert.



[link-1]: https://learn.microsoft.com/en-us/aspnet/core/security/authorization/iard?view=aspnetcore-9.0