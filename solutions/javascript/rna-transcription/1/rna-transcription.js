//
// This is only a SKELETON file for the 'RNA Transcription' exercise. It's been provided as a
// convenience to get you started writing code faster.
//

export const toRna = (dna) => {
  let rna = '';
  for (let char of dna) {
    if (char === "G") {
      rna += "C";
    } else if (char === "C") {
      rna += "G";
    } else if (char === "T") {
      rna += "A";
    } else if (char === "A") {
      rna += "U";
    }
  }
  return rna;
};
