
def recite(start_verse, end_verse):
    full_verse = [
        ('first', 'a Partridge in a Pear Tree.'),
        ('second', 'two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('third', 'three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('fourth', 'four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('fifth', 'five Gold Rings, four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('sixth', 'six Geese-a-Laying, five Gold Rings, four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('seventh', 'seven Swans-a-Swimming, six Geese-a-Laying, five Gold Rings, four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('eighth', 'eight Maids-a-Milking, seven Swans-a-Swimming, six Geese-a-Laying, five Gold Rings, four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('ninth', 'nine Ladies Dancing, eight Maids-a-Milking, seven Swans-a-Swimming, six Geese-a-Laying, five Gold Rings, four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('tenth', 'ten Lords-a-Leaping, nine Ladies Dancing, eight Maids-a-Milking, seven Swans-a-Swimming, six Geese-a-Laying, five Gold Rings, four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('eleventh', 'eleven Pipers Piping, ten Lords-a-Leaping, nine Ladies Dancing, eight Maids-a-Milking, seven Swans-a-Swimming, six Geese-a-Laying, five Gold Rings, four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.'),
        ('twelfth', 'twelve Drummers Drumming, eleven Pipers Piping, ten Lords-a-Leaping, nine Ladies Dancing, eight Maids-a-Milking, seven Swans-a-Swimming, six Geese-a-Laying, five Gold Rings, four Calling Birds, three French Hens, two Turtle Doves, and a Partridge in a Pear Tree.')
    ]
    return ["".join(f'On the {full_verse[index][0]} day of Christmas my true love gave to me: {full_verse[index][1]}') for index in range(start_verse - 1, end_verse)]
