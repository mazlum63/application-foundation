## 🌐 UI-Localization

Im Frontend wird die aktuelle Sprache (Culture-Information) im **`localStorage`** des Browsers gespeichert.  
Wenn beim Senden von HTTP-Anfragen z. B. per Query-String oder über den Header `Accept-Language` auf die Sprache zugegriffen werden muss, wird dieser Wert aus dem `localStorage` entnommen.

---

### 📥 Laden von Übersetzungen

Alle UI-spezifischen Lokalisierungstexte werden **vor dem Laden der Seite** einmalig vom Backend abgerufen und in den globalen **State** gespeichert.  
Dies stellt sicher, dass alle Texte im UI konsistent und performant zur Verfügung stehen.

---

### 🧪 Verwendung im Template

Im Frontend werden Lokalisierungstexte über einen eigenen **`localization`-Pipe** verwendet.  
Die Schlüssel müssen im Format **`ResourceName__Key`** angegeben werden, z. B.:

```html
{{ 'Identity__LoginTitle' | localization }}
```

Der localization-Pipe sucht den passenden Eintrag basierend auf dem `ResourceName` und dem angegebenen Schlüssel im State und gibt den übersetzten Text zurück – ähnlich wie im Backend.

---