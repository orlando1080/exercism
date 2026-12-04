import random
import string

class Robot:

    def __init__(self):
        self.seed = random.randint(0, 999999)
        self.name = f'{random.choice(string.ascii_uppercase)}{random.choice(string.ascii_uppercase)}{random.randint(100, 999)}'

    def reset(self):
        random.seed(self.seed)
        self.name = f'{random.choice(string.ascii_uppercase)}{random.choice(string.ascii_uppercase)}{random.randint(100, 999)}'

