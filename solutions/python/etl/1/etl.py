def transform(legacy_data):
    scores = {}
    for key, value in legacy_data.items():
        for score in value:
            scores[score.lower()] = key
    return scores

    
