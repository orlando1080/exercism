class Matrix:
    def __init__(self, matrix_string):
        self.matrix = matrix_string

    def row(self, index):
        self.matrix = self.matrix.split('\n')
        return [int(n) for n in self.matrix[index - 1].split()]
        
    def column(self, index):
        self.matrix = self.matrix.split('\n')
        numbers = [int(n) for row in self.matrix for n in row.split()]
        return [numbers[(index - 1) + i] for i in range(0, len(numbers), len(self.matrix[0].split()))]
