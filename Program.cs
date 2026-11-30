// Probe.Run();

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);
board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
board.TryAssign(101, "Сергей");
board.TryComplete(101);

board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));


Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

Console.WriteLine();
List<Quest> quests = board.GetQuests();
foreach (Quest quest in quests) {
    Console.WriteLine(quest.GetInfo());
}
Console.WriteLine($"Открыто: {board.CountByStatus(QuestStatus.Open)}, " +
    $"назначено: {board.CountByStatus(QuestStatus.Assigned)}, " +
    $"выполнено: {board.CountByStatus(QuestStatus.Completed)}, " +
    $"отменено: {board.CountByStatus(QuestStatus.Cancelled)}");

Quest? yaroslavNow = board.FindActiveQuest("Ярослав");
if (yaroslavNow != null) {
    Console.WriteLine($"Ярослав сейчас: №{yaroslavNow.Id} «{yaroslavNow.Title}»");
} else {
    Console.WriteLine("Ярослав сейчас: свободен");
}

Quest? sergeyNow = board.FindActiveQuest("Сергей");
if (sergeyNow != null) {
    Console.WriteLine($"Сергей сейчас: №{sergeyNow.Id} «{sergeyNow.Title}»");
} else {
    Console.WriteLine("Сергей сейчас: свободен");
}

Console.WriteLine();
Console.WriteLine(sergey.GetInfo());






Console.WriteLine();
Console.WriteLine(">>> каталог игр <<<");

Game witcher = new Game("The Witcher 3", "RPG", 2015);
Game minecraft = new Game("Minecraft", "Sandbox", 2011);
Game cyberpunk = new Game("Cyberpunk 2077", "RPG", 2020);

witcher.UpdateRating(9.8);
minecraft.UpdateRating(9.5);

GameLibrary library = new GameLibrary();

Console.WriteLine($"приём Witcher 3: {library.AddGame(witcher)}");
Console.WriteLine($"приём Minecraft: {library.AddGame(minecraft)}");
Console.WriteLine($"приём Cyberpunk 2077: {library.AddGame(cyberpunk)}");

List<Game> games = library.GetGames();

if (games.Count > 0) {
    Console.WriteLine($"игр в каталоге: {library.Count}");
    Console.WriteLine($"первая: {games[0].Title}");
    Console.WriteLine($"последняя: {games[games.Count - 1].Title}");
}

Console.WriteLine();
foreach (Game game in games) {
    Console.WriteLine(game.GetInfo());
    Console.WriteLine();
}

Console.WriteLine();
Console.WriteLine(">>> проверка действий <<<");

Console.WriteLine($"рейтинг Cyberpunk до изменений: {cyberpunk.Rating}");
cyberpunk.UpdateRating(8.7);
Console.WriteLine($"после допустимого вызова: {cyberpunk.Rating}");
cyberpunk.UpdateRating(25.0);
Console.WriteLine($"после неверного вызова: {cyberpunk.Rating}");

witcher.AddPlayHours(120);
witcher.AddPlayHours(-5);
Console.WriteLine($"часы в Witcher 3: {witcher.PlayHours}");

Console.WriteLine($"Witcher 3 высоко оценён: {witcher.IsHighlyRated()}");
Console.WriteLine($"Cyberpunk 2077 высоко оценён: {cyberpunk.IsHighlyRated()}");

minecraft.AddPlayHours(40);
Console.WriteLine($"часы в Minecraft: {minecraft.PlayHours}, в Witcher 3 по прежнему: {witcher.PlayHours}");

Game? foundGame = library.FindGameByTitle(" cYbErPuNk 2077 ");
if (foundGame != null) {
    Console.WriteLine($"найден по запросу « cYbErPuNk 2077 »: {foundGame.Title}");
    foundGame.AddPlayHours(50);
    Console.WriteLine($"наиграно в Cyberpunk 2077 через поиск: {cyberpunk.PlayHours}");
} else {
    Console.WriteLine("по запросу « cYbErPuNk 2077 » никого нет.");
}

