using System;
using System.Collections.Generic;
using System.Text;

namespace ForestWold
{
    internal class Player
    {
        int x;
        int y;

        int lastX;
        int lastY;

        string codePoint;

        public Player()
        {
            x = 0;
            y = 0;
            lastX = 0;
            lastY = 0;
            codePoint = "🧙";
        }
        public Player(int x, int y)
        {
            this.x = x;
            this.y = y;
            this.lastX = x;
            this.lastY = y;
            codePoint = "🧙";
        }

        public Player(int x, int y, string codePoint)
        {
            this.x = x;
            this.y = y;
            this.lastX = x;
            this.lastY = y;
            this.codePoint = codePoint;
        }

        public void Draw()
        {
            Console.SetCursorPosition(x, y);
            Console.Write(codePoint);
        }

        public void Clear()
        {
            Console.SetCursorPosition(lastX, lastY);
            Console.Write(" ");
        }

        public void Move(int xOffset, int yOffset)
        {
            x += xOffset;
            y += yOffset;

            if (x != lastX || y != lastY)
            {
                Clear();
                Draw();

                lastX = x;
                lastY = y;
            }
        }
    }
}
