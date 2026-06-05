namespace GestaoDeEquipamentos.ConsoleApp.Utilidades
{
    public static class GeradorIDs
    {
        private static int contadorEquipamentos = 0;
        private static int contadorChamados = 0;

        public static int GerarIDEquipamento()
        {
            contadorEquipamentos++;
            return contadorEquipamentos;
        }

        public static int GerarIDChamado()
        {
            contadorChamados++;
            return contadorChamados;
        }
    }

}