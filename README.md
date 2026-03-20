# HobbyRoom - Smart Home Control Center

En konsolapplikation som simulerar ett smart home-system. Man kan styra lampor, TV, fläkt och spelkonsol via en gemensam hub med stöd för kommandon, undo, replay och olika systemlägen.

## Hur man kör programmet

1. Se till att du har .NET 10 SDK installerat
2. Klona repot
3. Kör:
```
cd HobbyRoom
dotnet run
```

En interaktiv meny visas där man kan styra alla enheter, byta systemläge, köra rutiner med mera.

## Designmönster

### Observer (`Observer/`)
**Problem:** När en enhet ändrar status (t.ex. lampan slås på) behöver flera delar av systemet veta om det — loggen, dashboarden och audit-systemet.

**Lösning:** `Appliance` implementerar `ISubject` och skickar notifieringar till alla registrerade `IObserver`. Jag har tre observers med olika ansvar: `Logger` skriver ut händelser, `Dashboard` visar live-status och `Audit` loggar med tidsstämpel och markerar säkerhetshändelser (t.ex. kontobyte). Alla tre reagerar automatiskt varje gång något händer med en enhet.

**Filer:** `IObserver.cs`, `ISubject.cs`, `Appliance.cs`, `Logger.cs`, `Dashboard.cs`, `Audit.cs`

---

### Command (`Commands/`)
**Problem:** Att styra enheter genom direkta metodanrop gör det svårt att lägga till undo, historik eller replay utan att ändra överallt.

**Lösning:** Varje åtgärd är ett objekt som implementerar `ICommand` med `Execute()` och `Undo()`. `RemoteControl` fungerar som invoker och håller en historik — den kan ångra senaste kommandot eller köra om de sista N kommandona. `MacroCommand` samlar ihop flera kommandon till ett, t.ex. "slå på allt".

**Filer:** `ICommand.cs`, `TurnOnCommand.cs`, `TurnOffCommand.cs`, `ChangeChannelCommand.cs`, `ChangeLightModeCommand.cs`, `ApplyFanStrategyCommand.cs`, `MacroCommand.cs`, `RemoteControl.cs`

---

### Strategy (`Strategy/`)
**Problem:** Systemet ska kunna byta beteende beroende på läge (Eco, Normal, Party) utan massa if-satser överallt.

**Lösning:** `IModeStrategy` definierar ett interface med `CanExecute()` som avgör vilka kommandon som tillåts. `EcoMode` blockerar t.ex. `MacroCommand` (inga batch-operationer) medan `NormalMode` och `PartyMode` tillåter allt. `PartyMode` triggar dessutom en rutin som sätter alla lampor till LED-läge. Strategy används även för fläkten via `IFanStrategy` — `AutoStrategy` justerar fläktstyrkan baserat på temperatur, medan `ManualStrategy` låter användaren styra stegvis.

**Filer:** `IModeStrategy.cs`, `NormalMode.cs`, `EcoMode.cs`, `PartyMode.cs`, `IFanStrategy.cs`, `AutoStrategy.cs`, `ManualStrategy.cs`

---

### Facade (`SmartHomeFacade.cs`)
**Problem:** Utan en facade behöver `Program.cs` känna till RemoteControl, SmartHub, alla kommandon och alla enheter direkt — det blir rörigt.

**Lösning:** `SmartHomeFacade` ger ett rent gränssnitt med metoder som `RunCommand()`, `SetMode()`, `MorningRoutine()`, `NightRoutine()` och `GetStatus()`. Huvudmenyn pratar bara med facaden och behöver inte veta hur saker fungerar under ytan. Till exempel kör `MorningRoutine()` en sekvens av kommandon internt utan att anroparen behöver bry sig om detaljerna.

**Fil:** `SmartHomeFacade.cs`

---

### Singleton (`Logger.cs`, `Dashboard.cs`, `Audit.cs`, `RemoteControl.cs`)
**Problem:** Om det skapas flera instanser av loggern eller remote-kontrollen hamnar data på olika ställen och systemet tappar koll.

**Lösning:** `Logger`, `Dashboard`, `Audit` och `RemoteControl` har privata konstruktorer och en statisk metod som returnerar samma instans varje gång. Det innebär att alla delar av systemet delar på samma logg och samma kommandohistorik.

---

## Exempelkörning

```
  === Hobby Room (Mode: Normal) ===
  1) Desk Lamp      (On: False, Mode: Warm)
  2) TV             (On: False, Ch: 1, Vol: 50, Mode: Movie)
  3) Fan            (On: False, Power: 0, Temp: 22°)
  4) Game Console   (On: False, Sleep: False, Account: N/A)
  5) SmartHub        (All Appliances)
  6) Undo Last Command
  7) Replay Last N Commands
  8) Set System Mode (Current: Normal)
  9) Morning Routine
  10) Night Routine
  11) Exit

> 9
  Running Morning Routine...
  [LOG]: Desk Lamp turned on
  [DASHBOARD]: Desk Lamp turned on
  [AUDIT] [2026-03-19 14:30:00] [SECURITY]: Desk Lamp turned on
  [LOG]: Living Room TV turned on
  [DASHBOARD]: Living Room TV turned on
  [AUDIT] [2026-03-19 14:30:00] [SECURITY]: Living Room TV turned on
```

## Klassdiagram

![alt text](Diagram-1.png)

## Reflektion: när ska man INTE använda mönster?

Designmönster är inte alltid rätt svar. I det här projektet passade det bra eftersom kraven styrde mot det, men i ett mindre program hade det varit overkill. Till exempel: om systemet bara hade en enhet och inga lägen hade Observer och Strategy bara lagt till komplexitet utan nytta. Singleton kan också bli problematiskt — det är i princip en global variabel, och i ett större system med tester kan det göra saker svårare att mocka och isolera. Mönster löser specifika problem, och om problemet inte finns skapar mönstret bara onödig abstraktion. Bättre att börja enkelt och refaktorisera in ett mönster när behovet faktiskt dyker upp.
