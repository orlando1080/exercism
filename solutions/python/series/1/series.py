def slices(series, length):
    if length == 0:
        raise ValueError('slice length cannot be zero')
    if length < 0:
        raise ValueError('slice length cannot be negative')
    if not series:
        raise ValueError('series cannot be empty')
    if length > len(series):
        raise ValueError('slice length cannot be greater than series length')
    
    result = []
    index = 0
    while len(series[index: index + length]) == length:
        result.append(series[index: index + length])
        index += 1
    return result
    
