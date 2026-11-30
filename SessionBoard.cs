public class SessionBoard {
    private readonly GameLibrary _library;
    private readonly List<PlaySession> _sessions = new List<PlaySession>();

    public SessionBoard(GameLibrary library) {
        _library = library;
    }

    public bool AddSession(PlaySession session) {
        if (session.Status != SessionStatus.Open) {
            return false;
        }
        if (FindSession(session.Id) != null) {
            return false;
        }
        _sessions.Add(session);
        return true;
    }

    public PlaySession? FindSession(int sessionId) {
        foreach (PlaySession session in _sessions) {
            if (session.Id == sessionId) {
                return session;
            }
        }
        return null;
    }

    public bool TryStart(int sessionId, string gameTitle) {
        PlaySession? session = FindSession(sessionId);
        if (session == null) {
            return false;
        }

        Game? game = _library.FindGameByTitle(gameTitle);
        if (game == null) {
            return false;
        }

        if (IsBusy(game)) {
            return false;
        }

        return session.TryStart(game);
    }

    public bool TryFinish(int sessionId) {
        PlaySession? session = FindSession(sessionId);
        if (session == null) {
            return false;
        }
        return session.TryFinish();
    }

    public bool TryCancel(int sessionId) {
        PlaySession? session = FindSession(sessionId);
        if (session == null) {
            return false;
        }
        return session.TryCancel();
    }

    public bool IsBusy(Game game) {
        foreach (PlaySession session in _sessions) {
            if (session.Status == SessionStatus.Active && session.LinkedGame == game) {
                return true;
            }
        }
        return false;
    }

    public List<PlaySession> GetSessions() {
        return new List<PlaySession>(_sessions);
    }
    public int CountByStatus(SessionStatus status) {
    int count = 0;
    foreach (PlaySession session in _sessions) {
        if (session.Status == status) {
            count++;
        }
    }
    return count;
}

public PlaySession? FindActiveSession(string gameTitle) {
    Game? game = _library.FindGameByTitle(gameTitle);
    if (game == null) {
        return null;
    }

    foreach (PlaySession session in _sessions) {
        if (session.Status == SessionStatus.Active && session.LinkedGame == game) {
            return session;
        }
    }
    return null;
}

}
