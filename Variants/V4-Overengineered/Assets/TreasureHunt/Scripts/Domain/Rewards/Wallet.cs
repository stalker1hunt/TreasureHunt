using System.Collections.Generic;

namespace TreasureHunt
{
    public class Wallet
    {
        private readonly Dictionary<string, long> _balances = new();

        public long Balance(string id) => _balances.GetValueOrDefault(id);

        public void Credit(Reward prize) => _balances[prize.Id] = checked(Balance(prize.Id) + prize.Amount);
    }
}
