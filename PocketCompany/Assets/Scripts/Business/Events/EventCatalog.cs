using System.Collections.Generic;

namespace PocketCompany.Business.Events
{
    public static class EventCatalog
    {
        public static readonly IReadOnlyList<WorkEvent> OrderEvents = new[]
        {
            new WorkEvent("Tricky bug solved", "{name} cracked the nastiest bug of the order.", true) { SpeedFactor = 1.1f, SpeedHours = 8 },
            new WorkEvent("Reusable component", "{name} found a ready component in an old project.", true) { ProgressShare = 0.1f },
            new WorkEvent("Happy client", "The client loved the demo and added a tip.", true) { RewardShare = 0.15f },
            new WorkEvent("In the zone", "{name} is in a deep flow state. Nothing can stop them now.", true) { SpeedFactor = 1.25f, SpeedHours = 4 },
            new WorkEvent("Perfect spec", "The client sent a clear and complete spec. No guessing needed.", true) { SpeedFactor = 1.15f, SpeedHours = 12 },
            new WorkEvent("Pair programming", "{name} paired with a teammate and everything clicked.", true) { SpeedFactor = 1.2f, SpeedHours = 6, Fatigue = -5 },
            new WorkEvent("Early approval", "The client approved the design on the first try.", true) { ProgressShare = 0.05f, Reputation = 1 },
            new WorkEvent("Bonus feature paid", "The client liked the work and paid for a small extra feature.", true) { RewardShare = 0.1f, ProgressShare = -0.03f },
            new WorkEvent("Requirements changed", "The client changed the requirements in the middle of work.", false) { SpeedFactor = 0.9f, SpeedHours = 12, RewardShare = 0.2f },
            new WorkEvent("Scope creep", "The client wants a few more pages. Some work starts over.", false) { ProgressShare = -0.1f, RewardShare = 0.1f },
            new WorkEvent("Merge conflict hell", "{name} spent hours untangling a huge merge conflict.", false) { SpeedFactor = 0.8f, SpeedHours = 4 },
            new WorkEvent("Laptop died", "{name}'s laptop died and took yesterday's work with it.", false) { ProgressShare = -0.05f },
            new WorkEvent("Client ghosted", "The client stopped answering questions. The team is stuck waiting.", false) { SpeedFactor = 0.7f, SpeedHours = 6 },
            new WorkEvent("Night crunch", "The deadline is close. The team stayed late.", false) { SpeedFactor = 1.1f, SpeedHours = 4, Fatigue = 10 },
            new WorkEvent("Bug in production", "{name} shipped a bug and the client noticed.", false) { SpeedFactor = 0.85f, SpeedHours = 8, Fatigue = 5, Reputation = -1 },
            new WorkEvent("Discount haggling", "The client found a cheaper offer and asks for a discount.", false) { RewardShare = -0.1f },
            new WorkEvent("Wrong branch", "{name} pushed to the wrong branch and had to roll back.", false) { ProgressShare = -0.04f, SpeedFactor = 0.9f, SpeedHours = 3 },
            new WorkEvent("Client referral", "The client told a friend about your studio.", true) { Reputation = 2 },
            new WorkEvent("Five-star review", "The client left a glowing review and a small bonus.", true) { Reputation = 1, RewardShare = 0.05f },
            new WorkEvent("Lucky answer", "{name} found the exact answer on a forum in five minutes.", true) { ProgressShare = 0.08f },
            new WorkEvent("Fresh coffee", "Someone brought great coffee. {name} works like a machine.", true) { SpeedFactor = 1.2f, SpeedHours = 4, Fatigue = -3 },
            new WorkEvent("Mentor tip", "An old friend gave {name} a clever trick for this task.", true) { SpeedFactor = 1.15f, SpeedHours = 8 },
            new WorkEvent("Internet outage", "The office internet went down. Everyone stares at the router.", false) { SpeedFactor = 0.6f, SpeedHours = 3 },
            new WorkEvent("Endless meetings", "The client called three meetings in a row.", false) { SpeedFactor = 0.85f, SpeedHours = 6, Fatigue = 4 },
            new WorkEvent("New colors please", "The client wants everything in a different color.", false) { ProgressShare = -0.03f }
        };

        public static readonly IReadOnlyList<WorkEvent> ProjectEvents = new[]
        {
            new WorkEvent("Ready-made solution", "{name} found an open-source library that does half the job.", true) { SpeedFactor = 1.25f, SpeedHours = 12 },
            new WorkEvent("Beta testers love it", "Early testers are excited and send great feedback.", true) { ProgressShare = 0.08f },
            new WorkEvent("Angel investor", "An investor liked the prototype and sent some money.", true) { Money = 400 },
            new WorkEvent("Clean architecture", "{name} refactored the core. Everything is easier now.", true) { SpeedFactor = 1.15f, SpeedHours = 24 },
            new WorkEvent("Hackathon weekend", "The team built a big chunk in one wild session.", true) { ProgressShare = 0.1f, Fatigue = 8 },
            new WorkEvent("Mockups are ready", "The designer finished all screens ahead of time.", true) { SpeedFactor = 1.2f, SpeedHours = 8 },
            new WorkEvent("Great tooling", "{name} set up automatic builds and tests.", true) { SpeedFactor = 1.1f, SpeedHours = 24 },
            new WorkEvent("Database dropped", "{name} accidentally dropped the database. Backups are old.", false) { ProgressShare = -0.1f, SpeedFactor = 0.9f, SpeedHours = 6 },
            new WorkEvent("Wrong framework", "The chosen framework does not fit. Part of the code is rewritten.", false) { SpeedFactor = 0.8f, SpeedHours = 12 },
            new WorkEvent("Spaghetti code", "{name} wrote code nobody understands, even them.", false) { SpeedFactor = 0.85f, SpeedHours = 24 },
            new WorkEvent("Burnout wave", "Long hours on the project start to hurt.", false) { Fatigue = 12 },
            new WorkEvent("Feature creep", "Everyone keeps adding 'just one more feature'.", false) { ProgressShare = -0.08f },
            new WorkEvent("Lost backups", "{name} found out the backups never worked.", false) { ProgressShare = -0.05f, SpeedFactor = 0.9f, SpeedHours = 8 },
            new WorkEvent("Failed security audit", "A quick audit found holes. They must be fixed first.", false) { SpeedFactor = 0.75f, SpeedHours = 6 },
            new WorkEvent("Server bill shock", "{name} left test servers running all week.", false) { Money = -300 },
            new WorkEvent("Viral teaser", "A short teaser of the project went viral.", true) { Reputation = 2 },
            new WorkEvent("Open-source helpers", "Volunteers sent several useful patches.", true) { ProgressShare = 0.06f },
            new WorkEvent("Startup grant", "The city gave the project a small startup grant.", true) { Money = 600 },
            new WorkEvent("Conference talk", "{name} talked about the project at a conference.", true) { Reputation = 3, Fatigue = 3 },
            new WorkEvent("Dependency broke", "A library update broke the build. {name} is fixing it.", false) { SpeedFactor = 0.8f, SpeedHours = 8 },
            new WorkEvent("Big argument", "The team argued about tabs and spaces for half a day.", false) { SpeedFactor = 0.9f, SpeedHours = 6, Fatigue = 6 }
        };
    }
}
