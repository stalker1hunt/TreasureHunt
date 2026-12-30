namespace TreasureHunt
{
    public class BoardViewModel
    {
        public BoardSnapshot Board { get; }
        public int MaxAttempts { get; }
        public int TreasureIndex { get; } = -1;
        public string Status { get; }
        public string Hint { get; }
        public bool Finished => Board.State is RoundState.Won or RoundState.Lost;

        public BoardViewModel(BoardSnapshot board, int maxAttempts)
        {
            Board = board;
            MaxAttempts = maxAttempts;
            int closed = 0;
            for (int i = 0; i < board.Chests.Count; i++)
            {
                if (board.Chests[i] == ChestState.Treasure)
                    TreasureIndex = i;
                else if (board.Chests[i] == ChestState.Closed)
                    closed++;
            }

            switch (board.State)
            {
                case RoundState.Won:
                    // ShowWin owns the win text and animation.
                    break;
                case RoundState.Lost:
                    Status = "Out of attempts!";
                    Hint = "Try your luck in a new round.";
                    break;
                case RoundState.Opening:
                    Status = "Opening...";
                    Hint = closed > 1 ? "Tap another chest to switch for free." : string.Empty;
                    break;
                case RoundState.Ready:
                    Status = board.AttemptsLeft == maxAttempts ? "Pick a chest" : "Keep looking!";
                    Hint = "One chest holds the treasure.";
                    break;
            }
        }
    }
}
