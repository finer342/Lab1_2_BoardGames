using System;
using System.Collections.Generic;
using Lab1_2_BoardGames.Core;
using Lab1_2_BoardGames.Games;
using Lab1_2_BoardGames.Factory;
using Lab1_2_BoardGames.UI;

namespace Lab1_2_BoardGames;

class Program
{
    static void Main()
    {
        var players = new List<Player>
        {
            new Player("Alice"),
            new Player("Bob")
        };

        IGameFactory factory = new GameFactory();
        var game = factory.CreateGame("Chess", players);

        var ui = new ConsoleUI();
        ui.Subscribe(game);

        game.Start();
        game.MakeMove(players[0], new ChessMove("e2-e4"));
        game.MakeMove(players[1], new ChessMove("e7-e5"));

        Console.WriteLine(game.GetBoardState());
    }
}
