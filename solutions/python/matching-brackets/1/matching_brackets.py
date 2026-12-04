def is_paired(input_string):
    opening_brackets = ["(", "{", "["]
    closing_brackets = [")", "}", "]"]

    bracket_stack = []

    for bracket in input_string:
        if bracket in opening_brackets:
            bracket_stack.append(bracket)

        elif bracket in closing_brackets:
            if len(bracket_stack) == 0:
                return False
            popped_bracket = bracket_stack.pop()
            if popped_bracket == '(' and bracket != ')':
                return False
            if popped_bracket == '{' and bracket != '}':
                return False
            if popped_bracket == '[' and bracket != ']':
                return False
                        
    if len(bracket_stack) != 0:
        return False

    return True
