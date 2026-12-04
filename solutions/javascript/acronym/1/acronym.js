//
// This is only a SKELETON file for the 'Acronym' exercise. It's been provided as a
// convenience to get you started writing code faster.
//

export const parse = (phrase) => {
  return phrase.replace(/[-_]/g, ' ').split(/\s/g).reduce((acc, i) => i ? [...acc, i] : acc, []).map(word => word[0].toUpperCase()).join('');
};
