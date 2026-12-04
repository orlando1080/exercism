def label(colours):
    colour_values = {
        'black': '0',
        'brown': '1',
        'red': '2',
        'orange': '3',
        'yellow': '4',
        'green': '5',
        'blue': '6',
        'violet': '7',
        'grey': '8',
        'white': '9'
    }
    
    ohms = []
    for colour in colours[:2]:
        ohms.append(colour_values[colour])
    value = len(f'{"".join(ohms)}{"0" * int(colour_values[colours[2]])}')
    if ohms[0] == '0':
        return f'{ohms[1]} ohms'
    if 3 == value:
        return f'{"".join(ohms[:2])}0 ohms'
    if 4 == value:
        return f'{"".join(ohms[0])} kiloohms'
    if 5 == value:
        return f'{"".join(ohms[:2])} kiloohms'
    if 6 == value:
        return f'{"".join(ohms[:2])}0 kiloohms'
    if 8 == value:
        return f'{"".join(ohms[:2])} megaohms'
    if 11 == value:
        return f'{"".join(ohms[:2])} gigaohms'
        
    return f'{"".join(ohms)} ohms'
        
        
