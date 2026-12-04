def steps(number):
    if number <= 0:
        raise ValueError('Only positive integers are allowed')
    next_number = number
    count = 0
    while next_number > 1:
        if next_number % 2 == 0:
            next_number = next_number / 2
            count += 1
        else:
            next_number = next_number * 3 + 1
            count += 1
    return count
