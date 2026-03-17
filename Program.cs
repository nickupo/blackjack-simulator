// See https://aka.ms/new-console-template for more information
using System.Security.Authentication.ExtendedProtection;
using Blackjack;

Shoe test = new Shoe(2); //create a shoe with 2 decks
Player p1 = new Player(100); //create a player with 100 buyin
Dealer dealer = new Dealer(); // create a dealer
p1.getCard(test.DrawCard()); //give the player a card
dealer.getCard(test.DrawCard()); // give the dealer a card
p1.getCard(test.DrawCard()); //gives the player 2nd card


Console.WriteLine("Player total: " + p1.HandTotal());
Console.WriteLine("Dealer total: " + dealer.HandTotal());

while ((p1.HandTotal() <= 11) || (dealer.HandTotal() > 6 && p1.HandTotal() < 17))
{
    p1.getCard(test.DrawCard());
    Console.WriteLine("Player Hits");
}
while(p1.HandTotal() <= 21 && dealer.HandTotal() < 17)
{
    Console.WriteLine("Dealer Hits");
    dealer.getCard(test.DrawCard());
}
Console.WriteLine("Player total: " + p1.HandTotal());
Console.WriteLine("Dealer total: " + dealer.HandTotal());

if(p1.HandTotal() <= 21 && p1.HandTotal() > dealer.HandTotal() || dealer.HandTotal() > 21)
{
    Console.WriteLine("Player Wins");
}
else
    Console.WriteLine("Dealer Wins.");
