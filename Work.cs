// ГОТОВЫЙ КЛАСС: одна сданная (или не сданная) работа команды. Этот файл НЕ МЕНЯТЬ.

public class Work
{
    public int Team { get; }          // номер команды
    public int Task { get; }          // номер задания
    public int Score { get; }         // балл по критериям 0–100; -1 — работа не сдана
    public bool Defended { get; }     // команда объяснила свой код на устной защите
    public bool Late { get; }         // сдано после практики

    public Work(int team, int task, int score, bool defended, bool late)
    {
        Team = team;
        Task = task;
        Score = score;
        Defended = defended;
        Late = late;
    }
}
