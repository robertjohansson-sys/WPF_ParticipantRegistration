# WPF – Deltagarregistrering

Ett enkelt WPF-projekt som demonstrerar hur vi bygger ett registreringsformulär med **XAML och C#**, använder `Grid` för layout och hanterar användarens inmatning genom **code-behind**.

## Funktioner

- Ange deltagarens namn och e-postadress med `TextBox`.
- Välja erfarenhetsnivå med `ComboBox`.
- Ange medlemskap med `CheckBox`.
- Registrera deltagaren och visa uppgifterna i en `MessageBox`.
- Kontrollera att namn och e-postadress är ifyllda.
- Kontrollera att e-postadressen innehåller `@`.
- Rensa formuläret och återställa standardvärden.

> **Observera:** Uppgifterna visas endast i ett meddelandefönster och sparas inte i någon databas.

## Tekniker och begrepp

| Begrepp | Förklaring |
|---|---|
| **WPF** | Ramverk för Windows-applikationer |
| **XAML** | Deklarativt språk för användargränssnitt |
| `Grid` | Organiserar kontroller i rader och kolumner |
| `RowDefinition` | Definierar en rad i Grid |
| `ColumnDefinition` | Definierar en kolumn i Grid |
| `Grid.ColumnSpan` | Låter en kontroll sträcka sig över flera kolumner |
| `Margin` och `Padding` | Styr avstånd runt och inuti kontroller |
| `x:Name` | Gör att en kontroll kan nås från C# |
| `Click` | Kopplar en knapphändelse till en metod |
| `MessageBox.Show()` | Visar ett meddelandefönster |
| `SelectedItem` | Hämtar valt alternativ från ComboBox |
| `IsChecked` | Kontrollerar om CheckBox är markerad |

## Projektstruktur

- **`MainWindow.xaml`** – Innehåller formuläret, kontrollerna och Grid-layouten.
- **`MainWindow.xaml.cs`** – Hanterar knappklick, validering, registrering och återställning av formuläret.

## Starta applikationen

1. Klona eller ladda ner projektet från GitHub.
2. Öppna lösningen i Visual Studio.
3. Starta applikationen med **F5**.
4. Testa registrering med både giltiga och tomma fält.
5. Testa Rensa-knappen och ändra fönstrets storlek.

## Vad tränar vi på?

Efter övningen ska du ha fått en grundläggande förståelse för hur du:

- Bygger formulär med `Grid` och vanliga WPF-kontroller.
- Använder rader, kolumner och olika layoutinställningar.
- Kopplar XAML-kontroller till C# med `x:Name`.
- Hanterar händelser med `Click`.
- Läser värden från `TextBox`, `ComboBox` och `CheckBox`.
- Validerar användarens inmatning med enkla `if`-satser.
- Återställer kontroller programmatiskt.

Projektet använder **code-behind**. Senare i kursen kommer vi att arbeta med databindning och **MVVM (Model–View–ViewModel)**.

---

**Systementor AB | Windows applikationsutveckling**
