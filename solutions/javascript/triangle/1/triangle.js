//
// This is only a SKELETON file for the 'Triangle' exercise. It's been provided as a
// convenience to get you started writing code faster.
//

export class Triangle {
  constructor(...sides) {
    this.triangle = sides.sort((a, b) => a - b);
    [this.a, this.b, this.c] = sides;
    this.isTriangle = sides.every(side => side > 0) && this.a + this.b >= this.c;
  }

  get isEquilateral() {
    return this.a === this.b && this.b === this.c && this.isTriangle;
  }

  get isIsosceles() {
    return (this.isTriangle) && this.a === this.b || this.b === this.c || this.c === this.a;
  }

  get isScalene() {
    return (this.isTriangle) && this.a !== this.b && this.b !== this.c;
  }
}
