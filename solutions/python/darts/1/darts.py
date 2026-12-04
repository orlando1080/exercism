def score(x, y):
    if abs(x) + abs(y) >= 0 and abs(x) + abs(y) <= 1.5:
        return 10
    if (abs(x) + abs(y)) <= 7 and abs(x) + abs(y) >= 1.6:
        return 5
    if abs(x) + abs(y) <= 14 and abs(x) + abs(y) >= 7.1:
        return 1
    return 0