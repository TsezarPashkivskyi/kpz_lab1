using Critters_at_War.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Critters_at_War.Classes
{
    public class GeneralCard : Card
    {
        public bool IsGeneralFirst { get; set; }
        public GeneralCard(CardType type, bool isGeneralFirst) : base(type)
        {
            IsGeneralFirst = isGeneralFirst;
        }


    }
}
