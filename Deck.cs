
    public class Deck
    {
        public List<Card> Cards { get; private set; }  // <-- field or property

        public Deck()  // <-- constructor must be inside the class
        {
            Cards = new List<Card>();
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in Enum.GetValues(typeof(Rank)))
            {
                Cards.Add(new Card(suit, rank));
            }
        }
        }
    }