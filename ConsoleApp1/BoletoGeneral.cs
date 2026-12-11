namespace VentaBoletos
{
    internal class BoletoGeneral : Boleto
    {
        public BoletoGeneral(int numero)
            : base(numero, 400m)
        {
        }

        public override string ObtenerTipo()
        {
            return "General";
        }
    }
}