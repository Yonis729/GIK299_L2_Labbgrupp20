# Reflektion – Laboration 2 (GIK299)

I den här laborationen har vi byggt en konsolapplikation i C# för att
analysera maj månads temperaturer. Vi delade upp koden i klasserna
`Program` (meny och inmatning) och `TemperaturAnalys` (array och
beräkningar) för att få en tydligare struktur. För att slippa skriva in
31 värden manuellt slumpade vi fram rimliga temperaturer mellan 8.0 och
22.0 grader.

En viktig lärdom var att använda `Array.Copy` innan vi sorterade i
metoderna för median och sortering, så att originalordningen på dagarna
inte förstörs för övriga funktioner. Vi la även in felhantering med
`TryParse` och `if`-satser i `VisaDag` för att undvika krascher vid
ogiltig inmatning eller för dag 1 och 31. För att hitta den vanligaste
temperaturen avrundade vi till heltal och använde en enkel räknar-array.

Överlag uppfyller programmet alla user stories och fungerar bra. En liten
förbättring vi hade kunnat göra framöver är att ta bort det extra
kommatecknet som hamnar efter sista värdet i vissa utskrifter.

Min reflektion.md hade försvunnit och jag la till den.