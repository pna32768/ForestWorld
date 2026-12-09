using System;
using System.Collections.Generic;
using System.Text;

namespace ForestWold
{
    internal class Game
    {
        bool gameRunning = true;

        Tree[] treeMap;
        Enemy[] enemies;

        Player mainPlayer;

        public Game()
        {
        }

        public void Init()
        {
            Console.OutputEncoding = Encoding.UTF8;

            int numberOfTrees = 100;
            treeMap = new Tree[numberOfTrees];

            for (int i = 0; i < numberOfTrees; i++)
            {
                int x = new Random().Next(0, Console.WindowWidth);
                int y = new Random().Next(0, Console.WindowHeight);
                treeMap[i] = new Tree(x, y);
            }

            int numberOfEnemies = 10;
            enemies = new Enemy[numberOfEnemies];
            for (int i = 0; i < numberOfEnemies; i++)
            {
                int x = new Random().Next(0, Console.WindowWidth);
                int y = new Random().Next(0, Console.WindowHeight);
                enemies[i] = new Enemy(x, y);
            }

            mainPlayer = new Player(10, 10);

            DrawMap();
        }

        public void GameLoop()
        {
            while (gameRunning)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.W:
                            mainPlayer.Move(0, -1);
                            break;
                        case ConsoleKey.S:
                            mainPlayer.Move(0, 1);
                            break;
                        case ConsoleKey.A:
                            mainPlayer.Move(-1, 0);
                            break;
                        case ConsoleKey.D:
                            mainPlayer.Move(1, 0);
                            break;
                        case ConsoleKey.Escape:
                            gameRunning = false;
                            break;
                    }
                    DrawMap();
                }
            }
        }

        public void Shutdown()
        {
            Console.Clear();
        }

        private void DrawMap()
        {
            Console.Clear();

            foreach (Tree tree in treeMap)
            {
                tree.Draw();
            }

            foreach (Enemy enemy in enemies)
            {
                enemy.Draw();
            }

            mainPlayer.Draw();
        }
    }
}