def is_valid(isbn):
    isbn = isbn.replace('-', '')
    if len(isbn) == 10 and isbn[:8].isdigit():
        if isbn.endswith('X'):
            return (sum(int(isbn[10 - i]) * i for i in range(10, 1, -1)) + 10) % 11 == 0
        if isbn[-1].isdigit():
            return sum(int(isbn[10 - i]) * i for i in range(10, 0, -1)) % 11 == 0
        else:
            return False
    return False


