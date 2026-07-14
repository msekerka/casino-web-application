using Casino.Domain.Entities;

namespace Casino.Infrastructure.Database.Seeding
{
    internal class GameInit
    {
        public IList<Game> GetGames()
        {
            IList<Game> games = new List<Game>();

            games.Add(new Game()
            {
                Id = 1,
                Name = "Ruleta",
                MinBet = 10,
                MaxBet = 100,
                Description = "Legendární hra, kde se vsází na čísla, barvy nebo skupiny čísel. Kolo se roztočí, kulička poskočí… a výhra závisí na tom, kde se zastaví.",
                ImageSrc = "/img/games/ruleta.jpg"
            });

            games.Add(new Game()
            {
                Id = 2,
                Name = "Kostky",
                MinBet = 10,
                MaxBet = 100,
                Description = "Rychlá a jednoduchá hra založená na hodu dvou kostek. Vsadíš na výsledek a sleduješ, jestli ti štěstí přeje.",
                ImageSrc = "/img/games/kostky.jpg"
            });

            games.Add(new Game()
            {
                Id = 3,
                Name = "Blackjack",
                MinBet = 10,
                MaxBet = 100,
                Description = "Karetní klasika, kde cílem je získat hodnotu co nejblíže 21, ale nepřesáhnout ji. Hraješ proti dealerovi a rozhoduje taktika i štěstí",
                ImageSrc = "/img/games/blackjack.jpg"
            });

            return games;
        }
    }
}
