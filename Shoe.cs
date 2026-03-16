public class Shoe
{
    public List<Card> AllCards {get; private set;}

    public Shoe(int deckCount)
    {
        AllCards = new List<Card>();

        for(int i = 0; i < deckCount; i++)
        {
            Deck deck = new Deck();
            AllCards.AddRange(deck.Cards);
        }
        Shuffle();
    }
    private void Shuffle()
    {
        Random rng = new Random();
        int n = AllCards.Count;

        while(n > 1)
        {
            n--;
            int k = rng.Next(n+1);
            Card temp = AllCards[k];
            AllCards[k] = AllCards[n];
            AllCards[n] = temp;
        }
    }

    public Card DrawCard()
    {
        if(AllCards.Count == 0)
            throw new InvalidOperationException("The shoe is empty!!! OH NO");
            Card drawn = AllCards[0];
            AllCards.RemoveAt(0);
            return drawn;
    }

    public void PrintShoe()
    {
        foreach(Card card in AllCards)
        {
            Console.WriteLine(card.Rank + " of " + card.Suit);
        }
    }
}