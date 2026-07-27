Feature: Tennis match

A tennis match is played between two players over a best of three sets (2 winning sets).
Points within a game are scored 0, 15, 30, 40; at 40-40 the game reaches "Deuce" and a
player must then take a two-point lead (going through "Advantage") to win the game.
A set is won at 6 games with a two-game lead, or 7-5 / 7-6.

Scenario: A new match starts at love all
	Given a new tennis match between "A" and "B"
	Then the game score is "0-0"

Scenario Outline: The game score reflects the points won
	Given a new tennis match between "A" and "B"
	When "A" scores <a> points
	And "B" scores <b> points
	Then the game score is "<score>"

	Examples:
		| a | b | score |
		| 1 | 0 | 15-0  |
		| 2 | 1 | 30-15 |
		| 3 | 0 | 40-0  |
		| 3 | 2 | 40-30 |
		| 3 | 3 | Deuce |

Scenario: A player takes the advantage after deuce
	Given a new tennis match between "A" and "B"
	When "A" scores 3 points
	And "B" scores 3 points
	And "A" scores a point
	Then the game score is "Advantage A"

Scenario: The advantage is lost and the game returns to deuce
	Given a new tennis match between "A" and "B"
	When "A" scores 3 points
	And "B" scores 3 points
	And "A" scores a point
	And "B" scores a point
	Then the game score is "Deuce"

Scenario: Winning two points from deuce wins the game
	Given a new tennis match between "A" and "B"
	When "A" scores 3 points
	And "B" scores 3 points
	And "A" scores 2 points
	Then the set score is 1-0
	And the game score is "0-0"

Scenario: Four straight points win a game
	Given a new tennis match between "A" and "B"
	When "A" scores 4 points
	Then the set score is 1-0

Scenario: Winning six games to love wins the set
	Given a new tennis match between "A" and "B"
	When "A" wins 6 games
	Then the sets score is 1-0
	And the set score is 0-0

Scenario: A set can be won 7-5
	Given a new tennis match between "A" and "B"
	When the following games are won:
		| player |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
		| A      |
	Then the sets score is 1-0

Scenario: A set can be won 7-6
	Given a new tennis match between "A" and "B"
	When the following games are won:
		| player |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
		| B      |
		| A      |
	Then the sets score is 1-0

Scenario: Winning two sets wins the match
	Given a new tennis match between "A" and "B"
	When "A" wins 2 sets
	Then "A" wins the match

Scenario: The match continues at one set all
	Given a new tennis match between "A" and "B"
	When "A" wins 1 set
	And "B" wins 1 set
	Then the match is still in progress
	And the sets score is 1-1
