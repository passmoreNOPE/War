namespace Card_Game
{
    public class Game
    {
        private readonly Random _rng = new();
        private const int WAR_CARDS_NEEDED = 4;
        private const int SHUFFLE_INTERVAL = 10;

        public Player Player1 { get; private set; }
        public Player Player2 { get; private set; }
        public List<Card> Deck { get; private set; }
        public List<Card> Player1Stack { get; private set; }
        public List<Card> Player2Stack { get; private set; }
        public string Winner { get; private set; }
        public int TurnNumber { get; private set; }

        public Game()
        {
            Player1 = new Player();
            Player2 = new Player();
            Deck = InitializeDeck();
            Winner = string.Empty;
            Player1Stack = new List<Card>();
            Player2Stack = new List<Card>();
        }

        public void DealCards()
        {
            for (int i = 0; i < Deck.Count; i++)
            {
                if (i % 2 == 0)
                    Player1.Hand.Add(Deck[i]);
                else
                    Player2.Hand.Add(Deck[i]);
            }
        }

        public List<Card> InitializeDeck()
        {
            List<Card> deck = new List<Card>();
            string[] suits = { "Hearts", "Diamonds", "Clubs", "Spades" };

            for (int i = 2; i < 15; i++)
            {
                foreach (string suit in suits)
                {
                    string name = string.Empty;
                    switch (i)
                    {
                        case 11:
                            name = "Jack";
                            break;
                        case 12:
                            name = "Queen";
                            break;
                        case 13:
                            name = "King";
                            break;
                        case 14:
                            name = "Ace";
                            break;
                        default:
                            name = i.ToString();
                            break;
                    }

                    Card card = new Card(name, suit, i);
                    deck.Add(card);
                }
            }

            return ShuffleCards(deck);
        }

        public List<Card> RandomizeHand(List<Card> hand)
        {
            return ShuffleCards(hand);
        }

        public List<Card> ShuffleCards(List<Card> cards)
        {
            int n = cards.Count;

            while (n > 1)
            {
                n--;
                int k = _rng.Next(n + 1);
                (cards[k], cards[n]) = (cards[n], cards[k]);
            }

            return cards;
        }

        public void WriteMessage(string message)
        {
            foreach (string c in message.Split(' '))
            {
                Console.Write(c + " ");
                Thread.Sleep(10);
            }

            Console.WriteLine();
            Console.WriteLine();
        }

        public bool IsGameOver()
        {
            return Winner != string.Empty;
        }

        public void PlayTurn()
        {
            TurnNumber++;

            if (TurnNumber % SHUFFLE_INTERVAL == 0)
            {
                Console.WriteLine("10 turns have passed. Reshuffling hands!");
                Player1.Hand = ShuffleCards(Player1.Hand);
                Player2.Hand = ShuffleCards(Player2.Hand);
            }

            DisplayGameState();

            // Move top cards to stacks
            Player1Stack.Add(Player1.Hand[0]);
            Player1.Hand.RemoveAt(0);

            DisplayCardPlayed(1, Player1Stack[^1]);

            Player2Stack.Add(Player2.Hand[0]);
            Player2.Hand.RemoveAt(0);

            DisplayCardPlayed(2, Player2Stack[^1]);

            ResolveBattle();
        }

        private void ResolveBattle()
        {
            int index = 0;

            while (true)
            {
                if (Player1Stack[index].Value == Player2Stack[index].Value)
                {
                    WriteMessage("A tie! This means WAR! Players will place 3 cards face down and 1 card face up to determine the winner of the WAR.");
                    if (!HandleWar())
                        return;
                    index += WAR_CARDS_NEEDED;
                }
                else
                {
                    AwardCards(Player1Stack[index].Value > Player2Stack[index].Value);
                    return;
                }
            }
        }

        private bool HandleWar()
        {
            if (Player1.Hand.Count < WAR_CARDS_NEEDED)
            {
                Winner = "Player 2";
                WriteMessage("Player 1 is out of cards and can no longer fund the war effort.");
                return false;
            }

            if (Player2.Hand.Count < WAR_CARDS_NEEDED)
            {
                Winner = "Player 1";
                WriteMessage("Player 2 is out of cards and can no longer fund the war effort.");
                return false;
            }

            for (int i = 0; i < WAR_CARDS_NEEDED; i++)
            {
                Player1Stack.Add(Player1.Hand[0]);
                Player1.Hand.RemoveAt(0);

                Player2Stack.Add(Player2.Hand[0]);
                Player2.Hand.RemoveAt(0);
            }

            DisplayCardPlayed(1, Player1Stack[Player1Stack.Count - 1]);
            DisplayCardPlayed(2, Player2Stack[Player1Stack.Count - 1]);

            return true;
        }

        private void AwardCards(bool player1Wins)
        {
            var winner = player1Wins ? Player1 : Player2;

            winner.Hand.AddRange(Player1Stack);
            winner.Hand.AddRange(Player2Stack);

            Player1Stack.Clear();
            Player2Stack.Clear();

            DisplayBattleResult(player1Wins);

            CheckForWinner();
        }

        private void CheckForWinner()
        {
            if (Player1.Hand.Count == 0)
                Winner = "Player 2";
            else if (Player2.Hand.Count == 0)
                Winner = "Player 1";
        }

        public void DisplayGameState()
        {
            Console.WriteLine("---");
            Console.WriteLine($"Turn {TurnNumber}");
            Console.WriteLine($"Player 1: {Player1.Hand.Count} cards");
            Console.WriteLine($"Player 2: {Player2.Hand.Count} cards");
            Console.WriteLine();
        }

        public void DisplayCardPlayed(int playerNumber, Card card)
        {
            WriteMessage($"Player {playerNumber} plays {card.Name} of {card.Suit}!");
        }

        public void DisplayBattleResult(bool player1Wins)
        {
            if (player1Wins)
                WriteMessage("Player 1 wins the battle!");
            else
                WriteMessage("Player 2 wins the battle!");
        }

        public void DisplayWinner()
        {
            WriteMessage($"\n{Winner} has won the war!!!");
        }
    }
}
