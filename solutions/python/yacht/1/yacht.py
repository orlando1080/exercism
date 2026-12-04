# Score categories.
# Change the values as you see fit.
YACHT = 'yacht'
ONES = 'ones'
TWOS = 'twos'
THREES = 'threes'
FOURS = 'fours'
FIVES = 'fives'
SIXES = 'sixes'
FULL_HOUSE = 'full house'
FOUR_OF_A_KIND = 'four of a kind'
LITTLE_STRAIGHT = list(range(1, 6))
BIG_STRAIGHT = list(range(2, 7))
CHOICE = 'choice'

def score(dice, category):
    if category == 'sixes':
        return 6 * dice.count(6)
    if category == 'fives':
        return 5 * dice.count(5)
    if category == 'fours':
        return 4 * dice.count(4)
    if category == 'threes':
        return 3 * dice.count(3)
    if category == 'twos':
        return 2 * dice.count(2)
    if category == 'ones':
        return 1 * dice.count(1)
    if sorted(dice) == category:
        return 30
    if sorted(dice) == category:
        return 30
    if category == 'yacht':
        if len(set(dice)) == 1:
            return 50
    if category == 'four of a kind':
        for number in dice:
            if dice.count(number) >= 4:
                return 4 * number
    if category == 'full house':
        dice.sort()
        if dice.count(dice[0]) == 3 or dice.count(dice[0]) == 2:
            if dice.count(dice[-1]) == 3 or dice.count(dice[-1]) == 2:
                return sum(dice)
    if category == 'choice':
        return sum(dice)
                
    return 0
        