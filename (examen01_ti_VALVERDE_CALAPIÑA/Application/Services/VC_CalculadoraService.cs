using _examen01_ti_VALVERDE_CALAPIÑA.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _examen01_ti_VALVERDE_CALAPIÑA.Application.Services;
public class VC_CalculadoraService
{
    public string Calcular(VC_IOperacion operacion, string a, string b)
    {
        return operacion.Operar(a, b);
    }


}
