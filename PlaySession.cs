public class PlaySession {
    public int Id { get; private set; }
    public string Title { get; private set; }
    public double MinRating { get; private set; }
    public int PlannedHours { get; private set; }
    public Game? LinkedGame { get; private set; }
   public SessionStatus Status { get; private set; }


    public PlaySession(int id, string title, double minRating, int plannedHours) {
        Id = id;

        if (string.IsNullOrWhiteSpace(title)) {
            Title = "Безымянная сессия";
        } else {
            Title = title.Trim();
        }

        MinRating = minRating;
        if (MinRating < 0) {
            MinRating = 0;
        }

        PlannedHours = plannedHours;
        if (PlannedHours < 1) {
            PlannedHours = 1;
        }

        LinkedGame = null;
        Status = SessionStatus.Open;
;
    }

  public bool TryStart(Game game) {
    if (Status != SessionStatus.Open) {
        return false;
    }
    if (game == null) {
        return false;
    }
    if (game.Rating < MinRating) {
        return false;
    }

    LinkedGame = game;
    Status = SessionStatus.Active;
    return true;
}


  public bool TryFinish() {
    if (Status != SessionStatus.Active) {
        return false;
    }

    Game? game = LinkedGame;
    if (game == null) {
        return false;
    }

    game.AddPlayHours(PlannedHours);
    Status = SessionStatus.Finished;
    return true;
}
public bool TryCancel() {
    if (Status != SessionStatus.Open && Status != SessionStatus.Active) {
        return false;
    }

    Status = SessionStatus.Cancelled;
    return true;
}

  public string GetStatusText() {
    switch (Status) {
        case SessionStatus.Open:
            return "создана";
        case SessionStatus.Active:
            return "идёт";
        case SessionStatus.Finished:
            return "завершена";
        case SessionStatus.Cancelled:
            return "отменена";
        default:
            return "неизвестно";
    }
}

public string GetInfo() {
    string gameText = "не начата";
    if (LinkedGame != null) {
        gameText = LinkedGame.Title;
    }

    return $"№{Id} «{Title}»: {GetStatusText()}, игра {gameText}";
}

}
