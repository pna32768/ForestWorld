using System;
using System.Collections.Generic;
using System.Text;

namespace ForestWold
{
    internal class Tree
    {
        int x;
        int y;

        string codePoint;

        public Tree()
        {
            x = 0;
            y = 0;
            codePoint = "🌳";
        }
        public Tree(int x, int y)
        {
            this.x = x;
            this.y = y;
            codePoint = "🌳";
        }

        public Tree(int x, int y, string codePoint)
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
