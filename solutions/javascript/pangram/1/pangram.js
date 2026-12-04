//
// This is only a SKELETON file for the 'Pangram' exercise. It's been provided as a
// convenience to get you started writing code faster.
//

export const isPangram = (sentence) => {
  let newSentence = new Set(sentence.replace(/[\s_\d\.\!"]/g, "").toLowerCase());
  return newSentence.size === 26;
};
