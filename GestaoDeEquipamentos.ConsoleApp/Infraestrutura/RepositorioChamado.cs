using GestaoDeEquipamentos.ConsoleApp.Dominio;

namespace GestaoDeEquipamentos.ConsoleApp.Infraestrutura;

public class RepositorioChamado
{
    private Chamados[] chamadosSalvos = new Chamados[100];
    public void Cadastrar(Chamados novoChamado)
    {

        for (int i = 0; i < chamadosSalvos.Length; i++)
        {
            if (chamadosSalvos[i] == null)
            {
                chamadosSalvos[i] = novoChamado;
                break;
            }
        }
    }
    public void Editar(int idSelecionado, Chamados chamadoAtualizado)
    {
        for (int i = 0; i < chamadosSalvos.Length; i++)
        {
            Chamados chamadoSelecionado = chamadosSalvos[i];

            if (chamadoSelecionado == null)
                continue;

            if (chamadoSelecionado.Id == idSelecionado)
            {
                chamadoSelecionado.Atualizar(chamadoAtualizado.Titulo, chamadoAtualizado.Descricao, chamadoAtualizado.Equipamento);
                break;
            }
        }
    }

    public void Excluir(int chamadoSelecionado)
    {
        for (int i = 0; i < chamadosSalvos.Length; i++)
        {
            Chamados ch = chamadosSalvos[i];

            if (ch == null)
                continue;

            if (ch.Id == chamadoSelecionado)
            {
                chamadosSalvos[i] = null;
            }

        }
    }
    public Chamados[] SelecionarTodos()
    {
        return chamadosSalvos;
    }
}

