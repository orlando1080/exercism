import re

def translate(text):
    pig_latin = []
    text = text.split()
    for word in text:
        vowel = re.match(r'\ba|\be|\bi|\bo|\bu|\bxr|\byt', word)
        consonent_cluster = re.match(r'\bsqu|\bthr|\bsch', word)
        consonent_cluster_2 = re.match(r'\bqu|\bth|\bch|\brh', word)
        if vowel:
             pig_latin.append(f'{word}ay')
        elif consonent_cluster:
            word = list(word)
            pig_latin.append(f'{"".join(word[3:] + word[:3])}ay')
        elif consonent_cluster_2:
            word = list(word)
            pig_latin.append(f'{"".join(word[2:] + word[:2])}ay')
        else:
            word = list(word)
            word.append(word.pop(0))
            pig_latin.append(f'{"".join(word)}ay')
    return ' '.join(pig_latin) 
