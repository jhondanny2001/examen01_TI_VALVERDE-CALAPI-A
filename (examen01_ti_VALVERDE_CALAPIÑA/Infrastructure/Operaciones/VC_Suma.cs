using _examen01_ti_VALVERDE_CALAPIÑA.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _examen01_ti_VALVERDE_CALAPIÑA.Infrastructure.Operaciones;
public class VC_Suma : VC_IOperacion
{
    public string Operar(string a, string b)
    {
        string resultado = "";
        int acarreo = 0;
        int i = a.Length - 1;
        int j = b.Length - 1;

        while (i >= 0 || j >= 0 || acarreo > 0)
        {
            int digA = i >= 0 ? a[i] - '0' : 0;
            int digB = j >= 0 ? b[j] - '0' : 0;

            int suma = digA + digB + acarreo;
            acarreo = suma / 10;
            resultado = (suma % 10) + resultado;

            i--;
            j--;
        }

        return resultado.TrimStart('0');
    }

}
