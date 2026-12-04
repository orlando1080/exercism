
def flatten(iterable):
    flat = []
    for element in iterable:
        if isinstance(element, list):
            flat.extend(flatten(element))
        elif element is not None:
            flat.append(element)
    return flat