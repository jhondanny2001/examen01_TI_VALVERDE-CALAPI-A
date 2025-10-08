
using _examen01_ti_VALVERDE_CALAPIÑA.Application.Services;
using _examen01_ti_VALVERDE_CALAPIÑA.Domain.Interfaces;
using _examen01_ti_VALVERDE_CALAPIÑA.Infrastructure.Operaciones;
using System;

namespace _examen01_ti_VALVERDE_CALAPIÑA;

    public    class Program
{
    static void Main(string[] args)
    {
        //fin del proyecto
        Console.WriteLine("Ingrese número A:");
        string a = Console.ReadLine();

        Console.WriteLine("Ingrese número B:");
        string b = Console.ReadLine();

        if (!VC_ValidadorEntrada.EsValido(a) || !VC_ValidadorEntrada.EsValido(b))
        {
            Console.WriteLine("Error: los números deben tener hasta 200 dígitos y contener solo dígitos.");
            return;
        }

        var calculadora = new VC_CalculadoraService();

        VC_IOperacion suma = new VC_Suma();
        VC_IOperacion resta = new VC_Resta();

        string resultadoSuma = calculadora.Calcular(suma, a, b);
        string resultadoResta = calculadora.Calcular(resta, a, b);

        Console.WriteLine("SUMA: " + resultadoSuma);
        Console.WriteLine("RESTA: " + resultadoResta);
    }
}
