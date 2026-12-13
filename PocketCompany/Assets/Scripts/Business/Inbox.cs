using System.Collections.Generic;

namespace PocketCompany.Business
{
    public enum InboxKind
    {
        Info,
        Good,
        Bad,
        Bill
    }

    public sealed class InboxMessage
    {
        public InboxMessage(int day, int hour, string text, InboxKind kind)
        {
            Day = day;
            Hour = hour;
            Text = text;
            Kind = kind;
        }

        public int Day { get; }

        public int Hour { get; }

        public string Text { get; }

        public InboxKind Kind { get; }
    }

    public sealed class UtilityBill
    {
        public UtilityBill(int day, long amount)
        {
            Day = day;
            Amount = amount;
        }

        public int Day { get; }

        public long Amount { get; }

        public bool IsPaid { get; private set; }

        public void MarkPaid()
        {
            IsPaid = true;
        }
    }

    public sealed class Inbox
    {
        private const int MaxMessages = 100;

        private readonly List<InboxMessage> _messages = new();

        public IReadOnlyList<InboxMessage> Messages => _messages;

        public void Clear()
        {
            _messages.Clear();
        }

        public void Add(InboxMessage message)
        {
            _messages.Insert(0, message);

            if (_messages.Count > MaxMessages)
            {
                _messages.RemoveAt(_messages.Count - 1);
            }
        }
    }
}
