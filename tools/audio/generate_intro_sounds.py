import math
import random
import struct
import wave
from pathlib import Path

OUT = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "Audio"
RATE = 44100


def save(name, samples):
    peak = max(1e-6, max(abs(s) for s in samples))
    scale = 0.85 / peak
    with wave.open(str(OUT / f"{name}.wav"), "w") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(RATE)
        out.writeframes(b"".join(struct.pack("<h", int(max(-1, min(1, s * scale)) * 32767)) for s in samples))


def env(t, length, attack=0.005, release=None):
    release = release or length * 0.8
    if t < attack:
        return t / attack
    return max(0.0, 1 - (t - attack) / release)


def tone(freq, length, shape="square", volume=1.0, decay=None):
    out = []
    for i in range(int(RATE * length)):
        t = i / RATE
        phase = (t * freq) % 1
        if shape == "square":
            value = 1 if phase < 0.5 else -1
        elif shape == "triangle":
            value = 4 * abs(phase - 0.5) - 1
        else:
            value = math.sin(2 * math.pi * phase)
        out.append(value * volume * env(t, length, release=decay or length))
    return out


def mix(*tracks, offsets=None):
    offsets = offsets or [0] * len(tracks)
    length = max(int(o * RATE) + len(tr) for tr, o in zip(tracks, offsets))
    out = [0.0] * length
    for track, offset in zip(tracks, offsets):
        start = int(offset * RATE)
        for i, value in enumerate(track):
            out[start + i] += value
    return out


def noise(length, volume=1.0, decay=None, lowpass=0.0):
    rnd = random.Random(7)
    out, last = [], 0.0
    for i in range(int(RATE * length)):
        t = i / RATE
        value = rnd.uniform(-1, 1)
        last = last * lowpass + value * (1 - lowpass)
        out.append(last * volume * env(t, length, release=decay or length))
    return out


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    save("intro_type", tone(1400, 0.025, "square", 0.5))
    whoosh = []
    rnd = random.Random(3)
    last = 0.0
    length = 0.45
    for i in range(int(RATE * length)):
        t = i / RATE
        cut = 0.97 - 0.5 * math.sin(math.pi * t / length)
        last = last * cut + rnd.uniform(-1, 1) * (1 - cut)
        whoosh.append(last * math.sin(math.pi * t / length))
    save("intro_whoosh", whoosh)
    save("intro_tick", mix(tone(2200, 0.02, "square", 0.6), tone(1600, 0.03, "square", 0.4), offsets=[0, 0.01]))
    chime = mix(*[tone(f, 0.6, "sine", 0.5, 0.55) for f in (784, 988, 1175, 1568)], offsets=[0, 0.08, 0.16, 0.24])
    save("intro_chime", chime)
    crash = mix(noise(0.5, 1.0, 0.35, 0.3), tone(70, 0.3, "triangle", 0.9, 0.25), tone(140, 0.15, "square", 0.3, 0.12))
    coins = mix(*[tone(f, 0.18, "square", 0.25, 0.15) for f in (1760, 2093, 1568, 2349, 1976, 2637)], offsets=[0.05, 0.12, 0.2, 0.27, 0.36, 0.44])
    save("intro_smash", mix(crash, coins, offsets=[0, 0.08]))
    save("intro_coins", mix(*[tone(f, 0.16, "square", 0.25, 0.13) for f in (1568, 1976, 2349, 2093, 2637)], offsets=[0, 0.09, 0.2, 0.3, 0.42]))
    save("intro_keys", mix(*[tone(f, 0.12, "triangle", 0.4, 0.1) for f in (2600, 3100, 2800, 3300)], offsets=[0, 0.06, 0.13, 0.2]))
    print("saved intro sounds")


if __name__ == "__main__":
    main()
