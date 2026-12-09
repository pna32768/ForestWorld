using System;
using System.Collections.Generic;
using System.Text;

namespace ForestWold
{
    internal class Enemy
    {
        int x;
        int y;

        string codePoint;

        public Enemy()
        {
            x = 0;
            y = 0;
            codePoint = "👹";
        }
        public Enemy(int x, int y)
        {
            this.x = x;
            this.y = y;
            codePoint = "👹";
        }

        public Enemy(int x, int y, string codePoint)
        {
            this.x = x;
            this.y = y;
            this.codePoint = codePoint;
        }

        public void Draw()
        {
            Console.SetCursorPosition(x, y);
            Console.Write(codePoint);
        }
    }
}
