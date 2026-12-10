string collegeName = "ВФ ВолГУ";
string myName = "Дарья Буничева";
int courseNumber = 2;
double scholarship = 1500;
bool isBudget = true;
char favoriteLetter = 'A';
var city = "Волжский"; 

Console.WriteLine("Визитка");
Console.WriteLine($"ФИО: {myName}, курс: {courseNumber}");
Console.WriteLine($"Город: {city}, заведение: {collegeName}");
Console.WriteLine($"Бюджет: {isBudget}");
Console.WriteLine($"Стипендия за семестр: {scholarship * 4} руб.");
Console.WriteLine($"Любимая буква: {favoriteLetter}");
Console.WriteLine("Первая строка\nВторая строка");
Console.WriteLine();


Console.Write("Сколько предметов вы изучаете: ");
int count = ReadInt(1, 10); 

string[] subjects = new string[count]; 
for (int i = 0; i < count; i++)
{
    Console.Write($"Предмет {i + 1}: ");
    subjects[i] = Console.ReadLine() ?? "";
}

int[] scores = new int[count]; 
for (int i = 0; i < count; i++)
{
    Console.Write($"Оценка по «{subjects[i]}» (0-100): ");
    scores[i] = ReadInt(0, 100);
}


int sum = SumArray(scores);
Console.WriteLine($"Сумма оценок: {sum}");
Console.WriteLine($"Минимум: {FindMin(scores)}");
Console.WriteLine($"Максимум: {FindMax(scores)}");
Console.WriteLine($"Среднее: {(double)sum / count:F2}");
Console.WriteLine($"Оценок 50+: {CountAtLeast(scores, 50)}");

Console.Write("Какую оценку найти: ");
int target = ReadInt(0, 100);
int index = FindIndex(scores, target);
Console.WriteLine(index == -1 ? "Оценка не найдена" : $"Первый индекс: {index}");
Console.WriteLine();


Console.Write("Введите заметку за день: ");
string note = Console.ReadLine() ?? "";
Console.WriteLine($"Длина: {note.Length}");
Console.WriteLine($"Слов: {note.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length}");
Console.WriteLine($"Без пробелов по краям: [{note.Trim()}]");
Console.WriteLine($"Верхний регистр: [{note.ToUpper()}]");
Console.WriteLine($"Замена пробелов: [{note.Replace(' ', '_')}]");

int letters = 0, digits = 0, spaces = 0;
foreach (char c in note)
{
    if (char.IsLetter(c)) letters++;
    if (char.IsDigit(c)) digits++;
    if (c == ' ') spaces++;
}
Console.WriteLine($"Букв: {letters}, цифр: {digits}, пробелов: {spaces}");

Console.Write("Символ для поиска: ");
char searchChar = Convert.ToChar(Console.ReadLine() ?? " ");
int charIndex = -1;
for (int i = 0; i < note.Length; i++)
{
    if (note[i] == searchChar)
    {
        charIndex = i;
        break;
    }
}
Console.WriteLine(charIndex == -1 ? "Символ не найден" : $"Индекс символа: {charIndex}");


int SumArray(int[] numbers)
{
    int sum = 0;
    foreach (int n in numbers)
    {
        sum += n;
    }
    return sum;
}

int FindMin(int[] numbers)
{
    int min = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < min) min = numbers[i];
    }
    return min;
}

int FindMax(int[] numbers)
{
    int max = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] > max) max = numbers[i];
    }
    return max;
}

int CountAtLeast(int[] numbers, int limit)
{
    int count = 0;
    foreach (int n in numbers)
    {
        if (n >= limit) count++;
    }
    return count;
}

int FindIndex(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target) return i;
    }
    return -1;
}


int ReadInt(int min, int max)
{
    while (true)
    {
        string input = Console.ReadLine() ?? "";
        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }
        Console.Write($"Ошибка! Введите целое число от {min} до {max}: ");
    }
}