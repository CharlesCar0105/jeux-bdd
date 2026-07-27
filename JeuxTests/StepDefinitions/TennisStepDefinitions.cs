using JeuxLibrary.Tennis;

namespace Jeux.StepDefinitions
{
    [Binding]
    public sealed class TennisStepDefinitions
    {
        private Tennis _match = new("A", "B");

        [Given("a new tennis match between {string} and {string}")]
        public void GivenANewTennisMatch(string joueurA, string joueurB)
        {
            _match = new Tennis(joueurA, joueurB);
        }

        [When("{string} scores a point")]
        public void WhenPlayerScoresAPoint(string player)
        {
            _match.MarquerPoint(player);
        }

        [When("{string} scores {int} points")]
        public void WhenPlayerScoresPoints(string player, int points)
        {
            for (var i = 0; i < points; i++)
            {
                _match.MarquerPoint(player);
            }
        }

        [When("the following points are won:")]
        public void WhenTheFollowingPointsAreWon(Table table)
        {
            foreach (var row in table.Rows)
            {
                _match.MarquerPoint(row["player"]);
            }
        }

        [When("the following games are won:")]
        public void WhenTheFollowingGamesAreWon(Table table)
        {
            foreach (var row in table.Rows)
            {
                GagnerUnJeu(row["player"]);
            }
        }

        [When("{string} wins {int} games")]
        public void WhenPlayerWinsGames(string player, int games)
        {
            for (var i = 0; i < games; i++)
            {
                GagnerUnJeu(player);
            }
        }

        [When("{string} wins {int} sets")]
        public void WhenPlayerWinsSets(string player, int sets)
        {
            for (var s = 0; s < sets; s++)
            {
                for (var g = 0; g < 6; g++)
                {
                    GagnerUnJeu(player);
                }
            }
        }

        [When("{string} wins {int} set")]
        public void WhenPlayerWinsOneSet(string player, int sets) => WhenPlayerWinsSets(player, sets);

        [Then("the game score is {string}")]
        public void ThenTheGameScoreIs(string score)
        {
            Assert.AreEqual(score, _match.ScoreJeu);
        }

        [Then("the set score is {int}-{int}")]
        public void ThenTheSetScoreIs(int jeuxA, int jeuxB)
        {
            Assert.AreEqual(jeuxA, _match.JeuxA, "Jeux du joueur A incorrects.");
            Assert.AreEqual(jeuxB, _match.JeuxB, "Jeux du joueur B incorrects.");
        }

        [Then("the sets score is {int}-{int}")]
        public void ThenTheSetsScoreIs(int setsA, int setsB)
        {
            Assert.AreEqual(setsA, _match.SetsA, "Sets du joueur A incorrects.");
            Assert.AreEqual(setsB, _match.SetsB, "Sets du joueur B incorrects.");
        }

        [Then("{string} wins the match")]
        public void ThenPlayerWinsTheMatch(string player)
        {
            Assert.AreEqual(StatutPartie.Terminee, _match.Statut);
            Assert.AreEqual(player, _match.Vainqueur);
        }

        [Then("the match is still in progress")]
        public void ThenTheMatchIsStillInProgress()
        {
            Assert.AreEqual(StatutPartie.EnCours, _match.Statut);
            Assert.IsNull(_match.Vainqueur);
        }

        // Fait gagner un jeu "propre" (4 points d'affilée) au joueur, depuis un jeu vierge.
        private void GagnerUnJeu(string player)
        {
            for (var i = 0; i < 4; i++)
            {
                _match.MarquerPoint(player);
            }
        }
    }
}
