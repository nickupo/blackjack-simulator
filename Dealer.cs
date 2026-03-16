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
}