# MyApp

Prosta aplikacja konsolowa w C# (.NET 10).

## Continuous Integration

Workflow jest zdefiniowany w pliku `.github/workflows/build.yml` (nazwa: `CI`).

- **Zdarzenia (triggery):** `workflow_dispatch` (uruchomienie ręczne), `push` na gałąź `main`, `pull_request` do gałęzi `main`. Współbieżność jest ograniczona przez `concurrency` (`cancel-in-progress: true`), dzięki czemu nowsze uruchomienie dla tej samej gałęzi/PR-a anuluje poprzednie.
- **Projekt:** `MyApp` (`./src/MyApp/MyApp.csproj`) oraz projekt testowy xUnit `MyApp.Tests` (`./tests/MyApp.Tests/MyApp.Tests.csproj`).
- **Wersja .NET:** `10.0.x` (`TargetFramework: net10.0`).
- **Lista kontroli:**
  - `format` — przywraca zależności i sprawdza formatowanie kodu (`dotnet format --verify-no-changes`) dla projektu głównego i testowego (działa równolegle z `build`).
  - `build` — wykonuje `dotnet restore`, `dotnet build` (`Release`) oraz `dotnet run` dla projektu głównego.
  - `test` (`needs: build`) — uruchamia się po sukcesie `build`, wykonuje `dotnet test` dla `tests/MyApp.Tests/MyApp.Tests.csproj` i zapisuje raport TRX (`test-results.trx`) w katalogu `./TestResults`.
- **Artefakt i retencja:** katalog `./TestResults` jest publikowany jako artefakt `test-results-<github.sha>` przez `actions/upload-artifact@v4` z warunkiem `if: always()` (również w przypadku niepowodzenia testów) i przechowywany przez **7 dni**.
- **Odczyt logów i artefaktów:** na GitHubie w zakładce **Actions** (po otwarciu uruchomienia: logi są dostępne po kliknięciu konkretnego joba i kroku, a raport testów w sekcji **Artifacts** w podsumowaniu uruchomienia) oraz w zakładce **Checks** w Pull Requeście.
