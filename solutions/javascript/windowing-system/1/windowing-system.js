// @ts-check

/**
 * Implement the classes etc. that are needed to solve the
 * exercise in this file. Do not forget to export the entities
 * you defined so they are available for the tests.
 */

export function Size(width = 80, height = 60) {
  this.width = width;
  this.height = height;
  this.resize = (newWidth, newHeight) => {
    this.width = newWidth;
    this.height = newHeight;
  };
}

export function Position(x = 0, y = 0) {
  this.x = x;
  this.y = y;
  this.move = (newX, newY) => {
    this.x = newX;
    this.y = newY;
  };
}

export function changeWindow(window) {
  window.size = new Size(400, 300);
  window.position = new Position(100, 150);
  return window;
  }

export class ProgramWindow {
  constructor() {
    this.screenSize = {
      width: 800,
      height: 600
    };
    this.size = new Size();
    this.position = new Position();
  }

  resize(newSize) {

    if (newSize.width < 1 || newSize.height < 1) {
      this.size.resize(1, 1);
    } else {
      this.size.resize(newSize.width, newSize.height);
    }

    if (this.position.x + this.size.width > this.screenSize.width || this.position.y + this.size.height > this.screenSize.height) {
      this.size.resize(this.screenSize.width - this.position.x, this.screenSize.height - this.position.y);
    }
  }

  move(position) {
    if (position.x < 0 && position.y < 0){
      this.position.move(0, 0);
    } else {
      this.position.move(position.x, position.y);
    }

    if (position.x + this.size.width > this.screenSize.width || position.y + this.size.height > this.screenSize.height) {
      this.position.move(this.screenSize.width - this.size.width, this.screenSize.height - this.size.height);
    }
  }
}
