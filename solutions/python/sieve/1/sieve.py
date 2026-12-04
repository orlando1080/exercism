def primes(limit):
    prime = [True for _ in range(limit+1)]
    p = 2
    while p * p <= limit:
        if prime[p] == True:
            for i in range(p * p, limit+1, p):
                prime[i] = False
        p += 1
    primes = [p for p in range(2, limit+1) if prime[p]]
    return primes

