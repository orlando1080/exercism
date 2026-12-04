def transpose(lines):
    # Handle empty input
    if not lines:
        return ''

    # Split the input string into rows and get the maximum width of the row
    rows = lines.split('\n')
    width = max([len(line) for line in rows])

    # Create a list of lists to hold the transposed rows
    result = [[] for line in range(width)]

    # Iterate over the rows of the input string
    for r in range(len(rows)):
        line = rows[r]

        # Iterate over the characters in the row
        for c in range(len(line)):
            row = result[c]

            # If the current row in the result list is shorter than the current row in the input,
            # pad it with spaces until it matches the current row in the input
            if len(row) < r:
                while len(row) < r:
                    row.append(' ')

            # Add the current character to the appropriate row in the result list
            row.append(line[c])

    # Convert the list of lists back into a string, joining each row with '\n' and each character within
    # a row with an empty string
    return '\n'.join([''.join(row) for row in result])
