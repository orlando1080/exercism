def score(word):
    score = 0
    one = {'a', 'e', 'i', 'o', 'u', 'l', 'n', 'r', 's', 't'}
    two = {'d', 'g'}
    three = {'b', 'c', 'm', 'p'}
    four = {'f', 'h', 'v', 'w', 'y'}
    five = {'k'}
    eight = {'j', 'x'}
    ten = {'q', 'z'}
    
    for char in word.lower():
        if char in one:
            score += 1
        elif char in two:
            score += 2
        elif char in three:
            score += 3
        elif char in four:
            score += 4
        elif char in five:
            score += 5
        elif char in eight:
            score += 8
        else:
            score += 10
    return score
        
    
        
    
