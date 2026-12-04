def sum_of_multiples(limit, multiples):
    return sum(set([number * multiple for number in range(limit) for multiple in multiples if number * multiple < limit]))
