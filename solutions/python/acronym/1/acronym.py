def abbreviate(words):
    words = words.replace('-', ' ').replace('_', ' ').title().split()
    return ''.join(words[0][0] for words in words)
