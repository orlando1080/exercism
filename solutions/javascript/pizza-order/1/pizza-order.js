/// <reference path="./global.d.ts" />
//
// @ts-check

/**
 * Determine the prize of the pizza given the pizza and optional extras
 *
 * @param {Pizza} pizza name of the pizza to be made
 * @param {Extra[]} extras list of extras
 *
 * @returns {number} the price of the pizza
 */
export function pizzaPrice(pizza, ...extras) {
  const pizzas = {
    Margherita: 7,
      Caprese: 9,
      Formaggio: 10
  }

  const toppings = {
    ExtraSauce: 1,
    ExtraToppings: 2
  }
  let totalCost = pizzas[pizza];
  for (let topping of extras) {
    totalCost += toppings[topping];
  }
  return totalCost;
}

/**
 * Calculate the prize of the total order, given individual orders
 *
 * @param {PizzaOrder[]} pizzaOrders a list of pizza orders
 * @returns {number} the price of the total order
 */
export const orderPrice = (pizzaOrders) => pizzaOrders.reduce((acc, pizzaOrder) => 
  acc + pizzaPrice(pizzaOrder.pizza, ...pizzaOrder.extras), 0);

