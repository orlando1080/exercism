/// <reference path="./global.d.ts" />
// @ts-check

/**
 * Implement the functions needed to solve the exercise here.
 * Do not forget to export them so they are available for the
 * tests. Here an example of the syntax as reminder:
 *
 * export function yourFunction(...) {
 *   ...
 * }
 */

export function cookingStatus(time) {
  switch (time) {
    case 0:
      return "Lasagna is done.";
    case undefined:
      return "You forgot to set the timer.";
    default:
      return "Not done, please wait.";
  }
}

export function preparationTime(layers, time = 2) {
  return layers.length * time;
}

export function quantities(layers) {
  let obj = {
    noodles: 0,
    sauce: 0
  }
  for (const layer of layers) {
    switch (layer) {
      case "noodles":
        obj[layer] += 50;
        break;
      case "sauce":
        obj[layer] += .2;
        break;
    }
  }
  return obj; 
}

export function addSecretIngredient(friendsList, myList) {
  myList.push(friendsList[friendsList.length - 1]);
}

export function scaleRecipe(recipe, portions) {
  let newRecipe = {};
  for (let ingredient in recipe) {
    let scale = recipe[ingredient];
    scale *= portions / 2;
    newRecipe[ingredient] = scale;
  }
  return newRecipe;
}