export function decodedValue(colours: Array<string>): number {
  let value: string = '';
  for (let i = 0; i < 2; i++) {
    value += Colours[colours[i] as keyof typeof Colours].toString();
  }
  return Number(value);
}

enum Colours {
  black,
  brown,
  red,
  orange,
  yellow,
  green,
  blue,
  violet,
  grey,
  white
}
