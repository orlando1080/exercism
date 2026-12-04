def classify(number):
    """ A perfect number equals the sum of its positive divisors.

    :param number: int a positive integer
    :return: str the classification of the input integer
    """
    perfect = 0
    if number <= 0:
        raise ValueError('Classification is only possible for positive integers.')
    for integer in range(1, number):
        if number % integer == 0:
            perfect += integer
    if number == perfect:
        return 'perfect'  
    if perfect > number:
        return 'abundant'
    return 'deficient'