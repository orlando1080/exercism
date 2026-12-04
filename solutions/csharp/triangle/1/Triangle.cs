using System;
using System.Collections.Generic;
using System.Linq;

public static class Triangle
{
    public static bool IsScalene(double side1, double side2, double side3) => IsTriangular(side1, side2, side3) && side1 != side2 && side2 != side3 && side3 != side1;

    public static bool IsIsosceles(double side1, double side2, double side3) => IsTriangular(side1, side2, side3) && (side1 == side2 || side2 == side3 || side3 == side1);

    public static bool IsEquilateral(double side1, double side2, double side3) => IsTriangular(side1, side2, side3) && side1 == side2 && side2 == side3;

    private static bool IsTriangular(double side1, double side2, double side3) => (side1 + side2 >= side3 && side2 + side3 >= side1 && side1 + side3 >= side2) && new List<double>() {side1, side2, side3}.All(side => side > 0);
}