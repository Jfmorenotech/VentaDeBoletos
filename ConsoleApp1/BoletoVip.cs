using System;
using System.Collections.Generic;
using System.Text;

namespace VentaBoletos
{
    internal class BoletoVIP : Boleto
    {
        public BoletoVIP(int numero)
            : base(numero, 600m)
        {
        }

        public override string ObtenerTipo()
        {
            return "VIP";
        }
    }
}