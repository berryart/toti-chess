using System;
using System.IO;
using System.Diagnostics;
using core;


namespace App {
    class Program {
        static void Main(string[] args) {
            var text = File.ReadAllText("State.json");
            var board = Board.FromState(text);
            board.Start();

            for (var i = 0; i < 20; i++) {
                var moves = board.Moves(i % 2);
                var bestMove = board.GetBestMove(3, i % 2 == 0); 
                board.MakeMove(bestMove);
                Console.WriteLine(board);
                Console.WriteLine($"First blood: {board.FirstBlood}.");
                // Console.WriteLine(board.Core0.GetState().ToJson());
                // Console.WriteLine(board.Core1.GetState().ToJson());
            }

            Console.WriteLine(board.GetState().ToJson());

            // var stopwatch = new Stopwatch();
            // stopwatch.Start();

            // var bestMove = board.GetBestMove(4, false);
            // Console.WriteLine(board);
            // Console.WriteLine($"Best move for black: {bestMove}.");

            // stopwatch.Stop();
            // Console.WriteLine($"Elapsed Time: {stopwatch.ElapsedMilliseconds}.");
        }
    }
}
