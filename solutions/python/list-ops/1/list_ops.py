def append(list1, list2):
    for item in list2:
        list1.append(item)
    return list1

def concat(lists):
    return [item for sublist in lists for item in sublist]


def filter(function, lists):
    return [number for number in lists if function(number)]
  
def length(list):
    return len(list)


def map(function, list):
    return [function(number) for number in list]


def foldl(function, list, initial):
    fold = 0
    if fold == 0 and list != []:
        fold = function(list[0], list[1])
        for number in list[2:]:
            fold = function(number, fold)
    return fold + initial

def foldr(function, list, initial):
    fold = 0
    string = ''
    if fold == 0 and list != [] and type(list[0]) is int:
        fold = function(list[0], list[1])
        for number in list[2:]:
            fold = function(number, fold)
        return fold + initial
    elif list != [] and type(list[0]) is str:
        for char in list:
            string = function(char, string)
        return f'{string[::-1]}{initial}'
    return fold + initial

def reverse(lists):
    return list(reversed(lists))
