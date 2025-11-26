// Типы списков слов для имени
public enum NameListType
{
    OneWordNames,
    Nouns,
    Adjectives,
    FounderNames,
    FunctionalPrefixes
}

// Класс для хранения данных сгенерированного имени
[System.Serializable]
public class GeneratedNameData
{
    public int PatternIndex; // Какой шаблон имени использовался
    public NameListType List1Type;
    public int Index1;
    public NameListType List2Type;
    public int Index2;
    public int Number;
    public string Letter;

    // Метод для преобразования данных в строку для сохранения
    public override string ToString()
    {
        switch (PatternIndex)
        {
            case 0: // Прилагательное + Существительное
            case 1: // Существительное + Существительное
            case 3: // Существительное + Имя основателя
                return $"{PatternIndex};{(int)List1Type};{Index1};{(int)List2Type};{Index2}";
            case 2: // Односложное название
                return $"{PatternIndex};{(int)List1Type};{Index1}";
            case 4: // Функциональный префикс
                return $"{PatternIndex};{(int)List1Type};{Index1};{Number};{Letter}";
            default:
                return "";
        }
    }

    // Статический метод для восстановления данных из строки
    public static GeneratedNameData FromString(string data)
    {
        if (string.IsNullOrEmpty(data)) return null;

        var parts = data.Split(';');
        var nameData = new GeneratedNameData();
        nameData.PatternIndex = int.Parse(parts[0]);

        switch (nameData.PatternIndex)
        {
            case 0:
            case 1:
            case 3:
                nameData.List1Type = (NameListType)int.Parse(parts[1]);
                nameData.Index1 = int.Parse(parts[2]);
                nameData.List2Type = (NameListType)int.Parse(parts[3]);
                nameData.Index2 = int.Parse(parts[4]);
                break;
            case 2:
                nameData.List1Type = (NameListType)int.Parse(parts[1]);
                nameData.Index1 = int.Parse(parts[2]);
                break;
            case 4:
                nameData.List1Type = (NameListType)int.Parse(parts[1]);
                nameData.Index1 = int.Parse(parts[2]);
                nameData.Number = int.Parse(parts[3]);
                nameData.Letter = parts[4];
                break;
        }
        return nameData;
    }
}