using System;

namespace Ro_Sham_Bo
{
    class Player
    {
        public int PlayerHealth;
        public string PlayerAttack;
        public string PlayerName;

        public int Damage ()
        {
            PlayerHealth--;

            if (PlayerHealth == 0)
            {
                Console.WriteLine("You Lost!");
                Console.ReadKey();
                Environment.Exit(0);
            }

            return PlayerHealth;

        }

    }

    class Enemy
    {
        public int EnemyHealth;
        public int EnemyAttack;

        public string Attack()
        {
            Random numberGen = new Random();
            EnemyAttack = numberGen.Next(1, 4);

            if (EnemyAttack == 1)
            {
                
                string _enemyAttack = "Rock";
                return _enemyAttack;
            }

            else if (EnemyAttack == 2)
            {
                
                string _enemyAttack = "Paper";
                return _enemyAttack;
            }

            else if (EnemyAttack == 3)
            {
                
                string _enemyAttack = "Scizzor";

                return _enemyAttack;
            }

            return "Error Line 43";
        }

        public int Damage()
        {
            EnemyHealth--;

            if (EnemyHealth == 0)
            {
                Console.WriteLine("You beat me...");
                Console.ReadKey();
                Environment.Exit(0);
            }

            return EnemyHealth;
        }

    }

    class Program
    {

        static void Main(string[] args)
        {
            string _playerAttack = " ";
            Player player = new Player();
            Enemy enemy = new Enemy();

            enemy.EnemyHealth = 3;
            player.PlayerHealth = 3;

            Console.WriteLine("Hello there, what is your name?");
            player.PlayerName = Console.ReadLine();
            Console.Clear();

            if (player.PlayerName == "Shuu" || player.PlayerName == "shuu")
            {
                Console.WriteLine("Wait... I'm Shuu");
                Console.ReadKey();
                Console.WriteLine("Wait what...");
                Console.ReadKey();
                Environment.Exit(0);
            }

            else if (player.PlayerName == "Gab" || player.PlayerName == "gab" || player.PlayerName == "Gab4681" || player.PlayerName == "gab4681")
            {
                Console.WriteLine("Oh, hello gab. Let's play terraria ;P");
                Environment.Exit(0);
            }

            else if (player.PlayerName == "Kervie" || player.PlayerName == "kervie" || player.PlayerName == "CyA" || player.PlayerName == "cya" || player.PlayerName == "Cya" || player.PlayerName == "CYA")
            {
                Console.WriteLine("Hello kerbo, I hope you're doing well!");
                Environment.Exit(0);
            }

            Console.WriteLine("Nice to meet you " + player.PlayerName);
            Console.WriteLine("My name is Shuu, I challenge you to Roshambo!");
            Console.ReadKey();
            Console.Clear();

                Console.ReadKey();
            }
        }
        public void Battle ()
        {

            string _playerAttack = " ";
            Player player = new Player();
            Enemy enemy = new Enemy();

            enemy.EnemyHealth = 3;
            player.PlayerHealth = 3;

            for (int i = 0; i < 999; i++)
            {
                Console.Clear();

                string _enemyAttack = enemy.Attack();

                Console.WriteLine("Pick: Rock, Paper, Scizzor");
                string attack = player.PlayerAttack = Console.ReadLine();
                Console.Clear();



                if (player.PlayerAttack == "Rock" || player.PlayerAttack == "rock" || player.PlayerAttack == "r" || player.PlayerAttack == "P")
                {
                    _playerAttack = "Rock";

                }

                else if (player.PlayerAttack == "Paper" || player.PlayerAttack == "paper" || player.PlayerAttack == "p" || player.PlayerAttack == "P")
                {
                    _playerAttack = "Paper";

                }

                else if (player.PlayerAttack == "Scizzor" || player.PlayerAttack == "scizzor" || player.PlayerAttack == "s" || player.PlayerAttack == "S")
                {
                    _playerAttack = "Scizzor";

                }

                else
                {
                    Console.WriteLine("ERROR LINE 87");
                    Console.ReadKey();
                    Environment.Exit(0);
                }


                //Player Loses

                if (_enemyAttack == "Rock" && _playerAttack == "Scizzor")
                {
                    player.Damage();
                    Console.WriteLine("Opponent picked rock! You lost 1 Hp!");
                }

                else if (_enemyAttack == "Paper" && _playerAttack == "Rock")
                {
                    player.Damage();
                    Console.WriteLine("Opponent picked paper! You lost 1 Hp!");
                }

                else if (_enemyAttack == "Scizzor" && _playerAttack == "Paper")
                {
                    player.Damage();
                    Console.WriteLine("Opponent picked scizzor! You lost 1 Hp!");
                }

                //Draws

                else if (_enemyAttack == _playerAttack)
                {
                    Console.WriteLine("Opponent picked " + _enemyAttack + "! Both of you tied!");
                }

                //Player Wins

                else if (_enemyAttack == "Rock" && _playerAttack == "Paper")
                {
                    enemy.Damage();
                    Console.WriteLine("Opponent picked rock! They lost 1 Hp!");
                }

                else if (_enemyAttack == "Paper" && _playerAttack == "Scizzor")
                {
                    enemy.Damage();
                    Console.WriteLine("Opponent picked paper! They lost 1 Hp!");
                    Console.ReadKey();
                }

                else if (_enemyAttack == "Scizzor" && _playerAttack == "Rock")
                {
                    enemy.Damage();
                    Console.WriteLine("Opponent picked scizzor! They lost 1 Hp!");
                }

                Console.ReadKey();
            }
        }
    }
}
