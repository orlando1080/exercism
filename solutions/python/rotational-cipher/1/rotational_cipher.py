def rotate(text, key):
    cipher = ''
    for char in text:
        if char.isspace() or char.isnumeric() or not char.isalpha():
            cipher += char
            continue
        if char.isupper():
            cipher += chr((ord(char) + key - 65) % 26 + 65)
        else:
            cipher += chr((ord(char) + key - 97) % 26 + 97)
    return cipher

 