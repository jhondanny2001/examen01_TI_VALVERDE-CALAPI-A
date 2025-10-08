using _examen01_ti_VALVERDE_CALAPIÑA.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _examen01_ti_VALVERDE_CALAPIÑA.Infrastructure.Operaciones;
public class VC_Resta : VC_IOperacion
{
    public string Operar(string a, string b)
    {
        if (a == b) return "0";

        string resultado = "";
        int i = a.Length - 1;
        int j = b.Length - 1;
        int prestamo = 0;

        while (i >= 0)
        {
            int digA = a[i] - '0' - prestamo;
            int digB = j >= 0 ? b[j] - '0' : 0;

            if (digA < digB)
            {
                digA += 10;
                prestamo = 1;
            }
            else
            {
                prestamo = 0;
            }

            int resta = digA - digB;
            resultado = resta + resultado;

            i--;
            j--;
        }

        return resultado.TrimStart('0');
    }

}
