using System;
using System.Data.Common;
using GestaoDeEquipamentos.ConsoleApp.Dominio;
using GestaoDeEquipamentos.ConsoleApp.Utilidades;

namespace GestaoDeEquipamentos.ConsoleApp.Dominio;

public class Chamados
{
    public int Id { get; private set; }

    public string Titulo { get; private set; }

    public string Descricao { get; private set; }

    public DateTime DataAbertura { get; private set; }

    public Equipamento Equipamento { get; private set; }


    public Chamados(string titulo, string descricao, Equipamento equipamento)
    {

        Id = GeradorIDs.GerarIDChamado();
        Titulo = titulo;
        Descricao = descricao;
        Equipamento = equipamento;

        DataAbertura = DateTime.Now;
    }


    public void Atualizar(string titulo, string descricao, Equipamento equipamento)
    {
        Titulo = titulo;
        Descricao = descricao;
        Equipamento = equipamento;
    }


}