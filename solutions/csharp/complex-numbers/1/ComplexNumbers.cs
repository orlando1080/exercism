using System;
using System.Threading;

public struct ComplexNumber
{
    private readonly double _real;
    private readonly double _imaginary;

    public ComplexNumber(double real, double imaginary)
    {
        _real = real;
        _imaginary = imaginary;
    }

    public double Real() => _real;

    public double Imaginary() => _imaginary;

    public ComplexNumber Mul(ComplexNumber other) => new (_real * other.Real() - _imaginary * other.Imaginary(), _real * other.Imaginary() + _imaginary * other.Real());

    public ComplexNumber Mul(int real) => new(_real * real, _imaginary * real);

    public ComplexNumber Add(ComplexNumber other) => new(_real + other.Real(), _imaginary + other.Imaginary());

    public ComplexNumber Add(int real) => new(_real + real, _imaginary);

    public ComplexNumber Sub(ComplexNumber other) => new(_real - other.Real(), _imaginary - other.Imaginary());

    public ComplexNumber Div(ComplexNumber other)
    {
        double denominator = Math.Pow(other.Real(), 2) + Math.Pow(other.Imaginary(), 2);
        return new ComplexNumber((_real * other.Real() + _imaginary * other.Imaginary()) / denominator, (_imaginary * other.Real() - _real * other.Imaginary()) / denominator);
    }

    public ComplexNumber Div(int real)
    {
        double denominator = Math.Pow(real, 2);
        return new ComplexNumber((_real * real) / denominator, (_imaginary * real) / denominator);
    }

    public double Abs() => Math.Sqrt(Math.Pow(_real, 2) + Math.Pow(_imaginary, 2));

    public ComplexNumber Conjugate() => new(_real, -_imaginary);

    public ComplexNumber Exp()
    {
        double magnitude = Math.Exp(_real);
        return new ComplexNumber(magnitude * Math.Cos(_imaginary), magnitude * Math.Sin(_imaginary));
    }
}