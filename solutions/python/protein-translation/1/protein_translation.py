def proteins(strand):
    codons_and_proteins = {
        'AUG': 'Methionine',
        'UUU': 'Phenylalanine',
        'UUC': 'Phenylalanine',
        'UUA': 'Leucine',
        'UUG': 'Leucine',
        'UCU': 'Serine',
        'UCC': 'Serine',
        'UCA': 'Serine',
        'UCG': 'Serine',
        'UAU': 'Tyrosine',
        'UAC': 'Tyrosine',
        'UGU': 'Cysteine',
        'UGC': 'Cysteine',
        'UGG': 'Tryptophan'
    }
    codons = [strand[index: index + 3] for index in range(0, len(strand), 3)]
    proteins = []
    for codon in codons:
        if codon in codons_and_proteins:
            proteins.append(codons_and_proteins.get(codon))
        else:
            break
    return proteins

