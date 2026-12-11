namespace VentaBoletos
{
    internal class BoletoEstudiante : Boleto
    {
        public BoletoEstudiante(int numero)
            : base(numero, 200m)
        {
        }

        public override string ObtenerTipo()
        {
            return "Estudiante";
        }
    }
}