using System;
using System.Data.Common;
using GestaoDeEquipamentos.ConsoleApp.Dominio;

namespace GestaoDeEquipamentos.ConsoleApp.Dominio;

public class Chamados
{
    public int id;

    public string titulo;

    public string descricao;

    public DateTime dataAbertura;

    public Equipamento equipamento;
}


