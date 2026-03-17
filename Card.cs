public enum Suit
{
    Hearts,
    Diamonds,
    Clubs,
    Spades
}

public enum Rank
{
    Ace,
    Two,
    Three,
    Four,
    Five,
    Six,
    Seven,
    Eight,
    Nine,
    Ten,
    Jack,
    Queen,
    King
}

public class Card
{
    public Suit Suit { get; }
    public Rank Rank { get; }

    public Card(Suit suit, Rank rank)
    {
        Suit = suit;
        Rank = rank;
    }

    public override string ToString()
    {
        return $"{Rank} of {Suit}";
    }
    public int GetValue()
    {
        if (Rank == Rank.Jack || Rank == Rank.Queen || Rank == Rank.King)
            return 10;
        if (Rank == Rank.Ace)
            return 11;
        return (int)Rank + 1;
    }
}
