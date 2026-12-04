using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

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

            // 1. 같은 폴더에 index.html이 없으면 exe 내부 리소스에서 임시 폴더로 자동 추출 (진정한 단독 실행 지원)
            if (!File.Exists(htmlPath))
            {
                try
                {
                    string tempDir = Path.Combine(Path.GetTempPath(), "ClassSeatApp");
                    if (!Directory.Exists(tempDir))
                    {
                        Directory.CreateDirectory(tempDir);
                    }
                    htmlPath = Path.Combine(tempDir, "index.html");

                    using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ClassSeatApp.index.html"))
                    {
                        if (stream != null)
                        {
                            using (FileStream fs = new FileStream(htmlPath, FileMode.Create, FileAccess.Write))
                            {
                                stream.CopyTo(fs);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("임시 파일 생성 중 오류: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            if (!File.Exists(htmlPath))
            {
                MessageBox.Show("index.html 파일을 찾을 수 없습니다.\n프로그램 파일 구성을 확인해주세요.", 
                                "우리 반 자리 바꾸기", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string fileUri = new Uri(htmlPath).AbsoluteUri;

            // Microsoft Edge 또는 Chrome 탐색 (레지스트리 및 64/32비트 경로 전체 탐색)
            string browserPath = FindBrowser();

            bool launched = false;
            if (!string.IsNullOrEmpty(browserPath) && File.Exists(browserPath))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = browserPath;
                    psi.Arguments = string.Format("--app=\"{0}\" --window-size=1300,880", fileUri);
                    psi.UseShellExecute = false;
                    Process.Start(psi);
                    launched = true;
                }
                catch
                {
                    launched = false;
                }
            }

            // 브라우저 앱 모드 실패 시 시스템 기본 브라우저로 오픈
            if (!launched)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(fileUri) { UseShellExecute = true });
                }
                catch
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(htmlPath) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("프로그램 실행 오류: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        static string FindBrowser()
        {
            // 1. 레지스트리에서 Edge / Chrome 등록 경로 확인
            string[] regKeys = new string[]
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\msedge.exe",
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe"
            };

            foreach (string regKey in regKeys)
            {
                try
                {
                    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(regKey))
                    {
                        if (key != null)
                        {
                            object val = key.GetValue("");
                            if (val != null && File.Exists(val.ToString()))
                            {
                                return val.ToString();
                            }
                        }
                    }
                }
                catch { }
            }

            // 2. 알려진 64비트 및 32비트 경로 전체 탐색
            string programFiles64 = Environment.GetEnvironmentVariable("ProgramW6432") ?? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            string[] candidatePaths = new string[]
            {
                Path.Combine(programFilesX86, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(programFiles64, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(localAppData, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(programFiles64, @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(programFilesX86, @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(localAppData, @"Google\Chrome\Application\chrome.exe")
            };

            foreach (string path in candidatePaths)
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    return path;
                }
            }

            return null;
        }
    }
}
