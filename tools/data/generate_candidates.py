import random
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "tools" / "art"))

import generate_avatars as avatars  # noqa: E402

POOL = ROOT / "PocketCompany" / "Assets" / "Scripts" / "Business" / "CandidatePool.cs"
OUTPUT = ROOT / "PocketCompany" / "Assets" / "Scripts" / "Business" / "GeneratedCandidates.cs"
FIRST_AVATAR = 50
SEED = 4242

FEMALE = ["Anna", "Bella", "Camila", "Diana", "Elena", "Fiona", "Gabriela", "Hannah", "Isla", "Julia", "Kate", "Laura",
          "Lucy", "Mira", "Nora", "Paula", "Rosa", "Sofia", "Tara", "Vera", "Wendy", "Yara", "Alice", "Bianca", "Daria",
          "Eva", "Freya", "Iris", "Jade", "Leah", "Mila", "Nina", "Olga", "Pia", "Rita", "Selena", "Tina", "Ursula",
          "Violet", "Zara", "Ada", "Elsa", "Hazel", "Ines", "Luna", "Maya", "Naomi", "Ruth", "Stella", "Tess"]
MALE = ["Aaron", "Ben", "Carlos", "David", "Ethan", "Felix", "George", "Henry", "Ivan", "Jack", "Kevin", "Luke",
        "Mason", "Nathan", "Oscar", "Paul", "Quentin", "Ralph", "Simon", "Theo", "Umar", "Victor", "Will", "Xavier",
        "Yusuf", "Zack", "Adam", "Bruno", "Caleb", "Dmitri", "Elias", "Frank", "Gavin", "Hector", "Igor", "Jonas",
        "Kai", "Leon", "Mateo", "Nikolai", "Omar", "Pedro", "Rafael", "Sergio", "Tobias", "Vincent", "Wes", "Arjun",
        "Diego", "Hiro"]
LAST = ["Anderson", "Baker", "Castro", "Dubois", "Edwards", "Fernandez", "Gomez", "Hughes", "Ivanova", "Jensen",
        "Kowalski", "Lambert", "Moreau", "Nakamura", "Olsen", "Patel", "Quinn", "Romero", "Schmidt", "Tanaka",
        "Ueda", "Vargas", "Weber", "Young", "Zimmer", "Abbott", "Barnes", "Chen", "Dalton", "Ellis", "Ford",
        "Garcia", "Holm", "Ito", "Jovanovic", "Klein", "Lopez", "Meyer", "Novak", "Ortiz", "Price", "Ramos",
        "Sato", "Torres", "Ward", "Yilmaz", "Zhou", "Bauer", "Costa", "Diaz", "Engel", "Fox", "Grey", "Haas",
        "Kaur", "Lind", "Marsh", "Nguyen", "Pham", "Reed"]

ROLES = {
    "Frontend": ("Frontend Intern", "Frontend Developer", "Frontend Developer", "Senior Frontend Developer", "Frontend Lead"),
    "Backend": ("Backend Intern", "Backend Developer", "Backend Developer", "Senior Backend Developer", "Backend Lead"),
    "Designer": ("Design Intern", "UI Designer", "Product Designer", "Senior Designer", "Design Lead"),
    "Qa": ("QA Intern", "QA Engineer", "QA Engineer", "Senior QA Engineer", "QA Lead"),
    "DevOps": ("DevOps Intern", "DevOps Engineer", "DevOps Engineer", "Senior DevOps Engineer", "DevOps Lead"),
    "GameDev": ("Game Dev Intern", "Game Developer", "Game Developer", "Senior Game Developer", "Game Dev Lead"),
    "Seo": ("SEO Intern", "SEO Specialist", "SEO Specialist", "Senior SEO Specialist", "Head of SEO"),
    "Manager": ("Project Intern", "Project Manager", "Project Manager", "Senior Product Manager", "Head of Product"),
}
LEVELS = ["Intern", "Junior", "Middle", "Senior", "Lead"]
LEVEL_WEIGHTS = [15, 30, 30, 18, 7]
AGES = {"Intern": (18, 21), "Junior": (21, 27), "Middle": (25, 34), "Senior": (30, 46), "Lead": (38, 58)}
EXPERIENCE = {"Intern": (0, 0), "Junior": (1, 3), "Middle": (4, 8), "Senior": (9, 18), "Lead": (15, 30)}
TRAITS = ["Calm", "Ambitious", "Perfectionist", "Friendly", "Lazy", "Grumpy"]

