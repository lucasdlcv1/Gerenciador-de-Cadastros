using System.Data;
using GestaoDeEquipamentos.ConsoleApp.Dominio;
using GestaoDeEquipamentos.ConsoleApp.Apresentacao;
using GestaoDeEquipamentos.ConsoleApp.Infraestrutura;

DateTime dataAgora = DateTime.Now;

RepositorioEquipameto repositorioEquipameto = new RepositorioEquipameto();
RepositorioChamado repositorioChamado = new RepositorioChamado();

TelaPrincipal telaPrincipal = new TelaPrincipal();
telaEquipamento telaEquipamento = new telaEquipamento();
telaEquipamento.repositorioEquipameto = repositorioEquipameto;

TelaChamado telaChamado = new TelaChamado();
telaChamado.repositorioChamado = repositorioChamado;
telaChamado.repositorioEquipameto = repositorioEquipameto;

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
        string? opcaoMenu = telaChamado.obterOpcaoMenu();

        if (opcaoMenu == "S")
        {
            Console.Clear();
            break;
        }

        if (opcaoMenu == "1")
        {
            telaChamado.Cadastrar();
        }

        if (opcaoMenu == "2")
        {
            telaChamado.Editar();
        }

        if (opcaoMenu == "3")
        {
            telaChamado.Excluir();
        }

        else if (opcaoMenu == "4")
        {
            telaChamado.VisualizarTodos();
        }

    }


}

