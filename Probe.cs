public static class Probe {
    public static void Run() {
    Console.WriteLine(">>> Проба <<<");

    Guild probeGuild = new Guild("Учебная гильдия");
    Hero master = new Hero("Учебный мастер", 110);
    probeGuild.AddHero(master);

    QuestBoard probeBoard = new QuestBoard(probeGuild);
    probeBoard.AddQuest(new Quest(1, "Верхняя площадка", 100, 10));
    probeBoard.AddQuest(new Quest(2, "Нижняя площадка", 100, 10));

    Console.WriteLine($"На первое: {probeBoard.TryAssign(1, "Учебный мастер")}");
    Console.WriteLine($"На второе: {probeBoard.TryAssign(2, "Учебный мастер")}");
}

}

