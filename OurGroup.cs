// Вымышленная группа для серии заданий «Наша группа».
// Все совпадения с реальными людьми и оценками случайны. Этот файл НЕ МЕНЯТЬ.

static class OurGroup
{
    public const string Name = "Ис-25-27б";
    public const int Teams = 5;

    // Задания одного дня практики.
    public static readonly int[] DayTasks = { 13, 14, 15 };

    // Работы команд за этот день: команда, задание, балл, защитили ли код, сдано ли поздно.
    // Команда 4 не сдала задание 14, команда 5 не сдала ничего.
    public static readonly Work[] Works =
    {
        new Work(1, 13, 100, true, false),
        new Work(2, 13, 90, false, false),
        new Work(3, 13, 100, false, true),
        new Work(4, 13, 95, true, false),
        new Work(1, 14, 95, true, false),
        new Work(2, 14, 90, false, false),
        new Work(3, 14, 100, false, true),
        new Work(4, 14, -1, true, false),
        new Work(1, 15, 90, true, false),
        new Work(2, 15, 85, false, false),
        new Work(3, 15, 100, true, false),
        new Work(4, 15, 80, true, true),
    };
}