SKILLS = {
    "Frontend": ["Builds smooth, responsive interfaces that work on every phone.",
                 "Turns design mockups into pixel-perfect pages.",
                 "Loves animations and makes every button feel alive.",
                 "Knows how to make heavy pages load in a blink.",
                 "Writes clean components that the whole team can reuse."],
    "Backend": ["Designs APIs that are simple to use and hard to break.",
                "Keeps databases fast even when traffic explodes.",
                "Writes reliable services with tests for every edge case.",
                "Untangles legacy code without breaking anything.",
                "Loves queues, caches and anything that makes systems faster."],
    "Designer": ["Draws friendly interfaces that users understand at first glance.",
                 "Creates bright illustrations and icons for any product.",
                 "Builds tidy design systems with clear rules.",
                 "Talks to users and turns their pain into better screens.",
                 "Has a great eye for color and typography."],
    "Qa": ["Finds bugs in places nobody thinks to look.",
           "Writes automated tests that run every night.",
           "Keeps a clear checklist for every release.",
           "Reproduces even the strangest bugs step by step.",
           "Tests apps on every device in the office."],
    "DevOps": ["Automates builds and deploys so releases take minutes.",
               "Keeps servers healthy and dashboards green.",
               "Knows containers and cloud services inside out.",
               "Sets up monitoring that wakes nobody up for nothing.",
               "Cuts hosting bills without slowing anything down."],
    "GameDev": ["Prototypes fun game mechanics in a single evening.",
                "Builds levels that players want to replay.",
                "Makes characters move and feel great to control.",
                "Optimizes games to run smoothly on old phones.",
                "Has shipped small games at many game jams."],
    "Seo": ["Brings websites to the first page of search results.",
            "Finds keywords that competitors miss.",
            "Turns analytics into simple, useful reports.",
            "Fixes slow pages and broken links before they hurt rankings.",
            "Writes content plans that bring steady traffic."],
    "Manager": ["Keeps tasks clear and deadlines realistic.",
                "Talks to clients calmly even when things go wrong.",
                "Plans sprints that the team can actually finish.",
                "Makes meetings short and useful.",
                "Knows what users need before they ask."],
}
CHARACTER = {
    "Calm": ["Never panics, even on release day.", "Speaks quietly and solves problems the same way.",
             "Keeps the whole team calm under pressure."],
    "Ambitious": ["Wants to grow fast and take on bigger tasks.", "Dreams of leading a team one day.",
                  "Always asks for the hardest task on the board."],
    "Perfectionist": ["Polishes every detail, sometimes a bit too long.", "Hates sloppy work and messy notes.",
                      "Checks everything twice before calling it done."],
    "Friendly": ["Gets along with everyone in the office.", "Brings snacks and good mood to every meeting.",
                 "Happy to help teammates with anything."],
    "Lazy": ["Does the job, but never a minute more.", "Works best right before a deadline.",
             "Brilliant when interested, slow when bored."],
    "Grumpy": ["Great work, short temper.", "Hates meetings and long emails.",
               "Complains a lot but always delivers."],
}


def existing_names():
    return set(re.findall(r'name: "([^"]+)"', POOL.read_text()))


def csharp(text):
    return '"' + text.replace('"', '\\"') + '"'


def build():
    rnd = random.Random(SEED)
    used = existing_names()
    specialties = list(ROLES)
    entries = []
    for index, character in enumerate(avatars.chars[FIRST_AVATAR:avatars.AVATAR_COUNT], start=FIRST_AVATAR):
        first_names = FEMALE if character["girl"] else MALE
        while True:
            name = f"{rnd.choice(first_names)} {rnd.choice(LAST)}"
            if name not in used:
                used.add(name)
                break
        specialty = specialties[index % len(specialties)]
        level = rnd.choices(LEVELS, LEVEL_WEIGHTS)[0]
        level_index = LEVELS.index(level)
        age = rnd.randint(*AGES[level])
        low, high = EXPERIENCE[level]
        experience = min(rnd.randint(low, high), max(0, age - 18))
        trait = rnd.choice(TRAITS)
        skills = rnd.sample(SKILLS[specialty], 2)
        bio = f"{skills[0]} {skills[1]} {rnd.choice(CHARACTER[trait])}"
        fatigue = rnd.randint(5, 45)
        entries.append(dict(name=name, role=ROLES[specialty][level_index], specialty=specialty, level=level,
                            avatar=avatars.file_stem(index, character), age=age, experience=experience, trait=trait,
                            bio=bio, fatigue=fatigue))
    return entries


def write(entries):
    lines = [
        "using System.Collections.Generic;",
        "",
        "namespace PocketCompany.Business",
        "{",
        "    public static class GeneratedCandidates",
        "    {",
        "        public static IEnumerable<EmployeeProfile> All()",
        "        {",
    ]
    blocks = []
    for e in entries:
        blocks.append("\n".join([
            "            yield return new EmployeeProfile(",
            f"                name: {csharp(e['name'])},",
            f"                role: {csharp(e['role'])},",
            f"                specialty: Specialty.{e['specialty']},",
            f"                level: EmployeeLevel.{e['level']},",
            f"                avatarName: {csharp(e['avatar'])},",
            f"                age: {e['age']},",
            f"                experienceYears: {e['experience']},",
            f"                trait: CharacterTrait.{e['trait']},",
            f"                bio: {csharp(e['bio'])},",
            f"                fatigue: {e['fatigue']});",
        ]))
    lines.append("\n\n".join(blocks))
    lines += ["        }", "    }", "}", ""]
    OUTPUT.write_text("\n".join(lines))


if __name__ == "__main__":
    candidates = build()
    write(candidates)
    print(f"generated {len(candidates)} candidates -> {OUTPUT}")
