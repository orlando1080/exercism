//
// This is only a SKELETON file for the 'Gigasecond' exercise. It's been provided as a
// convenience to get you started writing code faster.
//

const GIGASECOND = 10 ** 12;

export const gigasecond = (date) => {
  const futureDate = new Date();
  futureDate.setTime(date.getTime() + GIGASECOND);
  return futureDate;
};
