using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("우리 반 자리 바꾸기")]
[assembly: AssemblyDescription("스마트 교실 좌석 배치 및 자리 바꾸기 프로그램")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Rami")]
[assembly: AssemblyProduct("우리 반 자리 바꾸기 (ClassSeat)")]
[assembly: AssemblyCopyright("Copyright © Rami Since 2026. All rights reserved.")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]
[assembly: AssemblyVersion("1.4.1.0")]
[assembly: AssemblyFileVersion("1.4.1.0")]

namespace ClassSeatApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string htmlPath = Path.Combine(appDir, "index.html");

            if (!File.Exists(htmlPath))
            {
                MessageBox.Show("index.html 파일을 찾을 수 없습니다.\n같은 폴더에 index.html 파일이 있는지 확인해주세요.", 
                                "우리 반 자리 바꾸기", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string fileUri = new Uri(htmlPath).AbsoluteUri;

            // Microsoft Edge 또는 Chrome을 찾아 독립된 데스크톱 앱 창(--app)으로 실행
            string[] possibleBrowsers = new string[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Google\Chrome\Application\chrome.exe")
            };

            string browserPath = null;
            foreach (string p in possibleBrowsers)
            {
                if (File.Exists(p))
                {
                    browserPath = p;
                    break;
                }
            }

            try
            {
                if (!string.IsNullOrEmpty(browserPath))
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = browserPath;
                    psi.Arguments = string.Format("--app=\"{0}\" --window-size=1300,880", fileUri);
                    psi.UseShellExecute = false;
                    Process.Start(psi);
                }
                else
                {
                    Process.Start(new ProcessStartInfo(fileUri) { UseShellExecute = true });
                }
            }
            catch (Exception)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(fileUri) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("프로그램 실행 오류: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
