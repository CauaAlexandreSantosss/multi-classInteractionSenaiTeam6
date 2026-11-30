# Modelagem do banco

Entidades iniciais: Users, Movies, Genres, Watchlist.
Evolução: WatchHistory, Series, Seasons, Episodes.

Relacionamentos:
- Users N:N Movies (via Watchlist)
- Movies N:N Genres
- Users 1:N WatchHistory
- Series 1:N Seasons 1:N Episodes
