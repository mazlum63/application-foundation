## 🚌 Event-Bus-System

Das **Event-Bus-System** ermöglicht die asynchrone Kommunikation zwischen Modulen innerhalb einer Anwendung – ohne direkte Abhängigkeiten zwischen Sendern und Empfängern.

---

### 🧭 Registrierung bei Anwendungsstart

Beim Start der Anwendung werden sämtliche Assemblies im Projekt automatisch durchsucht.  
Alle Klassen, die das Interface `ILocalEventHandler` implementieren, werden erkannt und gemeinsam mit ihren zugehörigen Event-Typen als **`Transient`** im **Dependency Injection (DI) Container** registriert.

---

### 📡 Event-Verarbeitung

Die Methode `PublishAsync` im Interface `ILocalEventBus` übernimmt das Publizieren von Events.  
Zur Laufzeit sucht sie alle passenden `ILocalEventHandler`-Services im DI-Container, die mit dem angegebenen Event-Typ kompatibel sind, und ruft deren `Handle`-Methoden asynchron auf.

---

### 💡 Hinweise zur Lebensdauer

Da `ILocalEventBus` selbst als **`Transient`** registriert ist, **müssen auch alle Services**, die es verwenden, **ebenfalls als `Transient` registriert** werden.  
Andernfalls kann es zu unerwartetem Verhalten aufgrund von Lebenszykluskonflikten kommen.

---

### Ein Bespiel

```csharp
public class ExampleAppService: IExampleAppService
{
    private readonly ILocalEventBus localEventBus;

    public ExampleAppService(ILocalEventBus localEventBus)
    {
        this.localEventBus = localEventBus;
    }

    public async Task ExampleMethodAsync()
    {
        ...
        await this.localEventBus.PublishAsync(new EntityCreatedEvent(){ Id = Guid.NewGuid()});
        ...
    }
}

public class ExampleEventHandler : ILocalEventHandler<EntityCreatedEvent>
{
    public Task HandleEventAsync(EntityCreatedEvent eventData)
    {
        ...
    }
}
```
