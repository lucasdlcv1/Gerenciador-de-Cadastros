using GestaoDeEquipamentos.ConsoleApp.Dominio;
using GestaoDeEquipamentos.ConsoleApp.Infraestrutura;

namespace GestaoDeEquipamentos.ConsoleApp.Apresentacao;

public class TelaChamado
{
    public RepositorioChamado repositorioChamado;
    public RepositorioEquipameto repositorioEquipameto;
    public string? obterOpcaoMenu()
    {
        Console.Clear();
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Gestão de Chamados");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("1 - Cadastrar chamados");
        Console.WriteLine("2 - Editar chamados");
        Console.WriteLine("3 - Excluir chamados");
        Console.WriteLine("4 - Visualizar chamados");
        Console.WriteLine("S - Sair");
        Console.WriteLine("---------------------------------");
        Console.Write("> ");
        string? opcaoMenuChamados = Console.ReadLine()?.ToUpper();

        return opcaoMenuChamados;
    }

    public void Cadastrar()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Cadastro do Chamado");
        Console.WriteLine("---------------------------------");

        // obtecao dados
        Console.Write("Digite o titulo do chamado: ");
        string titulo = Console.ReadLine();

        Console.Write("Digite a descricao do chamado: ");
        string descricao = Console.ReadLine();

        DateTime dataAbertura = DateTime.Now;

        // visualizar os equipamentos

        Console.WriteLine("---------------------------------");

        Equipamento[] equipamentosSalvos = repositorioEquipameto.SelecionarTodos();

        Console.WriteLine(
            "{0, -7} | {1, -15} | {2, -20} | {3, -15}",
            "Id", "Nome", "Preco de Aquisicao", "Data de Fabricacao"
        );

        for (int i = 0; i < equipamentosSalvos.Length; i++)
        {
            Equipamento eq = equipamentosSalvos[i];

            if (eq == null)
                continue;

            Console.WriteLine(
                "{0, -7} | {1, -15} | {2, -20} | {3, -15}",
                eq.id, eq.nome, eq.precoAquisicao, eq.dataFabricacao
            );
        }
        Console.WriteLine("---------------------------------");

        Console.Write("Digite o ID que deseja selecionar: ");
        int idEquipamentoSelecionado = Convert.ToInt32(Console.ReadLine());

        Equipamento equipamentoSelecionado = null;

        for (int i = 0; i < equipamentosSalvos.Length; i++)
        {
            Equipamento eq = equipamentosSalvos[i];

            if (eq == null)
                continue;

            if (eq.id == idEquipamentoSelecionado)
                equipamentoSelecionado = eq;
            break;
        }

        Chamados novoChamado = new Chamados();
        novoChamado.titulo = titulo;
        novoChamado.descricao = descricao;
        novoChamado.dataAbertura = dataAbertura;
        novoChamado.equipamento = equipamentoSelecionado;

        repositorioChamado.Cadastrar(novoChamado);


        Console.WriteLine($"O chamado {novoChamado.titulo} foi cadastrado com sucesso.");
        Console.ReadLine();
    }
    public void Editar()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Edicao de Chamado");
        Console.WriteLine("---------------------------------");

        Chamados[] chamadosSalvos = repositorioChamado.SelecionarTodos();
        // Visualiza os chamados

        Console.WriteLine(
            "{0, -7} | {1, -15} | {2, -30} | {3, -20} | {4, -15}",
            "Id", "Titulo", "Descricao", "Data de Abertura", "Equipamento"
        );

        for (int i = 0; i < chamadosSalvos.Length; i++)
        {
            Chamados ch = chamadosSalvos[i];

            if (ch == null)
                continue;

            Console.WriteLine(
                "{0, -7} | {1, -15} | {2, -30} | {3, -20} | {4, -15}",
                ch.id, ch.titulo, ch.descricao, ch.dataAbertura, ch.equipamento.nome
            );
        }

        Console.WriteLine("---------------------------------");

        Console.Write("Digite o ID que deseja editar: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o Titulo do chamado: ");
        string titulo = Console.ReadLine();

        Console.Write("Digite a descricao do chamado: ");
        string descricao = Console.ReadLine();

        Console.Write("Digite a id do equipamento: ");
        int idEquipamentoSelecionado = Convert.ToInt32(Console.ReadLine());

        Equipamento equipamentoSelecionado = null;

        Equipamento[] equipamentosSalvos = repositorioEquipameto.SelecionarTodos();

        for (int i = 0; i < equipamentosSalvos.Length; i++)
        {
            Equipamento eq = equipamentosSalvos[i];

            if (eq == null)
                continue;

            if (eq.id == idEquipamentoSelecionado)
            {
                equipamentoSelecionado = eq;
                break;
            }
        }
        Chamados chamadoAtualizado = new Chamados();
        chamadoAtualizado.titulo = titulo;
        chamadoAtualizado.descricao = descricao;
        chamadoAtualizado.equipamento = equipamentoSelecionado;

        repositorioChamado.Editar(idSelecionado, chamadoAtualizado);

        Console.WriteLine($"O chamado {titulo} foi editado com sucesso!");
        Console.ReadLine();

    }
    public void Excluir()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Exclusao de Chamados");
        Console.WriteLine("---------------------------------");

        Chamados[] chamadosSalvos = repositorioChamado.SelecionarTodos();

        Console.WriteLine(
            "{0, -7} | {1, -15} | {2, -30} | {3, -20} | {4, -15}",
            "Id", "Titulo", "Descricao", "Data de Abertura", "Equipamento"
        );

        for (int i = 0; i < chamadosSalvos.Length; i++)
        {
            Chamados ch = chamadosSalvos[i];

            if (ch == null)
                continue;

            Console.WriteLine(
                "{0, -7} | {1, -15} | {2, -30} | {3, -20} | {4, -15}",
                ch.id, ch.titulo, ch.descricao, ch.dataAbertura, ch.equipamento.nome
            );
        }

        Console.WriteLine("Digite o id do chmado que deseja excluir: ");
        int chamadoSelecionado = Convert.ToInt32(Console.ReadLine());

        repositorioChamado.Excluir(chamadoSelecionado);

        Console.WriteLine($"O chamado foi excluido com sucesso.");
        Console.ReadLine();
    }


    public void VisualizarTodos()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Visualizão de Chamados");
        Console.WriteLine("---------------------------------");
        Chamados[] chamadosSalvos = repositorioChamado.SelecionarTodos();

        Console.WriteLine(
            "{0, -7} | {1, -15} | {2, -30} | {3, -20} | {4, -15}",
            "Id", "Titulo", "Descricao", "Data de Abertura", "Equipamento"
        );

        for (int i = 0; i < chamadosSalvos.Length; i++)
        {
            Chamados ch = chamadosSalvos[i];

            if (ch == null)
                continue;

            Console.WriteLine(
                "{0, -7} | {1, -15} | {2, -30} | {3, -20} | {4, -15}",
                ch.id, ch.titulo, ch.descricao, ch.dataAbertura, ch.equipamento.nome
            );
        }

        Console.WriteLine($"Digite ENTER para continuar...");
        Console.ReadLine();
    }
}