def equilateral(sides):
    if sides[0] <= 0 or sides[1] <= 0 or sides[2] <= 0:
        return False
    return len(set(sides)) == 1
    
def isosceles(sides):
    if sides[0] <= 0 or sides[1] <= 0 or sides[2] <= 0:
        return False
    if sides[0] + sides[1] >= sides[2] and sides[1] + sides[2] >= sides[0] and sides[0] + sides[2] >= sides[1]:
        if sides[0] == sides[1] or sides[1] == sides[2] or sides[0] == sides[2]:
    
            return len(set(sides)) >= 1
    return False


def scalene(sides):
    if sides[0] <= 0 or sides[1] <= 0 or sides[2] <= 0:
        return False
    if sides[0] + sides[1] >= sides[2] and sides[1] + sides[2] >= sides[0] and sides[0] + sides[2] >= sides[1]:
    
        return len(set(sides)) == 3
    return False
