def proverb(*words, qualifier=None):
    rhyme = []
    if len(words) == 0:
        return rhyme
    elif len(words) == 1:
        if qualifier:
            rhyme.append(f'And all for the want of a {qualifier} {words[0]}.')
        else:
            rhyme.append(f'And all for the want of a {words[0]}.')
        return rhyme
    for index in range(len(words) - 1):
        rhyme.append(f'For want of a {words[index]} the {words[index + 1]} was lost.')
    if qualifier:
        rhyme.append(f'And all for the want of a {qualifier} {words[0]}.')
    else:
        rhyme.append(f'And all for the want of a {words[0]}.')
    return rhyme
    