using System;

namespace PocketCompany.Business
{
    public enum OfficeStat
    {
        Workplaces,
        WorkSpeed,
        Comfort,
        Energy,
        Mood,
        Rest,
        Teamwork,
        Learning,
        Reputation
    }

    public readonly struct StatBonus
    {
        public StatBonus(OfficeStat stat, int value)
        {
            Stat = stat;
            Value = value;
        }

        public OfficeStat Stat { get; }

        public int Value { get; }

        public string Text => Stat switch
        {
            OfficeStat.Workplaces => $"+{Value} workplace{(Value == 1 ? string.Empty : "s")}",
            OfficeStat.WorkSpeed => $"+{Value}% work speed",
            OfficeStat.Comfort => $"+{Value}% comfort",
            OfficeStat.Energy => $"+{Value}% energy",
            OfficeStat.Mood => $"+{Value}% mood",
            OfficeStat.Rest => $"+{Value}% rest",
            OfficeStat.Teamwork => $"+{Value}% teamwork",
            OfficeStat.Learning => $"+{Value}% skill growth",
            OfficeStat.Reputation => $"+{Value}% reputation gain",
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}
