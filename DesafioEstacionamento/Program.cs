using DesafioEstacionamento.Models;

Console.WriteLine("Informe o preço inicial: ");
decimal precoInicial = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Informe o preço por hora: ");
decimal precoPorHora = Convert.ToDecimal(Console.ReadLine());

Estacionamento es = new Estacionamento(precoInicial, precoPorHora);

string opcao = "";
bool exibirMenu = true;

while (exibirMenu)
{
    Console.Clear();
    Console.WriteLine("Selecione uma opção:");
    Console.WriteLine("1 - Cadastrar veículo");
    Console.WriteLine("2 - Remover veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Encerrar");
    
    switch (Console.ReadLine())
    {
        case "1":
            Console.Clear();
            Console.WriteLine("Informe a placa do veículo: ");
            string placa = Console.ReadLine();
            placa = placa.ToUpper();
            es.AdicionarVeiculo(placa);
            break;

        case "2":
            if (es.isEmpty())
            {
                Console.Clear();
                Console.WriteLine("Não há veículos estacionados aqui");
                Thread.Sleep(2000);
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Informe a placa do veículo para remover: ");
                string placaRemover = Console.ReadLine();
                placaRemover = placaRemover.ToUpper();
                es.RemoverVeiculo(placaRemover);
            }
            break;

        case "3":
            Console.Clear();
            es.ListarVeiculos();
            break;

        case "4":
            exibirMenu = false;
            break;
    }
}
