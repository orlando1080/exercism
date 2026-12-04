
export const COLORS: string[] = [
 "black",
  "brown",
  "red",
  "orange",
  "yellow",
  "green",
  "blue",
  "violet",
  "grey",
  "white"
];

export const colorCode = (color: string): number | string[] => {
  if (color === "Colors") {
    return COLORS;
  }
  return COLORS.indexOf(color);
}

