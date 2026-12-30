using System;
using System.Collections.Generic;

namespace TreasureHunt
{
    public class BoardSnapshot
    {
        public int AttemptsLeft { get; }
        public RoundState State { get; }
        public IReadOnlyList<ChestState> Chests { get; }
        public int? OpeningIndex { get; }
        public Reward? Payout { get; }
        public long Balance { get; }

        internal BoardSnapshot(GameRound round, Wallet wallet)
        {
            AttemptsLeft = round.AttemptsLeft;
            State = round.State;
            OpeningIndex = round.OpeningIndex;
            var chests = new ChestState[round.ChestCount];
            for (int i = 0; i < chests.Length; i++)
                chests[i] = round.GetChest(i);
            Chests = Array.AsReadOnly(chests);

            if (round.State == RoundState.Won)
            {
                Payout = round.Reward;
                Balance = wallet.Balance(round.Reward.Id);
            }
        }
    }
}
