import re

def translate(text):
    pig_latin = ''
    vowel = re.match(r'\ba|\be|\bi|\bo|\bu|\bxr|\byt', text)
    consonent_cluster = re.match(r'\bsqu|\bthr|\bsch', text)
    consonent_cluster_2 = re.match(r'\bqu|\bth|\bch|\brh', text)
    if len(text.split()) > 1:
        text = text.split()
        for word in text:
            vowel = re.match(r'\ba|\be|\bi|\bo|\bu|\bxr|\byt', word)
            consonent_cluster = re.match(r'\bsqu|\bthr|\bsch', word)
            consonent_cluster_2 = re.match(r'\bqu|\bth|\bch|\brh', word)
            if vowel:
                pig_latin += f'{word}ay '
            elif consonent_cluster:
                word = list(word)
                pig_latin += f'{"".join(word[3:] + word[:3])}ay '
            elif consonent_cluster_2:
                word = list(word)
                pig_latin += f'{"".join(word[2:] + word[:2])}ay '
            else:
                word = list(word)
                word.append(word.pop(0))
                pig_latin += f'{"".join(word)}ay '
        return pig_latin.rstrip()   
    if vowel:
        pig_latin += f'{text}ay '
    elif consonent_cluster:
        text = list(text)
        pig_latin += f'{"".join(text[3:] + text[:3])}ay'
    elif consonent_cluster_2:
        text = list(text)
        pig_latin += f'{"".join(text[2:] + text[:2])}ay'
    else:
        text = list(text)
        text.append(text.pop(0))
        pig_latin += f'{"".join(text)}ay'
    return pig_latin.rstrip()
