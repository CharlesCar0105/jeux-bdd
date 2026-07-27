using JeuxLibrary.Mastermind;

namespace Jeux.StepDefinitions
{
    [Binding]
    public sealed class MastermindStepDefinitions
    {
        private Mastermind _partie = new(new[] { "R", "R", "G", "B" });
        private Feedback? _dernierFeedback;

        [Given("a secret code {string}")]
        public void GivenASecretCode(string code)
        {
            _partie = new Mastermind(Pions(code));
        }

        [When("I guess {string}")]
        public void WhenIGuess(string proposition)
        {
            _dernierFeedback = _partie.Proposer(Pions(proposition));
        }

        [When("I make {int} wrong guesses")]
        public void WhenIMakeWrongGuesses(int nombre)
        {
            var mauvais = Enumerable.Repeat("Y", _partie.LongueurCode).ToArray();
            for (var i = 0; i < nombre; i++)
            {
                _dernierFeedback = _partie.Proposer(mauvais);
            }
        }

        [Then("the game is won")]
        public void ThenTheGameIsWon()
        {
            Assert.IsTrue(_partie.EstGagne, "La partie devait être gagnée.");
            Assert.AreEqual(StatutPartie.Terminee, _partie.Statut);
        }

        [Then("the game is lost")]
        public void ThenTheGameIsLost()
        {
            Assert.IsTrue(_partie.EstPerdu, "La partie devait être perdue.");
            Assert.AreEqual(StatutPartie.Terminee, _partie.Statut);
        }

        [Then("the game is still in progress")]
        public void ThenTheGameIsStillInProgress()
        {
            Assert.AreEqual(StatutPartie.EnCours, _partie.Statut);
        }

        [Then("the feedback is {int} well-placed and {int} misplaced")]
        public void ThenTheFeedbackIs(int bienPlaces, int malPlaces)
        {
            Assert.IsNotNull(_dernierFeedback);
            Assert.AreEqual(bienPlaces, _dernierFeedback!.BienPlaces, "Pions bien placés incorrects.");
            Assert.AreEqual(malPlaces, _dernierFeedback.MalPlaces, "Pions mal placés incorrects.");
        }

        [Then("{int} attempts remain")]
        public void ThenAttemptsRemain(int restantes)
        {
            Assert.AreEqual(restantes, _partie.TentativesRestantes);
        }

        // Transforme "R R G B" en tableau de pions.
        private static string[] Pions(string valeur)
            => valeur.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}