Game? missing = library.FindGameByTitle("Doom");
if (missing != null) {
    Console.WriteLine($"найден: {missing.Title}");
} else {
    Console.WriteLine("по запросу «Doom» никого нет.");
}

Console.WriteLine($"повтор Minecraft принят: {library.AddGame(minecraft)}");
Console.WriteLine($"после добавления четвёртой игры: {library.AddGame(new Game("Roblox", "Sandbox", 2006))}, игр: {library.Count}");

Console.WriteLine($"игры больше 100 часов: {library.CountLongGames(100)}");

Console.WriteLine($"удалён отсутствующий: {library.RemoveGame("Doom")}");
Console.WriteLine($"удалён Roblox: {library.RemoveGame(" roblox ")}");
Console.WriteLine($"игр после удалений: {library.Count}");

Console.WriteLine();
foreach (Game game in library.GetGames()) {
    Console.WriteLine(game.GetInfo());
    Console.WriteLine();
}
Console.WriteLine();
Console.WriteLine(">>> игровая сессия <<<");

SessionBoard sessionBoard = new SessionBoard(library);

sessionBoard.AddSession(new PlaySession(501, "вечер с Witcher 3", 9.0, 20));
sessionBoard.AddSession(new PlaySession(502, "спокойный вечер", 8.0, 10));
sessionBoard.AddSession(new PlaySession(503, "хардкор вечер", 9.0, 15));

Console.WriteLine($"старт №501 (The Witcher 3): {sessionBoard.TryStart(501, "The Witcher 3")}");
Console.WriteLine($"старт №502 (The Witcher 3 занята): {sessionBoard.TryStart(502, "The Witcher 3")}");
Console.WriteLine($"отмена №501: {sessionBoard.TryCancel(501)}");
Console.WriteLine($"старт №502 после отмены: {sessionBoard.TryStart(502, "The Witcher 3")}");
Console.WriteLine($"старт №503 (Cyberpunk 2077, рейтинг мал): {sessionBoard.TryStart(503, "Cyberpunk 2077")}");
Console.WriteLine($"старт №503 (Minecraft): {sessionBoard.TryStart(503, "Minecraft")}");
Console.WriteLine($"завершение №502: {sessionBoard.TryFinish(502)}");
Console.WriteLine($"завершение №503: {sessionBoard.TryFinish(503)}");
Console.WriteLine($"повторное завершение №502: {sessionBoard.TryFinish(502)}");
Console.WriteLine($"завершение отменённой №501: {sessionBoard.TryFinish(501)}");

Console.WriteLine();
foreach (PlaySession session in sessionBoard.GetSessions()) {
    Console.WriteLine(session.GetInfo());
}

Console.WriteLine($"создана: {sessionBoard.CountByStatus(SessionStatus.Open)}, " +
    $"идёт: {sessionBoard.CountByStatus(SessionStatus.Active)}, " +
    $"завершена: {sessionBoard.CountByStatus(SessionStatus.Finished)}, " +
    $"отменена: {sessionBoard.CountByStatus(SessionStatus.Cancelled)}");

PlaySession? witcherNow = sessionBoard.FindActiveSession("The Witcher 3");
if (witcherNow != null) {
    Console.WriteLine($"The Witcher 3 сейчас: №{witcherNow.Id} «{witcherNow.Title}»");
} else {
    Console.WriteLine("The Witcher 3 сейчас: свободна");
}

PlaySession? minecraftNow = sessionBoard.FindActiveSession("Minecraft");
if (minecraftNow != null) {
    Console.WriteLine($"Minecraft сейчас: №{minecraftNow.Id} «{minecraftNow.Title}»");
} else {
    Console.WriteLine("Minecraft сейчас: свободна");
}

Console.WriteLine();
Console.WriteLine(witcher.GetInfo());

