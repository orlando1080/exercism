// @ts-check

/**
 * Determine how many cards of a certain type there are in the deck
 *
 * @param {number[]} stack
 * @param {number} card
 *
 * @returns {number} number of cards of a single type there are in the deck
 */
export function cardTypeCheck(stack, card) {
    let cardCount = 0;
    stack.forEach(type => {
      if (type === card) {
        cardCount++;
    }
  })
  return cardCount;    
}

/**
 * Determine how many cards are odd or even
 *
 * @param {number[]} stack
 * @param {boolean} type the type of value to check for - odd or even
 * @returns {number} number of cards that are either odd or even (depending on `type`)
 */
export function determineOddEvenCards(stack, type) {
  let even = 0,
    odd = 0;
  for (let card of stack) {
    if (card % 2) {
      odd++
    } else {
      even++
    }
  }
  return type ? even : odd;
}
