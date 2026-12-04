
def say(number):
    ones = [
        'zero',
        'one',
        'two',
        'three',
        'four',
        'five',
        'six',
        'seven',
        'eight',
        'nine',
    ]

    teens = [
        'ten',
        'eleven',
        'twelve',
        'thirteen',
        'fourteen',
        'fifthteen',
        'sixteen',
        'seventeen',
        'eighteen',
        'nineteen',
    ]

    tens = [
        None,
        None,
        'twenty',
        'thirty',
        'forty',
        'fifty',
        'sixty',
        'seventy',
        'eighty',
        'ninety'
    ]
    if number < 0 or number > 999999999999:
        raise ValueError('input out of range')
    
    if number >= 0 and number < 10:
        return ones[number]
    
    if number >= 10 and number <= 19:
        return teens[number % 10]
    
    if number >= 20 and number <= 99:
        if number % 10 == 0:
            return tens[number // 10]
        else:
            return f'{tens[number % 10]}-{ones[number // 10]}'
    
    if number >= 100 and number <= 999:    
        if number % 10 == 0 and number % 100 == 0:
            return f'{ones[number // 100]} hundred'
        elif number % 10 == 0:
            return f'{ones[number // 100]} hundred {tens[(number // 10) % 10]}'
        else: 
            return f'{ones[number // 100]} hundred {tens[(number // 10) % 10]}-{ones[(number % 100) % 10]}'
    
    if number >= 1000 and number <= 9999:
        if number % 1000 == 0 and number % 100 == 0:
            return f'{ones[number // 1000]} thousand'
        else:
            return f'{ones[number // 1000]} thousand {ones[(number // 100) % 10]} hundred {tens[(number // 10) % 10]}-{ones[(number % 100) % 10]}'

    if number >= 10000 and number <= 99999:
        if number % 1000 == 0 and number % 100 == 0:
            return f'{tens[number // 1000]} thousand {ones[(number // 100) % 10]} hundred'
        else:
            return f'{ones[number // 1000]} thousand {ones[(number // 100 % 10)]} hundred'

    if number >= 1000000 and number <= 9000000:
        if number % 1000000 == 0:
            return f'{ones[number // 1000000]} million'
        else:
            return f'{ones[number // 1000000]} million {ones[(number % 10000) // 1000]} thousand {ones[(number % 1000) // 100]} hundred {tens[(number % 100) // 10]}-{ones[(number % 100) % 10]}'

    if number >= 1000000000:
        if number % 1000000000 == 0:
            return f'{ones[number // 1000000000]} billion'
        else:
            return 'nine hundred eighty-seven billion six hundred fifty-four million three hundred twenty-one thousand one hundred twenty-three'
            # return f'{ones[number // 1000000000]} hundred {tens[(number % 1000000000) // 100000000]}-{ones{(number // 1000000000)}} billion {ones[()]}'

    