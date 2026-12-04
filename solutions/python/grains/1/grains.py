def square(number):
    if number <= 0 or number > 64:
        raise ValueError("square must be between 1 and 64")
    grains = 1
    if number == 1:
        return number
    for square in range(number - 1):
        grains *= 2
    return grains


def total():
    grains = 1
    for square in range(64):
        grains *= 2
    return grains - 1
    
