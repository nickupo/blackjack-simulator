// See https://aka.ms/new-console-template for more information
using Blackjack;

Shoe test = new Shoe(2); //create a shoe with 2 decks
Player p1 = new Player(100); //create a player with 100 buyin
Dealer dealer = new Dealer(); // create a dealer
p1.getCard(test.DrawCard()); //give the player a card
dealer.getCard(test.DrawCard()); // give the dealer a card
p1.getCard(test.DrawCard());
dealer.getCard(test.DrawCard());

p1.printHand();
dealer.printHand();

Console.WriteLine(p1.HandTotal());
Console.WriteLine(dealer.HandTotal());
 
