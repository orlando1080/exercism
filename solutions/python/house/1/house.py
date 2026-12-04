"""
Exercism solution for "house"
"""
from typing import List
NOUNS_AND_VERBS = [
    ("house that Jack built.", "lay in"),
    ("malt", "ate"),
    ("rat", "killed"),
    ("cat", "worried"),
    ("dog", "tossed"),
    ("cow with the crumpled horn", "milked"),
    ("maiden all forlorn", "kissed"),
    ("man all tattered and torn", "married"),
    ("priest all shaven and shorn", "woke"),
    ("rooster that crowed in the morn", "kept"),
    ("farmer sowing his corn", "belonged to"),
    ("horse and the hound and the horn", ""),
]
def verse(nth: int) -> str:
    """
    Return the nth verse in the rhyme.
    """
    noun = NOUNS_AND_VERBS[nth - 1][0]
    result = [f"This is the {noun}"]
    for noun, verb in reversed(NOUNS_AND_VERBS[: nth - 1]):
        result.append(f"that {verb} the {noun}")
    return " ".join(result)
def recite(start: int, end: int) -> List[str]:
    """
    Recite the rhyme from the start verse to the end verse.
    """
    result = []
    for nth in range(start, end + 1):
        result.append(verse(nth))
    return result
