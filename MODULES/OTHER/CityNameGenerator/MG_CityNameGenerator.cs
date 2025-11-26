using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class MG_CityNameGenerator : MonoBehaviour
{
    // --- Singleton Pattern ---
    public static MG_CityNameGenerator Instance { get; private set; }

    // --- Списки слов (теперь они пустые и будут заполняться из файлов) ---
    public List<string> oneWordNames = new List<string>();
    public List<string> nouns = new List<string>();
    public List<string> adjectives = new List<string>();
    public List<string> founderNames = new List<string>();
    public List<string> functionalPrefixes = new List<string>();

    public string testGeneratedName = "";

    // Путь к файлам внутри папки Resources
    private const string FilePath = "CityNameData/";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            ///LoadAllWordLists(); // Вызываем загрузку всех списков при инициализации
            ///DontDestroyOnLoad(gameObject);
        }
    }

    [Button]
    private void LoadAllWordLists()
    {
        LoadListFromFile(oneWordNames, $"{FilePath}oneWordNames");
        LoadListFromFile(nouns, $"{FilePath}nouns");
        LoadListFromFile(adjectives, $"{FilePath}adjectives");
        LoadListFromFile(founderNames, $"{FilePath}founderNames");
        LoadListFromFile(functionalPrefixes, $"{FilePath}functionalPrefixes");

        Debug.Log("Списки имен для городов успешно загружены.");
    }

    /// <summary>
    /// Загружает текстовый файл из папки Resources, разбирает его построчно и заполняет указанный список.
    /// </summary>
    /// <param name="targetList">Список, который нужно заполнить.</param>
    /// <param name="resourcePath">Путь к файлу в папке Resources (без расширения .txt).</param>
    private void LoadListFromFile(List<string> targetList, string resourcePath)
    {
        // Загружаем текстовый ассет из Resources
        TextAsset textAsset = Resources.Load<TextAsset>(resourcePath);

        if (textAsset != null)
        {
            // Очищаем список перед заполнением
            targetList.Clear();

            // Разделяем весь текст на отдельные строки
            string[] lines = textAsset.text.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                // Убираем лишние пробелы и добавляем в список, если строка не пустая
                string trimmedLine = line.Trim();
                if (!string.IsNullOrEmpty(trimmedLine))
                {
                    targetList.Add(trimmedLine);
                }
            }
        }
        else
        {
            // Если файл не найден, выводим предупреждение в консоль Unity
            Debug.LogWarning($"[CityNameGenerator] Файл не найден по пути: Resources/{resourcePath}.txt");
        }
    }

    [Button]
    public (string name, GeneratedNameData data) GenerateNameAndData()
    {
        int roll = Random.Range(0, 100);
        var data = new GeneratedNameData();
        string name;

        if (roll < 35) // Прил. + Сущ.
        {
            var adj = GetRandomWithIndex(adjectives);
            var noun = GetRandomWithIndex(nouns);
            name = $"{adj.word} {noun.word}";
            data.PatternIndex = 0;
            data.List1Type = NameListType.Adjectives; data.Index1 = adj.index;
            data.List2Type = NameListType.Nouns; data.Index2 = noun.index;
        }
        else if (roll < 60) // Сущ. + Сущ.
        {
            var noun1 = GetRandomWithIndex(nouns);
            var noun2 = GetRandomWithIndex(nouns);
            name = $"{noun1.word}-{noun2.word.ToLower()}";
            data.PatternIndex = 1;
            data.List1Type = NameListType.Nouns; data.Index1 = noun1.index;
            data.List2Type = NameListType.Nouns; data.Index2 = noun2.index;
        }
        else if (roll < 75) // Одно слово
        {
            var oneWord = GetRandomWithIndex(oneWordNames);
            name = oneWord.word;
            data.PatternIndex = 2;
            data.List1Type = NameListType.OneWordNames; data.Index1 = oneWord.index;
        }
        else if (roll < 90) // Сущ. + Имя
        {
            var noun = GetRandomWithIndex(nouns);
            var founder = GetRandomWithIndex(founderNames);
            name = $"{noun.word} {founder.word}";
            data.PatternIndex = 3;
            data.List1Type = NameListType.Nouns; data.Index1 = noun.index;
            data.List2Type = NameListType.FounderNames; data.Index2 = founder.index;
        }
        else // Префикс + номер
        {
            var prefix = GetRandomWithIndex(functionalPrefixes);
            int number = Random.Range(1, 100);
            string letter = ((char)Random.Range('A', 'Z')).ToString();
            name = $"{prefix.word}-{number}{letter}";
            data.PatternIndex = 4;
            data.List1Type = NameListType.FunctionalPrefixes; data.Index1 = prefix.index;
            data.Number = number;
            data.Letter = letter;
        }

        testGeneratedName = name;
        return (name, data);
    }

    // Старый метод для обратной совместимости
    public string GenerateName() => GenerateNameAndData().name;

    // НОВЫЙ МЕТОД: Воссоздание имени по данным
    public string ReconstructName(GeneratedNameData data)
    {
        if (data == null || data.Index1 == -1) return "Безымянный";

        List<string> GetList(NameListType type)
        {
            switch (type)
            {
                case NameListType.OneWordNames: return oneWordNames;
                case NameListType.Nouns: return nouns;
                case NameListType.Adjectives: return adjectives;
                case NameListType.FounderNames: return founderNames;
                case NameListType.FunctionalPrefixes: return functionalPrefixes;
                default: return null;
            }
        }

        var list1 = GetList(data.List1Type);
        var list2 = GetList(data.List2Type);

        switch (data.PatternIndex)
        {
            case 0: return $"{list1[data.Index1]} {list2[data.Index2]}";
            case 1: return $"{list1[data.Index1]}-{list2[data.Index2].ToLower()}";
            case 2: return list1[data.Index1];
            case 3: return $"{list1[data.Index1]} {list2[data.Index2]}";
            case 4: return $"{list1[data.Index1]}-{data.Number}{data.Letter}";
            default: return "Безымянный";
        }
    }

    private string GetRandom(List<string> list)
    {
        if (list == null || list.Count == 0)
        {
            Debug.LogError($"[CityNameGenerator] Попытка получить имя из пустого списка. Проверьте файлы в Resources/{FilePath}");
            return "Безымянный"; // Запасной вариант
        }
        int index = Random.Range(0, list.Count);
        return list[index];
    }

    private (string word, int index) GetRandomWithIndex(List<string> list)
    {
        if (list == null || list.Count == 0)
        {
            Debug.LogError($"[CityNameGenerator] Попытка получить имя из пустого списка.");
            return ("Безымянный", -1);
        }
        int index = Random.Range(0, list.Count);
        return (list[index], index);
    }
}