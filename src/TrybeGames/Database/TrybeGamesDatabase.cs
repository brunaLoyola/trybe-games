namespace TrybeGames;

public class TrybeGamesDatabase
{
    public List<Game> Games = new List<Game>();

    public List<GameStudio> GameStudios = new List<GameStudio>();

    public List<Player> Players = new List<Player>();

    // 4. Crie a funcionalidade de buscar jogos desenvolvidos por um estúdio de jogos
   public List<Game> GetGamesDevelopedBy(GameStudio gameStudio)
{
    List<Game> gamesDevelopedByStudio = new List<Game>();

    foreach (Game game in Games)
    {
        if (game.DeveloperStudio == gameStudio.Id)
        {
            gamesDevelopedByStudio.Add(game);
        }
    }

    return gamesDevelopedByStudio;
}

    // 5. Crie a funcionalidade de buscar jogos jogados por uma pessoa jogadora
   public List<Game> GetGamesPlayedBy(Player player)
{
    List<Game> gamesPlayedByPlayer = new List<Game>();

    foreach (Game game in Games)
    {
        if (game.Players.Contains(player.Id))
        {
            gamesPlayedByPlayer.Add(game);
        }
    }

    return gamesPlayedByPlayer;
}
    // 6. Crie a funcionalidade de buscar jogos comprados por uma pessoa jogadora
    public List<Game> GetGamesOwnedBy(Player player)
    {
    List<Game> gamesOwnedByPlayer = new List<Game>();

    foreach (Game game in Games)
    {
        if (game.Players.Any(playerId => playerId == player.Id))
        {
            gamesOwnedByPlayer.Add(game);
        }
    }

    return gamesOwnedByPlayer;
    }


    // 7. Crie a funcionalidade de buscar todos os jogos junto do nome do estúdio desenvolvedor
    public List<GameWithStudio> GetGamesWithStudio()
    {
       List<GameWithStudio> gamesWithStudio = new List<GameWithStudio>();

    foreach (Game game in Games)
    {
        GameStudio studio = GameStudios.FirstOrDefault(s => s.Id == game.DeveloperStudio);

        if (studio != null)
        {
            gamesWithStudio.Add(new GameWithStudio
            {
                GameName = game.Name,
                StudioName = studio.Name,
                NumberOfPlayers = game.Players.Count
            });
        }
    }

    return gamesWithStudio;                 
    }
    
    // 8. Crie a funcionalidade de buscar todos os diferentes Tipos de jogos dentre os jogos cadastrados
   public List<GameType> GetGameTypes()
    {
    HashSet<GameType> uniqueGameTypes = new HashSet<GameType>();

    foreach (Game game in Games)
    {
        uniqueGameTypes.Add(game.GameType);
    }

    return uniqueGameTypes.ToList();
    }

    // 9. Crie a funcionalidade de buscar todos os estúdios de jogos junto dos seus jogos desenvolvidos com suas pessoas jogadoras
    public List<StudioGamesPlayers> GetStudiosWithGamesAndPlayers()
    {
    var studiosWithGamesAndPlayers = GameStudios.Select(studio => new StudioGamesPlayers
    {
        GameStudioName = studio.Name,
        Games = Games.Where(game => game.DeveloperStudio == studio.Id)
                    .Select(game => new GamePlayer
                    {
                        GameName = game.Name,
                        Players = Players.Where(player => game.Players.Contains(player.Id)).ToList()
                    }).ToList()
    }).ToList();

    return studiosWithGamesAndPlayers;
    }

}
