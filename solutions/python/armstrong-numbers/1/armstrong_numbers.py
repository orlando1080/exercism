def is_armstrong_number(number):
    num = 0
    for integer in str(number):
        num += int(integer)**len(str(number))
    return num == number
