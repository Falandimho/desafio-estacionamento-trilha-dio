namespace DesafioEstacionamento.Models
{
    public class Estacionamento
    {
        decimal precoInicial;
        decimal precoPorHora;
        List<string> veiculos = new List<string>();

        public bool isEmpty()
        {
            return veiculos.Count == 0;
        }


        public Estacionamento(decimal precoInicial, decimal precoPorHora, List<string> veiculos)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
            this.veiculos = veiculos;
        }

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public void AdicionarVeiculo(string placa)
        {
            Console.Clear();
            veiculos.Add(placa);
            Console.WriteLine("Placa cadastrada com sucesso!");
            Thread.Sleep(2000);
            Console.Clear();
            
        }
        public void RemoverVeiculo(string placa)
        {
            if (isEmpty())
            {
                Console.WriteLine("Não há veículos estacionados aqui");
                Thread.Sleep(2000);
            }
            else if (!veiculos.Contains(placa))
            {
                Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente");
                Thread.Sleep(2000);
                Console.Clear();
                return;
            }
            else
            {
                
                Console.WriteLine("Informe quantas horas o veículo permaneceu no estacionamento");
                int horas = Convert.ToInt32(Console.ReadLine());

                decimal valorTotal = precoInicial + (precoPorHora * horas);

                Console.WriteLine($"O valor a ser pago pelo {placa} é de: R$ {valorTotal}");
                Console.ReadKey();
                veiculos.Remove(placa);
            }
        }

        public void ListarVeiculos()
        {
            if (isEmpty())
            {
                Console.WriteLine("Não há veículos estacionados aqui");
                Thread.Sleep(2000);
                
            }
            else
            {
                Console.WriteLine("Aqui estão os carros");
                foreach (string veiculo in veiculos)
                {
                    Console.WriteLine(veiculo);
                }
                Console.WriteLine("\nAperte qualquer tecla para voltar");
                Console.ReadKey();
            }
        }
    }
}
