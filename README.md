# Elfek és orkok csatája

C# (.NET 8) konzolalkalmazás, amely elfek és orkok csapatának harcát szimulálja menetenként, amíg az egyik csapat összes tagja meg nem hal.

## Feladat röviden

Az elfek három típusa: vakmerő, ügyes, bölcs. Az orkoké: vérengző, ravasz, óvatos. Mindegyiknek típusfüggő életereje, támadó és pajzs értéke van. A legyőzött harcos kincse a győztesé lesz, az elfek pedig kincsből és életelixírből gyógyíthatják magukat. A harcosokat fájlból (`harcosok.txt`) tölti be a program.

## Felépítés

- **Tervezési minták:** Abstract Factory és Template Method (`HarcosGyar`, `ElfGyar`, `OrkGyar`), Visitor (`IHarcosVisitor`, `AllapotKiroVisitor`)
- **Saját kivételosztályok:** fájlbetöltési hiba, érvénytelen típus, már halott harcos
- **Tesztek:** 83 MSTest egységteszt (`Elf.Tests`)
- **Dokumentáció:** használati eset, osztály-, állapot- és szekvenciadiagram, leírás (`Dokumentacio+diagrammok/`)

## Futtatás (.NET 8 SDK)

    dotnet run --project Elf
    dotnet test

## Technológiák

C#, .NET 8, MSTest, objektumorientált tervezés
