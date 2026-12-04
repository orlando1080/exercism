def transform(legacy_data):
    scores = {}
    for point, letters in legacy_data.items():
        for letter in letters:
            scores[letter.lower()] = point
    return scores