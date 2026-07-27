Feature: Mastermind

The code breaker tries to find a secret code made of coloured pegs within a limited
number of attempts. After each guess, the game returns the number of well-placed pegs
(right colour and right position) and misplaced pegs (right colour, wrong position).

Background:
	Given a secret code "R R G B"

Scenario: Guessing the exact code wins the game
	When I guess "R R G B"
	Then the game is won

Scenario Outline: The feedback reports well-placed and misplaced pegs
	When I guess "<guess>"
	Then the feedback is <well_placed> well-placed and <misplaced> misplaced

	Examples:
		| description        | guess   | well_placed | misplaced |
		| exact match        | R R G B | 4           | 0         |
		| duplicate in guess | R R R R | 2           | 0         |
		| all wrong places   | B G R R | 0           | 4         |
		| mixed              | R B G R | 2           | 2         |
		| unknown colour     | G R B Y | 1           | 2         |

Scenario: A wrong guess consumes one attempt
	When I guess "Y Y Y Y"
	Then the game is still in progress
	And 9 attempts remain

Scenario: The game is lost after all attempts are used without finding the code
	When I make 10 wrong guesses
	Then the game is lost
