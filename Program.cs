using Card_Game;

Game game = new Game();
game.DealCards();

game.WriteMessage("Welcome to the War card game! Press Enter to play each turn.");

while (!game.IsGameOver())
{
    Console.ReadLine();
    game.PlayTurn();
}

game.DisplayWinner();

