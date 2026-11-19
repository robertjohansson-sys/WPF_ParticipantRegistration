# WPF – Dag 2: Deltagarregistrering

Ett enkelt WPF-projekt som demonstrerar hur vi bygger ett formulär med **XAML och C#** och hanterar användarens inmatning genom **code-behind**.

Projektet är ett facit till dag 2 i kursen **Windows applikationsutveckling** hos Systementor AB.

## Funktioner

- Ange deltagarens namn i en `TextBox`
- Välja en nivå i en `ComboBox`
- Ange medlemskap med en `CheckBox`
- Registrera uppgifterna genom att klicka på en `Button`
- Visa resultatet med `MessageBox`
- Kontrollera att namnet inte är tomt

> **Observera:** Uppgifterna visas endast i ett meddelandefönster och sparas inte.

## Tekniker och begrepp

| Begrepp | Förklaring |
|---|---|
| **WPF** | Ramverk för Windows-applikationer |
| **XAML** | Deklarativt språk för användargränssnitt |
| `StackPanel` | Placerar kontroller vertikalt eller horisontellt |
| `TextBox` | Tar emot text från användaren |
| `ComboBox` | Låter användaren välja ett alternativ |
| `CheckBox` | Används för att markera ett val |
| `Click` | Händelse som anropar en metod i code-behind |
| `x:Name` | Gör att vi kan komma åt en kontroll från C# |
| `MessageBox.Show()` | Visar ett meddelandefönster |

## Projektstruktur

- **`MainWindow.xaml`** – Innehåller formulärets kontroller och layout.
- **`MainWindow.xaml.cs`** – Hanterar knappklick, läser användarens inmatning och kontrollerar att namnet är ifyllt.

## Starta applikationen

1. Klona eller ladda ner projektet.
2. Öppna lösningen i Visual Studio.
3. Starta applikationen med **F5**.
4. Testa att registrera en deltagare med och utan namn.

## Vad tränar vi på?

Efter övningen ska du ha fått en grundläggande förståelse för hur du:

- Bygger formulär med vanliga WPF-kontroller.
- Kopplar XAML-kontroller till C# med `x:Name`.
- Hanterar händelser med `Click`.
- Läser värden från `TextBox`, `ComboBox` och `CheckBox`.
- Använder enkel validering med `if` och `string.IsNullOrWhiteSpace()`.

Projektet använder **code-behind**. Senare i kursen kommer vi att arbeta med databindning och **MVVM (Model–View–ViewModel)**.

---

**Systementor AB | Windows applikationsutveckling**
