using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Card_Game
{
    public class Player
    {
        public Player()
        {
            Hand = new List<Card>();
        }

        public List<Card> Hand { get; set; }

        
    }
}
