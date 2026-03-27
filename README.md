# SmartHome — Smart Home Control Center

Ett konsolprogram i C# som simulerar ett smart hem med hjälp av fem designmönster.

---

## Hur man kör programmet

1. Öppna `SmartHome.sln` i Visual Studio
2. Tryck på den gröna **▶ Start**-knappen (eller F5)
3. Programmet kör automatiskt tre scenarion: Normal Mode, Eco Mode och Party Mode, följt av en Replay och alla loggar

---

## Designmönster — var finns de och varför

### 1. Observer — live uppdateringar
**Var i koden:** `Observers/IObserver.cs`, `Observers/ISubject.cs`, `Devices/SmartDevice.cs`, `Observers/DashboardObserver.cs`, `Observers/LoggerObserver.cs`, `Observers/AuditObserver.cs`

**Problemet jag löste:** När en enhet (lampa, termostat, dörrlås) ändrar sitt state behöver flera delar av systemet få reda på det direkt — Dashboard, Logger och Audit. Utan Observer hade jag behövt anropa varje lyssnare manuellt inne i varje enhet, vilket hade gjort koden svår att utöka.

**Lösningen:** Varje enhet ärver från `SmartDevice` som implementerar `ISubject`. Den håller en lista med `IObserver`-lyssnare och anropar `NotifyObservers()` automatiskt vid varje state-ändring. Tre observers reagerar på samma event: `DashboardObserver` (visar status), `LoggerObserver` (sparar tid och händelse) och `AuditObserver` (säkerhetslogg).

---

### 2. Command — kommandon som objekt
**Var i koden:** `Commands/ICommand.cs`, `Commands/TurnOnLampCommand.cs`, `Commands/SetTemperatureCommand.cs`, `Commands/LockDoorCommand.cs`, `Commands/CommandInvoker.cs`

**Problemet jag löste:** Jag ville kunna köa kommandon, logga dem och köra om dem i efterhand (replay). Om jag bara anropade metoder direkt hade det inte gått att spara eller repetera dem.

**Lösningen:** Varje handling kapslas in som ett objekt som implementerar `ICommand` med en `Execute()`-metod. `CommandInvoker` sparar alla körda kommandon i en historik och kan köra om de senaste 5 via `ReplayLast()`.

---

### 3. Strategy — utbytbara lägen
**Var i koden:** `Strategies/IModeStrategy.cs`, `Strategies/NormalMode.cs`, `Strategies/EcoMode.cs`, `Strategies/PartyMode.cs`

**Problemet jag löste:** Systemet ska bete sig olika beroende på vilket läge som är aktivt. Utan Strategy hade koden fyllts av if/else-satser överallt som kollar vilket läge som är aktivt.

**Lösningen:** Varje läge är en egen klass som implementerar `IModeStrategy`. Façaden håller en referens till aktuell strategi och frågar den innan varje handling: `CanTurnOnLamp()` och `CanChangeTemperature()`. Att byta läge innebär bara att byta ut strategiobjektet — ingen annan kod behöver ändras.

- **NormalMode:** Allt tillåtet
- **EcoMode:** Lampor blockerade, max 20°C
- **PartyMode:** Allt tillåtet med festmeddelanden

---

### 4. Facade — ett enkelt API för allt
**Var i koden:** `Program.cs` — klassen `SmartHomeFacade`

**Problemet jag löste:** Systemet har många delar: enheter, kommandon, observers, strategies och logger. Utan Facade hade `Main`-metoden behövt känna till och hantera alla dessa delar direkt, vilket hade gjort koden rörig och svår att förstå.

**Lösningen:** `SmartHomeFacade` erbjuder ett rent gränssnitt med metoder som `AddDevice()`, `SetMode()`, `RunCommand()`, `ReplayCommands()` och `MorningRoutine()`. I `Main` används nästan uteslutande Facade — inga interna detaljer syns utifrån.

---

### 5. Singleton — en gemensam instans
**Var i koden:** `Logger.cs`

**Problemet jag löste:** Loggern ska vara gemensam för hela systemet. Om varje klass skapade sin egen Logger-instans hade loggarna spridits ut på flera ställen och `PrintAllLogs()` hade inte visat en komplett historik.

**Lösningen:** `Logger` har en privat konstruktor och en statisk metod `GetInstance()` som alltid returnerar samma instans. Oavsett var i koden `Logger.GetInstance()` anropas — i Facade, i observers, i commands — är det alltid exakt samma objekt.

---

## Reflektion — när ska man INTE använda designmönster?

Designmönster är verktyg, inte mål i sig. Det finns tillfällen då de gör mer skada än nytta:

- **Singleton** kan göra testning svårt eftersom det är global state. I ett litet projekt som detta är det okej, men i ett stort system kan det skapa dolda beroenden.
- **Observer** lägger till komplexitet. Om bara en lyssnare någonsin kommer att finnas är ett vanligt metodanrop enklare och tydligare.
- **Command** är överkill om man bara behöver köra en handling en gång och aldrig behöver köa, logga eller ångra den.

Grundregeln: börja enkelt. Lägg till ett mönster när du faktiskt stöter på problemet det löser — inte i förväg.

---

## Demo-output (exempel på körning)

```
[LOGGER] Enhet tillagd: Vardagsrumslampa
[LOGGER] Enhet tillagd: Termostat
[LOGGER] Enhet tillagd: Ytterdörr

╔══════════════════════════╗
║      NORMAL MODE         ║
╚══════════════════════════╝
[HUB] Läge satt till: Normal

=== Morgonrutin startar ===
[DASHBOARD] Vardagsrumslampa är nu: på
[LOGG] 12:41:40 — Vardagsrumslampa ändrades till: på
[SÄKERHETSLOGG] Enhet 'Vardagsrumslampa' ändrade state till 'på'
[DASHBOARD] Termostat är nu: 22°C
[DASHBOARD] Ytterdörr är nu: låst
=== Morgonrutin klar ===

╔══════════════════════════╗
║       ECO MODE           ║
╚══════════════════════════╝
[ECO] Lampor är blockerade i Eco-läge!
[ECO] Temperaturen 22° är för hög! Max 20° i Eco-läge.

╔══════════════════════════╗
║      PARTY MODE          ║
╚══════════════════════════╝
[PARTY] Lamporna tänds — fest!
[PARTY] Temperatur sätts till 22° — party on!

--- Replay: kör om de senaste 5 kommandona ---
--- Replay klar ---
```

---

## Projektstruktur

```
SmartHome/
├── Commands/
│   ├── ICommand.cs
│   ├── TurnOnLampCommand.cs
│   ├── SetTemperatureCommand.cs
│   ├── LockDoorCommand.cs
│   └── CommandInvoker.cs
├── Devices/
│   ├── SmartDevice.cs
│   ├── Lamp.cs
│   ├── Thermostat.cs
│   └── DoorLock.cs
├── Observers/
│   ├── IObserver.cs
│   ├── ISubject.cs
│   ├── DashboardObserver.cs
│   ├── LoggerObserver.cs
│   └── AuditObserver.cs
├── Strategies/
│   ├── IModeStrategy.cs
│   ├── NormalMode.cs
│   ├── EcoMode.cs
│   └── PartyMode.cs
├── Logger.cs
└── Program.cs
```
