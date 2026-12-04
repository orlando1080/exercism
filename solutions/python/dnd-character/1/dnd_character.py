from random import randint

class Character:
    def __init__(self):
        self.strength = sum(sorted([randint(1, 7) for n in range(4)][:-1]))
        self.dexterity = sum(sorted([randint(1, 7) for n in range(4)][:-1]))
        self.constitution = sum(sorted([randint(1, 7) for n in range(4)][:-1]))
        self.intelligence = sum(sorted([randint(1, 7) for n in range(4)][:-1]))
        self.wisdom = sum(sorted([randint(1, 7) for n in range(4)][:-1]))
        self.charisma = sum(sorted([randint(1, 7) for n in range(4)][:-1]))
        self.hitpoints = 10 + modifier(self.constitution)

    def ability(self):
        return self.hitpoints

def modifier(n):
    return (n - 10) // 2