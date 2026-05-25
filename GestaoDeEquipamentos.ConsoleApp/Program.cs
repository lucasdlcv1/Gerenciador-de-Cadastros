using System.Data;
using GestaoDeEquipamentos.ConsoleApp;

DateTime dataAgora = DateTime.Now;

int ContadordeIDEquipamentos = 1;

Equipamento[] equipamentosSalvos = new Equipamento[100];

int contadorIDChamados = 1;
Chamados[] chamadosSalvos = new Chamados[100];

while (true)
{
    //Console.Clear();
    Console.WriteLine("---------------------------------");
    Console.WriteLine("Gestão de Equipamentos");
    Console.WriteLine("---------------------------------");
    Console.WriteLine("1 - Controle de equipamentos");
    Console.WriteLine("2 - Contole de chamados");
    Console.WriteLine("S - Sair");
    Console.WriteLine("---------------------------------");
    Console.Write("> ");

    string opcaoMenuPrincipal = Console.ReadLine()?.ToUpper();

    if (opcaoMenuPrincipal == "S")
    {
        Console.Clear();
        break;
    }

    if (opcaoMenuPrincipal == "1")
    {

        while (true)
        {
            //Console.Clear();
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Gestão de Equipamentos");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("1 - Cadastrar equipamento");
            Console.WriteLine("2 - Editar equipamento");
            Console.WriteLine("3 - Excluir equipamento");
            Console.WriteLine("4 - Visualizar equipamentos");
            Console.WriteLine("S - Sair");
            Console.WriteLine("---------------------------------");
            Console.Write("> ");
            string? opcaoMenu = Console.ReadLine()?.ToUpper();

            if (opcaoMenu == "S")
            {
                //Console.Clear();
                break;
            }

            if (opcaoMenu == "1")
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Cadastro do Equipamento");
                Console.WriteLine("---------------------------------");
                Console.Write("Digite o nome do equipamento: ");
                string nome = Console.ReadLine();

                Console.Write("Digite o preco de aquisicao do equipamento: ");
                decimal precoAquisicao = Convert.ToDecimal(Console.ReadLine());

                Console.Write("Digite a data de fabricacao do equipamento: ");
                DateTime dataFabricacao = DateTime.Parse(Console.ReadLine());

                Equipamento equipamento = new Equipamento();
                equipamento.id = ContadordeIDEquipamentos++;
                equipamento.nome = nome;
                equipamento.precoAquisicao = precoAquisicao;
                equipamento.dataFabricacao = dataFabricacao;

                for (int i = 0; i < equipamentosSalvos.Length; i++)
                {
                    if (equipamentosSalvos[i] == null)
                    {
                        equipamentosSalvos[i] = equipamento;
                        break;
                    }

                    Console.WriteLine($"O equipamento{equipamento.nome} foi cadastrado com sucesso.");
                    Console.ReadLine();
                }
            }
            else if (opcaoMenu == "2")
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Edicão de Equipamentos");
                Console.WriteLine("---------------------------------");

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

                Console.Write("Digite o ID que deseja editar: ");
                int idSelecionado = Convert.ToInt32(Console.ReadLine());

                Console.Write("Digite o nome do equipamento: ");
                string nome = Console.ReadLine();

                Console.Write("Digite o preco de aquisicao do equipamento: ");
                decimal precoAquisicao = Convert.ToDecimal(Console.ReadLine());

                Console.Write("Digite a data de fabricacao do equipamento: ");
                DateTime dataFabricacao = DateTime.Parse(Console.ReadLine());

                for (int i = 0; i < equipamentosSalvos.Length; i++)
                {
                    Equipamento equipamentoSelecionado = equipamentosSalvos[i];

                    if (equipamentoSelecionado == null)
                        continue;

                    if (equipamentosSalvos[i].id == idSelecionado)
                    {
                        equipamentoSelecionado.nome = nome;
                        equipamentoSelecionado.precoAquisicao = precoAquisicao;
                        equipamentoSelecionado.dataFabricacao = dataFabricacao;
                        break;
                    }
                }

                Console.WriteLine($"O equipamento{nome} foi editado com sucesso.");
            }

            else if (opcaoMenu == "3")
            {

                Console.WriteLine("---------------------------------");
                Console.WriteLine("Exclusão de Equipamentos");
                Console.WriteLine("---------------------------------");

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

                Console.Write("Digite o ID que deseja excluir: ");
                int idSelecionado = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < equipamentosSalvos.Length; i++)
                {
                    Equipamento equipamentoSelecionado = equipamentosSalvos[i];

                    if (equipamentoSelecionado == null)
                        continue;

                    if (equipamentoSelecionado.id == idSelecionado)
                    {
                        equipamentosSalvos[i] = null;
                    }

                    Console.WriteLine($"O equipamento foi excluido com sucesso.");
                }
            }

            else if (opcaoMenu == "4")
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Visualizão de Equipamentos");
                Console.WriteLine("---------------------------------");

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

                Console.WriteLine($"Digite ENTER para continuar...");
                Console.ReadLine();

            }
        }
    }

    else if (opcaoMenuPrincipal == "2")
    {
        //Console.Clear();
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
        string? opcaoMenu = Console.ReadLine()?.ToUpper();

        if (opcaoMenu == "S")
        {
            Console.Clear();
            break;
        }

        if (opcaoMenu == "1")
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

        if (opcaoMenu == "2")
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

                if (equipamentosSalvos[i].id == idSelecionado)
                {
                    chamadoSelecionado.titulo = titulo;
                    chamadoSelecionado.descricao = descricao;
                    chamadoSelecionado.equipamento.id = idEquipamento;
                    break;
                }
            }
        }

        if (opcaoMenu == "3")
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

        else if (opcaoMenu == "4")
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

