def answer(question):
    if 'cubed' in question:
        raise ValueError('unknown operation')
    operators = ['plus', 'minus', 'multiplied', 'divided',]
    if not question.startswith('What'):
        raise ValueError('unknown operation')
    if not any([char.isdigit() for char in question]):
        raise ValueError('syntax error')
    question = question.replace('?', '').split()
    parsed = []
    result = 0
    for char in question:
        if char.isdigit() or '-' in char:
            parsed.append(char)
        if char in operators:
            if char == 'plus':
                parsed.append('+')
            if char == 'minus':
                parsed.append('-')
            if char == 'multiplied':
                parsed.append('*')
            if char == 'divided':
                parsed.append('/')
    if len(parsed) == 1:
        return int(parsed[0])
    if parsed[0] in '+-*/' or parsed[-1] in '+-*/':
        raise ValueError('syntax error')
    if len(parsed) % 2 == 0:
        raise ValueError('syntax error')
    if len(parsed) <= 3:
        return eval(''.join(parsed))
    else:
        for index in range(1, len(parsed) - 2):
            parsed[index: index + 2] = [''.join(parsed[index : index + 2])]
        last_piece = parsed.pop(0)
        for piece in parsed:
            result = eval(f'{last_piece}{piece}')
            last_piece = str(result)
        return result