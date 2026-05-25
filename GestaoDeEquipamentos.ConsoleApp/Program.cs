using System.Data;
using GestaoDeEquipamentos.ConsoleApp.Dominio;
using GestaoDeEquipamentos.ConsoleApp.Apresentacao;
using GestaoDeEquipamentos.ConsoleAp.Dominio;

DateTime dataAgora = DateTime.Now;



int contadorIDChamados = 1;
Chamados[] chamadosSalvos = new Chamados[100];

TelaPrincipal telaPrincipal = new TelaPrincipal();

telaEquipamento telaEquipamento = new telaEquipamento();

while (true)
{

    string? opcaoMenuPrincipal = telaPrincipal.ObterOpcaoMenuPrincipal();


    if (opcaoMenuPrincipal == "S")
    {
        Console.Clear();
        break;
    }

    if (opcaoMenuPrincipal == "1")
    {
        string? opcaoMenu = telaEquipamento.obterOpcaoMenu();

        if (opcaoMenu == "S")
        {
            Console.Clear();
            break;
        }

        if (opcaoMenu == "1")
            telaEquipamento.Cadastrar();

        else if (opcaoMenu == "2")
            telaEquipamento.Editar();

        else if (opcaoMenu == "3")
            telaEquipamento.Excluir();

        else if (opcaoMenu == "4")
            telaEquipamento.VisualizarTodos();
    }



    else if (opcaoMenuPrincipal == "2")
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

        if (opcaoMenuChamados == "S")
        {
            Console.Clear();
            break;
        }

        if (opcaoMenuChamados == "1")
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

            Console.WriteLine(
                "{0, -7} | {1, -15} | {2, -20} | {3, -15}",
                "Id", "Nome", "Preco de Aquisicao", "Data de Fabricacao"
            );

            for (int i = 0; i < telaEquipamento.equipamentosSalvos.Length; i++)
            {
                Equipamento eq = telaEquipamento.equipamentosSalvos[i];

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

            for (int i = 0; i < telaEquipamento.equipamentosSalvos.Length; i++)
            {
                Equipamento eq = telaEquipamento.equipamentosSalvos[i];

                if (eq == null)
                    continue;

                if (eq.id == idEquipamentoSelecionado)
                    equipamentoSelecionado = eq;
                break;
            }

            Chamados novoChamado = new Chamados();
            novoChamado.id = contadorIDChamados++;
            novoChamado.titulo = titulo;
            novoChamado.descricao = descricao;
            novoChamado.dataAbertura = dataAbertura;
            novoChamado.equipamento = equipamentoSelecionado;

            for (int i = 0; i < chamadosSalvos.Length; i++)
            {
                if (chamadosSalvos[i] == null)
                {
                    chamadosSalvos[i] = novoChamado;
                    break;
                }
            }
            Console.WriteLine($"O chamado {novoChamado.titulo} foi cadastrado com sucesso.");
            Console.ReadLine();
        }

        if (opcaoMenuChamados == "2")
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Edicao de Chamado");
            Console.WriteLine("---------------------------------");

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
            int idEquipamento = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < chamadosSalvos.Length; i++)
            {
                Chamados chamadoSelecionado = chamadosSalvos[i];

                if (chamadoSelecionado == null)
                    continue;

                if (telaEquipamento.equipamentosSalvos[i].id == idSelecionado)
                {
                    chamadoSelecionado.titulo = titulo;
                    chamadoSelecionado.descricao = descricao;
                    chamadoSelecionado.equipamento.id = idEquipamento;
                    break;
                }
            }
        }

        if (opcaoMenuChamados == "3")
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Exclusao de Chamados");
            Console.WriteLine("---------------------------------");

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

            for (int i = 0; i < chamadosSalvos.Length; i++)
            {
                Chamados ch = chamadosSalvos[i];

                if (ch == null)
                    continue;

                if (ch.id == chamadoSelecionado)
                {
                    chamadosSalvos[i] = null;
                }

                Console.WriteLine($"O chamado foi excluido com sucesso.");
                Console.ReadLine();
            }
        }

        else if (opcaoMenuChamados == "4")
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Visualizão de Chamados");
            Console.WriteLine("---------------------------------");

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


}

