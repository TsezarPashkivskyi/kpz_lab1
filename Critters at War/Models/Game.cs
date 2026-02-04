using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Critters_at_War.Enums;

namespace Critters_at_War.Classes
{
    static class Game
    {
        public static List<PlayingCard> CreateDeck()
        {
            var Deck = new List<PlayingCard>();
            Deck.Add(new PlayingCard(CardName.Support_A1, CardValue.One, CardType.Air));
            Deck.Add(new PlayingCard(CardName.Air_Drop_A2, CardValue.Two, CardType.Air));
            Deck.Add(new PlayingCard(CardName.Maneuver_A3, CardValue.Three, CardType.Air));
            Deck.Add(new PlayingCard(CardName.Aerodrome_A4, CardValue.Four, CardType.Air));
            Deck.Add(new PlayingCard(CardName.Containment_A5, CardValue.Five, CardType.Air));
            Deck.Add(new PlayingCard(CardName.Heavy_Bombers_A6, CardValue.Six, CardType.Air));
            Deck.Add(new PlayingCard(CardName.Reinforce_L1, CardValue.One, CardType.Ground));
            Deck.Add(new PlayingCard(CardName.Ambush_L2, CardValue.Two, CardType.Ground));
            Deck.Add(new PlayingCard(CardName.Maneuver_L3, CardValue.Three, CardType.Ground));
            Deck.Add(new PlayingCard(CardName.Cover_Fire_L4, CardValue.Four, CardType.Ground));
            Deck.Add(new PlayingCard(CardName.Disrupt_L5, CardValue.Five, CardType.Ground));
            Deck.Add(new PlayingCard(CardName.Heavy_Tanks_L6, CardValue.Six, CardType.Ground));
            Deck.Add(new PlayingCard(CardName.Transport_S1, CardValue.One, CardType.Sea));
            Deck.Add(new PlayingCard(CardName.Escalation_S2, CardValue.Two, CardType.Sea));
            Deck.Add(new PlayingCard(CardName.Maneuver_S3, CardValue.Three, CardType.Sea));
            Deck.Add(new PlayingCard(CardName.Redeploy_S4, CardValue.Four, CardType.Sea));
            Deck.Add(new PlayingCard(CardName.Blockade_S5, CardValue.Five, CardType.Sea));
            Deck.Add(new PlayingCard(CardName.Super_Battleship_S6, CardValue.Six, CardType.Sea));
            return Deck;
        }
        public static List<PlayingCard> ShuffleDeck(List<PlayingCard> deck)
        {
            var random = new Random();
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                var temp = deck[i];
                deck[i] = deck[j];
                deck[j] = temp;
            }
            return deck;
        }
    }
}
