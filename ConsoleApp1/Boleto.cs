namespace VentaBoletos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Boleto> boletos = new List<Boleto>();

            Boleto general = new BoletoGeneral(1123);
            Boleto vip = new BoletoVIP(2421);
            Boleto estudiante = new BoletoEstudiante(3123);

            boletos.Add(general);
            boletos.Add(vip);
            boletos.Add(estudiante);

            MostrarInformacionBoletos(boletos);
        }

        static void MostrarInformacionBoletos(List<Boleto> boletos)
        {
            foreach (var boleto in boletos)
            {
                boleto.MostrarInformacion();
            }
        }
    }
}