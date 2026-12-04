def is_armstrong_number(number):
    return int(number) == sum([int(num)**len(str(number)) for num in str(number)])
