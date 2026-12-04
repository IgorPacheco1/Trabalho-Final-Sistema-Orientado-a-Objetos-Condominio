using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

internal static class Program
{
    [DllImport("user32.dll")]
    private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);

    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Length >= 2 && args[0] == "--capture")
        {
            ExecutarCapturaValidacao(args[1]);
            return;
        }

        Condominio condominio = new Condominio("Residencial");
        Application.Run(new FormPrincipal(condominio));
    }

    private static void ExecutarCapturaValidacao(string pastaSaida)
    {
        string logPath = Path.Combine(pastaSaida, "scratch", "capture.log");
        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
        File.WriteAllText(logPath, "Iniciando captura...\n");

        Condominio condominio = new Condominio("Residencial");
        using FormPrincipal form = new FormPrincipal(condominio)
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(60, 40)
        };

        form.Shown += async (_, _) =>
        {
            try
            {
                await Task.Delay(250);
                form.SelecionarAba(0);
                CapturarJanela(form, Path.Combine(pastaSaida, "val_01_unidades_vazio.png"));
                File.AppendAllText(logPath, "01 salvo\n");

                using (FormModalBase modalInfo = DialogoSistema.CriarModalDetalhes(
                    $"Condomínio {condominio.Nome}",
                    "Painel de informações consolidadas do condomínio",
                    IconType.Building,
                    new (string, string)[]
                    {
                        ("Unidades cadastradas", "3"),
                        ("Total de moradores", "2"),
                        ("Unidades inadimplentes", "0"),
                        ("Total financeiro em aberto", "R$ 410,00"),
                        ("Áreas comuns cadastradas", "2"),
                        ("Próximas reservas agendadas", "1"),
                        ("Ocorrências pendentes", "1")
                    }))
                {
                    modalInfo.StartPosition = FormStartPosition.Manual;
                    modalInfo.Location = new Point(form.Left + (form.Width - modalInfo.Width) / 2, form.Top + (form.Height - modalInfo.Height) / 2);
                    modalInfo.Show(form);
                    await Task.Delay(180);
                    CapturarJanela(modalInfo, Path.Combine(pastaSaida, "val_05_painel_info_condominio.png"));
                    modalInfo.Close();
                }
                File.AppendAllText(logPath, "05 salvo\n");

                using (ModalNovaUnidade modalUni = new ModalNovaUnidade(condominio))
                {
                    modalUni.StartPosition = FormStartPosition.Manual;
                    modalUni.Location = new Point(form.Left + (form.Width - modalUni.Width) / 2, form.Top + (form.Height - modalUni.Height) / 2);
                    modalUni.Show(form);
                    await Task.Delay(180);
                    CapturarJanela(modalUni, Path.Combine(pastaSaida, "val_06_modal_nova_unidade.png"));
                    modalUni.Close();
                }
                File.AppendAllText(logPath, "06 salvo\n");

                Apartamento ap101 = new Apartamento("101", 68m, 2);
                Morador m1 = new Morador("Ana Beatriz Souza", "12345678901", "11987654321");
                Morador m2 = new Morador("Carlos Eduardo Lima", "98765432100", "11912345678");
                ap101.AdicionarMorador(m1);
                ap101.AdicionarMorador(m2);

                Cobertura cob301 = new Cobertura("301", 120m, 40m, true);
                SalaComercial sala01 = new SalaComercial("S-01", 45m, "Arquitetura");

                condominio.AdicionarUnidade(ap101);
                condominio.AdicionarUnidade(cob301);
                condominio.AdicionarUnidade(sala01);

                condominio.GerarTaxasDoMes(12, 2026);
                ap101.PagarTaxa(12, 2026);

                SalaoDeFestas salao = new SalaoDeFestas("Salão Gourmet", 60);
                Quadra quadra = new Quadra("Quadra Poliesportiva", 20);
                condominio.AdicionarAreaComum(salao);
                condominio.AdicionarAreaComum(quadra);
                salao.Reservar(ap101, DateTime.Today.AddDays(10).AddHours(18), DateTime.Today.AddDays(10).AddHours(22));

                Ocorrencia oc1 = new Ocorrencia("Iluminação oscilando no corredor do 1º andar.", m1);
                Ocorrencia oc2 = new Ocorrencia("Ajuste no interfone da portaria principal.", m2);
                oc2.AlterarSituacao(SituacaoOcorrencia.EmAndamento);
                condominio.AdicionarOcorrencia(oc1);
                condominio.AdicionarOcorrencia(oc2);

                form.SelecionarAba(0);
                await Task.Delay(180);
                CapturarJanela(form, Path.Combine(pastaSaida, "val_01b_unidades_preenchido.png"));

                form.SelecionarAba(1);
                await Task.Delay(180);
                CapturarJanela(form, Path.Combine(pastaSaida, "val_02_financeiro.png"));

                form.SelecionarAba(2);
                await Task.Delay(180);
                CapturarJanela(form, Path.Combine(pastaSaida, "val_03_reservas.png"));

                form.SelecionarAba(3);
                await Task.Delay(180);
                CapturarJanela(form, Path.Combine(pastaSaida, "val_04_ocorrencias.png"));

                form.Size = form.MinimumSize;
                form.SelecionarAba(0);
                await Task.Delay(200);
                CapturarJanela(form, Path.Combine(pastaSaida, "val_07_redimensionado_minimo.png"));
                File.AppendAllText(logPath, "Concluído!\n");
            }
            catch (Exception ex)
            {
                File.AppendAllText(logPath, "ERRO: " + ex + "\n");
            }
            finally
            {
                form.Close();
            }
        };

        Application.Run(form);
    }

    private static void CapturarJanela(Form janela, string caminhoArquivo)
    {
        janela.Refresh();
        Application.DoEvents();
        using Bitmap bmp = new Bitmap(janela.Width, janela.Height, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            IntPtr hdc = g.GetHdc();
            bool ok = PrintWindow(janela.Handle, hdc, 2);
            g.ReleaseHdc(hdc);
            if (!ok)
                janela.DrawToBitmap(bmp, new Rectangle(0, 0, janela.Width, janela.Height));
        }
        bmp.Save(caminhoArquivo, ImageFormat.Png);
    }
}
