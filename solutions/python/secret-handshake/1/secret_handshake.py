def commands(binary_str):
    handshake = []
    if binary_str[-1] is '1':
        handshake.append('wink')
    if binary_str[-2] is '1':
        handshake.append('double blink')
    if binary_str[-3] is '1':
        handshake.append('close your eyes')
    if binary_str[-4] is '1':
        handshake.append('jump')
    if binary_str[-5] is '1':
        handshake.reverse()
    return handshake