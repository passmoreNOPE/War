namespace Card_Game
{
    public class Card
    {
        public Card(string name, string suit, int value)
        {
            Name = name;
            Suit = suit;
            Value = value;
        }

        public string Name { get; set; }
        public string Suit { get; set; }
        public int Value { get; set; }
    }
}
