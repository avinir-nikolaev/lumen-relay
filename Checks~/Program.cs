using System;
using Lumen;

for (int i = 0; i < Board.Count; i++)
{
    var board = new Board(i);
    for (int j = 0; j < Board.Count; j++)
    {
        int distance = Math.Abs(i / 5 - j / 5) + Math.Abs(i % 5 - j % 5);
        Check(board.IsOn(j) == (distance <= 1), "orthogonal neighbours");
    }
    uint start = board.Lights;
    board.Press(i);
    Check(board.Solved && board.Moves == 1, "inverse");
    board.Undo();
    board.Undo();
    Check(board.Lights == start && board.Moves == 0, "undo boundary");
}
var rng = new Random(42);
var puzzle = new Board(6, 8, 17);
uint initial = puzzle.Lights;
for (int i = 0; i < 1000; i++) puzzle.Press(rng.Next(Board.Count));
while (puzzle.Moves > 0) puzzle.Undo();
Check(initial == puzzle.Lights, "long history");

Console.WriteLine("All checks passed.");

static void Check(bool condition, string scenario)
{
    if (!condition) throw new Exception(scenario);
}
