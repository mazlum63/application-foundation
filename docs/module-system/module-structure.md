## 📁 Core/Modules

Unter dem Ordner `Core/Modules` befinden sich Module, die grundlegende Funktionen für jedes Projekt bereitstellen.

Die Klassen dieser Module sollten mit dem Schlüsselwort `internal` deklariert und folgende `[assembly: InternalsVisibleTo("Helpdesk.Core...")]`  kode genutzt  werden, sodass sie nur in `Helpdesk.Core` sichtbar sind. Ein Beispiel:
```csharp
...

[assembly: InternalsVisibleTo("Helpdesk.Core.Application")]

namespace Helpdesk.Permission;

internal class HelpdeskPermissionModule : HelpdeskModule {}
```

### Base-Module
Das „Base“-Modul enthält alle grundlegenden Komponenten, die für jedes Modul erforderlich sind, sowie kleinere Funktionalitäten, für die sich ein eigenes Modul nicht lohnen würde.
Alle Core-Module referenzieren dieses Modul.
Es wurde nach den Prinzipien des Domain-Driven Design (DDD) entwickelt.


### Helpdesk.Core-Module

Module, die mit `Helpdesk.Core` beginnen, dienen als Root für das Hauptprojekt. Alle Core-Module werden diesen Root-Modulen hinzugefügt.

---

## 📁 Modules-Ordner

Im Ordner `Modules` befinden sich projektspezifische Module. Diese sollten gemäß dem Prinzip des Modularen Monolithen gestaltet und mit dem `HelpdeskDependencyAttribute` in das Hauptprojekt eingebunden werden.

Module können je nach Bedarf entweder nach DDD (Domain-Driven Design) oder standardmäßig erstellt werden:

- **DDD-Module** sollten in dieselben Schichten wie die `Helpdesk.Core`-Module einsortiert werden (z. B. Domain, Application usw.).
- **Standardmodule** reichen aus, wenn sie nur in die `Core.Application`-Schicht integriert werden.

---

## 📁 Src-Ordner

Im Ordner `Src` befinden sich die Hauptmodule des Projekts im Rahmen der DDD-Struktur. Hier sind allgemeine Konfigurationen des Projekts enthalten.

---

## ℹ️ Weitere Informationen

Wie das Modulsystem im Detail funktioniert, findest du auf der Seite [Module System](./module-system.md).