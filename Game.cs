namespace Card_Game
{
    public class Game
    {
        public Game()
        {
            player1 = new Player();
            player2 = new Player();
            Deck = InitializeDeck();
            Winner = string.Empty;
            player1_Stack = new List<Card>();
            player2_Stack = new List<Card>();
        }

        public List<Card> Deck { get; set; }
        public Player player1 { get; set; }
        public Player player2 { get; set; }
        public List<Card> player1_Stack { get; set; }
        public List<Card> player2_Stack { get; set; }
        public string Winner { get; set; }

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

            Random rng = new Random();
            int n = deck.Count;

            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (deck[k], deck[n]) = (deck[n], deck[k]);
            }

            return deck;
        }

        public List<Card> RandomizeHand(List<Card> hand)
        {
            Random rng = new Random();
            int n = hand.Count;

            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (hand[k], hand[n]) = (hand[n], hand[k]);
            }

            return hand;
        }

        public void WriteMessage(string message)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(1);
            }

            Console.WriteLine();
        }
    }
}
