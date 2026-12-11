namespace VentaBoletos
{
    internal abstract class Boleto
    {
        public int Numero { get; private set; }

        public decimal Precio { get; private set; }

        public Boleto(int numero, decimal precio)
        {
            Numero = numero;
            Precio = precio;
        }

        public abstract string ObtenerTipo();

        public override string ToString()
        {
            return $"Numero: {Numero}, Tipo: {ObtenerTipo()}, Precio: {Precio:C}";
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine(this.ToString());
        }
    }
}