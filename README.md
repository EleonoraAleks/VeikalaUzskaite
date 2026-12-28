# Preču uzskaites sistēma veikalā

Kursa projekts "Individuālais projekts-2" (OOP). Darbvirsmas lietotne veikala preču uzskaitei.

Eleonora Aleksejeva, st 91660

## Funkcijas

- Preču pievienošana, labošana un dzēšana 
- Meklēšana un filtrēšana 
- Kārtošana pēc vairākiem laukiem
- Statistika 
- Kategoriju un piegādātāju pārvaldība
- Lietotāju lomas: Administrators (pilnas tiesības) un Pārdevējs (tikai skatīšanās)

## Tehnoloģijas

- C# un .NET 10
- Avalonia UI (darbojas Windows un macOS)
- SQLite datubāze (fails veikals.db tiek izveidots automātiski mapē Dokumenti)

## Kā palaist

### Variants 1: gatava programma (ZIP arhīvs)

Gatavās versijas ir pieejamas pie projekta iesniegšanas (VeikalaUzskaite_Windows.zip un VeikalaUzskaite_Mac.zip).

- **Windows:** izpakot arhīvu un palaist VeikalaUzskaite.exe.
  Ja parādās brīdinājums "Windows protected your PC", jānospiež **More info** → **Run anyway** .
- **macOS:** izpakot arhīvu, ar labo peles pogu uzklikšķināt uz VeikalaUzskaite → **Open**.
  Ja sistēma bloķē failu, termināļā jāizpilda: xattr -d com.apple.quarantine VeikalaUzskaite

### Variants 2: palaist no pirmkoda

Nepieciešams .NET 10 SDK (https://dotnet.microsoft.com/download).

git clone https://github.com/EleonoraAleks/VeikalaUzskaite.git
cd VeikalaUzskaite
dotnet run

## Testi

Vienībtesti (NUnit) atrodas mapē Tests. Palaišana:

dotnet test Tests

Kopā ir 24 testi.


## Pieteikšanās

Programmas sākumā jāizvēlas loma: **Administrators** vai **Pārdevējs**. Parole nav nepieciešama.

## Piezīmes

- Programma izstrādāta un pārbaudīta uz macOS (Apple M1). Windows versija ir uzbūvēta, bet nav testēta uz īsta Windows datora.
- Pirmajā palaišanas reizē tiek izveidota datubāze ar 12 demonstrācijas precēm.
