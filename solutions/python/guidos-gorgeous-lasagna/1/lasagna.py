
EXPECTED_BAKE_TIME = 40

PREPARATION_TIME = 2

def bake_time_remaining(minutes):
    '''Returns the bake time that is remaining.'''
    return EXPECTED_BAKE_TIME - minutes

def preparation_time_in_minutes(layers):
    '''Returns the preparation time 2 minute per layer.'''
    return PREPARATION_TIME * layers

def elapsed_time_in_minutes(number_of_layers, elapsed_bake_time):
    """Return elapsed cooking time.
    
    This function takes two numbers representing the number of layers and the time already spentb baking anc calculates the total elapsed minutes spent cooking the lasagna."""
    return (number_of_layers * 2) + elapsed_bake_time
    