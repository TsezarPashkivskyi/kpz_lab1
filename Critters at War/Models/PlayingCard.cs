using Critters_at_War.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Critters_at_War.Classes
{
    public class PlayingCard : Card
    {

        public CardName Name { get; set; }
        public CardValue Value { get; set; }
        public string ImagePath {  get; }
        private bool isCardCovered;
        public bool IsCardCovered
        {
            get { return isCardCovered; }
            set
            {
                if (isCardCovered != value)
                {
                    isCardCovered = value;
                }
            }
        }

        public PlayingCard(CardName name, CardValue value, CardType type) : base(type) 
        {
            Name = name;
            Value = value;
            ImagePath = $"pack://application:Critters_At_War/Resources/Images/{name}.png";
        }



        public void FlipCard() { }
    }
}
