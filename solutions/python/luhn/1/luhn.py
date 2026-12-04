class Luhn:
    def __init__(self, card_num):
        self.card_num = card_num

    def valid(self):
        card = ''.join(self.card_num.split())
        if card.isnumeric() and len(card) > 1:
            card = list(card)
            for index in range(-2, -len(card) - 1, -2):
                card[index] = int(card[index]) * 2
                if card[index] > 9:
                    card[index] = card[index] - 9
                    card[index] = str(card[index])
                else:
                    card[index] = str(card[index])
            return sum([int(num) for num in card]) % 10 == 0
        return False
