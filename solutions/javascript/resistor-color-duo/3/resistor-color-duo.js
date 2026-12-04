//
// This is only a SKELETON file for the 'Resistor Color Duo' exercise. It's been provided as a
// convenience to get you started writing code faster.
//

export const decodedValue = (colors) => {
  colors = colors.slice(0, 2);
  return getValue(colors);
};

export function getValue(colors) {
  const values = colors.map((color) => String(COLORS.indexOf(color)));
  return Number(values.join(''));
}

export const COLORS = [
  'black',
  'brown',
  'red',
  'orange',
  'yellow',
  'green',
  'blue',
  'violet',
  'grey',
  'white'
];