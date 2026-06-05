using System;
using GestaoDeEquipamentos.ConsoleApp.Dominio;
using GestaoDeEquipamentos.ConsoleApp.Utilidades;

namespace GestaoDeEquipamentos.ConsoleApp.Dominio;

public class Equipamento
{
    public int Id { get; private set; }

    public string Nome { get; private set; }

    public decimal PrecoAquisicao { get; private set; }

    public DateTime DataFabricacao { get; private set; }

    // metodo construtor

    public Equipamento(string nome, decimal precoAquisicao, DateTime dataFabricacao)
    {
        Id = GeradorIDs.GerarIDEquipamento();

        Nome = nome;
        PrecoAquisicao = precoAquisicao;
        DataFabricacao = dataFabricacao;
    }

    public void Atualizar(string nome, decimal precoAquisicao, DateTime dataFabricacao)
    {
        Nome = nome;
        PrecoAquisicao = precoAquisicao;
        DataFabricacao = dataFabricacao;
    }
}
