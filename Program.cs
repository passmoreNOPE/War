using Card_Game;

bool battle = false;

Console.WriteLine("Welcome to War! Press Enter to start");
Console.ReadLine();

Game game = new Game();

game.WriteMessage("Dealing Cards!");
for (int i = 0; i < game.Deck.Count; i++)
{
    if (i % 2 == 0)
    {
        game.player1.Hand.Add(game.Deck[i]);
    }
    else
    {
        game.player2.Hand.Add(game.Deck[i]);
    }
}

int turns = 1;

do
{
    game.WriteMessage("---");
    if (turns % 10 == 0)
    {
        game.WriteMessage("Every 10 turns, hands are randomized!");
        game.player1.Hand = game.RandomizeHand(game.player1.Hand);
        game.player2.Hand = game.RandomizeHand(game.player2.Hand);
    }

    Console.Write("Player 1's hand: ");
    foreach (Card card in game.player1.Hand)
    {
        Console.Write(card.Name + ", ");
    }
    Console.WriteLine();

    Console.Write("Player 2's hand: ");
    foreach (Card card in game.player2.Hand)
    {
        Console.Write(card.Name + ", ");
    }
    Console.WriteLine();

    Console.WriteLine("Press Enter to play card");
    Console.ReadLine();

    game.player1_Stack.Add(game.player1.Hand[0]);
    game.player1.Hand.RemoveAt(0);

    game.player2_Stack.Add(game.player2.Hand[0]);
    game.player2.Hand.RemoveAt(0);

    game.WriteMessage($"Player 1 plays {game.player1_Stack[0].Name} of {game.player1_Stack[0].Suit}!");
    game.WriteMessage($"Player 2 plays {game.player2_Stack[0].Name} of {game.player2_Stack[0].Suit}!");

    battle = true;
    int i = 0;
    while (battle)
    {
        // WAR!
        if (game.player1_Stack[i].Value == game.player2_Stack[i].Value)
        {
            game.WriteMessage("Tie! THIS IS WAR! Each player places 3 cards face down and then does battle again!");

            if (game.player1.Hand.Count < 4)
            {
                game.WriteMessage("Player 1 is unable to fund the war effort. Not enough cards.");
                game.Winner = "Player 2";
                continue;
            }
            else if (game.player2.Hand.Count < 4)
            {
                game.WriteMessage("Player 2 is unable to fund the war effort. Not enough cards.");
                game.Winner = "Player 1";
                continue;
            }

                for (int j = 0; j <= 4; j++)
                {
                    game.player1_Stack.Add(game.player1.Hand[0]);
                    game.player1.Hand.RemoveAt(0);

                    game.player2_Stack.Add(game.player2.Hand[0]);
                    game.player2.Hand.RemoveAt(0);
                }

            i += 4;

            game.WriteMessage($"Player 1 plays {game.player1_Stack[i].Name} of {game.player1_Stack[i].Suit}!");
            game.WriteMessage($"Player 2 plays {game.player2_Stack[i].Name} of {game.player2_Stack[i].Suit}!");
        }
        else // Regular battle
        {
            if (game.player1_Stack[i].Value > game.player2_Stack[i].Value)
            {
                game.WriteMessage($"{game.player1_Stack[i].Name} beats {game.player2_Stack[i].Name}; Player 1 wins the battle");
                foreach (Card card in game.player1_Stack)
                {
                    game.player2.Hand.Add(card);
                }
                foreach (Card card in game.player2_Stack)
                {
                    game.player2.Hand.Add(card);
                }
            }
            else // player 2 wins
            {
                game.WriteMessage($"{game.player2_Stack[i].Name} beats {game.player1_Stack[i].Name}; Player 2 wins the battle");
                foreach (Card card in game.player1_Stack)
                {
                    game.player1.Hand.Add(card);
                }
                foreach (Card card in game.player2_Stack)
                {
                    game.player1.Hand.Add(card);
                }
            }

            game.player1_Stack.Clear();
            game.player2_Stack.Clear();
            battle = false;

            if (game.player1.Hand.Count == 0)
            {
                game.Winner = "Player 2";
            }

            if (game.player2.Hand.Count == 0)
            {
                game.Winner = "Player 1";
            }
        }
    }

    turns++;
}
while (game.Winner == string.Empty);

game.WriteMessage($"\n\r{game.Winner} has won the war!!!");
