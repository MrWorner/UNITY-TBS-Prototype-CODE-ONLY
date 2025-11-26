// НАЗНАЧЕНИЕ: Утилита для сборки множества C# файлов в один или несколько текстовых файлов (TXT) для удобной передачи кода ИИ, а также для копирования дополнительных файлов.
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public class CodeAggregator : MonoBehaviour
{
    // =================================================================================================
    //                                      1. CODE AGGREGATION (TXT)
    // =================================================================================================
    #region Поля: Aggregation Required
    [PropertyOrder(-10)]
    [BoxGroup("AGGREGATION (TXT GENERATOR)", ShowLabel = false)]
    [BoxGroup("AGGREGATION (TXT GENERATOR)/REQUIRED", ShowLabel = false)]
    [Tooltip("Папка, в которую будут сохранены итоговые текстовые файлы.")]
    [FolderPath(AbsolutePath = true), SerializeField]
    private string _outputFolderPath;
    #endregion

    #region Поля: Aggregation Settings
    // --- AGGREGATION ---
    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS")]
    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Code Aggregation"), Tooltip("Пути к папкам, из которых нужно рекурсивно собрать все .cs файлы.")]
    [FolderPath(AbsolutePath = true, RequireExistingPath = true), SerializeField]
    private List<string> _sourceFolderPaths = new List<string>();

    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Code Aggregation"), Tooltip("Пути к отдельным .cs файлам, которые нужно добавить к агрегации.")]
    [FilePath(AbsolutePath = true, RequireExistingPath = true, Extensions = ".cs"), SerializeField]
    private List<string> _sourceFilePaths = new List<string>();

    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Code Aggregation"), Tooltip("Имя конечного файла, если агрегация идет в один файл.")]
    [SerializeField] private string _outputFileName = "AggregatedCode.txt";

    // --- ADDITIONAL FILES ---
    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Additional Files to Copy"), Tooltip("Выберите дополнительные файлы (любого типа), которые нужно скопировать в папку назначения.")]
    [FilePath(AbsolutePath = true, RequireExistingPath = true), SerializeField]
    private List<string> _filesToCopyPaths = new List<string>();

    // --- FEATURES ---
    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Aggregation Features"), Tooltip("Разделить весь код на несколько файлов?")]
    [SerializeField] private bool _splitOutput = true;

    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Aggregation Features"), EnableIf("_splitOutput"), Tooltip("На сколько файлов разделить весь код.")]
    [Range(2, 20), SerializeField] private int _numberOfFiles = 10;

    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Aggregation Features"), EnableIf("_splitOutput"), Tooltip("Создать отдельный файл-манифест с картой всего проекта?")]
    [SerializeField] private bool _createManifestFile = true;

    // --- FORMATTING ---
    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Aggregation Formatting"), Tooltip("В начале каждого TXT файла добавлять 'оглавление' со списком классов?")]
    [SerializeField] private bool _addClassListHeader = true;

    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/Aggregation Formatting"), Tooltip("Перед кодом каждого класса добавлять комментарий с его оригинальным путем в проекте?")]
    [SerializeField] private bool _addOriginalPathComment = true;

    // --- GENERAL ---
    [BoxGroup("AGGREGATION (TXT GENERATOR)/SETTINGS/General Actions"), Tooltip("Если включено, все .txt файлы в папке назначения будут УДАЛЕНЫ перед созданием новых агрегированных файлов.")]
    [SerializeField] private bool _cleanOutputFolderFirst = true;
    #endregion

    // =================================================================================================
    //                                      2. EXPORT STRUCTURE (GITHUB)
    // =================================================================================================
    #region Поля: Export Structure
    [PropertyOrder(-5)]
    [BoxGroup("EXPORT STRUCTURE FOR GITHUB", ShowLabel = false)]
    [BoxGroup("EXPORT STRUCTURE FOR GITHUB/SETTINGS", ShowLabel = false)]
    [Tooltip("Корневая папка проекта (Source), откуда брать скрипты (например, Assets/Scripts).")]
    [FolderPath(AbsolutePath = true, RequireExistingPath = true), SerializeField]
    private string _exportSourceFolder;

    [BoxGroup("EXPORT STRUCTURE FOR GITHUB/SETTINGS")]
    [Tooltip("Папка экспорта (куда будет скопирована структура).")]
    [FolderPath(AbsolutePath = true), SerializeField]
    private string _exportTargetFolder;

    [BoxGroup("EXPORT STRUCTURE FOR GITHUB/SETTINGS")]
    [Tooltip("Если включено, папка экспорта будет полностью очищена перед копированием.")]
    [SerializeField] private bool _cleanTargetBeforeExport = true;
    #endregion

    #region Общие Поля
    [BoxGroup("DEBUG"), SerializeField]
    protected bool _ColoredDebug;
    #endregion

    #region Публичные методы (Кнопки)

    // --- BUTTON: AGGREGATION ---
    /// <summary>
    /// Запускает процесс агрегации в TXT.
    /// </summary>
    [Button("Запустить агрегацию (TXT)", ButtonSizes.Large), GUIColor(0.2f, 0.8f, 0.4f)]
    [BoxGroup("AGGREGATION (TXT GENERATOR)/ACTIONS", ShowLabel = false)]
    public void StartProcess()
    {
        ColoredDebug.CLog(gameObject, "<color=cyan>CodeAggregator:</color> Запуск процесса агрегации...", _ColoredDebug);

        bool isAggregationRequested = _sourceFolderPaths.Any() || _sourceFilePaths.Any();
        bool isCopyRequested = _filesToCopyPaths.Any();

        if (!isAggregationRequested && !isCopyRequested)
        {
            ColoredDebug.CLog(gameObject, "<color=red>Ошибка!</color> Не выбраны ни файлы для агрегации, ни файлы для копирования.", true);
            return;
        }

        if (string.IsNullOrEmpty(_outputFolderPath))
        {
            ColoredDebug.CLog(gameObject, "<color=red>Ошибка!</color> Не указана папка назначения для агрегации.", true);
            return;
        }

        try
        {
            if (!Directory.Exists(_outputFolderPath))
            {
                Directory.CreateDirectory(_outputFolderPath);
            }

            bool aggregationSucceeded = false;
            if (isAggregationRequested) aggregationSucceeded = RunAggregation();

            bool copySucceeded = false;
            if (isCopyRequested) copySucceeded = RunCopying();

            if (aggregationSucceeded || copySucceeded)
            {
                ColoredDebug.CLog(gameObject, "<color=lime>Процесс агрегации завершен.</color>", _ColoredDebug);
                OpenFolderInWindowsExplorer(_outputFolderPath);
            }
        }
        catch (System.Exception e)
        {
            ColoredDebug.CLog(gameObject, $"<color=red>[CodeAggregator] Ошибка:</color> {e.Message}\n{e.StackTrace}", true);
        }
    }

    // --- BUTTON: EXPORT STRUCTURE ---
    /// <summary>
    /// Запускает процесс экспорта чистой структуры кода.
    /// </summary>
    [Button("Экспортировать структуру (CS Only)", ButtonSizes.Large), GUIColor(0.2f, 0.6f, 1f)]
    [BoxGroup("EXPORT STRUCTURE FOR GITHUB/ACTIONS", ShowLabel = false)]
    public void StartExportStructure()
    {
        ColoredDebug.CLog(gameObject, "<color=cyan>CodeAggregator:</color> Запуск экспорта структуры для GitHub...", _ColoredDebug);

        if (string.IsNullOrEmpty(_exportSourceFolder) || !Directory.Exists(_exportSourceFolder))
        {
            ColoredDebug.CLog(gameObject, "<color=red>Ошибка!</color> Исходная папка не указана или не существует.", true);
            return;
        }
        if (string.IsNullOrEmpty(_exportTargetFolder))
        {
            ColoredDebug.CLog(gameObject, "<color=red>Ошибка!</color> Папка экспорта не указана.", true);
            return;
        }

        try
        {
            // 1. Очистка (если нужно)
            if (_cleanTargetBeforeExport && Directory.Exists(_exportTargetFolder))
            {
                Directory.Delete(_exportTargetFolder, true);
                ColoredDebug.CLog(gameObject, "<color=orange>Экспорт:</color> Папка назначения очищена.", _ColoredDebug);
            }
            if (!Directory.Exists(_exportTargetFolder)) Directory.CreateDirectory(_exportTargetFolder);

            // 2. Поиск файлов
            // Берем ВСЕ файлы .cs рекурсивно
            string[] allCsFiles = Directory.GetFiles(_exportSourceFolder, "*.cs", SearchOption.AllDirectories);

            if (allCsFiles.Length == 0)
            {
                ColoredDebug.CLog(gameObject, "<color=orange>Экспорт:</color> В исходной папке не найдено CS файлов.", true);
                return;
            }

            int copiedCount = 0;

            // 3. Копирование с сохранением структуры
            foreach (string filePath in allCsFiles)
            {
                // Получаем относительный путь (например: \SubFolder\Script.cs)
                string relativePath = filePath.Substring(_exportSourceFolder.Length);

                // Убираем ведущий слеш, если есть, чтобы Path.Combine сработал корректно
                if (relativePath.StartsWith("\\") || relativePath.StartsWith("/"))
                    relativePath = relativePath.Substring(1);

                string destPath = Path.Combine(_exportTargetFolder, relativePath);
                string destDir = Path.GetDirectoryName(destPath);

                // ! ГЛАВНАЯ ФИШКА: Создаем папку только если мы точно копируем туда файл !
                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                File.Copy(filePath, destPath, true);
                copiedCount++;
            }

            ColoredDebug.CLog(gameObject, $"<color=lime>Экспорт завершен!</color> Скопировано <color=yellow>{copiedCount}</color> скриптов. Пустые папки проигнорированы.", _ColoredDebug);
            OpenFolderInWindowsExplorer(_exportTargetFolder);
        }
        catch (System.Exception e)
        {
            ColoredDebug.CLog(gameObject, $"<color=red>[CodeAggregator] Ошибка экспорта:</color> {e.Message}\n{e.StackTrace}", true);
        }
    }

    #endregion

    #region Основные процессы (Aggregation Logic)
    private bool RunAggregation()
    {
        if (string.IsNullOrEmpty(_outputFileName))
        {
            ColoredDebug.CLog(gameObject, "<color=red>Ошибка агрегации!</color> Не указано имя выходного файла.", true);
            return false;
        }

        CleanOutputFolder();
        List<string> uniqueFilePaths = GetUniqueFilePaths();
        if (uniqueFilePaths.Count == 0)
        {
            ColoredDebug.CLog(gameObject, "<color=orange>Агрегация:</color> Не найдено ни одного .cs файла для обработки.", _ColoredDebug);
            return false;
        }

        ColoredDebug.CLog(gameObject, "<color=cyan>Агрегация:</color> Найдено <color=yellow>{0}</color> уникальных C# файлов.", _ColoredDebug, uniqueFilePaths.Count);

        if (_splitOutput)
        {
            ProcessSplitting(uniqueFilePaths);
        }
        else
        {
            ProcessSingleFile(uniqueFilePaths);
        }
        return true;
    }

    private bool RunCopying()
    {
        int copiedFilesCount = 0;
        foreach (var filePath in _filesToCopyPaths)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                ColoredDebug.CLog(gameObject, $"<color=orange>Копирование:</color> Пропущен неверный путь или файл не существует: <color=white>{filePath}</color>", _ColoredDebug);
                continue;
            }

            string fileName = Path.GetFileName(filePath);
            string destinationPath = Path.Combine(_outputFolderPath, fileName);

            File.Copy(filePath, destinationPath, true);
            copiedFilesCount++;
        }

        if (copiedFilesCount > 0)
        {
            ColoredDebug.CLog(gameObject, $"<color=lime>Копирование:</color> Успешно скопировано <color=yellow>{copiedFilesCount}</color> доп. файлов.", _ColoredDebug);
            return true;
        }

        ColoredDebug.CLog(gameObject, "<color=orange>Копирование:</color> Не найдено корректных файлов для копирования.", _ColoredDebug);
        return false;
    }

    private void ProcessSingleFile(List<string> filePaths)
    {
        string outputFilePath = Path.Combine(_outputFolderPath, _outputFileName);
        var combinedCode = new StringBuilder();
        var fileNames = filePaths.Select(Path.GetFileName).ToList();

        BuildHeader(combinedCode, fileNames);

        foreach (string filePath in filePaths)
        {
            AppendFileContent(combinedCode, filePath);
        }

        File.WriteAllText(outputFilePath, combinedCode.ToString());
        ColoredDebug.CLog(gameObject, "<color=lime>Агрегация успешно завершена.</color> Код объединен в: <color=white>{0}</color>", _ColoredDebug, outputFilePath);
    }

    private void ProcessSplitting(List<string> filePaths)
    {
        var filesWithData = filePaths.Select(path => new FileData(path)).ToList();
        filesWithData = filesWithData.OrderByDescending(f => f.LineCount).ToList();

        var chunks = new List<List<FileData>>();
        var chunkLineTotals = new long[_numberOfFiles];

        for (int i = 0; i < _numberOfFiles; i++) chunks.Add(new List<FileData>());

        foreach (var fileData in filesWithData)
        {
            long minLines = chunkLineTotals.Min();
            int minIndex = System.Array.IndexOf(chunkLineTotals, minLines);
            chunks[minIndex].Add(fileData);
            chunkLineTotals[minIndex] += fileData.LineCount;
        }

        string baseFileName = Path.GetFileNameWithoutExtension(_outputFileName);
        string extension = Path.GetExtension(_outputFileName);
        int partsCreated = chunks.Count(c => c.Any());
        var partFileNames = new List<string>();

        for (int i = 0; i < chunks.Count; i++)
        {
            var chunk = chunks[i];
            if (chunk.Count == 0) continue;

            string partFileName = $"{baseFileName}_Part_{i + 1:D2}{extension}";
            partFileNames.Add(partFileName);
            string outputFilePath = Path.Combine(_outputFolderPath, partFileName);
            var combinedCode = new StringBuilder();
            var fileNamesInChunk = chunk.Select(f => f.FileName).ToList();

            BuildHeader(combinedCode, fileNamesInChunk, i + 1, partsCreated);

            foreach (var file in chunk)
            {
                AppendFileContent(combinedCode, file.FullPath);
            }

            File.WriteAllText(outputFilePath, combinedCode.ToString());
            ColoredDebug.CLog(gameObject, $"<color=lime>Часть {i + 1} ({chunk.Count} файлов) создана:</color> <color=white>{outputFilePath}</color>", _ColoredDebug);
        }

        if (_createManifestFile)
        {
            GenerateManifestFile(filesWithData, chunks, partFileNames);
        }

        ColoredDebug.CLog(gameObject, "<color=lime>Агрегация успешно завершена.</color> <color=yellow>{0}</color> файлов распределено по <color=yellow>{1}</color> частям.", _ColoredDebug, filesWithData.Count, partsCreated);
    }
    #endregion

    #region Хелперы
    private void GenerateManifestFile(List<FileData> allFiles, List<List<FileData>> chunks, List<string> partFileNames)
    {
        var manifestBuilder = new StringBuilder();
        string manifestFilePath = Path.Combine(_outputFolderPath, "_MANIFEST.txt");

        manifestBuilder.AppendLine($"// ======================================================");
        manifestBuilder.AppendLine($"// МАНИФЕСТ ПРОЕКТА");
        manifestBuilder.AppendLine($"// Сгенерировано: {System.DateTime.Now}");
        manifestBuilder.AppendLine($"// ======================================================");
        manifestBuilder.AppendLine();
        manifestBuilder.AppendLine($"// ---------- ОБЩАЯ СВОДКА ----------");
        manifestBuilder.AppendLine($"// Всего скриптов: {allFiles.Count}");
        manifestBuilder.AppendLine($"// Всего строк кода (приблизительно): {allFiles.Sum(f => f.LineCount)}");
        manifestBuilder.AppendLine($"// Разделено на: {partFileNames.Count} частей");
        manifestBuilder.AppendLine();
        manifestBuilder.AppendLine($"// ---------- КАРТА ФАЙЛОВ ----------");
        foreach (var name in partFileNames) manifestBuilder.AppendLine($"// - {name}");
        manifestBuilder.AppendLine();
        manifestBuilder.AppendLine($"// ---------- ГЛОБАЛЬНЫЙ ИНДЕКС КЛАССОВ ----------");

        for (int i = 0; i < chunks.Count; i++)
        {
            var chunk = chunks[i];
            if (chunk.Count == 0) continue;
            string partName = partFileNames[i];
            foreach (var file in chunk.OrderBy(f => f.FileName))
            {
                manifestBuilder.AppendLine($"// {file.FileName,-40} -> находится в {partName}");
            }
        }

        File.WriteAllText(manifestFilePath, manifestBuilder.ToString());
        ColoredDebug.CLog(gameObject, "<color=cyan>Файл-манифест успешно создан:</color> <color=white>{0}</color>", _ColoredDebug, manifestFilePath);
    }

    private void BuildHeader(StringBuilder sb, List<string> fileNames, int partNumber = 0, int totalParts = 0)
    {
        string title = partNumber > 0
            ? $"АГРЕГАЦИЯ КОДА ({System.DateTime.Now}) - ЧАСТЬ {partNumber}/{totalParts}"
            : $"АГРЕГАЦИЯ КОДА ({System.DateTime.Now})";

        sb.AppendLine($"// ============== {title} ============= //");
        if (_addClassListHeader && fileNames.Any())
        {
            sb.AppendLine("//");
            sb.AppendLine($"// ------------ СОДЕРЖАНИЕ (Файлов: {fileNames.Count}) ------------ //");
            foreach (var name in fileNames.OrderBy(n => n)) sb.AppendLine($"//   - {name}");
            sb.AppendLine("// ------------------------------------------------ //");
        }
        sb.AppendLine($"// ================================================================================= //");
        sb.AppendLine();
    }

    private void AppendFileContent(StringBuilder sb, string filePath)
    {
        string fileName = Path.GetFileName(filePath);
        sb.AppendLine($"// ================== НАЧАЛО ФАЙЛА: {fileName} ================== //");

        if (_addOriginalPathComment)
        {
            string relativePath = filePath.StartsWith(Application.dataPath)
                ? "Assets" + filePath.Substring(Application.dataPath.Length)
                : filePath;
            sb.AppendLine($"// Оригинальный путь: {relativePath.Replace('\\', '/')}");
        }

        sb.AppendLine();
        sb.AppendLine(File.ReadAllText(filePath));
        sb.AppendLine();
        sb.AppendLine($"// =================== КОНЕЦ ФАЙЛА: {fileName} =================== //");
        sb.AppendLine();
        sb.AppendLine();
    }

    private sealed class FileData
    {
        public string FullPath { get; }
        public string FileName { get; }
        public int LineCount { get; }

        public FileData(string path)
        {
            FullPath = path;
            FileName = Path.GetFileName(path);
            LineCount = File.ReadLines(path).Count();
        }
    }

    private void CleanOutputFolder()
    {
        if (!_cleanOutputFolderFirst || !Directory.Exists(_outputFolderPath)) return;
        string[] txtFiles = Directory.GetFiles(_outputFolderPath, "*.txt");
        if (txtFiles.Length > 0)
        {
            ColoredDebug.CLog(gameObject, $"<color=orange>Очистка папки... Удаляется <color=yellow>{txtFiles.Length}</color> .txt файлов.</color>", _ColoredDebug);
            foreach (string file in txtFiles) File.Delete(file);
        }
    }

    private List<string> GetUniqueFilePaths()
    {
        var allFilePaths = new HashSet<string>();
        _sourceFolderPaths.ForEach(path =>
        {
            if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
            {
                var files = Directory.GetFiles(path, "*.cs", SearchOption.AllDirectories);
                foreach (var file in files) allFilePaths.Add(file);
            }
        });
        _sourceFilePaths.ForEach(path =>
        {
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                allFilePaths.Add(path);
            }
        });
        return allFilePaths.ToList();
    }

    private void OpenFolderInWindowsExplorer(string path)
    {
        if (Application.platform != RuntimePlatform.WindowsEditor) return;
        Process.Start("explorer.exe", path.Replace('/', '\\'));
    }
    #endregion
}