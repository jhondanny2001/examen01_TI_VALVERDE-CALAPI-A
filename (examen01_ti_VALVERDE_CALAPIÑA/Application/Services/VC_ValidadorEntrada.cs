using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _examen01_ti_VALVERDE_CALAPIÑA.Application.Services;
public class VC_ValidadorEntrada
{
    public static bool EsValido(string numero)
    {
        return numero.All(char.IsDigit) && numero.Length <= 200;
    }

}
