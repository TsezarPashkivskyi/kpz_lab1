using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Critters_at_War.Enums;

namespace Critters_at_War.Classes
{
    public abstract class Card
    {
        public CardType Type { get; set; }

        public Card(CardType type)
        {
            Type = type;
        }
        public virtual void Flip(CardType Card) { }
    }
}
