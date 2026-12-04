class Matrix:
    def __init__(self, matrix_string):
        self.matrix = [[int(n) for n in row.split()] for row in matrix_string.splitlines()]

    def row(self, index):
        return self.matrix[index - 1]
        
    def column(self, index):
        return [self.matrix[i][index - 1] for i in range(0, len(self.matrix))]
