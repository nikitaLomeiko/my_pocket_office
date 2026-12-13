import math, random

def run(strategy, seconds=3600, seed=1, sigma=0.012, drift_share=0.25, fee=0.01):
    rnd = random.Random(seed)
    price = 100.0; base = 100.0
    regime = 0; left = 0
    hist = [price]
    cash = 1000.0; shares = 0.0
    for t in range(seconds):
        if left <= 0:
            regime = rnd.choice([-1, 0, 0, 1]); left = rnd.randint(15, 90)
        left -= 1
        mu = regime * drift_share * sigma - 0.003 * math.log(price / base)
        if rnd.random() < 0.002:
            mu += rnd.choice([-1, 1]) * rnd.uniform(0.1, 0.35)
        price *= math.exp(mu + sigma * rnd.gauss(0, 1) - sigma * sigma / 2)
        hist.append(price)
        action = strategy(hist, shares > 0, rnd)
        if action == 'buy' and shares == 0:
            shares = cash * (1 - fee) / price; cash = 0
        elif action == 'sell' and shares > 0:
            cash = shares * price * (1 - fee); shares = 0
    if shares: cash = shares * price * (1 - fee)
    return cash / 1000.0 - 1

def momentum(n, th):
    def s(h, holding, rnd):
        if len(h) < n + 1: return None
        r = h[-1] / h[-1 - n] - 1
        if not holding and r > th: return 'buy'
        if holding and r < -th / 2: return 'sell'
    return s

def rand(h, holding, rnd):
    return rnd.choice(['buy', 'sell', None, None, None, None, None, None, None, None])

def hold(h, holding, rnd):
    return 'buy'

for name, st in [('random', rand), ('hold', hold), ('mom10', momentum(10, 0.03)), ('mom20', momentum(20, 0.05)), ('mom5', momentum(5, 0.02))]:
    res = [run(st, seed=s) for s in range(40)]
    avg = sum(res) / len(res)
    print(f"{name:8} per hour avg {avg*100:6.1f}%  min {min(res)*100:6.1f}% max {max(res)*100:6.1f}%")
