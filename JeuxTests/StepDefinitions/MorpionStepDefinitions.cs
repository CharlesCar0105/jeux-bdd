using JeuxLibrary.Morpion;

namespace Jeux.StepDefinitions
{
    [Binding]
    public sealed class MorpionStepDefinitions
    {
        private Morpion _morpion = new();
        private Exception? _exception;

        [Given("a new tic-tac-toe game")]
        public void GivenANewTicTacToeGame()
        {
            _morpion = new Morpion();
        }

        [When("the following moves are played:")]
        public void WhenTheFollowingMovesArePlayed(Table table)
        {
            foreach (var row in table.Rows)
            {
                // Le joueur est indiqué pour la lisibilité ; le moteur impose déjà l'alternance.
                _morpion.Jouer(int.Parse(row["cell"]));
            }
        }

        [When("{string} tries to play cell {int}")]
        public void WhenPlayerTriesToPlayCell(string player, int cell)
        {
            try
            {
                _morpion.Jouer(cell);
            }
            catch (Exception ex)
            {
                _exception = ex;
            }
        }

        [Then("the current player is {string}")]
        public void ThenTheCurrentPlayerIs(string player)
        {
            Assert.AreEqual(player, _morpion.JoueurCourant);
        }

        [Then("{string} wins the game")]
        public void ThenPlayerWinsTheGame(string player)
        {
            Assert.AreEqual(StatutPartie.Terminee, _morpion.Statut);
            Assert.AreEqual(player, _morpion.Vainqueur);
        }

        [Then("the game is a draw")]
        public void ThenTheGameIsADraw()
        {
            Assert.AreEqual(StatutPartie.Terminee, _morpion.Statut);
            Assert.IsTrue(_morpion.EstNul, "La partie devait être nulle.");
        }

        [Then("the move is rejected")]
        public void ThenTheMoveIsRejected()
        {
            Assert.IsNotNull(_exception, "Le coup aurait dû être refusé.");
            Assert.IsInstanceOfType(_exception, typeof(InvalidOperationException));
        }
    }
}
