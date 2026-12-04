using System;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

internal static class Program
{
    // Ponto de entrada da interface gráfica:
    // cria o Condominio (mesma classe usada pelo console) e abre a janela principal.
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Condominio condominio = new Condominio("Residencial");
        Application.Run(new FormPrincipal(condominio));
    }
}
