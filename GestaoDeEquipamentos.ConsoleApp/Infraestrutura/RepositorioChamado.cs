using GestaoDeEquipamentos.ConsoleApp.Dominio;

namespace GestaoDeEquipamentos.ConsoleApp.Infraestrutura;

public class RepositorioChamado
{
    private int contadorIDChamados = 1;
    private Chamados[] chamadosSalvos = new Chamados[100];
    public void Cadastrar(Chamados novoChamado)
    {
        novoChamado.id = contadorIDChamados++;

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

            if (chamadoSelecionado.id == idSelecionado)
            {
                chamadoSelecionado.titulo = chamadoAtualizado.titulo;
                chamadoSelecionado.descricao = chamadoAtualizado.descricao;
                chamadoSelecionado.equipamento = chamadoAtualizado.equipamento;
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

            if (ch.id == chamadoSelecionado)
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

