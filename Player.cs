namespace Blackjack;

public class Player
{

public int BuyIn{get; private set;}
public int Balance {get; private set;}
public List<Card> Hand { get; private set; }


    public Player(int buyIn)
    {
        BuyIn = buyIn;
        Balance = buyIn;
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
    public void clearHand()
    {
        Hand.Clear();
    }
}

