def steps(number):
    if number <= 0:
        raise ValueError('Only positive integers are allowed')
    next_number = number
    collatz_conjecture = []
    while next_number > 1:
        if next_number % 2 == 0:
            next_number = next_number / 2
            collatz_conjecture.append(next_number)
        else:
            next_number = next_number * 3 + 1
            collatz_conjecture.append(next_number)
    return len(collatz_conjecture)
