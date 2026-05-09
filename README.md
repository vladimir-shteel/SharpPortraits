# SharpPortraits

Мод для **Pathfinder: Kingmaker** (Unity Mod Manager + Harmony).

Кастомный портет в игре выглядит как мыло? Какое качество ни ставь - текстура жмется как шакал?
Держи мод убирающий размытие пользовательских портретов — игра отображает их в исходном разрешении, без билинейной фильтрации и компрессии.

В репозитории исходник, если кто-то захочит улучшить фильтрацию, качество или вообще добавить шейдеры.
Готовый мод лежит в релизах к этому репозиторию.

## Установка

1. Установить [Unity Mod Manager](https://www.nexusmods.com/site/mods/21) и применить его к Pathfinder: Kingmaker.
2. Скачать релизный архив (или собрать из исходников — см. ниже).
3. В UMM перетащить `.zip` на вкладку **Mods**, либо распаковать содержимое в `Pathfinder Kingmaker/Mods/SharpPortraits/`.
4. Запустить игру.

## Сборка из исходников

Требуется .NET Framework 4.8 SDK и установленная игра с UMM (нужны DLL из `Kingmaker_Data/Managed`).

Путь к игре берётся в таком порядке:

1. MSBuild-свойство `KingmakerPath`:
   ```
   dotnet build -p:KingmakerPath="D:\Games\Pathfinder Kingmaker"
   ```
2. Переменная окружения `KINGMAKER_PATH`:
   ```powershell
   $env:KINGMAKER_PATH = "D:\Games\Pathfinder Kingmaker"
   dotnet build
   ```
3. Локальный fallback в `SharpPortraits.csproj` (`D:\SteamLibrary\steamapps\common\Pathfinder Kingmaker`) — оставлен для удобства автора, для изменения задавайте свой путь через 1 или 2.

Собранная DLL и `Info.json` лежат в `bin/Debug/` или `bin/Release/`.

## Лицензия

[CC0 1.0 Universal](LICENSE) — public domain. Берите, форкайте, переделывайте, публикуйте, продавайте — без ограничений и без необходимости упоминать автора.
