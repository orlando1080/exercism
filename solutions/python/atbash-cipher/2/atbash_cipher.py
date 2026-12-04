from string import ascii_lowercase as alphabet

def encode(plain_text):
    clean_string = ''.join(letter.lower() for letter in plain_text if letter.isalnum())
    table = clean_string.maketrans(alphabet, alphabet[::-1])
    encoded_string = clean_string.translate(table)
    return ' '.join(encoded_string[i: i + 5] for i in range(0, len(encoded_string), 5))


def decode(ciphered_text):
    table = ciphered_text.maketrans(alphabet[::-1], alphabet)
    decoded_string = ciphered_text.translate(table)
    return ''.join(letter for letter in decoded_string if letter.isalnum())
