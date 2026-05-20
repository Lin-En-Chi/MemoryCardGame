using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemoryCardGame.Cards
{
    public class Card
    {
        public int cardID;
        public bool isFlipped;
        public bool isMatched;

        public Card(int id)
        {
            cardID = id;
            isFlipped = false;
            isMatched = false;
        }
    }
}
