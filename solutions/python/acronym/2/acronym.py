def abbreviate(words):
    if not words:
        return ''
    abbreviated = words.replace('_', '-').replace('-', ' ').title().split()
    return ''.join(word[0] for word in abbreviated)
