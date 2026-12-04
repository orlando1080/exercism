import string

def encode(plain_text):
    clean_string = ''.join(letter.lower() for letter in plain_text if letter.isalnum())
    table = clean_string.maketrans(string.ascii_lowercase, string.ascii_lowercase[::-1])
    encoded_string = clean_string.translate(table)
    return ' '.join(encoded_string[i: i + 5] for i in range(0, len(encoded_string), 5))


def decode(ciphered_text):
    table = ciphered_text.maketrans(string.ascii_lowercase[::-1], string.ascii_lowercase)
    decoded_string = ciphered_text.translate(table)
    return ''.join(letter for letter in decoded_string if letter.isalnum())
