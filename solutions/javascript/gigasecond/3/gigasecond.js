//
// This is only a SKELETON file for the 'Gigasecond' exercise. It's been provided as a
// convenience to get you started writing code faster.
//

export const gigasecond = (date) => {
  const futureDate = new Date();
  const GIGASECOND = 10 ** 12;
  futureDate.setTime(date.getTime() + GIGASECOND);
  return futureDate;
};
