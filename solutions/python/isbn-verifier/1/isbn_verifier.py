def is_valid(isbn):
    isbn = isbn.replace('-', '')
    if len(isbn) == 10 and isbn[:8].isdigit():
        if isbn.endswith('X'):
            return (int(isbn[0]) * 10 + int(isbn[1]) * 9 + int(isbn[2]) * 8 + int(isbn[3]) * 7 + int(isbn[4]) * 6 + int(isbn[5]) * 5 + int(isbn[6]) * 4 + int(isbn[7]) * 3 + int(isbn[8]) * 2 + 10 * 1) % 11 == 0
        if isbn[-1].isdigit():
            return (int(isbn[0]) * 10 + int(isbn[1]) * 9 + int(isbn[2]) * 8 + int(isbn[3]) * 7 + int(isbn[4]) * 6 + int(isbn[5]) * 5 + int(isbn[6]) * 4 + int(isbn[7]) * 3 + int(isbn[8]) * 2 + int(isbn[9]) * 1) % 11 == 0
        else:
            return False
    return False


