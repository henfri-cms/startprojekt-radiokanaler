# Radiokanaler

## Krav

- .NET SDK 10 eller 11
- Git

## Starta projektet

```dotnetcli
dotnet run --project src/Radiokanaler.Api
```

Webbsidan: http://localhost:5111/

Testgränssnittet för API:t: http://localhost:5111/swagger

## Köra tester

```dotnetcli
dotnet test
```

## Återställa databasen

Radera `src/Radiokanaler.Api/radiokanaler.db` och starta projektet på nytt.

## Mappstruktur

- `src/Radiokanaler.Api` innehåller API, databaskonfiguration, data- och domänmodeller samt statiska filer i `wwwroot`.
- `tests/Radiokanaler.Tests` innehåller startprojektets MSTest-test.
- `Radiokanaler.slnx` innehåller båda projekten.
