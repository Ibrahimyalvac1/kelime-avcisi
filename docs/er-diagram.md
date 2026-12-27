# Kelime Avcısı - Veritabanı ER Diyagramı

```mermaid
erDiagram
    USERS ||--o{ GAME_SESSIONS : plays
    WORDS ||--o{ GAME_SESSIONS : target_word
    GAME_SESSIONS ||--o{ GUESSES : contains

    USERS {
        string Id PK
        string UserName
        string Email
        string PasswordHash
        datetime CreatedAtUtc
    }

    WORDS {
        int Id PK
        string Text
        string Difficulty
        bool IsActive
    }

    GAME_SESSIONS {
        int Id PK
        string UserId FK
        int WordId FK
        string Status
        int AttemptCount
        datetime StartedAtUtc
        datetime CompletedAtUtc
    }

    GUESSES {
        int Id PK
        int GameSessionId FK
        string GuessedWord
        string ResultPattern
        int AttemptNumber
        datetime CreatedAtUtc
    }
```
