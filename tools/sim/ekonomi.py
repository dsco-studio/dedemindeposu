"""Piril Hali ekonomi simulasyonu (30 gun, 3 oyuncu tipi). Kazanma oranlari: sim.dll (bot, dikkatsizlik) ciktisindan.
python3 ekonomi.py"""
import random
WIN = {0.3: [1.00, 1.00, 0.93, 0.89], 0.5: [1.00, 0.92, 0.62, 0.38], 0.7: [1.00, 0.59, 0.31, 0.20]}   # 20 Ara 2026: hedef 93/95/97 ile
WAVE = [0, 1, 0, 1, 2, 1, 0, 1, 2, 1, 2, 3]
TIER_REWARD = [35, 50, 70]
DECOR = [(3,100),(8,180),(15,280),(22,350),(28,420),(36,480),(45,550),(60,650),(75,720),(90,800),(110,880),(130,1000),(160,1150),(190,1300),(230,1450),(270,1600),(285,1800),(305,2100),(325,2400),(350,2700),(375,3000),(400,3400),(425,3800),(450,4300),(475,5000)]   # +avlu 21 Ara
GIFT = [50,0,60,0,70,0,150,60,0,70,0,80,0,200,70,0,80,0,90,0,250,80,0,90,0,100,0,100,0,400]
WATER_PRICE = [400, 600, 800]
def tier(n): return 0 if n <= 5 else WAVE[(n-1) % 12]
def run(sl, levels_per_day, buy_water_p, days=30, seed=1):
    r = random.Random(seed); coins = 300; lvl = 1; owned = set(); spentW = spentD = 0; tries = 0
    log = []
    for day in range(days):
        coins += GIFT[day] + 25 + min(50, 5 * (day + 1))          # hediye + gunluk hali (seri)
        played = 0
        while played < levels_per_day:
            t = tier(lvl); p = WIN[sl][t]; tries += 1; played += 1
            won = r.random() < p
            if not won and r.random() < buy_water_p and coins >= WATER_PRICE[0]:
                coins -= WATER_PRICE[0]; spentW += WATER_PRICE[0]; won = r.random() < 0.85
            if won:
                coins += TIER_REWARD[0 if t <= 1 else t - 1] + 8
                if lvl % 10 == 0: coins += 60
                if lvl % 60 == 0: coins += 600
                if lvl in (100, 240, 480): coins += {100: 500, 240: 1000, 480: 2500}[lvl]
                lvl += 1
            for i, (lv, pr) in enumerate(DECOR):
                if i not in owned and lvl - 1 >= lv and coins >= pr + 150: coins -= pr; owned.add(i); spentD += pr
        log.append((day + 1, lvl - 1, coins, len(owned)))
    return log, spentW, spentD, tries
for sl, lpd, bw in [(0.3, 15, 0.1), (0.5, 12, 0.25), (0.7, 8, 0.35)]:
    log, sw, sd, tr = run(sl, lpd, bw)
    print(f"dikkatsizlik {sl}, gunde {lpd} deneme, su alma {bw}: 30. gun bolum {log[-1][1]}, jeton {log[-1][2]}, dukkan {log[-1][3]}/25, su harcama {sw}, dukkan harcama {sd}")
    print("   gun/bolum/jeton/dukkan:", [x for x in log if x[0] in (1, 3, 7, 14, 21, 30)])
