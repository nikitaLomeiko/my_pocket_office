import math
import random
import struct
import wave
from pathlib import Path

OUT = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "Audio"
RATE = 22050
LENGTH = 32.0
CHORDS = [
    (220.00, 261.63, 329.63),
    (174.61, 220.00, 261.63),
    (196.00, 246.94, 293.66),
    (164.81, 207.65, 246.94),
]


def pad(t):
    chord_length = LENGTH / len(CHORDS)
    index = int(t // chord_length) % len(CHORDS)
    local = t - index * chord_length
    fade = min(1.0, local / 2.5, (chord_length - local) / 2.5 + 0.35)
    value = 0.0
    for n, freq in enumerate(CHORDS[index]):
        wobble = 1 + 0.002 * math.sin(2 * math.pi * 0.25 * t + n)
        value += math.sin(2 * math.pi * freq * wobble * t) * (0.5 if n else 0.7)
        value += 0.15 * math.sin(2 * math.pi * freq * 2 * t)
    return value * fade * 0.22


def main():
    random.seed(7)
    count = int(RATE * LENGTH)
    samples = [0.0] * count
    for i in range(count):
        t = i / RATE
        samples[i] = pad(t) + 0.02 * math.sin(2 * math.pi * 55 * t)

    t = 0.6
    while t < LENGTH - 1.0:
        freq = random.uniform(4200, 4800)
        for chirp in range(random.randint(2, 4)):
            start = t + chirp * 0.11
            for j in range(int(RATE * 0.07)):
                k = int(start * RATE) + j
                local = j / RATE
                shape = math.sin(math.pi * local / 0.07)
                trill = 0.5 + 0.5 * math.sin(2 * math.pi * 45 * local)
                samples[k] += 0.05 * shape * trill * math.sin(2 * math.pi * freq * local)
        t += random.uniform(1.2, 3.0)

    blend = int(RATE * 1.5)
    for j in range(blend):
        w = j / blend
        samples[j] = samples[j] * w + samples[count - blend + j] * (1 - w)
    samples = samples[: count - blend]

    peak = max(abs(s) for s in samples)
    with wave.open(str(OUT / "music_night.wav"), "w") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(RATE)
        out.writeframes(b"".join(struct.pack("<h", int(s / peak * 0.8 * 32767)) for s in samples))
    print("saved", OUT / "music_night.wav")


if __name__ == "__main__":
    main()
