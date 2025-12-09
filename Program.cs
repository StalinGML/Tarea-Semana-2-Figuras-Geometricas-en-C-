// Alumno: Stalin Gabriel Mendieta López
// Fecha: (colocar fecha)
// Deber: Figuras Geométricas en C#
// Archivo: FigurasGeometricas.cs

using System;

// Clase Circulo: encapsula el radio y calcula área y perímetro.
public class Circulo
{
    private double radio;

    public Circulo(double radio)
    {
        this.radio = radio;
    }

    // Retorna el área del círculo: π * radio²
    public double CalcularArea()
    {
        return Math.PI * radio * radio;
    }

    // Retorna el perímetro del círculo: 2 * π * radio
    public double CalcularPerimetro()
    {
        return 2 * Math.PI * radio;
    }
}

// Clase Rectangulo: encapsula ancho y alto y calcula área y perímetro.
public class Rectangulo
{
    private double ancho;
    private double alto;

    public Rectangulo(double ancho, double alto)
    {
        this.ancho = ancho;
        this.alto = alto;
    }

    // Retorna el área del rectángulo: ancho * alto
    public double CalcularArea()
    {
        return ancho * alto;
    }

    // Retorna el perímetro del rectángulo: 2 * (ancho + alto)
    public double CalcularPerimetro()
    {
        return 2 * (ancho + alto);
    }
}

// Programa principal para probar las clases
public class Program
{
    public static void Main()
    {
        Circulo c = new Circulo(5);
        Console.WriteLine("CÍRCULO");
        Console.WriteLine("Área: " + c.CalcularArea());
        Console.WriteLine("Perímetro: " + c.CalcularPerimetro());

        Rectangulo r = new Rectangulo(4, 6);
        Console.WriteLine("\nRECTÁNGULO");
        Console.WriteLine("Área: " + r.CalcularArea());
        Console.WriteLine("Perímetro: " + r.CalcularPerimetro());

        Console.ReadLine(); // Pausa para visualizar consola
    }
}
