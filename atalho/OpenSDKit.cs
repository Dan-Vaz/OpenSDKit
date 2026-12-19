// Atalho do OpenSDKit: baixa a versao mais recente do script e abre no PowerShell.
// Criado por Daniel Vaz - https://github.com/Dan-Vaz/OpenSDKit - Licenca MIT.
// Para gerar o .exe: powershell -ExecutionPolicy RemoteSigned -File atalho\gerar-exe.ps1
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("OpenSDKit")]
[assembly: AssemblyProduct("OpenSDKit")]
[assembly: AssemblyDescription("A caixa de ferramentas do Service Desk")]
[assembly: AssemblyCompany("Daniel Vaz")]
[assembly: AssemblyCopyright("Copyright (c) 2026 Daniel Vaz - Licenca MIT")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

static class Program
{
    const string Fonte = "https://raw.githubusercontent.com/Dan-Vaz/OpenSDKit/main/OpenSDKit.ps1";

    [STAThread]
    static int Main()
    {
        try
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            HttpWebRequest pedido = (HttpWebRequest)WebRequest.Create(Fonte);
            pedido.UserAgent = "OpenSDKit";
            pedido.Timeout = 30000;
            if (pedido.Proxy != null) pedido.Proxy.Credentials = CredentialCache.DefaultCredentials;

            string script;
            using (WebResponse resposta = pedido.GetResponse())
            using (StreamReader leitor = new StreamReader(resposta.GetResponseStream(), Encoding.UTF8))
                script = leitor.ReadToEnd();
            if (!script.Contains("$global:AppName")) throw new Exception("O arquivo recebido nao e o OpenSDKit.");

            // O proprio script apaga este arquivo temporario assim que abre.
            string arquivo = Path.Combine(Path.GetTempPath(), "opensdkit_relaunch_" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".ps1");
            File.WriteAllText(arquivo, script, Encoding.ASCII);

            ProcessStartInfo inicio = new ProcessStartInfo();
            inicio.FileName = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
            inicio.Arguments = "-NoProfile -STA -ExecutionPolicy RemoteSigned -File \"" + arquivo + "\"";
            inicio.UseShellExecute = false;
            Process.Start(inicio);
            return 0;
        }
        catch (Exception erro)
        {
            MessageBox.Show("Nao foi possivel abrir o OpenSDKit.\nVerifique a conexao com a internet e tente novamente.\n\n" + erro.Message,
                "OpenSDKit", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
