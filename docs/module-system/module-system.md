## 🧩 Modulsystem

Das Modulsystem sorgt dafür, dass alle Module in einer **festgelegten Reihenfolge** von oben nach unten geladen werden.  
Zuerst werden die **Domain-Module** geladen, gefolgt von **Application**, **Infrastructure**, **Presentation** und schließlich das **WebAPI-Module**.

**Domains → Applications → Infrastructures → Presentations → WebAPI**

Diese Reihenfolge gewährleistet, dass alle Abhängigkeiten korrekt aufgelöst werden und jedes Modul auf die zuvor initialisierten Komponenten zugreifen kann.

Da alle Module innerhalb derselben Solution liegen und (direkt oder über Abhängigkeiten) im Hauptprojekt referenziert sind, werden die Controller und Razor Pages der Module von ASP.NET Core automatisch erfasst und eingebunden.

---

## 🧱 HelpdeskModule (Basisklasse)

`HelpdeskModule` fungiert als Basisklasse für alle Module und stellt mehrere Methoden bereit:

Zuerst werden die `PreConfigureServices`-Methoden aller Module aufgerufen.  
Anschließend folgen die `ConfigureServices`-Methoden aller Module.  
Danach werden die `PostConfigureServices`-Methoden ausgeführt.  
Es folgen die `PreAppInitialization`-Methoden.  
Zum Schluss werden die `OnAppInitialization`-Methoden aller Module aufgerufen.  

---

## 🔗 HelpdeskDependencyAttribute

Das Attribut `HelpdeskDependencyAttribute` gibt an, von welchen anderen Modulen ein Modul abhängig ist. Um ein Modul zum Core oder zum Projekt hinzuzufügen, **muss** dieses Attribut definiert werden.

Andernfalls werden im Modul definierte DI-Services und Konfigurationen **nicht** ins Projekt übernommen.

---