Feature: Tic-Tac-Toe (Morpion)

Two players, X and O, take turns marking cells of a 3x3 grid (numbered 1 to 9,
like a phone keypad). A player wins by aligning three of their marks on a row,
a column or a diagonal. The game is a draw when the grid is full without a winner.

	# Cell numbering:
	# 1 | 2 | 3
	# 4 | 5 | 6
	# 7 | 8 | 9

Scenario: X plays first
	Given a new tic-tac-toe game
	Then the current player is "X"

Scenario: Players take turns
	Given a new tic-tac-toe game
	When the following moves are played:
		| player | cell |
		| X      | 1    |
	Then the current player is "O"

Scenario: A cell cannot be played twice
	Given a new tic-tac-toe game
	When the following moves are played:
		| player | cell |
		| X      | 5    |
	And "O" tries to play cell 5
	Then the move is rejected

Scenario Outline: A player wins by aligning three marks
	Given a new tic-tac-toe game
	When the following moves are played:
		| player | cell    |
		| X      | <x1>    |
		| O      | <o1>    |
		| X      | <x2>    |
		| O      | <o2>    |
		| X      | <x3>    |
	Then "X" wins the game

	Examples:
		| description  | x1 | o1 | x2 | o2 | x3 |
		| top row      | 1  | 4  | 2  | 5  | 3  |
		| left column  | 1  | 2  | 4  | 3  | 7  |
		| main diagonal| 1  | 2  | 5  | 3  | 9  |
		| anti diagonal| 3  | 1  | 5  | 2  | 7  |

Scenario: The game is a draw when the grid is full without a winner
	Given a new tic-tac-toe game
	When the following moves are played:
		| player | cell |
		| X      | 1    |
		| O      | 2    |
		| X      | 3    |
		| O      | 5    |
		| X      | 4    |
		| O      | 6    |
		| X      | 8    |
		| O      | 7    |
		| X      | 9    |
	Then the game is a draw

Scenario: No move is allowed once the game is over
	Given a new tic-tac-toe game
	When the following moves are played:
		| player | cell |
		| X      | 1    |
		| O      | 4    |
		| X      | 2    |
		| O      | 5    |
		| X      | 3    |
	And "O" tries to play cell 6
	Then the move is rejected
