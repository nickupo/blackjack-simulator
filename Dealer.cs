public class Dealer{

public List<Card> Hand {get; private set;}

public Dealer()
    {
        Hand = new List<Card>();
    }

public void getCard(Card card)
    {
        Hand.Add(card);
    }
public void printHand()
    {
        foreach(Card card in Hand)
        {
            Console.WriteLine(card);
        }
    }
    public int HandTotal()
    {
        int handTotal = 0;
        int aceCount = 0;
        foreach (Card card in Hand)
        {
            handTotal += card.GetValue();
            if (card.Rank == Rank.Ace)
                aceCount++;

        }
        while (handTotal > 21 && aceCount > 0)
        {
            handTotal -= 10;
            aceCount--;
        }
        return handTotal;
    }
}