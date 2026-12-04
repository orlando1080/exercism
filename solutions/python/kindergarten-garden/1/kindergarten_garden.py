names = [
        'Alice',
        'Bob',
        'Charlie',
        'David',
        'Eve',
        'Fred',
        'Ginny',
        'Harriet',
        'Ileana',
        'Joseph',
        'Kincaid',
        'Larry'
]        


class Garden:
    def __init__(self, diagram, students=names):
        self.students = sorted(students)
        self.row1 = diagram.splitlines()[0]
        self.row2 = diagram.splitlines()[1]

    def plants(self, name):
        plant_names = {
            'V': 'Violets', 
            'R': 'Radishes',
            'C': 'Clover',
            'G': 'Grass'
        }
        student_plants = []
        for i in range(self.students.index(name), self.students.index(name) + 2):
            student_plants.append(plant_names[self.row1[i + self.students.index(name)]])
        for i in range(self.students.index(name), self.students.index(name) + 2):
            student_plants.append(plant_names[self.row2[i + self.students.index(name)]])
        return student_plants
    