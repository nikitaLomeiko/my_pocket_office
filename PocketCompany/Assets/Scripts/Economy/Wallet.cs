using System;
using System.Collections.Generic;

namespace PocketCompany.Economy
{
    public sealed class Wallet
    {
        private static readonly Random Salt = new();

        private readonly long _mask = ((long)Salt.Next() << 32) ^ Salt.Next();
        private readonly Dictionary<CurrencyType, long> _balances = new();
        private readonly Dictionary<CurrencyType, long> _shadows = new();

        public Wallet()
        {
            SetBalance(CurrencyType.Dollars, 0);
            SetBalance(CurrencyType.GoldCoins, 0);
        }

        public event Action<CurrencyType, long> BalanceChanged;

        public event Action<CurrencyType, long> Spent;

        public long GetBalance(CurrencyType currency)
        {
            var value = _balances[currency] ^ _mask;

            if (((_shadows[currency] ^ ~_mask) != value))
            {
                value = Math.Min(value, _shadows[currency] ^ ~_mask);
                SetBalance(currency, value);
            }

            return value;
        }

        public void Add(CurrencyType currency, long amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            }

            SetBalance(currency, GetBalance(currency) + amount);
        }

        public bool CanAfford(CurrencyType currency, long amount)
        {
            return amount >= 0 && GetBalance(currency) >= amount;
        }

        public bool TrySpend(CurrencyType currency, long amount)
        {
            if (!CanAfford(currency, amount))
            {
                return false;
            }

            SetBalance(currency, GetBalance(currency) - amount);
            Spent?.Invoke(currency, amount);
            return true;
        }

        public long SpendUpTo(CurrencyType currency, long amount)
        {
            var balance = GetBalance(currency);
            var spent = Math.Min(balance, Math.Max(0, amount));

            if (spent > 0)
            {
                SetBalance(currency, balance - spent);
            }

            return spent;
        }

        public void ForceSpend(CurrencyType currency, long amount)
        {
            if (amount > 0)
            {
                SetBalance(currency, GetBalance(currency) - amount);
            }
        }

        public void Restore(long dollars, long gold)
        {
            SetBalance(CurrencyType.Dollars, dollars);
            SetBalance(CurrencyType.GoldCoins, Math.Max(0, gold));
        }

        private void SetBalance(CurrencyType currency, long value)
        {
            _balances[currency] = value ^ _mask;
            _shadows[currency] = value ^ ~_mask;
            BalanceChanged?.Invoke(currency, value);
        }
    }
}
