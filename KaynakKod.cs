using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using System.Collections.Generic;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Threading;

namespace HizliMenuApp
{
    public class MenuAyarlari
    {
        public static readonly string AyarDosyasi = Path.Combine(Program.AppFolder, "ayarlar.cfg");

        public bool FareUzerindenCikincaKapat { get; set; } = true;
        public int FareCikisGecikmesiMs { get; set; } = 350;
        public bool FareyleUzerineGelinceOtomatikAc { get; set; } = true;
        public int AltMenuGecikmesiMs { get; set; } = 0;
        public bool GlobalKlavyeKisayolu { get; set; } = true;
        public bool BaslangictaCalistir { get; set; } = false;
        public bool DogrudanAramaAc { get; set; } = true;
        public bool KisayolCtrl { get; set; } = true;
        public bool KisayolShift { get; set; } = true;
        public bool KisayolAlt { get; set; } = false;
        public bool KisayolWin { get; set; } = false;
        public string KisayolTus { get; set; } = "A";

        public string KisayolMetni
        {
            get
            {
                List<string> parts = new List<string>();
                if (KisayolCtrl) parts.Add("Ctrl");
                if (KisayolShift) parts.Add("Shift");
                if (KisayolAlt) parts.Add("Alt");
                if (KisayolWin) parts.Add("Win");
                string tus = string.IsNullOrEmpty(KisayolTus) ? "A" : KisayolTus.Trim();
                parts.Add(tus);
                return string.Join(" + ", parts);
            }
        }

        public int KisayolModifierFlags
        {
            get
            {
                int mod = 0;
                if (KisayolAlt) mod |= 0x0001;
                if (KisayolCtrl) mod |= 0x0002;
                if (KisayolShift) mod |= 0x0004;
                if (KisayolWin) mod |= 0x0008;
                if (mod == 0) mod = 0x0002;
                mod |= 0x4000;
                return mod;
            }
        }

        public Keys KisayolKeyCode
        {
            get
            {
                if (string.IsNullOrEmpty(KisayolTus)) return Keys.A;
                string t = KisayolTus.Trim();
                if (t.Length == 1 && char.IsDigit(t[0]))
                {
                    try { return (Keys)Enum.Parse(typeof(Keys), "D" + t, true); } catch { }
                }
                try
                {
                    return (Keys)Enum.Parse(typeof(Keys), t, true);
                }
                catch
                {
                    return Keys.A;
                }
            }
        }

        public static MenuAyarlari Yukle()
        {
            MenuAyarlari a = new MenuAyarlari();
            try
            {
                if (File.Exists(AyarDosyasi))
                {
                    string[] satirlar = File.ReadAllLines(AyarDosyasi);
                    foreach (string s in satirlar)
                    {
                        string[] parts = s.Split(new char[] { '=' }, 2);
                        if (parts.Length == 2)
                        {
                            string k = parts[0].Trim();
                            string v = parts[1].Trim();

                            if (k.Equals("FareUzerindenCikincaKapat", StringComparison.OrdinalIgnoreCase))
                                a.FareUzerindenCikincaKapat = bool.Parse(v);
                            else if (k.Equals("FareCikisGecikmesiMs", StringComparison.OrdinalIgnoreCase))
                                a.FareCikisGecikmesiMs = int.Parse(v);
                            else if (k.Equals("FareyleUzerineGelinceOtomatikAc", StringComparison.OrdinalIgnoreCase))
                                a.FareyleUzerineGelinceOtomatikAc = bool.Parse(v);
                            else if (k.Equals("AltMenuGecikmesiMs", StringComparison.OrdinalIgnoreCase))
                                a.AltMenuGecikmesiMs = int.Parse(v);
                            else if (k.Equals("GlobalKlavyeKisayolu", StringComparison.OrdinalIgnoreCase))
                                a.GlobalKlavyeKisayolu = bool.Parse(v);
                            else if (k.Equals("BaslangictaCalistir", StringComparison.OrdinalIgnoreCase))
                                a.BaslangictaCalistir = bool.Parse(v);
                            else if (k.Equals("DogrudanAramaAc", StringComparison.OrdinalIgnoreCase))
                                a.DogrudanAramaAc = bool.Parse(v);
                            else if (k.Equals("KisayolCtrl", StringComparison.OrdinalIgnoreCase))
                                a.KisayolCtrl = bool.Parse(v);
                            else if (k.Equals("KisayolShift", StringComparison.OrdinalIgnoreCase))
                                a.KisayolShift = bool.Parse(v);
                            else if (k.Equals("KisayolAlt", StringComparison.OrdinalIgnoreCase))
                                a.KisayolAlt = bool.Parse(v);
                            else if (k.Equals("KisayolWin", StringComparison.OrdinalIgnoreCase))
                                a.KisayolWin = bool.Parse(v);
                            else if (k.Equals("KisayolTus", StringComparison.OrdinalIgnoreCase))
                                a.KisayolTus = v;
                        }
                    }
                }
            }
            catch { }
            return a;
        }

        public void Kaydet()
        {
            try
            {
                string icerik = "FareUzerindenCikincaKapat=" + FareUzerindenCikincaKapat.ToString() + "\r\n" +
                                "FareCikisGecikmesiMs=" + FareCikisGecikmesiMs.ToString() + "\r\n" +
                                "FareyleUzerineGelinceOtomatikAc=" + FareyleUzerineGelinceOtomatikAc.ToString() + "\r\n" +
                                "AltMenuGecikmesiMs=" + AltMenuGecikmesiMs.ToString() + "\r\n" +
                                "GlobalKlavyeKisayolu=" + GlobalKlavyeKisayolu.ToString() + "\r\n" +
                                "BaslangictaCalistir=" + BaslangictaCalistir.ToString() + "\r\n" +
                                "DogrudanAramaAc=" + DogrudanAramaAc.ToString() + "\r\n" +
                                "KisayolCtrl=" + KisayolCtrl.ToString() + "\r\n" +
                                "KisayolShift=" + KisayolShift.ToString() + "\r\n" +
                                "KisayolAlt=" + KisayolAlt.ToString() + "\r\n" +
                                "KisayolWin=" + KisayolWin.ToString() + "\r\n" +
                                "KisayolTus=" + (KisayolTus ?? "A") + "\r\n";
                File.WriteAllText(AyarDosyasi, icerik);
            }
            catch { }
        }
    }

    public static class Program
    {
        public static readonly string AppFolder = @"C:\HizliMenu";
        public static readonly string BaseDir = @"C:\HizliMenu\Gruplar";
        public static readonly string IconCacheDir = @"C:\HizliMenu\Ikonlar";
        public static readonly string MainExe = @"C:\HizliMenu\HizliMenu.exe";

        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!Directory.Exists(AppFolder))
            {
                Directory.CreateDirectory(AppFolder);
            }
            if (!Directory.Exists(BaseDir))
            {
                Directory.CreateDirectory(BaseDir);
                Directory.CreateDirectory(Path.Combine(BaseDir, "Hastane"));
                Directory.CreateDirectory(Path.Combine(BaseDir, "Uzak Erişim"));
            }
            if (!Directory.Exists(IconCacheDir))
            {
                Directory.CreateDirectory(IconCacheDir);
            }

            MenuAyarlari ayarlar = MenuAyarlari.Yukle();

            // 1. ÖZEL KATEGORİ BAŞLATICI KONTROLÜ (Örn: Menu_Hastane.exe)
            string exeName = Path.GetFileNameWithoutExtension(Application.ExecutablePath);
            if (exeName.StartsWith("Menu_", StringComparison.OrdinalIgnoreCase))
            {
                string katAdi = exeName.Substring(5).Replace("_", " ");
                string targetDir = Path.Combine(BaseDir, katAdi);

                if (!Directory.Exists(targetDir))
                {
                    foreach (string d in Directory.GetDirectories(BaseDir))
                    {
                        string dirName = Path.GetFileName(d);
                        if (string.Equals(dirName, katAdi, StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(dirName.Replace(" ", "_"), katAdi.Replace(" ", "_"), StringComparison.OrdinalIgnoreCase))
                        {
                            targetDir = d;
                            break;
                        }
                    }
                }

                if (Directory.Exists(targetDir))
                {
                    using (HizliMenuAramaFormu aramaForm = new HizliMenuAramaFormu(Cursor.Position, BaseDir, ayarlar))
                    {
                        aramaForm.ShowDialog();
                    }
                    return;
                }
            }

            string hedefKategori = null;

            // 2. ARGÜMAN ANALİZİ
            if (args != null && args.Length > 0)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i].Trim();
                    string argLower = arg.ToLowerInvariant();
                    string cleanArg = argLower.TrimStart('-');

                    if (cleanArg == "ayarla" || cleanArg == "ayarlar" || cleanArg == "settings")
                    {
                        using (YonetimFormu yf = new YonetimFormu())
                        {
                            yf.ShowDialog();
                        }
                        return;
                    }
                    else if (cleanArg == "ara" || cleanArg == "arama" || cleanArg == "search")
                    {
                        ayarlar.DogrudanAramaAc = true;
                    }
                    else if (cleanArg == "klasik" || cleanArg == "menu")
                    {
                        ayarlar.DogrudanAramaAc = false;
                    }
                    else if (cleanArg == "hotkey" || cleanArg == "arkaplan" || cleanArg == "tray")
                    {
                        Application.Run(new HotKeyTrayContext(ayarlar));
                        return;
                    }
                    else if (cleanArg == "hover" || cleanArg == "aninda-ac" || cleanArg == "oto-ac")
                    {
                        ayarlar.FareyleUzerineGelinceOtomatikAc = true;
                    }
                    else if (cleanArg == "no-hover" || cleanArg == "tikla-ac")
                    {
                        ayarlar.FareyleUzerineGelinceOtomatikAc = false;
                    }
                    else if (cleanArg == "autoclose" || cleanArg == "oto-kapat")
                    {
                        ayarlar.FareUzerindenCikincaKapat = true;
                    }
                    else if (cleanArg == "no-autoclose" || cleanArg == "kapatma")
                    {
                        ayarlar.FareUzerindenCikincaKapat = false;
                    }
                    else if (cleanArg.StartsWith("gecikme=") || cleanArg.StartsWith("delay="))
                    {
                        int ms;
                        if (int.TryParse(cleanArg.Substring(cleanArg.IndexOf('=') + 1), out ms))
                        {
                            ayarlar.FareCikisGecikmesiMs = ms;
                        }
                    }
                    else if (!arg.StartsWith("-"))
                    {
                        hedefKategori = arg;
                    }
                }
            }

            // 3. VARSAYILAN: SPOTLIGHT ARAMA AÇ
            using (HizliMenuAramaFormu aramaForm = new HizliMenuAramaFormu(Cursor.Position, BaseDir, ayarlar))
            {
                aramaForm.ShowDialog();
            }
        }
    }

    public static class Yardimci
    {
        [DllImport("shell32.dll")]
        private static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid rfid, uint dwFlags, IntPtr hToken, out IntPtr pszPath);

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern int ExtractIconEx(string lpszFile, int nIconIndex, IntPtr[] phiconLarge, IntPtr[] phiconSmall, int nIcons);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        public static Icon DllVeyaExedenIkonCikar(string dosyaYolu, bool kucuk)
        {
            try
            {
                if (string.IsNullOrEmpty(dosyaYolu) || !File.Exists(dosyaYolu)) return null;

                IntPtr[] large = new IntPtr[1];
                IntPtr[] small = new IntPtr[1];
                int count = ExtractIconEx(dosyaYolu, 0, large, small, 1);
                if (count > 0)
                {
                    IntPtr hIcon = kucuk ? (small[0] != IntPtr.Zero ? small[0] : large[0]) : (large[0] != IntPtr.Zero ? large[0] : small[0]);
                    if (hIcon != IntPtr.Zero)
                    {
                        Icon ico = (Icon)Icon.FromHandle(hIcon).Clone();
                        if (large[0] != IntPtr.Zero) DestroyIcon(large[0]);
                        if (small[0] != IntPtr.Zero && small[0] != large[0]) DestroyIcon(small[0]);
                        return ico;
                    }
                }
            }
            catch { }
            return null;
        }

        public static string BilinenKlasorYolunuCoz(string pathWithGuid)
        {
            if (string.IsNullOrEmpty(pathWithGuid) || !pathWithGuid.StartsWith("{")) return pathWithGuid;

            int endBrace = pathWithGuid.IndexOf('}');
            if (endBrace <= 1) return pathWithGuid;

            string guidStr = pathWithGuid.Substring(1, endBrace - 1);
            string subPath = pathWithGuid.Substring(endBrace + 1).TrimStart('\\', '/');

            Guid guid;
            if (Guid.TryParse(guidStr, out guid))
            {
                IntPtr pPath;
                if (SHGetKnownFolderPath(guid, 0, IntPtr.Zero, out pPath) == 0)
                {
                    string basePath = Marshal.PtrToStringUni(pPath);
                    Marshal.FreeCoTaskMem(pPath);
                    return Path.Combine(basePath, subPath);
                }
            }

            return pathWithGuid;
        }

        public static void KisayolBilgisiAl(string kisayolTamYol, out string hedefExe, out string argumanlar)
        {
            hedefExe = kisayolTamYol;
            argumanlar = "";
            if (string.IsNullOrEmpty(kisayolTamYol) || !File.Exists(kisayolTamYol)) return;
            try
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null) return;

                object shell = Activator.CreateInstance(shellType);
                object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { kisayolTamYol });
                if (shortcut == null) return;

                Type scType = shortcut.GetType();
                string target = scType.InvokeMember("TargetPath", BindingFlags.GetProperty, null, shortcut, null) as string;
                string args = scType.InvokeMember("Arguments", BindingFlags.GetProperty, null, shortcut, null) as string;

                if (!string.IsNullOrEmpty(target)) hedefExe = target;
                if (!string.IsNullOrEmpty(args)) argumanlar = args;
            }
            catch { }
        }

        public static void ProgramCalistir(string hedef, bool yoneticiOlarak = false)
        {
            if (string.IsNullOrEmpty(hedef)) return;

            try
            {
                // Web URL kontrolü (http:// veya https://)
                if (hedef.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    hedef.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    Process.Start(new ProcessStartInfo(hedef) { UseShellExecute = true });
                    return;
                }

                // 1. WhatsApp kontrolü (UWP arka plan ve protokol uyandırma)
                if (hedef.IndexOf("whatsapp", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo("whatsapp:") { UseShellExecute = true });
                        return;
                    }
                    catch { }

                    string masaustuLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "WhatsApp.lnk");
                    if (File.Exists(masaustuLnk))
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo(masaustuLnk) { UseShellExecute = true });
                            return;
                        }
                        catch { }
                    }

                    try
                    {
                        ProcessStartInfo cmdPsi = new ProcessStartInfo("cmd.exe", "/c start \"\" \"whatsapp:\"")
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false,
                            WindowStyle = ProcessWindowStyle.Hidden
                        };
                        Process.Start(cmdPsi);
                        return;
                    }
                    catch { }

                    Process.Start("explorer.exe", "\"shell:AppsFolder\\5319275A.WhatsAppDesktop_cv1g1gvanyjgm!App\"");
                    return;
                }

                // 2. Microsoft Yönetim Konsolu (.msc) araçları (Hizmetler, Aygıt Yöneticisi vb.)
                if (hedef.EndsWith(".msc", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        ProcessStartInfo mscPsi = new ProcessStartInfo("mmc.exe", "\"" + hedef + "\"")
                        {
                            UseShellExecute = true,
                            Verb = yoneticiOlarak ? "runas" : ""
                        };
                        Process.Start(mscPsi);
                        return;
                    }
                    catch (System.ComponentModel.Win32Exception)
                    {
                        try
                        {
                            ProcessStartInfo mscAdminPsi = new ProcessStartInfo("mmc.exe", "\"" + hedef + "\"")
                            {
                                UseShellExecute = true,
                                Verb = "runas"
                            };
                            Process.Start(mscAdminPsi);
                            return;
                        }
                        catch { }
                    }
                    catch { }

                    try
                    {
                        ProcessStartInfo cmdPsi = new ProcessStartInfo("cmd.exe", "/c start mmc.exe \"" + hedef + "\"")
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false,
                            WindowStyle = ProcessWindowStyle.Hidden
                        };
                        Process.Start(cmdPsi);
                        return;
                    }
                    catch { }
                }

                // 3. shell::: veya shell: klasörleri (Aygıtlar ve Yazıcılar, Bu Bilgisayar vb.)
                if (hedef.StartsWith("shell:::", StringComparison.OrdinalIgnoreCase) ||
                    hedef.StartsWith("shell:", StringComparison.OrdinalIgnoreCase))
                {
                    // Windows 11 Aygıtlar ve Yazıcılar CLSID düzeltmesi ve özel yürütmesi
                    if (hedef.IndexOf("A8A91A42", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        hedef.IndexOf("A8A91A66", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        hedef.IndexOf("printers", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        try
                        {
                            Process.Start("explorer.exe", "shell:::{A8A91A66-3A7D-4424-8D24-04E180695C7A}");
                            return;
                        }
                        catch { }

                        try
                        {
                            Process.Start("control.exe", "printers");
                            return;
                        }
                        catch { }

                        try
                        {
                            Process.Start(new ProcessStartInfo("ms-settings:printers") { UseShellExecute = true });
                            return;
                        }
                        catch { }
                    }

                    try
                    {
                        Process.Start("explorer.exe", hedef);
                        return;
                    }
                    catch
                    {
                        ProcessStartInfo cmdPsi = new ProcessStartInfo("cmd.exe", "/c start \"\" explorer.exe " + hedef)
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false,
                            WindowStyle = ProcessWindowStyle.Hidden
                        };
                        Process.Start(cmdPsi);
                        return;
                    }
                }

                // 4. Denetim Masası eklentileri (.cpl)
                if (hedef.EndsWith(".cpl", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        ProcessStartInfo cplPsi = new ProcessStartInfo("control.exe", "\"" + hedef + "\"")
                        {
                            UseShellExecute = true,
                            Verb = yoneticiOlarak ? "runas" : ""
                        };
                        Process.Start(cplPsi);
                        return;
                    }
                    catch { }
                }

                // 5. Windows Ayarlar protokolleri (ms-settings:...)
                if (hedef.StartsWith("ms-settings:", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        ProcessStartInfo psi = new ProcessStartInfo(hedef) { UseShellExecute = true };
                        Process.Start(psi);
                        return;
                    }
                    catch { }
                }

                // 6. AUMID Store uygulamaları
                if (hedef.Contains("!") && !hedef.Contains("\\") && !hedef.Contains("/"))
                {
                    try
                    {
                        ProcessStartInfo cmdPsi = new ProcessStartInfo("cmd.exe", "/c start \"\" \"shell:AppsFolder\\" + hedef + "\"")
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false,
                            WindowStyle = ProcessWindowStyle.Hidden
                        };
                        Process.Start(cmdPsi);
                        return;
                    }
                    catch
                    {
                        Process.Start("explorer.exe", "\"shell:AppsFolder\\" + hedef + "\"");
                        return;
                    }
                }

                // 7. Kısayol (.lnk) çözümleme (Yönetici yetkisi gerektiğinde hedefe doğrudan runas uygulanabilmesi için)
                string calistirilacakHedef = hedef;
                string argumanlar = "";
                if (hedef.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                {
                    string cozulenHedef, cozulenArg;
                    KisayolBilgisiAl(hedef, out cozulenHedef, out cozulenArg);
                    if (!string.IsNullOrEmpty(cozulenHedef))
                    {
                        calistirilacakHedef = cozulenHedef;
                        argumanlar = cozulenArg ?? "";
                    }
                }

                // 8. Komut İstemi veya PowerShell doğrudan hedefi
                string dosyaAdi = "";
                try { dosyaAdi = Path.GetFileName(calistirilacakHedef); } catch { }
                if (string.Equals(calistirilacakHedef, "cmd", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(calistirilacakHedef, "cmd.exe", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(dosyaAdi, "cmd.exe", StringComparison.OrdinalIgnoreCase))
                {
                    ProcessStartInfo cmdPsi = new ProcessStartInfo("cmd.exe")
                    {
                        UseShellExecute = true,
                        Verb = yoneticiOlarak ? "runas" : ""
                    };
                    if (!string.IsNullOrEmpty(argumanlar)) cmdPsi.Arguments = argumanlar;
                    Process.Start(cmdPsi);
                    return;
                }

                if (string.Equals(calistirilacakHedef, "powershell", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(calistirilacakHedef, "powershell.exe", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(dosyaAdi, "powershell.exe", StringComparison.OrdinalIgnoreCase))
                {
                    ProcessStartInfo psPsi = new ProcessStartInfo("powershell.exe")
                    {
                        UseShellExecute = true,
                        Verb = yoneticiOlarak ? "runas" : ""
                    };
                    if (!string.IsNullOrEmpty(argumanlar)) psPsi.Arguments = argumanlar;
                    Process.Start(psPsi);
                    return;
                }

                // 9. Standart Win32 exe, lnk, bat, cmd, ps1, dosya veya klasör
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo(calistirilacakHedef)
                    {
                        UseShellExecute = true,
                        Verb = yoneticiOlarak ? "runas" : ""
                    };
                    if (!string.IsNullOrEmpty(argumanlar))
                    {
                        psi.Arguments = argumanlar;
                    }
                    Process.Start(psi);
                    return;
                }
                catch (System.ComponentModel.Win32Exception wEx)
                {
                    // 1223: Kullanıcı UAC onayını iptal etti (ERROR_CANCELLED)
                    if (wEx.NativeErrorCode == 1223) return;

                    // 740: Yönetici yükseltmesi gerekiyor (ERROR_ELEVATION_REQUIRED) veya yönetici olarak istendi
                    if (yoneticiOlarak || wEx.NativeErrorCode == 740 || wEx.ErrorCode == unchecked((int)0x800702E4))
                    {
                        try
                        {
                            ProcessStartInfo adminPsi = new ProcessStartInfo(calistirilacakHedef)
                            {
                                UseShellExecute = true,
                                Verb = "runas"
                            };
                            if (!string.IsNullOrEmpty(argumanlar)) adminPsi.Arguments = argumanlar;
                            Process.Start(adminPsi);
                            return;
                        }
                        catch { }

                        // PowerShell Start-Process -Verb RunAs ile alternatif yükseltme dene
                        try
                        {
                            string psCmd = "Start-Process -FilePath '" + calistirilacakHedef.Replace("'", "''") + "' -Verb RunAs";
                            if (!string.IsNullOrEmpty(argumanlar))
                            {
                                psCmd = "Start-Process -FilePath '" + calistirilacakHedef.Replace("'", "''") + "' -ArgumentList '" + argumanlar.Replace("'", "''") + "' -Verb RunAs";
                            }
                            ProcessStartInfo psElevated = new ProcessStartInfo("powershell.exe", "-NoProfile -WindowStyle Hidden -Command \"" + psCmd + "\"")
                            {
                                CreateNoWindow = true,
                                UseShellExecute = false,
                                WindowStyle = ProcessWindowStyle.Hidden
                            };
                            Process.Start(psElevated);
                            return;
                        }
                        catch { }
                    }

                    // cmd.exe /c start ile evrensel başlatmayı dene (sadece normal çalıştırma için)
                    if (!yoneticiOlarak)
                    {
                        ProcessStartInfo cmdPsi = new ProcessStartInfo("cmd.exe", "/c start \"\" \"" + calistirilacakHedef + "\"")
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false,
                            WindowStyle = ProcessWindowStyle.Hidden
                        };
                        Process.Start(cmdPsi);
                    }
                }
            }
            catch (Exception ex)
            {
                if (!yoneticiOlarak)
                {
                    try
                    {
                        ProcessStartInfo cmdPsi = new ProcessStartInfo("cmd.exe", "/c start \"\" \"" + hedef + "\"")
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false,
                            WindowStyle = ProcessWindowStyle.Hidden
                        };
                        Process.Start(cmdPsi);
                    }
                    catch
                    {
                        MessageBox.Show("Program başlatılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private static readonly Dictionary<string, Bitmap> IkonOnbellegi = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);

        public static readonly string GruplarDosyasi = Path.Combine(Program.AppFolder, "gruplar.txt");
        public static readonly string ProgramGruplariDosyasi = Path.Combine(Program.AppFolder, "program_gruplari.txt");

        public static List<string> GruplariYukle()
        {
            List<string> liste = new List<string>();
            try
            {
                if (File.Exists(GruplarDosyasi))
                {
                    foreach (string s in File.ReadAllLines(GruplarDosyasi))
                    {
                        string t = (s ?? "").Trim();
                        if (!string.IsNullOrEmpty(t) && !liste.Exists(x => string.Equals(x, t, StringComparison.OrdinalIgnoreCase)))
                        {
                            liste.Add(t);
                        }
                    }
                }
            }
            catch { }
            return liste;
        }

        public static void GruplariKaydet(List<string> gruplar)
        {
            try
            {
                string dir = Path.GetDirectoryName(GruplarDosyasi);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllLines(GruplarDosyasi, gruplar ?? new List<string>());
            }
            catch { }
        }

        public static Dictionary<string, string> ProgramGruplariniYukle()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (File.Exists(ProgramGruplariDosyasi))
                {
                    foreach (string s in File.ReadAllLines(ProgramGruplariDosyasi))
                    {
                        if (string.IsNullOrWhiteSpace(s)) continue;
                        int sep = s.LastIndexOf('|');
                        if (sep > 0)
                        {
                            string key = s.Substring(0, sep).Trim();
                            string grp = s.Substring(sep + 1).Trim();
                            if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(grp))
                            {
                                map[key] = grp;
                            }
                        }
                    }
                }
            }
            catch { }
            return map;
        }

        public static void ProgramGrubuAta(string anahtar, string grupAdi)
        {
            if (string.IsNullOrEmpty(anahtar)) return;
            var map = ProgramGruplariniYukle();
            if (string.IsNullOrWhiteSpace(grupAdi)) map.Remove(anahtar);
            else map[anahtar] = grupAdi.Trim();
            try
            {
                string dir = Path.GetDirectoryName(ProgramGruplariDosyasi);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                List<string> lines = new List<string>();
                foreach (var kv in map) lines.Add(kv.Key + "|" + kv.Value);
                File.WriteAllLines(ProgramGruplariDosyasi, lines);
            }
            catch { }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        private static extern void SHCreateItemFromParsingName(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPath,
            IntPtr pbc,
            [MarshalAs(UnmanagedType.LPStruct)] Guid riid,
            [MarshalAs(UnmanagedType.Interface)] out IShellItemImageFactory ppv);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        [ComImport]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        [Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
        private interface IShellItemImageFactory
        {
            [PreserveSig]
            int GetImage(SIZE size, int flags, out IntPtr phbm);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SIZE
        {
            public int cx;
            public int cy;
            public SIZE(int cx, int cy) { this.cx = cx; this.cy = cy; }
        }

        private static Bitmap ShellAppsFolderIkonuGetir(string shellYol)
        {
            try
            {
                IShellItemImageFactory factory;
                SHCreateItemFromParsingName(shellYol, IntPtr.Zero, typeof(IShellItemImageFactory).GUID, out factory);
                if (factory != null)
                {
                    IntPtr hBitmap = IntPtr.Zero;
                    // SIIGBF_BIGGERSIZEOK (0x01) | SIIGBF_ICONONLY (0x04) = 0x05
                    int hr = factory.GetImage(new SIZE(32, 32), 0x05, out hBitmap);
                    if (hr == 0 && hBitmap != IntPtr.Zero)
                    {
                        try
                        {
                            using (Bitmap bmp = Image.FromHbitmap(hBitmap))
                            {
                                return new Bitmap(bmp);
                            }
                        }
                        finally
                        {
                            DeleteObject(hBitmap);
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        public static Bitmap IkonGetir(string ozelIkonYolu, string varsayilanHedef)
        {
            string key = (ozelIkonYolu ?? "") + "|" + (varsayilanHedef ?? "");
            lock (IkonOnbellegi)
            {
                if (IkonOnbellegi.TryGetValue(key, out Bitmap cached) && cached != null)
                {
                    return cached;
                }
            }

            Bitmap sonuc = null;

            if (!string.IsNullOrEmpty(ozelIkonYolu) && File.Exists(ozelIkonYolu))
            {
                sonuc = DosyadanIkonYukle(ozelIkonYolu);
            }

            if (sonuc == null && !string.IsNullOrEmpty(varsayilanHedef))
            {
                if (varsayilanHedef.IndexOf("whatsapp", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sonuc = WhatsAppIkonuCiz();
                }
                else if (varsayilanHedef.IndexOf("A8A91A", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         varsayilanHedef.IndexOf("yazıcı", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         varsayilanHedef.IndexOf("yazici", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         varsayilanHedef.IndexOf("printer", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         varsayilanHedef.IndexOf("devicecenter", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sonuc = DosyadanIkonYukle(@"C:\Windows\System32\DeviceCenter.dll") ?? YaziciIkonuCiz();
                }
                else if (varsayilanHedef.IndexOf("control.exe", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         varsayilanHedef.IndexOf("denetim", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sonuc = DosyadanIkonYukle(@"C:\Windows\System32\control.exe") ?? DenetimMasasiIkonuCiz();
                }
                else if (varsayilanHedef.IndexOf("spotify", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sonuc = SpotifyIkonuCiz();
                }
                else if (varsayilanHedef.IndexOf("calculator", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         varsayilanHedef.IndexOf("hesap", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sonuc = HesapMakinesiIkonuCiz();
                }
                else if (varsayilanHedef.IndexOf("settings", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         varsayilanHedef.IndexOf("ayar", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sonuc = AyarlarIkonuCiz();
                }
                else if (varsayilanHedef.IndexOf("store", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         varsayilanHedef.IndexOf("magaza", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sonuc = MagazaIkonuCiz();
                }
                else if (varsayilanHedef.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    varsayilanHedef.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    sonuc = WebIkonuCiz();
                }
                else if (Directory.Exists(varsayilanHedef))
                {
                    sonuc = DosyadanIkonYukle(@"C:\Windows\explorer.exe");
                }
                else if (File.Exists(varsayilanHedef))
                {
                    sonuc = DosyadanIkonYukle(varsayilanHedef);
                }
                else if (varsayilanHedef.StartsWith("shell:AppsFolder\\", StringComparison.OrdinalIgnoreCase))
                {
                    sonuc = ShellAppsFolderIkonuGetir(varsayilanHedef) ?? MagazaIkonuCiz();
                }
            }

            if (sonuc == null)
            {
                sonuc = VarsayilanIkonCiz();
            }

            lock (IkonOnbellegi)
            {
                IkonOnbellegi[key] = sonuc;
            }

            return sonuc;
        }

        public static void OnbellegiTemizle()
        {
            lock (IkonOnbellegi)
            {
                IkonOnbellegi.Clear();
            }
        }

        private static Bitmap DosyadanIkonYukle(string dosyaYolu)
        {
            try
            {
                if (string.IsNullOrEmpty(dosyaYolu) || !File.Exists(dosyaYolu)) return null;

                string ext = Path.GetExtension(dosyaYolu).ToLowerInvariant();

                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp")
                {
                    byte[] bytes = File.ReadAllBytes(dosyaYolu);
                    using (MemoryStream ms = new MemoryStream(bytes))
                    using (Image img = Image.FromStream(ms))
                    {
                        return Olcekle24x24(img);
                    }
                }
                else if (ext == ".ico")
                {
                    byte[] bytes = File.ReadAllBytes(dosyaYolu);

                    // 1. PNG sıkıştırmalı modern ICO kontrolü
                    if (bytes.Length > 22 && bytes[22] == 0x89 && bytes[23] == 0x50 && bytes[24] == 0x4E && bytes[25] == 0x47)
                    {
                        try
                        {
                            using (MemoryStream ms = new MemoryStream(bytes, 22, bytes.Length - 22))
                            using (Image img = Image.FromStream(ms))
                            {
                                return Olcekle24x24(img);
                            }
                        }
                        catch { }
                    }

                    // 2. Win32 HICON üzerinden yükle
                    try
                    {
                        using (Icon ico = new Icon(dosyaYolu))
                        {
                            using (Bitmap b = Bitmap.FromHicon(ico.Handle))
                            {
                                return Olcekle24x24(b);
                            }
                        }
                    }
                    catch { }

                    // 3. Standart Icon yükleyici
                    try
                    {
                        using (Icon ico = new Icon(dosyaYolu, new Size(24, 24)))
                        {
                            return new Bitmap(ico.ToBitmap(), new Size(24, 24));
                        }
                    }
                    catch { }
                }
                else
                {
                    try
                    {
                        using (Icon ico = DllVeyaExedenIkonCikar(dosyaYolu, true))
                        {
                            if (ico != null)
                            {
                                try
                                {
                                    using (Bitmap b = Bitmap.FromHicon(ico.Handle))
                                    {
                                        return Olcekle24x24(b);
                                    }
                                }
                                catch
                                {
                                    return Olcekle24x24(ico.ToBitmap());
                                }
                            }
                        }
                    }
                    catch { }

                    using (Icon ico = Icon.ExtractAssociatedIcon(dosyaYolu))
                    {
                        if (ico != null)
                        {
                            try
                            {
                                using (Bitmap b = Bitmap.FromHicon(ico.Handle))
                                {
                                    return Olcekle24x24(b);
                                }
                            }
                            catch
                            {
                                return new Bitmap(ico.ToBitmap(), new Size(24, 24));
                            }
                        }
                    }
                }
            }
            catch { }

            return null;
        }

        private static Bitmap Olcekle24x24(Image img)
        {
            Bitmap hedef = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(hedef))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(img, new Rectangle(0, 0, 24, 24));
            }
            return hedef;
        }

        public static Bitmap VarsayilanIkonCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(0, 120, 212)))
                {
                    g.FillEllipse(b, 2, 2, 20, 20);
                }

                using (Pen p = new Pen(Color.White, 2))
                {
                    g.DrawEllipse(p, 6, 6, 12, 12);
                }
            }
            return bmp;
        }

        public static Bitmap WebIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(16, 130, 100)))
                {
                    g.FillEllipse(b, 2, 2, 20, 20);
                }

                using (Pen p = new Pen(Color.White, 1.8f))
                {
                    g.DrawEllipse(p, 5, 5, 14, 14);
                    g.DrawLine(p, 5, 12, 19, 12);
                    g.DrawEllipse(p, 8, 5, 8, 14);
                }
            }
            return bmp;
        }

        public static Bitmap WhatsAppIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(37, 211, 102)))
                {
                    g.FillEllipse(b, 2, 2, 20, 20);
                }

                using (SolidBrush wb = new SolidBrush(Color.White))
                {
                    g.FillEllipse(wb, 6, 6, 12, 11);
                    Point[] kuyruk = new Point[] {
                        new Point(6, 13),
                        new Point(4, 18),
                        new Point(9, 16)
                    };
                    g.FillPolygon(wb, kuyruk);
                }

                using (SolidBrush gb = new SolidBrush(Color.FromArgb(37, 211, 102)))
                {
                    g.FillEllipse(gb, 8, 8, 8, 7);
                }
            }
            return bmp;
        }

        public static Bitmap SpotifyIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(29, 185, 84)))
                {
                    g.FillEllipse(b, 2, 2, 20, 20);
                }

                using (Pen p = new Pen(Color.FromArgb(20, 20, 20), 1.8f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    g.DrawArc(p, 6, 6, 12, 7, 200, 140);
                    g.DrawArc(p, 7, 9, 10, 6, 200, 140);
                    g.DrawArc(p, 8, 12, 8, 5, 200, 140);
                }
            }
            return bmp;
        }

        public static Bitmap HesapMakinesiIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(0, 120, 212)))
                {
                    using (GraphicsPath path = YuvarlakDikdortgen(2, 2, 20, 20, 4))
                    {
                        g.FillPath(b, path);
                    }
                }

                using (SolidBrush wb = new SolidBrush(Color.White))
                using (Pen p = new Pen(Color.White, 1.8f))
                {
                    g.FillRectangle(wb, 6, 5, 12, 4);

                    g.DrawLine(p, 8, 12, 11, 12);
                    g.DrawLine(p, 9.5f, 10.5f, 9.5f, 13.5f);

                    g.DrawLine(p, 14, 12, 17, 12);

                    g.DrawLine(p, 8, 17, 16, 17);
                    g.DrawLine(p, 8, 19, 16, 19);
                }
            }
            return bmp;
        }

        public static Bitmap MagazaIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(130, 45, 190)))
                {
                    using (GraphicsPath path = YuvarlakDikdortgen(2, 2, 20, 20, 4))
                    {
                        g.FillPath(b, path);
                    }
                }

                using (Pen p = new Pen(Color.White, 1.8f))
                {
                    g.DrawArc(p, 8, 4, 8, 6, 180, 180);
                    g.DrawRectangle(p, 6, 7, 12, 12);
                }
            }
            return bmp;
        }

        public static Bitmap AyarlarIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(70, 75, 90)))
                {
                    g.FillEllipse(b, 2, 2, 20, 20);
                }

                using (Pen p = new Pen(Color.White, 2f))
                {
                    g.DrawEllipse(p, 8, 8, 8, 8);
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = i * Math.PI / 4.0;
                        float x1 = 12f + (float)(Math.Cos(angle) * 7.5);
                        float y1 = 12f + (float)(Math.Sin(angle) * 7.5);
                        float x2 = 12f + (float)(Math.Cos(angle) * 10);
                        float y2 = 12f + (float)(Math.Sin(angle) * 10);
                        g.DrawLine(p, x1, y1, x2, y2);
                    }
                }
            }
            return bmp;
        }

        public static Bitmap YaziciIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(0, 130, 200)))
                {
                    using (GraphicsPath path = YuvarlakDikdortgen(2, 2, 20, 20, 4))
                    {
                        g.FillPath(b, path);
                    }
                }

                using (SolidBrush wb = new SolidBrush(Color.White))
                using (Pen p = new Pen(Color.FromArgb(0, 130, 200), 1f))
                {
                    g.FillRectangle(wb, 7, 5, 10, 4);

                    using (GraphicsPath body = YuvarlakDikdortgen(5, 8, 14, 8, 2))
                    {
                        g.FillPath(wb, body);
                    }

                    g.FillRectangle(wb, 7, 14, 10, 5);
                    g.DrawLine(p, 9, 16, 15, 16);
                }

                using (SolidBrush led = new SolidBrush(Color.FromArgb(0, 230, 120)))
                {
                    g.FillEllipse(led, 15, 10, 2, 2);
                }
            }
            return bmp;
        }

        public static Bitmap DenetimMasasiIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush b = new SolidBrush(Color.FromArgb(50, 100, 180)))
                {
                    using (GraphicsPath path = YuvarlakDikdortgen(2, 2, 20, 20, 4))
                    {
                        g.FillPath(b, path);
                    }
                }

                using (Pen p = new Pen(Color.White, 1.8f))
                using (SolidBrush wb = new SolidBrush(Color.White))
                {
                    g.DrawLine(p, 6, 8, 18, 8);
                    g.FillRectangle(wb, 9, 6, 3, 4);

                    g.DrawLine(p, 6, 12, 18, 12);
                    g.FillRectangle(wb, 14, 10, 3, 4);

                    g.DrawLine(p, 6, 16, 18, 16);
                    g.FillRectangle(wb, 8, 14, 3, 4);
                }
            }
            return bmp;
        }

        public static GraphicsPath YuvarlakDikdortgen(int x, int y, int width, int height, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + width - d, y, d, d, 270, 90);
            path.AddArc(x + width - d, y + height - d, d, d, 0, 90);
            path.AddArc(x, y + height - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static string ProgramDosyaYoluBul(string klasor, string progAdi)
        {
            if (string.IsNullOrEmpty(klasor) || string.IsNullOrEmpty(progAdi)) return "";
            string urlYol = Path.Combine(klasor, progAdi + ".url");
            if (File.Exists(urlYol)) return urlYol;
            string lnkYol = Path.Combine(klasor, progAdi + ".lnk");
            if (File.Exists(lnkYol)) return lnkYol;
            return urlYol;
        }

        public static List<MagazaUygulamaBilgisi> TumMagazaUygulamalariniGetir()
        {
            List<MagazaUygulamaBilgisi> liste = new List<MagazaUygulamaBilgisi>();
            HashSet<string> eklenenler = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var sistemAraclari = new[]
            {
                new { Ad = "Aygıtlar ve Yazıcılar (Klasik)", Hedef = "shell:::{A8A91A66-3A7D-4424-8D24-04E180695C7A}", Ikon = @"C:\Windows\System32\DeviceCenter.dll" },
                new { Ad = "Yazıcılar ve Tarayıcılar (Ayarlar)", Hedef = "ms-settings:printers", Ikon = @"C:\Windows\System32\DeviceCenter.dll" },
                new { Ad = "Aygıt Yöneticisi", Hedef = "devmgmt.msc", Ikon = @"C:\Windows\System32\devmgmt.msc" },
                new { Ad = "Denetim Masası", Hedef = "control.exe", Ikon = @"C:\Windows\System32\control.exe" },
                new { Ad = "Ağ Bağlantıları", Hedef = "ncpa.cpl", Ikon = @"C:\Windows\System32\ncpa.cpl" },
                new { Ad = "Programlar ve Özellikler", Hedef = "appwiz.cpl", Ikon = @"C:\Windows\System32\appwiz.cpl" },
                new { Ad = "Görev Yöneticisi", Hedef = "taskmgr.exe", Ikon = @"C:\Windows\System32\taskmgr.exe" },
                new { Ad = "Kayıt Defteri Düzenleyicisi", Hedef = @"C:\Windows\regedit.exe", Ikon = @"C:\Windows\regedit.exe" },
                new { Ad = "Bilgisayar Yönetimi", Hedef = "compmgmt.msc", Ikon = @"C:\Windows\System32\compmgmt.msc" },
                new { Ad = "Disk Yönetimi", Hedef = "diskmgmt.msc", Ikon = @"C:\Windows\System32\diskmgmt.msc" },
                new { Ad = "Hizmetler", Hedef = "services.msc", Ikon = @"C:\Windows\System32\filemgmt.dll" },
                new { Ad = "Disk Temizleme", Hedef = "cleanmgr.exe", Ikon = @"C:\Windows\System32\cleanmgr.exe" },
                new { Ad = "Olay Görüntüleyicisi", Hedef = "eventvwr.msc", Ikon = @"C:\Windows\System32\eventvwr.msc" },
                new { Ad = "Güç Seçenekleri", Hedef = "powercfg.cpl", Ikon = @"C:\Windows\System32\powercfg.cpl" },
                new { Ad = "Ses Ayarları", Hedef = "mmsys.cpl", Ikon = @"C:\Windows\System32\mmsys.cpl" },
                new { Ad = "Bluetooth ve Cihazlar", Hedef = "ms-settings:bluetooth", Ikon = @"C:\Windows\System32\DeviceCenter.dll" },
                new { Ad = "Windows Ayarları", Hedef = "ms-settings:", Ikon = @"C:\Windows\System32\control.exe" },
                new { Ad = "Komut İstemi (CMD)", Hedef = "cmd.exe", Ikon = @"C:\Windows\System32\cmd.exe" },
                new { Ad = "Windows PowerShell", Hedef = "powershell.exe", Ikon = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe" }
            };

            foreach (var arac in sistemAraclari)
            {
                if (!eklenenler.Contains(arac.Ad))
                {
                    eklenenler.Add(arac.Ad);
                    liste.Add(new MagazaUygulamaBilgisi { Ad = arac.Ad, AppId = arac.Hedef, IkonYolu = arac.Ikon });
                }
            }

            try
            {
                Type shellType = Type.GetTypeFromProgID("Shell.Application");
                if (shellType == null)
                {
                    liste.Sort((a, b) => string.Compare(a.Ad, b.Ad, StringComparison.CurrentCultureIgnoreCase));
                    return liste;
                }

                object shell = Activator.CreateInstance(shellType);
                object folder = shellType.InvokeMember("NameSpace", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { "shell:AppsFolder" });
                if (folder == null)
                {
                    liste.Sort((a, b) => string.Compare(a.Ad, b.Ad, StringComparison.CurrentCultureIgnoreCase));
                    return liste;
                }

                Type folderType = folder.GetType();
                object items = folderType.InvokeMember("Items", System.Reflection.BindingFlags.InvokeMethod, null, folder, null);
                System.Collections.IEnumerable enumerable = items as System.Collections.IEnumerable;
                if (enumerable == null)
                {
                    liste.Sort((a, b) => string.Compare(a.Ad, b.Ad, StringComparison.CurrentCultureIgnoreCase));
                    return liste;
                }

                foreach (object item in enumerable)
                {
                    try
                    {
                        Type itemType = item.GetType();
                        string name = itemType.InvokeMember("Name", System.Reflection.BindingFlags.GetProperty, null, item, null) as string;
                        string path = itemType.InvokeMember("Path", System.Reflection.BindingFlags.GetProperty, null, item, null) as string;

                        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(path)) continue;

                        string trimmedName = name.Trim();
                        string trimmedPath = path.Trim();

                        if (trimmedPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                            trimmedPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) continue;

                        if (trimmedPath.StartsWith("{") && trimmedPath.EndsWith("}")) continue;
                        if (trimmedPath.IndexOf("Microsoft.AutoGenerated", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                        if (trimmedName.StartsWith("uninstall", StringComparison.OrdinalIgnoreCase) ||
                            trimmedName.StartsWith("kaldır", StringComparison.OrdinalIgnoreCase) ||
                            trimmedName.IndexOf("kaldır", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            trimmedName.IndexOf("uninstall", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            trimmedPath.IndexOf("unins", StringComparison.OrdinalIgnoreCase) >= 0) continue;

                        string cozulmusPath = trimmedPath;
                        if (trimmedPath.StartsWith("{"))
                        {
                            cozulmusPath = BilinenKlasorYolunuCoz(trimmedPath);
                            if (!File.Exists(cozulmusPath)) continue;
                        }

                        if (!eklenenler.Contains(trimmedName))
                        {
                            eklenenler.Add(trimmedName);
                            liste.Add(new MagazaUygulamaBilgisi { Ad = trimmedName, AppId = cozulmusPath });
                        }
                    }
                    catch { }
                }

                liste.Sort((a, b) => string.Compare(a.Ad, b.Ad, StringComparison.CurrentCultureIgnoreCase));
            }
            catch { }

            return liste;
        }

        public static void UrlDosyasiOku(string urlDosyasi, out string hedef, out string ikon)
        {
            hedef = "";
            ikon = "";
            if (!File.Exists(urlDosyasi)) return;

            try
            {
                string[] satirlar = File.ReadAllLines(urlDosyasi);
                foreach (string s in satirlar)
                {
                    string trimmed = s.Trim();
                    if (trimmed.StartsWith("Target=", StringComparison.OrdinalIgnoreCase))
                    {
                        hedef = trimmed.Substring(7).Trim();
                    }
                    else if (trimmed.StartsWith("CustomIcon=", StringComparison.OrdinalIgnoreCase))
                    {
                        ikon = trimmed.Substring(11).Trim();
                    }
                    else if (string.IsNullOrEmpty(hedef) && trimmed.StartsWith("URL=file:///", StringComparison.OrdinalIgnoreCase))
                    {
                        hedef = Uri.UnescapeDataString(trimmed.Substring(11).Replace('/', '\\'));
                    }
                    else if (string.IsNullOrEmpty(hedef) && trimmed.StartsWith("URL=", StringComparison.OrdinalIgnoreCase))
                    {
                        hedef = trimmed.Substring(4).Trim();
                    }
                }
            }
            catch { }
        }

        public static void UrlDosyasiYaz(string urlDosyasi, string hedef, string ikon)
        {
            string icerik = "[InternetShortcut]\r\n" +
                            "Target=" + (hedef ?? "") + "\r\n" +
                            "URL=" + (hedef ?? "") + "\r\n" +
                            (string.IsNullOrEmpty(ikon) ? "" : "CustomIcon=" + ikon + "\r\n");
            File.WriteAllText(urlDosyasi, icerik);

            lock (IkonOnbellegi)
            {
                IkonOnbellegi.Clear();
            }
        }

        public static string KategoriIkonYoluGetir(string kategoriKlasoru)
        {
            if (string.IsNullOrEmpty(kategoriKlasoru) || !Directory.Exists(kategoriKlasoru)) return "";
            string cfg = Path.Combine(kategoriKlasoru, "kategori.cfg");
            if (File.Exists(cfg))
            {
                try
                {
                    string yol = File.ReadAllText(cfg).Trim();
                    if (File.Exists(yol)) return yol;
                }
                catch { }
            }
            return "";
        }

        public static List<string> SiraliKategorileriGetir(string baseDir)
        {
            List<string> sonuc = new List<string>();
            if (string.IsNullOrEmpty(baseDir) || !Directory.Exists(baseDir)) return sonuc;

            string[] mevcutKlasorler = Directory.GetDirectories(baseDir);
            Dictionary<string, string> klasorMap = new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase);
            foreach (string k in mevcutKlasorler)
            {
                string ad = Path.GetFileName(k);
                if (!string.IsNullOrEmpty(ad))
                {
                    klasorMap[ad] = k;
                }
            }

            string siraDosyasi = Path.Combine(baseDir, "sira.cfg");
            if (File.Exists(siraDosyasi))
            {
                try
                {
                    string[] satirlar = File.ReadAllLines(siraDosyasi);
                    foreach (string satir in satirlar)
                    {
                        string ad = (satir ?? "").Trim();
                        if (!string.IsNullOrEmpty(ad) && klasorMap.ContainsKey(ad) && !sonuc.Contains(klasorMap[ad]))
                        {
                            sonuc.Add(klasorMap[ad]);
                        }
                    }
                }
                catch { }
            }

            List<string> kalanlar = new List<string>();
            foreach (var kvp in klasorMap)
            {
                if (!sonuc.Contains(kvp.Value))
                {
                    kalanlar.Add(kvp.Value);
                }
            }
            kalanlar.Sort(StringComparer.CurrentCultureIgnoreCase);
            sonuc.AddRange(kalanlar);

            return sonuc;
        }

        public static List<string> SiraliProgramlariGetir(string katKlasor)
        {
            List<string> sonuc = new List<string>();
            if (string.IsNullOrEmpty(katKlasor) || !Directory.Exists(katKlasor)) return sonuc;

            List<string> mevcutDosyalar = new List<string>();
            mevcutDosyalar.AddRange(Directory.GetFiles(katKlasor, "*.url"));
            mevcutDosyalar.AddRange(Directory.GetFiles(katKlasor, "*.lnk"));
            Dictionary<string, string> dosyaMap = new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase);
            foreach (string d in mevcutDosyalar)
            {
                string ad = Path.GetFileNameWithoutExtension(d);
                if (!string.IsNullOrEmpty(ad) && !dosyaMap.ContainsKey(ad))
                {
                    dosyaMap[ad] = d;
                }
            }

            string siraDosyasi = Path.Combine(katKlasor, "sira.cfg");
            if (File.Exists(siraDosyasi))
            {
                try
                {
                    string[] satirlar = File.ReadAllLines(siraDosyasi);
                    foreach (string satir in satirlar)
                    {
                        string ad = (satir ?? "").Trim();
                        if (!string.IsNullOrEmpty(ad) && dosyaMap.ContainsKey(ad) && !sonuc.Contains(dosyaMap[ad]))
                        {
                            sonuc.Add(dosyaMap[ad]);
                        }
                    }
                }
                catch { }
            }

            List<string> kalanlar = new List<string>();
            foreach (var kvp in dosyaMap)
            {
                if (!sonuc.Contains(kvp.Value))
                {
                    kalanlar.Add(kvp.Value);
                }
            }
            kalanlar.Sort(StringComparer.CurrentCultureIgnoreCase);
            sonuc.AddRange(kalanlar);

            return sonuc;
        }

        public static List<AramaOgesi> TumProgramlariGetir(string baseDir)
        {
            List<AramaOgesi> liste = new List<AramaOgesi>();
            try
            {
                if (!Directory.Exists(baseDir)) return liste;
                List<string> kategoriler = SiraliKategorileriGetir(baseDir);
                foreach (string kat in kategoriler)
                {
                    string katAdi = Path.GetFileName(kat);
                    List<string> programlar = SiraliProgramlariGetir(kat);
                    foreach (string progDosya in programlar)
                    {
                        string ad = Path.GetFileNameWithoutExtension(progDosya);
                        string hedef = "";
                        string ozelIkon = "";
                        if (progDosya.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                        {
                            hedef = progDosya;
                        }
                        else
                        {
                            UrlDosyasiOku(progDosya, out hedef, out ozelIkon);
                        }

                        if (!string.IsNullOrEmpty(hedef))
                        {
                            liste.Add(new AramaOgesi
                            {
                                Ad = ad,
                                Kategori = katAdi,
                                DosyaYolu = progDosya,
                                Hedef = hedef,
                                IkonYolu = ozelIkon
                            });
                        }
                    }
                }
            }
            catch { }
            return liste;
        }

        public static void KategoriSirasiniKaydet(string baseDir, IEnumerable<string> kategoriAdlari)
        {
            try
            {
                if (string.IsNullOrEmpty(baseDir) || !Directory.Exists(baseDir)) return;
                string siraDosyasi = Path.Combine(baseDir, "sira.cfg");
                File.WriteAllLines(siraDosyasi, kategoriAdlari);
            }
            catch { }
        }

        public static void ProgramSirasiniKaydet(string katKlasor, IEnumerable<string> programAdlari)
        {
            try
            {
                if (string.IsNullOrEmpty(katKlasor) || !Directory.Exists(katKlasor)) return;
                string siraDosyasi = Path.Combine(katKlasor, "sira.cfg");
                File.WriteAllLines(siraDosyasi, programAdlari);
            }
            catch { }
        }

        public static string GercekIcoOlustur(string kaynakYol, string kayitAdi)
        {
            try
            {
                if (string.IsNullOrEmpty(kaynakYol) || !File.Exists(kaynakYol)) return "";

                string ext = Path.GetExtension(kaynakYol).ToLowerInvariant();
                string hedefIco = Path.Combine(Program.IconCacheDir, kayitAdi + ".ico");

                if (ext == ".ico")
                {
                    if (!string.Equals(kaynakYol, hedefIco, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(kaynakYol, hedefIco, true);
                    }
                    return hedefIco;
                }

                Bitmap kaynakBmp = null;
                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp")
                {
                    using (Image img = Image.FromFile(kaynakYol))
                    {
                        kaynakBmp = new Bitmap(img);
                    }
                }
                else
                {
                    using (Icon ico = Icon.ExtractAssociatedIcon(kaynakYol))
                    {
                        if (ico != null) kaynakBmp = ico.ToBitmap();
                    }
                }

                if (kaynakBmp == null) return "";

                using (kaynakBmp)
                {
                    using (Bitmap b256 = new Bitmap(256, 256, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics g = Graphics.FromImage(b256))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = SmoothingMode.HighQuality;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.Clear(Color.Transparent);

                            float oran = Math.Min(256f / kaynakBmp.Width, 256f / kaynakBmp.Height);
                            int yeniW = (int)(kaynakBmp.Width * oran);
                            int yeniH = (int)(kaynakBmp.Height * oran);
                            int posX = (256 - yeniW) / 2;
                            int posY = (256 - yeniH) / 2;

                            g.DrawImage(kaynakBmp, posX, posY, yeniW, yeniH);
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            b256.Save(ms, ImageFormat.Png);
                            byte[] pngBytes = ms.ToArray();

                            using (FileStream fs = new FileStream(hedefIco, FileMode.Create))
                            using (BinaryWriter bw = new BinaryWriter(fs))
                            {
                                bw.Write((ushort)0);
                                bw.Write((ushort)1);
                                bw.Write((ushort)1);

                                bw.Write((byte)0);
                                bw.Write((byte)0);
                                bw.Write((byte)0);
                                bw.Write((byte)0);
                                bw.Write((ushort)1);
                                bw.Write((ushort)32);
                                bw.Write((uint)pngBytes.Length);
                                bw.Write((uint)22);

                                bw.Write(pngBytes);
                            }
                        }
                    }
                }

                return hedefIco;
            }
            catch
            {
                return "";
            }
        }

        public static void MasaustuKisayolOlustur(string kisayolTamYol, string hedefExe, string ikonYolu, string argumanlar = "")
        {
            try
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null) return;

                object shell = Activator.CreateInstance(shellType);
                object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { kisayolTamYol });
                Type scType = shortcut.GetType();

                scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { hedefExe });
                scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { Path.GetDirectoryName(hedefExe) });

                if (!string.IsNullOrEmpty(argumanlar))
                {
                    scType.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { argumanlar });
                }

                if (!string.IsNullOrEmpty(ikonYolu) && File.Exists(ikonYolu))
                {
                    scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { ikonYolu });
                }
                else
                {
                    scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { hedefExe + ",0" });
                }

                scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            }
            catch { }
        }

        public static void BaslangicKisayolGuncelle(bool baslangictaCalistir)
        {
            try
            {
                string startupFolder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                string lnkYolu = Path.Combine(startupFolder, "HizliMenuHotKey.lnk");

                if (baslangictaCalistir)
                {
                    string wscriptExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "wscript.exe");
                    string vbsYolu = Path.Combine(Program.AppFolder, "HizliMenu.vbs");
                    string argumanlar = "\"" + vbsYolu + "\" hotkey";
                    MasaustuKisayolOlustur(lnkYolu, wscriptExe, "shell32.dll,43", argumanlar);
                }
                else
                {
                    if (File.Exists(lnkYolu))
                    {
                        File.Delete(lnkYolu);
                    }
                }
            }
            catch { }
        }

        public static void KlasoruKopyala(string kaynak, string hedef)
        {
            if (!Directory.Exists(hedef)) Directory.CreateDirectory(hedef);
            foreach (string f in Directory.GetFiles(kaynak))
            {
                string hDosya = Path.Combine(hedef, Path.GetFileName(f));
                File.Copy(f, hDosya, true);
            }
            foreach (string d in Directory.GetDirectories(kaynak))
            {
                string hDizin = Path.Combine(hedef, Path.GetFileName(d));
                KlasoruKopyala(d, hDizin);
            }
        }

        public static void YedekAl(string zipDosyaYolu)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "HizliMenu_Backup_" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(tempDir);

                string grupTemp = Path.Combine(tempDir, "Gruplar");
                if (Directory.Exists(Program.BaseDir))
                {
                    KlasoruKopyala(Program.BaseDir, grupTemp);
                }

                string ikonTemp = Path.Combine(tempDir, "Ikonlar");
                if (Directory.Exists(Program.IconCacheDir))
                {
                    KlasoruKopyala(Program.IconCacheDir, ikonTemp);
                }

                string ayarDosyasi = MenuAyarlari.AyarDosyasi;
                if (File.Exists(ayarDosyasi))
                {
                    File.Copy(ayarDosyasi, Path.Combine(tempDir, "ayarlar.cfg"), true);
                }

                string siraDosyasi = Path.Combine(Program.BaseDir, "sira.cfg");
                if (File.Exists(siraDosyasi))
                {
                    File.Copy(siraDosyasi, Path.Combine(tempDir, "sira.cfg"), true);
                }

                if (File.Exists(zipDosyaYolu))
                {
                    File.Delete(zipDosyaYolu);
                }

                ZipFile.CreateFromDirectory(tempDir, zipDosyaYolu);
            }
            finally
            {
                try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
            }
        }

        public static void YedekGeriYukle(string zipDosyaYolu)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "HizliMenu_Restore_" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(tempDir);
                ZipFile.ExtractToDirectory(zipDosyaYolu, tempDir);

                string grupTemp = Path.Combine(tempDir, "Gruplar");
                if (Directory.Exists(grupTemp))
                {
                    KlasoruKopyala(grupTemp, Program.BaseDir);
                }

                string ikonTemp = Path.Combine(tempDir, "Ikonlar");
                if (Directory.Exists(ikonTemp))
                {
                    KlasoruKopyala(ikonTemp, Program.IconCacheDir);
                }

                string ayarTemp = Path.Combine(tempDir, "ayarlar.cfg");
                if (File.Exists(ayarTemp))
                {
                    File.Copy(ayarTemp, MenuAyarlari.AyarDosyasi, true);
                }

                string siraTemp = Path.Combine(tempDir, "sira.cfg");
                if (File.Exists(siraTemp))
                {
                    File.Copy(siraTemp, Path.Combine(Program.BaseDir, "sira.cfg"), true);
                }

                OnbellegiTemizle();
            }
            finally
            {
                try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
            }
        }

        public static string DosyaAdiTemizle(string giris)
        {
            if (string.IsNullOrEmpty(giris)) return "";
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                giris = giris.Replace(c.ToString(), "");
            }
            return giris.Trim();
        }
    }

    public class Windows11ContextMenuStrip : ContextMenuStrip
    {
        private const int CS_DROPSHADOW = 0x00020000;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }
    }

    public class KoyuMenuRenkleri : ProfessionalColorTable
    {
        public static readonly Color ArkaPlan = Color.FromArgb(30, 30, 36);
        public static readonly Color SecimRengi = Color.FromArgb(50, 54, 68);
        public static readonly Color KenarlikRengi = Color.FromArgb(62, 66, 82);
        public static readonly Color AyiriciRengi = Color.FromArgb(56, 60, 74);
        public static readonly Color PasifYaziRengi = Color.FromArgb(130, 134, 148);

        public override Color ToolStripDropDownBackground => ArkaPlan;
        public override Color MenuBorder => KenarlikRengi;
        public override Color MenuItemBorder => Color.Transparent;

        public override Color MenuItemSelected => SecimRengi;
        public override Color MenuItemSelectedGradientBegin => SecimRengi;
        public override Color MenuItemSelectedGradientEnd => SecimRengi;

        public override Color MenuItemPressedGradientBegin => SecimRengi;
        public override Color MenuItemPressedGradientMiddle => SecimRengi;
        public override Color MenuItemPressedGradientEnd => SecimRengi;

        public override Color ImageMarginGradientBegin => ArkaPlan;
        public override Color ImageMarginGradientMiddle => ArkaPlan;
        public override Color ImageMarginGradientEnd => ArkaPlan;
        public override Color ImageMarginRevealedGradientBegin => ArkaPlan;
        public override Color ImageMarginRevealedGradientMiddle => ArkaPlan;
        public override Color ImageMarginRevealedGradientEnd => ArkaPlan;

        public override Color SeparatorDark => AyiriciRengi;
        public override Color SeparatorLight => Color.Transparent;

        public override Color MenuStripGradientBegin => ArkaPlan;
        public override Color MenuStripGradientEnd => ArkaPlan;
    }

    public class Windows11DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public Windows11DarkMenuRenderer() : base(new KoyuMenuRenkleri())
        {
            this.RoundedEdges = true;
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(KoyuMenuRenkleri.ArkaPlan))
            {
                e.Graphics.FillRectangle(b, e.AffectedBounds);
            }
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(KoyuMenuRenkleri.ArkaPlan))
            {
                e.Graphics.FillRectangle(b, e.AffectedBounds);
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen p = new Pen(KoyuMenuRenkleri.KenarlikRengi, 1))
            {
                Rectangle r = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
                e.Graphics.DrawRectangle(p, r);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item is ToolStripMenuItem) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (e.Item.Selected || e.Item.Pressed)
            {
                Rectangle bounds = new Rectangle(4, 2, e.Item.Width - 8, e.Item.Height - 4);
                using (GraphicsPath path = YuvarlakDikdortgen(bounds, 5))
                {
                    using (SolidBrush b = new SolidBrush(KoyuMenuRenkleri.SecimRengi))
                    {
                        g.FillPath(b, path);
                    }
                }
            }
            else
            {
                using (SolidBrush b = new SolidBrush(KoyuMenuRenkleri.ArkaPlan))
                {
                    g.FillRectangle(b, new Rectangle(Point.Empty, e.Item.Size));
                }
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? e.TextColor : KoyuMenuRenkleri.PasifYaziRengi;
            e.TextFont = e.Item.Font;
            e.TextFormat = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

            Rectangle textRect = e.TextRectangle;
            textRect.X += 2;
            TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, textRect, e.TextColor, e.TextFormat);
        }

        protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
        {
            if (e.Image != null)
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
                int y = (e.Item.Height - 24) / 2;
                int x = e.ImageRectangle.X;
                e.Graphics.DrawImage(e.Image, new Rectangle(x, y, 24, 24));
            }
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Point middle = new Point(e.ArrowRectangle.Left + e.ArrowRectangle.Width / 2,
                                     e.ArrowRectangle.Top + e.ArrowRectangle.Height / 2);

            Color arrowCol = (e.Item != null && e.Item.Selected)
                ? Color.FromArgb(120, 205, 255)
                : Color.FromArgb(190, 200, 220);

            using (Pen p = new Pen(arrowCol, 1.8f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, middle.X - 2, middle.Y - 4, middle.X + 2, middle.Y);
                g.DrawLine(p, middle.X + 2, middle.Y, middle.X - 2, middle.Y + 4);
            }
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            int y = e.Item.Height / 2;
            using (Pen p = new Pen(KoyuMenuRenkleri.AyiriciRengi, 1))
            {
                g.DrawLine(p, 12, y, e.Item.Width - 12, y);
            }
        }

        private static GraphicsPath YuvarlakDikdortgen(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class AramaOgesi
    {
        public string Ad { get; set; }
        public string Kategori { get; set; }
        public string DosyaYolu { get; set; }
        public string Hedef { get; set; }
        public string IkonYolu { get; set; }
        public override string ToString() { return Ad + " (" + Kategori + ")"; }
    }

    public class HizliMenuAramaFormu : Form
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private TextBox _txtArama;
        private ListBox _lstSonuclar;
        private Label _lblDurum;
        private List<AramaOgesi> _tumProgramlar;
        private List<AramaOgesi> _filtrelenenler;
        private readonly MenuAyarlari _ayarlar;
        private readonly string _baseDir;
        public AramaOgesi SecilenOge { get; private set; }
        private bool _ayarlarAciliyor = false;
        private Windows11ContextMenuStrip _aktifSagTikMenu;
        private bool _sagTikMenuAcik = false;
        private static readonly string FavorilerDosyasi = Path.Combine(Program.AppFolder, "favoriler.txt");
        private static readonly string KullanimDosyasi = Path.Combine(Program.AppFolder, "kullanim.txt");
        private HashSet<string> _favoriler = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, int> _kullanimSayilari = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private bool _sadeceFavoriler = true;
        private string _seciliGrupFiltre = "";
        private Button _btnFavori;
        private Button _btnGrupFiltre;

        private const int CS_DROPSHADOW = 0x00020000;
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        public HizliMenuAramaFormu(Point imlecKonumu, string baseDir, MenuAyarlari ayarlar = null)
        {
            _baseDir = baseDir;
            _ayarlar = ayarlar ?? MenuAyarlari.Yukle();

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.ShowInTaskbar = false;
            this.ClientSize = new Size(460, 480);
            this.BackColor = Color.FromArgb(24, 25, 32);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5F);
            this.DoubleBuffered = true;

            // Konum hesaplama: Ekran sınırları içinde ve imlece yakın açılır
            Screen ekran = Screen.FromPoint(imlecKonumu);
            Rectangle work = ekran.WorkingArea;

            int x = imlecKonumu.X - this.Width / 2;
            if (x < work.Left + 12) x = work.Left + 12;
            if (x + this.Width > work.Right - 12) x = work.Right - this.Width - 12;

            int y = imlecKonumu.Y - this.Height - 12;
            if (y < work.Top + 12) y = imlecKonumu.Y + 20;
            if (y + this.Height > work.Bottom - 12) y = work.Bottom - this.Height - 12;

            this.Location = new Point(x, y);

            // Başlık / Arama Kutusu Paneli
            Panel pnlArama = new Panel
            {
                Location = new Point(14, 14),
                Size = new Size(432, 42),
                BackColor = Color.FromArgb(36, 38, 48)
            };
            pnlArama.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(0, 120, 212), 1.5f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, pnlArama.Width - 1, pnlArama.Height - 1);
                }
            };

            Panel lblIkon = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(24, 22),
                BackColor = Color.Transparent
            };
            lblIkon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen p = new Pen(Color.FromArgb(130, 175, 245), 1.8f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    e.Graphics.DrawEllipse(p, 4, 3, 11, 11);
                    e.Graphics.DrawLine(p, 13.5f, 12.5f, 18.5f, 17.5f);
                }
            };

            _txtArama = new TextBox
            {
                Location = new Point(38, 10),
                Size = new Size(260, 24),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(36, 38, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F)
            };

            ToolTip tip = new ToolTip();

            _btnGrupFiltre = new Button
            {
                Text = "🏷️",
                Location = new Point(302, 7),
                Size = new Size(28, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(180, 190, 215),
                Font = new Font("Segoe UI Emoji", 10.5F),
                Cursor = Cursors.Hand
            };
            _btnGrupFiltre.FlatAppearance.BorderSize = 0;
            _btnGrupFiltre.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 55, 75);
            tip.SetToolTip(_btnGrupFiltre, "Gruba Göre Filtrele");
            _btnGrupFiltre.Click += (s, e) =>
            {
                Windows11ContextMenuStrip menu = new Windows11ContextMenuStrip();
                menu.Renderer = new Windows11DarkMenuRenderer();
                menu.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                menu.ForeColor = Color.White;
                menu.Padding = new Padding(4, 5, 4, 5);

                ToolStripMenuItem miTumu = new ToolStripMenuItem((string.IsNullOrEmpty(_seciliGrupFiltre) ? "✓ " : "") + "Tümü");
                miTumu.ForeColor = string.IsNullOrEmpty(_seciliGrupFiltre) ? Color.FromArgb(120, 220, 140) : Color.White;
                miTumu.Click += (ms, me) =>
                {
                    _seciliGrupFiltre = "";
                    _btnGrupFiltre.ForeColor = Color.FromArgb(180, 190, 215);
                    Filtrele();
                };
                menu.Items.Add(miTumu);
                menu.Items.Add(new ToolStripSeparator());

                var gruplar = Yardimci.GruplariYukle();
                if (gruplar.Count == 0)
                {
                    menu.Items.Add(new ToolStripMenuItem("(Ayarlardan grup ekleyin)") { Enabled = false });
                }
                else
                {
                    foreach (string g in gruplar)
                    {
                        string grp = g;
                        bool secili = string.Equals(_seciliGrupFiltre, grp, StringComparison.OrdinalIgnoreCase);
                        ToolStripMenuItem miG = new ToolStripMenuItem((secili ? "✓ " : "") + grp);
                        miG.ForeColor = secili ? Color.FromArgb(120, 220, 140) : Color.White;
                        miG.Click += (ms, me) =>
                        {
                            _seciliGrupFiltre = grp;
                            _btnGrupFiltre.ForeColor = Color.FromArgb(140, 200, 255);
                            Filtrele();
                        };
                        menu.Items.Add(miG);
                    }
                }

                _sagTikMenuAcik = true;
                menu.Closed += (ms, me) => { _sagTikMenuAcik = false; };
                menu.Show(_btnGrupFiltre, new Point(0, _btnGrupFiltre.Height));
            };

            _btnFavori = new Button
            {
                Text = "★",
                Location = new Point(334, 7),
                Size = new Size(28, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(255, 210, 70),
                Font = new Font("Segoe UI Emoji", 11F),
                Cursor = Cursors.Hand
            };
            _btnFavori.FlatAppearance.BorderSize = 0;
            _btnFavori.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 55, 75);
            tip.SetToolTip(_btnFavori, "Sadece Favorileri Göster");
            _btnFavori.Click += (s, e) =>
            {
                _sadeceFavoriler = !_sadeceFavoriler;
                _btnFavori.Text = _sadeceFavoriler ? "★" : "☆";
                _btnFavori.ForeColor = _sadeceFavoriler ? Color.FromArgb(255, 210, 70) : Color.FromArgb(180, 190, 215);
                Filtrele();
            };

            Button btnAyar = new Button
            {
                Text = "⚙",
                Location = new Point(366, 7),
                Size = new Size(28, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(255, 210, 90),
                Font = new Font("Segoe UI Emoji", 11F),
                Cursor = Cursors.Hand
            };
            btnAyar.FlatAppearance.BorderSize = 0;
            btnAyar.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 55, 75);
            tip.SetToolTip(btnAyar, "Menüyü Düzenle ve Ayarlar [F2]");
            btnAyar.Click += (s, e) =>
            {
                AyarlariAc();
            };

            Button btnKapat = new Button
            {
                Text = "✕",
                Location = new Point(398, 7),
                Size = new Size(28, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(160, 165, 180),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 50, 50);
            tip.SetToolTip(btnKapat, "Kapat [Esc]");
            btnKapat.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            pnlArama.Controls.Add(lblIkon);
            pnlArama.Controls.Add(_txtArama);
            pnlArama.Controls.Add(_btnGrupFiltre);
            pnlArama.Controls.Add(_btnFavori);
            FavorileriYukle();
            KullanimSayilariniYukle();
            pnlArama.Controls.Add(btnAyar);
            pnlArama.Controls.Add(btnKapat);

            // Sonuçlar Listesi
            _lstSonuclar = new ListBox
            {
                Location = new Point(14, 66),
                Size = new Size(432, 365),
                BackColor = Color.FromArgb(28, 29, 38),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 40,
                Font = new Font("Segoe UI", 10F),
                Cursor = Cursors.Hand
            };
            _lstSonuclar.DrawItem += LstSonuclar_DrawItem;
            _lstSonuclar.MouseMove += (s, e) =>
            {
                int index = _lstSonuclar.IndexFromPoint(e.Location);
                if (index != ListBox.NoMatches && index >= 0 && index < _filtrelenenler.Count)
                {
                    Rectangle rect = _lstSonuclar.GetItemRectangle(index);
                    if (rect.Contains(e.Location) && _lstSonuclar.SelectedIndex != index)
                    {
                        _lstSonuclar.SelectedIndex = index;
                    }
                }
            };
            _lstSonuclar.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    int index = _lstSonuclar.IndexFromPoint(e.Location);
                    if (index != ListBox.NoMatches && index >= 0 && index < _filtrelenenler.Count)
                    {
                        Rectangle rect = _lstSonuclar.GetItemRectangle(index);
                        if (rect.Contains(e.Location))
                        {
                            _lstSonuclar.SelectedIndex = index;
                            _lstSonuclar.Invalidate();
                            SagTikMenusuGoster(Cursor.Position);
                        }
                    }
                }
            };
            _lstSonuclar.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    int index = _lstSonuclar.IndexFromPoint(e.Location);
                    if (index != ListBox.NoMatches && index >= 0 && index < _filtrelenenler.Count)
                    {
                        Rectangle rect = _lstSonuclar.GetItemRectangle(index);
                        if (rect.Contains(e.Location))
                        {
                            AramaOgesi prog = _filtrelenenler[index];
                            if (FavoriIkonAlani(rect, prog).Contains(e.Location))
                            {
                                _lstSonuclar.SelectedIndex = index;
                                FavoriDegistir(prog);
                                return;
                            }
                            _lstSonuclar.SelectedIndex = index;
                            SecVeCalistir(yoneticiOlarak: false);
                        }
                    }
                }
            };
            _lstSonuclar.DoubleClick += (s, e) =>
            {
                Point pt = _lstSonuclar.PointToClient(Cursor.Position);
                int index = _lstSonuclar.IndexFromPoint(pt);
                if (index != ListBox.NoMatches && index >= 0 && index < _filtrelenenler.Count)
                {
                    Rectangle rect = _lstSonuclar.GetItemRectangle(index);
                    if (FavoriIkonAlani(rect, _filtrelenenler[index]).Contains(pt)) return;
                }
                SecVeCalistir(yoneticiOlarak: false);
            };
            _lstSonuclar.KeyDown += (s, e) =>
            {
                if (e.Control && e.Shift && e.KeyCode == Keys.Enter)
                {
                    SecVeCalistir(yoneticiOlarak: true);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    SecVeCalistir(yoneticiOlarak: false);
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Apps || (e.Shift && e.KeyCode == Keys.F10))
                {
                    if (_lstSonuclar.SelectedIndex >= 0 && _lstSonuclar.SelectedIndex < _filtrelenenler.Count)
                    {
                        Rectangle r = _lstSonuclar.GetItemRectangle(_lstSonuclar.SelectedIndex);
                        Point pt = _lstSonuclar.PointToScreen(new Point(r.Left + 50, r.Bottom));
                        SagTikMenusuGoster(pt);
                        e.Handled = true;
                    }
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.F2)
                {
                    AyarlariAc();
                    e.Handled = true;
                }
            };

            // Klavye Yönetimi: Arama kutusundan ok tuşları ve enter ile listeyi yönetme
            _txtArama.TextChanged += (s, e) => Filtrele();
            _txtArama.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Down)
                {
                    if (_lstSonuclar.SelectedIndex < _lstSonuclar.Items.Count - 1)
                    {
                        _lstSonuclar.SelectedIndex++;
                    }
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Up)
                {
                    if (_lstSonuclar.SelectedIndex > 0)
                    {
                        _lstSonuclar.SelectedIndex--;
                    }
                    e.Handled = true;
                }
                else if (e.Control && e.Shift && e.KeyCode == Keys.Enter)
                {
                    SecVeCalistir(yoneticiOlarak: true);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    SecVeCalistir(yoneticiOlarak: false);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                else if (e.KeyCode == Keys.Apps || (e.Shift && e.KeyCode == Keys.F10))
                {
                    if (_lstSonuclar.SelectedIndex >= 0 && _lstSonuclar.SelectedIndex < _filtrelenenler.Count)
                    {
                        Rectangle r = _lstSonuclar.GetItemRectangle(_lstSonuclar.SelectedIndex);
                        Point pt = _lstSonuclar.PointToScreen(new Point(r.Left + 50, r.Bottom));
                        SagTikMenusuGoster(pt);
                        e.Handled = true;
                    }
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.F2)
                {
                    AyarlariAc();
                    e.Handled = true;
                }
            };

            // Alt Bilgi Çubuğu
            _lblDurum = new Label
            {
                Location = new Point(16, 442),
                Size = new Size(428, 22),
                ForeColor = Color.FromArgb(140, 145, 160),
                Font = new Font("Segoe UI", 8.8F),
                Text = "[↑/↓] Gezin  •  [Enter] Başlat  •  [Sağ Tık] Yönetici  •  [Esc] Çıkış"
            };

            this.Controls.Add(pnlArama);
            this.Controls.Add(_lstSonuclar);
            this.Controls.Add(_lblDurum);

            // Dışına tıklayınca otomatik kapat
            this.Deactivate += (s, e) =>
            {
                if (_ayarlarAciliyor || _sagTikMenuAcik) return;
                if (!this.IsDisposed)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            };

            // Verileri yükle
            _tumProgramlar = Yardimci.TumProgramlariGetir(baseDir);

            // Windows Sistem ve Mağaza uygulamalarını da arama havuzuna ekle
            try
            {
                var magaza = Yardimci.TumMagazaUygulamalariniGetir();
                foreach (var app in magaza)
                {
                    if (!_tumProgramlar.Exists(p => string.Equals(p.Ad, app.Ad, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        _tumProgramlar.Add(new AramaOgesi
                        {
                            Ad = app.Ad,
                            Kategori = "Windows",
                            DosyaYolu = app.AppId,
                            Hedef = (!string.IsNullOrEmpty(app.AppId) && !app.AppId.StartsWith("shell:", StringComparison.OrdinalIgnoreCase) && !app.AppId.Contains("\\") && !app.AppId.Contains(":"))
                                ? "shell:AppsFolder\\" + app.AppId
                                : app.AppId,
                            IkonYolu = app.IkonYolu
                        });
                    }
                }
            }
            catch { }

            // Sistem Komutlarını ekle
            _tumProgramlar.Add(new AramaOgesi { Ad = "Bilgisayarı Kapat", Kategori = "Sistem", DosyaYolu = "sys:shutdown", Hedef = "sys:shutdown" });
            _tumProgramlar.Add(new AramaOgesi { Ad = "Yeniden Başlat", Kategori = "Sistem", DosyaYolu = "sys:restart", Hedef = "sys:restart" });
            _tumProgramlar.Add(new AramaOgesi { Ad = "Uyku Modu", Kategori = "Sistem", DosyaYolu = "sys:sleep", Hedef = "sys:sleep" });
            _tumProgramlar.Add(new AramaOgesi { Ad = "Ekranı Kilitle", Kategori = "Sistem", DosyaYolu = "sys:lock", Hedef = "sys:lock" });

            // Özel atanan grupları uygula
            var ozelGruplar = Yardimci.ProgramGruplariniYukle();
            foreach (var p in _tumProgramlar)
            {
                string key = OgeAnahtari(p);
                string grp;
                if (!string.IsNullOrEmpty(key) && ozelGruplar.TryGetValue(key, out grp))
                {
                    p.Kategori = grp;
                }
            }

            _filtrelenenler = new List<AramaOgesi>(_tumProgramlar);
            ListeyiGuncelle();

            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    foreach (var p in _tumProgramlar)
                    {
                        if (this.IsDisposed) break;
                        Yardimci.IkonGetir(p.IkonYolu, p.Hedef);
                    }
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.BeginInvoke((Action)(() => { if (!_lstSonuclar.IsDisposed) _lstSonuclar.Invalidate(); }));
                    }
                }
                catch { }
            });
        }

        private void AyarlariAc()
        {
            _ayarlarAciliyor = true;
            this.Hide();
            try
            {
                using (YonetimFormu yf = new YonetimFormu())
                {
                    yf.ShowDialog();
                }
            }
            catch { }
            finally
            {
                _ayarlarAciliyor = false;
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Color.FromArgb(60, 64, 80), 1))
            {
                e.Graphics.DrawRectangle(p, 0, 0, this.Width - 1, this.Height - 1);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                SetForegroundWindow(this.Handle);
            }
            catch { }
            this.Activate();
            this.BringToFront();
            this.ActiveControl = _txtArama;
            _txtArama.Focus();
            _txtArama.Select();
            _txtArama.SelectAll();
        }

        private static string GuvenliDosyaAdiAl(string yol)
        {
            if (string.IsNullOrEmpty(yol)) return "";
            try
            {
                string temiz = yol.Trim('"', '\'', ' ', '\t');
                int lastSlash = Math.Max(temiz.LastIndexOf('\\'), temiz.LastIndexOf('/'));
                string name = lastSlash >= 0 && lastSlash < temiz.Length - 1 ? temiz.Substring(lastSlash + 1) : temiz;
                int dot = name.LastIndexOf('.');
                return dot > 0 ? name.Substring(0, dot) : name;
            }
            catch
            {
                return "";
            }
        }

        private void FavorileriYukle()
        {
            _favoriler.Clear();
            try
            {
                if (File.Exists(FavorilerDosyasi))
                {
                    foreach (string satir in File.ReadAllLines(FavorilerDosyasi))
                    {
                        string t = (satir ?? "").Trim();
                        if (!string.IsNullOrEmpty(t)) _favoriler.Add(t);
                    }
                }
            }
            catch { }
        }

        private void FavorileriKaydet()
        {
            try
            {
                string dir = Path.GetDirectoryName(FavorilerDosyasi);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllLines(FavorilerDosyasi, _favoriler);
            }
            catch { }
        }

        private string OgeAnahtari(AramaOgesi oge)
        {
            if (oge == null) return "";
            if (!string.IsNullOrEmpty(oge.Hedef)) return oge.Hedef.Trim();
            if (!string.IsNullOrEmpty(oge.DosyaYolu)) return oge.DosyaYolu.Trim();
            return (oge.Ad ?? "").Trim();
        }

        private bool FavoriMi(AramaOgesi oge)
        {
            string key = OgeAnahtari(oge);
            return !string.IsNullOrEmpty(key) && _favoriler.Contains(key);
        }

        private void FavoriDegistir(AramaOgesi oge)
        {
            string key = OgeAnahtari(oge);
            if (string.IsNullOrEmpty(key)) return;
            if (_favoriler.Contains(key)) _favoriler.Remove(key);
            else _favoriler.Add(key);
            FavorileriKaydet();
            if (_sadeceFavoriler) Filtrele();
            else _lstSonuclar.Invalidate();
        }

        private Rectangle FavoriIkonAlani(Rectangle itemBounds, AramaOgesi prog)
        {
            int starSize = 24;
            int starX = itemBounds.Right - 108;
            int starY = itemBounds.Y + (itemBounds.Height - starSize) / 2;
            return new Rectangle(starX, starY, starSize, starSize);
        }

        private static void GrupRozetRenkleriGetir(string kategori, out Color arkaPlan, out Color kenarlik, out Color yazi)
        {
            if (string.Equals(kategori, "Windows", StringComparison.OrdinalIgnoreCase))
            {
                arkaPlan = Color.FromArgb(40, 43, 56);
                kenarlik = Color.FromArgb(65, 70, 88);
                yazi = Color.FromArgb(170, 175, 195);
                return;
            }
            if (string.Equals(kategori, "Sistem", StringComparison.OrdinalIgnoreCase))
            {
                arkaPlan = Color.FromArgb(68, 36, 42);
                kenarlik = Color.FromArgb(135, 65, 78);
                yazi = Color.FromArgb(245, 165, 175);
                return;
            }
            if (string.Equals(kategori, "Hesapla", StringComparison.OrdinalIgnoreCase))
            {
                arkaPlan = Color.FromArgb(35, 62, 52);
                kenarlik = Color.FromArgb(65, 130, 105);
                yazi = Color.FromArgb(145, 235, 195);
                return;
            }

            Color[] bgPalet = new Color[]
            {
                Color.FromArgb(34, 54, 82),  // Mavi
                Color.FromArgb(32, 66, 58),  // Zümrüt
                Color.FromArgb(56, 42, 82),  // Mor
                Color.FromArgb(72, 54, 32),  // Amber
                Color.FromArgb(30, 64, 76)   // Turkuaz
            };
            Color[] brdPalet = new Color[]
            {
                Color.FromArgb(65, 110, 170),
                Color.FromArgb(55, 130, 110),
                Color.FromArgb(110, 80, 165),
                Color.FromArgb(145, 105, 55),
                Color.FromArgb(55, 125, 150)
            };
            Color[] txtPalet = new Color[]
            {
                Color.FromArgb(150, 200, 255),
                Color.FromArgb(140, 230, 205),
                Color.FromArgb(195, 170, 255),
                Color.FromArgb(245, 200, 130),
                Color.FromArgb(140, 220, 245)
            };

            int h = 0;
            foreach (char c in (kategori ?? "")) h = (h * 31) + char.ToLowerInvariant(c);
            int idx = Math.Abs(h) % bgPalet.Length;
            arkaPlan = bgPalet[idx];
            kenarlik = brdPalet[idx];
            yazi = txtPalet[idx];
        }

        private void KullanimSayilariniYukle()
        {
            _kullanimSayilari.Clear();
            try
            {
                if (File.Exists(KullanimDosyasi))
                {
                    foreach (string satir in File.ReadAllLines(KullanimDosyasi))
                    {
                        if (string.IsNullOrWhiteSpace(satir)) continue;
                        int sep = satir.LastIndexOf('|');
                        if (sep > 0)
                        {
                            string key = satir.Substring(0, sep).Trim();
                            int sayi;
                            if (int.TryParse(satir.Substring(sep + 1).Trim(), out sayi) && sayi > 0)
                            {
                                _kullanimSayilari[key] = sayi;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void KullanimArtir(AramaOgesi oge)
        {
            string key = OgeAnahtari(oge);
            if (string.IsNullOrEmpty(key)) return;
            int mevcut = 0;
            _kullanimSayilari.TryGetValue(key, out mevcut);
            _kullanimSayilari[key] = mevcut + 1;
            try
            {
                string dir = Path.GetDirectoryName(KullanimDosyasi);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                List<string> satirlar = new List<string>();
                foreach (var kv in _kullanimSayilari)
                {
                    satirlar.Add(kv.Key + "|" + kv.Value);
                }
                File.WriteAllLines(KullanimDosyasi, satirlar);
            }
            catch { }
        }

        private int KullanimSayisi(AramaOgesi oge)
        {
            string key = OgeAnahtari(oge);
            if (string.IsNullOrEmpty(key)) return 0;
            int sayi = 0;
            _kullanimSayilari.TryGetValue(key, out sayi);
            return sayi;
        }

        private static string TurkceNormalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i')
                    .Replace('Ğ', 'g').Replace('ğ', 'g')
                    .Replace('Ü', 'u').Replace('ü', 'u')
                    .Replace('Ş', 's').Replace('ş', 's')
                    .Replace('Ö', 'o').Replace('ö', 'o')
                    .Replace('Ç', 'c').Replace('ç', 'c')
                    .ToLowerInvariant();
        }

        private static bool FuzzyEslesirMi(string metin, string arananNorm)
        {
            if (string.IsNullOrEmpty(metin) || string.IsNullOrEmpty(arananNorm)) return false;
            string m = TurkceNormalize(metin);
            if (m.IndexOf(arananNorm, StringComparison.Ordinal) >= 0) return true;
            if (arananNorm.Length >= 2)
            {
                int idx = 0;
                for (int i = 0; i < m.Length && idx < arananNorm.Length; i++)
                {
                    if (m[i] == arananNorm[idx]) idx++;
                }
                if (idx == arananNorm.Length) return true;
            }
            return false;
        }

        private static string HesaplaIfade(string ifade)
        {
            if (string.IsNullOrWhiteSpace(ifade)) return null;
            bool operatorVar = false;
            foreach (char c in ifade)
            {
                if ("+-*/%".IndexOf(c) >= 0) operatorVar = true;
                else if (!char.IsDigit(c) && c != '.' && c != ',' && c != '(' && c != ')' && c != ' ') return null;
            }
            if (!operatorVar) return null;
            try
            {
                var dt = new System.Data.DataTable();
                object res = dt.Compute(ifade.Replace(',', '.'), "");
                if (res != null && res != DBNull.Value)
                {
                    return Convert.ToString(res, System.Globalization.CultureInfo.InvariantCulture);
                }
            }
            catch { }
            return null;
        }

        private void Filtrele()
        {
            try
            {
                string aranan = (_txtArama.Text ?? "").Trim();

                List<AramaOgesi> temelHavuz = !string.IsNullOrEmpty(_seciliGrupFiltre)
                    ? _tumProgramlar.FindAll(p => string.Equals(p.Kategori, _seciliGrupFiltre, StringComparison.OrdinalIgnoreCase))
                    : _tumProgramlar;

                if (string.IsNullOrEmpty(aranan))
                {
                    List<AramaOgesi> kaynak = (_sadeceFavoriler && string.IsNullOrEmpty(_seciliGrupFiltre))
                        ? temelHavuz.FindAll(p => FavoriMi(p))
                        : temelHavuz;
                    _filtrelenenler = new List<AramaOgesi>(kaynak);
                    _filtrelenenler.Sort((a, b) =>
                    {
                        int ka = KullanimSayisi(a);
                        int kb = KullanimSayisi(b);
                        if (ka != kb) return kb.CompareTo(ka);
                        return string.Compare(a.Ad ?? "", b.Ad ?? "", StringComparison.CurrentCultureIgnoreCase);
                    });
                }
                else
                {
                    string arananNorm = TurkceNormalize(aranan);
                    _filtrelenenler = temelHavuz.FindAll(p =>
                    {
                        if (FuzzyEslesirMi(p.Ad, arananNorm)) return true;
                        if (FuzzyEslesirMi(p.Kategori, arananNorm)) return true;
                        if (p.Hedef != null && p.Hedef.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0) return true;
                        return false;
                    });

                    _filtrelenenler.Sort((a, b) =>
                    {
                        string aNorm = TurkceNormalize(a.Ad);
                        string bNorm = TurkceNormalize(b.Ad);
                        bool aTam = string.Equals(aNorm, arananNorm, StringComparison.Ordinal);
                        bool bTam = string.Equals(bNorm, arananNorm, StringComparison.Ordinal);
                        if (aTam && !bTam) return -1;
                        if (!aTam && bTam) return 1;

                        bool aBasliyor = aNorm.StartsWith(arananNorm, StringComparison.Ordinal);
                        bool bBasliyor = bNorm.StartsWith(arananNorm, StringComparison.Ordinal);
                        if (aBasliyor && !bBasliyor) return -1;
                        if (!aBasliyor && bBasliyor) return 1;

                        bool aIcerir = aNorm.IndexOf(arananNorm, StringComparison.Ordinal) >= 0;
                        bool bIcerir = bNorm.IndexOf(arananNorm, StringComparison.Ordinal) >= 0;
                        if (aIcerir && !bIcerir) return -1;
                        if (!aIcerir && bIcerir) return 1;

                        return string.Compare(a.Ad ?? "", b.Ad ?? "", StringComparison.CurrentCultureIgnoreCase);
                    });

                    string hesapSonuc = HesaplaIfade(aranan);
                    if (!string.IsNullOrEmpty(hesapSonuc))
                    {
                        _filtrelenenler.Insert(0, new AramaOgesi
                        {
                            Ad = "= " + hesapSonuc + "  (Enter: Kopyala)",
                            Kategori = "Hesapla",
                            DosyaYolu = "calc:" + hesapSonuc,
                            Hedef = "calc:" + hesapSonuc
                        });
                    }
                }
            }
            catch { }

            ListeyiGuncelle();
        }

        private void ListeyiGuncelle()
        {
            _lstSonuclar.BeginUpdate();
            _lstSonuclar.Items.Clear();
            foreach (var prog in _filtrelenenler)
            {
                _lstSonuclar.Items.Add(prog);
            }
            _lstSonuclar.EndUpdate();

            _lblDurum.Text = _filtrelenenler.Count + " program  •  [Enter] Başlat  •  [Sağ Tık] Yönetici Olarak Çalıştır";
            if (_lstSonuclar.Items.Count > 0)
            {
                _lstSonuclar.SelectedIndex = 0;
            }
        }

        private void LstSonuclar_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _filtrelenenler.Count) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bg = secili ? Color.FromArgb(46, 50, 66) : (e.Index % 2 == 0 ? Color.FromArgb(28, 29, 38) : Color.FromArgb(24, 25, 33));

            using (SolidBrush b = new SolidBrush(bg))
            {
                g.FillRectangle(b, e.Bounds);
            }

            if (secili)
            {
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(0, 120, 212)))
                {
                    g.FillRectangle(accent, e.Bounds.X, e.Bounds.Y + 2, 4, e.Bounds.Height - 4);
                }
            }

            AramaOgesi prog = _filtrelenenler[e.Index];

            // Modern İkon Çerçevesi + İkon çizimi
            int iconBoxSize = 30;
            int iconBoxX = e.Bounds.X + 10;
            int iconBoxY = e.Bounds.Y + (e.Bounds.Height - iconBoxSize) / 2;
            using (GraphicsPath pIconBg = Yardimci.YuvarlakDikdortgen(iconBoxX, iconBoxY, iconBoxSize, iconBoxSize, 7))
            {
                using (SolidBrush bIconBg = new SolidBrush(secili ? Color.FromArgb(35, 58, 92) : Color.FromArgb(38, 41, 54)))
                {
                    g.FillPath(bIconBg, pIconBg);
                }
                using (Pen pIconBorder = new Pen(secili ? Color.FromArgb(0, 120, 212) : Color.FromArgb(56, 61, 80), 1))
                {
                    g.DrawPath(pIconBorder, pIconBg);
                }
            }

            Bitmap icon = Yardimci.IkonGetir(prog.IkonYolu, prog.Hedef);
            if (icon != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(icon, iconBoxX + 5, iconBoxY + 5, 20, 20);
            }

            // Program Adı
            TextRenderer.DrawText(g, prog.Ad, new Font("Segoe UI", 10F, FontStyle.Regular),
                new Point(e.Bounds.X + 48, e.Bounds.Y + 10), secili ? Color.FromArgb(120, 205, 255) : Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            // Favori Yıldız İkonu
            Rectangle favRect = FavoriIkonAlani(e.Bounds, prog);
            bool fav = FavoriMi(prog);
            using (Font fFav = new Font("Segoe UI Emoji", 10.5F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, fav ? "★" : "☆", fFav, favRect,
                    fav ? Color.FromArgb(255, 210, 70) : Color.FromArgb(95, 102, 122),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // Kategori Rozeti
            if (!string.IsNullOrEmpty(prog.Kategori))
            {
                string katText = prog.Kategori;
                Font fKat = new Font("Segoe UI", 8.2F, FontStyle.Regular);
                Size katSz = TextRenderer.MeasureText(katText, fKat);
                int badgeW = Math.Min(katSz.Width + 12, 74);
                int badgeH = 20;
                int badgeX = e.Bounds.Right - badgeW - 10;
                int badgeY = e.Bounds.Y + (e.Bounds.Height - badgeH) / 2;

                Color rBg, rBrd, rTxt;
                GrupRozetRenkleriGetir(katText, out rBg, out rBrd, out rTxt);

                using (GraphicsPath pPill = Yardimci.YuvarlakDikdortgen(badgeX, badgeY, badgeW, badgeH, 4))
                {
                    using (SolidBrush bPill = new SolidBrush(rBg))
                    {
                        g.FillPath(bPill, pPill);
                    }
                    using (Pen penPill = new Pen(rBrd, 1))
                    {
                        g.DrawPath(penPill, pPill);
                    }
                }

                TextRenderer.DrawText(g, katText, fKat,
                    new Rectangle(badgeX, badgeY, badgeW, badgeH), rTxt,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        private bool _programBaslatildi = false;

        private void SecVeCalistir(bool yoneticiOlarak = false)
        {
            if (_lstSonuclar.SelectedIndex >= 0 && _lstSonuclar.SelectedIndex < _filtrelenenler.Count)
            {
                SecilenOge = _filtrelenenler[_lstSonuclar.SelectedIndex];
                string calistirilacak = "";
                if (SecilenOge != null)
                {
                    calistirilacak = !string.IsNullOrEmpty(SecilenOge.Hedef) ? SecilenOge.Hedef : SecilenOge.DosyaYolu;
                }

                if (!_programBaslatildi && !string.IsNullOrEmpty(calistirilacak))
                {
                    _programBaslatildi = true;
                    if (calistirilacak.StartsWith("calc:", StringComparison.Ordinal))
                    {
                        try { Clipboard.SetText(calistirilacak.Substring(5)); } catch { }
                    }
                    else if (calistirilacak == "sys:shutdown")
                    {
                        try { Process.Start("shutdown", "/s /t 0"); } catch { }
                    }
                    else if (calistirilacak == "sys:restart")
                    {
                        try { Process.Start("shutdown", "/r /t 0"); } catch { }
                    }
                    else if (calistirilacak == "sys:sleep")
                    {
                        try { Application.SetSuspendState(PowerState.Suspend, false, false); } catch { }
                    }
                    else if (calistirilacak == "sys:lock")
                    {
                        try { Process.Start("rundll32.exe", "user32.dll,LockWorkStation"); } catch { }
                    }
                    else
                    {
                        KullanimArtir(SecilenOge);
                        try
                        {
                            Yardimci.ProgramCalistir(calistirilacak, yoneticiOlarak);
                        }
                        catch { }
                    }
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void SagTikMenusuGoster(Point konum)
        {
            if (_lstSonuclar.SelectedIndex < 0 || _lstSonuclar.SelectedIndex >= _filtrelenenler.Count) return;

            AramaOgesi oge = _filtrelenenler[_lstSonuclar.SelectedIndex];
            if (oge == null) return;

            try
            {
                if (_aktifSagTikMenu != null)
                {
                    _aktifSagTikMenu.Close();
                    _aktifSagTikMenu.Dispose();
                    _aktifSagTikMenu = null;
                }

                _sagTikMenuAcik = true;

                Windows11ContextMenuStrip ctx = new Windows11ContextMenuStrip();
                ctx.Renderer = new Windows11DarkMenuRenderer();
                ctx.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                ctx.ForeColor = Color.White;
                ctx.ImageScalingSize = new Size(20, 20);
                ctx.Padding = new Padding(4, 5, 4, 5);

                // 1. Yönetici Olarak Çalıştır
                ToolStripMenuItem miAdmin = new ToolStripMenuItem("⚡ Yönetici Olarak Çalıştır");
                miAdmin.ForeColor = Color.FromArgb(255, 215, 100);
                miAdmin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                miAdmin.Click += (s, e) =>
                {
                    SecVeCalistir(yoneticiOlarak: true);
                };

                // 2. Normal Çalıştır
                ToolStripMenuItem miNormal = new ToolStripMenuItem("▶ Çalıştır");
                miNormal.ForeColor = Color.White;
                miNormal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                miNormal.Click += (s, e) =>
                {
                    SecVeCalistir(yoneticiOlarak: false);
                };

                // 3. Dosya Konumunu Aç
                ToolStripMenuItem miExplorer = new ToolStripMenuItem("📂 Dosya Konumunu Aç");
                miExplorer.ForeColor = Color.FromArgb(220, 225, 240);
                miExplorer.Click += (s, e) =>
                {
                    try
                    {
                        string dosya = oge.DosyaYolu;
                        string hedef = oge.Hedef;
                        string bakilacak = !string.IsNullOrEmpty(dosya) ? dosya : (hedef ?? "");

                        bool exists = false;
                        try { exists = File.Exists(bakilacak); } catch { }
                        bool dirExists = false;
                        try { dirExists = Directory.Exists(bakilacak); } catch { }

                        if (exists)
                        {
                            Process.Start("explorer.exe", "/select,\"" + bakilacak + "\"");
                        }
                        else if (dirExists)
                        {
                            Process.Start("explorer.exe", "\"" + bakilacak + "\"");
                        }
                        else
                        {
                            string dosyaIsmi = GuvenliDosyaAdiAl(bakilacak);
                            string sys32Dosya = "";
                            try
                            {
                                if (!string.IsNullOrEmpty(dosyaIsmi))
                                {
                                    string testYol = Path.Combine(Environment.SystemDirectory, dosyaIsmi + ".exe");
                                    if (File.Exists(testYol)) sys32Dosya = testYol;
                                }
                            }
                            catch { }

                            if (!string.IsNullOrEmpty(sys32Dosya))
                            {
                                Process.Start("explorer.exe", "/select,\"" + sys32Dosya + "\"");
                            }
                            else
                            {
                                Yardimci.ProgramCalistir(bakilacak, false);
                            }
                        }
                    }
                    catch { }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                };

                // 4. Hedef Yolu Kopyala
                ToolStripMenuItem miCopy = new ToolStripMenuItem("📋 Hedef Yolu Kopyala");
                miCopy.ForeColor = Color.FromArgb(190, 200, 220);
                miCopy.Click += (s, e) =>
                {
                    try
                    {
                        string kopyalanacak = !string.IsNullOrEmpty(oge.Hedef) ? oge.Hedef : oge.DosyaYolu;
                        if (!string.IsNullOrEmpty(kopyalanacak))
                        {
                            Clipboard.SetText(kopyalanacak);
                        }
                    }
                    catch { }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                };

                ToolStripMenuItem miFav = new ToolStripMenuItem(FavoriMi(oge) ? "☆ Favorilerden Çıkar" : "★ Favorilere Ekle");
                miFav.ForeColor = Color.FromArgb(255, 210, 70);
                miFav.Click += (s, e) => FavoriDegistir(oge);

                var ozelGruplar = Yardimci.ProgramGruplariniYukle();
                string atanmisGrup = null;
                ozelGruplar.TryGetValue(OgeAnahtari(oge), out atanmisGrup);
                bool gruptaMi = !string.IsNullOrEmpty(atanmisGrup);

                ToolStripMenuItem miGrup = new ToolStripMenuItem(gruptaMi ? ("🏷️ Grubu Değiştir (" + atanmisGrup + ")") : "🏷️ Gruba Ekle");
                miGrup.ForeColor = Color.FromArgb(140, 200, 255);
                var gruplar = Yardimci.GruplariYukle();
                if (gruplar.Count == 0)
                {
                    ToolStripMenuItem miBos = new ToolStripMenuItem("(Ayarlardan grup ekleyin)") { Enabled = false };
                    miGrup.DropDownItems.Add(miBos);
                }
                else
                {
                    foreach (string g in gruplar)
                    {
                        string grupAdi = g;
                        bool seciliGrup = string.Equals(atanmisGrup, grupAdi, StringComparison.OrdinalIgnoreCase);
                        ToolStripMenuItem miAlt = new ToolStripMenuItem((seciliGrup ? "✓ " : "") + grupAdi);
                        miAlt.ForeColor = seciliGrup ? Color.FromArgb(120, 220, 140) : Color.White;
                        miAlt.Click += (s, e) =>
                        {
                            Yardimci.ProgramGrubuAta(OgeAnahtari(oge), grupAdi);
                            oge.Kategori = grupAdi;
                            _lstSonuclar.Invalidate();
                        };
                        miGrup.DropDownItems.Add(miAlt);
                    }
                    if (gruptaMi)
                    {
                        miGrup.DropDownItems.Add(new ToolStripSeparator());
                        ToolStripMenuItem miGrupCikar = new ToolStripMenuItem("✖ Gruptan Çıkar");
                        miGrupCikar.ForeColor = Color.FromArgb(240, 120, 120);
                        miGrupCikar.Click += (s, e) =>
                        {
                            Yardimci.ProgramGrubuAta(OgeAnahtari(oge), "");
                            oge.Kategori = "";
                            _lstSonuclar.Invalidate();
                        };
                        miGrup.DropDownItems.Add(miGrupCikar);
                    }
                }

                ctx.Items.Add(miAdmin);
                ctx.Items.Add(miNormal);
                ctx.Items.Add(new ToolStripSeparator());
                ctx.Items.Add(miFav);
                ctx.Items.Add(miGrup);
                ctx.Items.Add(miExplorer);
                ctx.Items.Add(miCopy);

                ctx.Closed += (s, e) =>
                {
                    _sagTikMenuAcik = false;
                    _aktifSagTikMenu = null;

                    this.BeginInvoke(new Action(() =>
                    {
                        if (this.IsDisposed) return;
                        Point imlec = Cursor.Position;
                        if (!this.Bounds.Contains(imlec) && Form.ActiveForm != this)
                        {
                            this.DialogResult = DialogResult.Cancel;
                            this.Close();
                        }
                        else
                        {
                            _txtArama.Focus();
                        }
                    }));
                };

                _aktifSagTikMenu = ctx;
                ctx.Show(konum);
            }
            catch { }
        }
    }

    public class HotKeyTrayContext : ApplicationContext
    {
        private MenuAyarlari _ayarlar;
        private Mutex _singleInstanceMutex;
        private NotifyIcon _trayIcon;
        private ToolStripMenuItem _miAc;
        private System.Windows.Forms.Timer _ayarKontrolTimer;
        private HotKeyWindow _window;
        private bool _hotkeyKayitli = false;

        private const int HOTKEY_ID = 9001;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private class HotKeyWindow : NativeWindow, IDisposable
        {
            private const int WM_HOTKEY = 0x0312;
            private readonly Action<int> _onHotKey;

            public HotKeyWindow(Action<int> onHotKey)
            {
                _onHotKey = onHotKey;
                CreateHandle(new CreateParams());
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_HOTKEY)
                {
                    if (_onHotKey != null) _onHotKey(m.WParam.ToInt32());
                }
                base.WndProc(ref m);
            }

            public void Dispose()
            {
                DestroyHandle();
            }
        }

        public HotKeyTrayContext(MenuAyarlari ayarlar)
        {
            _ayarlar = ayarlar ?? MenuAyarlari.Yukle();

            bool createdNew;
            _singleInstanceMutex = new Mutex(true, "HizliMenu_HotKey_Tray_Mutex", out createdNew);
            if (!createdNew)
            {
                Environment.Exit(0);
                return;
            }

            _window = new HotKeyWindow(OnHotKeyPressed);

            InitializeTray();
            KisayolKaydetVeBaslat();
        }

        private void OnHotKeyPressed(int hotkeyId)
        {
            if (hotkeyId == HOTKEY_ID)
            {
                MenuyuAc();
            }
        }

        private void InitializeTray()
        {
            _trayIcon = new NotifyIcon();
            _trayIcon.Text = "Hızlı Menü (" + _ayarlar.KisayolMetni + ")";

            try
            {
                using (Bitmap bmp = new Bitmap(32, 32))
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath bg = Yardimci.YuvarlakDikdortgen(2, 2, 28, 28, 7))
                    using (LinearGradientBrush br = new LinearGradientBrush(
                        new Rectangle(0, 0, 32, 32),
                        Color.FromArgb(0, 145, 255),
                        Color.FromArgb(0, 90, 200),
                        45f))
                    {
                        g.FillPath(br, bg);
                    }
                    // Beyaz şimşek (hızlı başlatıcı) ikonu
                    Point[] bolt = new Point[]
                    {
                        new Point(18, 6),
                        new Point(9, 17),
                        new Point(15, 17),
                        new Point(14, 26),
                        new Point(23, 15),
                        new Point(17, 15)
                    };
                    using (SolidBrush wb = new SolidBrush(Color.White))
                    {
                        g.FillPolygon(wb, bolt);
                    }
                    _trayIcon.Icon = Icon.FromHandle(bmp.GetHicon());
                }
            }
            catch
            {
                _trayIcon.Icon = SystemIcons.Application;
            }

            Windows11ContextMenuStrip trayMenu = new Windows11ContextMenuStrip();
            trayMenu.Renderer = new Windows11DarkMenuRenderer();
            trayMenu.Font = new Font("Segoe UI", 9.5F);
            trayMenu.ForeColor = Color.White;

            _miAc = new ToolStripMenuItem("⚡ Hızlı Menüyü Aç (" + _ayarlar.KisayolMetni + ")");
            _miAc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _miAc.Click += (s, e) => MenuyuAc();

            ToolStripMenuItem miAyar = new ToolStripMenuItem("⚙️ Düzenle ve Ayarlar");
            miAyar.Click += (s, e) =>
            {
                try
                {
                    Thread t = new Thread(() =>
                    {
                        try
                        {
                            using (YonetimFormu yf = new YonetimFormu())
                            {
                                yf.ShowDialog();
                            }
                        }
                        catch { }
                    });
                    t.SetApartmentState(ApartmentState.STA);
                    t.Start();
                }
                catch { }
            };

            ToolStripMenuItem miCikis = new ToolStripMenuItem("❌ Arka Planı Kapat");
            miCikis.Click += (s, e) => CikisYap();

            trayMenu.Items.Add(_miAc);
            trayMenu.Items.Add(miAyar);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(miCikis);

            _trayIcon.ContextMenuStrip = trayMenu;
            _trayIcon.DoubleClick += (s, e) => MenuyuAc();
            _trayIcon.Visible = true;

            _ayarKontrolTimer = new System.Windows.Forms.Timer { Interval = 2000 };
            _ayarKontrolTimer.Tick += (s, e) =>
            {
                MenuAyarlari guncel = MenuAyarlari.Yukle();
                if (!guncel.GlobalKlavyeKisayolu)
                {
                    CikisYap();
                    return;
                }

                if (guncel.KisayolMetni != _ayarlar.KisayolMetni || guncel.GlobalKlavyeKisayolu != _ayarlar.GlobalKlavyeKisayolu)
                {
                    _ayarlar = guncel;
                    KisayolKaydetVeBaslat();
                }
            };
            _ayarKontrolTimer.Start();
        }

        private void KisayolKaydetVeBaslat()
        {
            if (_window == null || _window.Handle == IntPtr.Zero) return;

            if (_hotkeyKayitli)
            {
                try { UnregisterHotKey(_window.Handle, HOTKEY_ID); } catch { }
                _hotkeyKayitli = false;
            }

            if (_ayarlar.GlobalKlavyeKisayolu)
            {
                int mod = _ayarlar.KisayolModifierFlags;
                int vk = (int)_ayarlar.KisayolKeyCode;
                bool ok = RegisterHotKey(_window.Handle, HOTKEY_ID, mod, vk);
                if (!ok)
                {
                    mod &= ~0x4000;
                    ok = RegisterHotKey(_window.Handle, HOTKEY_ID, mod, vk);
                }
                _hotkeyKayitli = ok;

                string kMetin = _ayarlar.KisayolMetni;
                if (_trayIcon != null)
                {
                    _trayIcon.Text = "Hızlı Menü (" + kMetin + ")";
                }
                if (_miAc != null)
                {
                    _miAc.Text = "⚡ Hızlı Menüyü Aç (" + kMetin + ")";
                }
            }
        }

        private bool _menuAcik = false;

        private void MenuyuAc()
        {
            if (_menuAcik) return;
            _menuAcik = true;
            try
            {
                _ayarlar = MenuAyarlari.Yukle();
                using (HizliMenuAramaFormu aramaForm = new HizliMenuAramaFormu(Cursor.Position, Program.BaseDir, _ayarlar))
                {
                    aramaForm.ShowDialog();
                }
            }
            catch { }
            finally
            {
                _menuAcik = false;
            }
        }

        private void CikisYap()
        {
            if (_ayarKontrolTimer != null)
            {
                _ayarKontrolTimer.Stop();
                _ayarKontrolTimer.Dispose();
                _ayarKontrolTimer = null;
            }

            if (_hotkeyKayitli && _window != null && _window.Handle != IntPtr.Zero)
            {
                try { UnregisterHotKey(_window.Handle, HOTKEY_ID); } catch { }
                _hotkeyKayitli = false;
            }

            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }

            if (_window != null)
            {
                _window.Dispose();
                _window = null;
            }

            if (_singleInstanceMutex != null)
            {
                try { _singleInstanceMutex.ReleaseMutex(); } catch { }
                _singleInstanceMutex.Dispose();
                _singleInstanceMutex = null;
            }

            ExitThread();
        }
    }

    public class MagazaUygulamaBilgisi
    {
        public string Ad { get; set; }
        public string AppId { get; set; }
        public string IkonYolu { get; set; }
    }

    public class YonetimFormu : Form
    {
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private const int SW_SHOWNORMAL = 1;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                ShowWindow(this.Handle, SW_SHOWNORMAL);
                SetForegroundWindow(this.Handle);
                this.Activate();
                this.BringToFront();
            }
            catch { }
        }

        private CheckBox chkOtoKapat;
        private CheckBox chkAnindaAc;
        private CheckBox chkKlavyeKisayolu;
        private CheckBox chkBaslangictaCalistir;
        private CheckBox chkDogrudanArama;
        private CheckBox chkCtrl;
        private CheckBox chkShift;
        private CheckBox chkAlt;
        private CheckBox chkWin;
        private ComboBox cmbTus;
        private Label lblKisayolOnizleme;
        private Button btnTusYakala;
        private bool _tusYakaliyor = false;
        private ComboBox cmbGecikme;
        private Label lblAyarKaydedildi;
        private MenuAyarlari _ayarlar;

        public YonetimFormu()
        {
            _ayarlar = MenuAyarlari.Yukle();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "⚙ Hızlı Menü Ayarları - Windows 11 Dark Studio";
            this.Size = new Size(580, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.BackColor = Color.FromArgb(24, 24, 29);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel pnlUst = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(32, 33, 40)
            };

            Label lblBaslik = new Label()
            {
                Text = "⚙ HIZLI MENÜ AYARLARI",
                Location = new Point(20, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(96, 165, 250)
            };

            Label lblAltBaslik = new Label()
            {
                Text = "Davranış, Global Kısayol ve Yedekleme Ayarları",
                Location = new Point(21, 37),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(156, 163, 175)
            };

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);

            // AYARLAR PANELİ
            Panel pnlAyarlar = new Panel()
            {
                Location = new Point(16, 78),
                Size = new Size(532, 326),
                BackColor = Color.FromArgb(32, 33, 42)
            };

            Label lblAyarBaslik = new Label()
            {
                Text = "⚙️ ÇALIŞMA VE KISAYOL AYARLARI",
                Location = new Point(14, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(240, 200, 90)
            };

            chkOtoKapat = new CheckBox()
            {
                Text = "Fare menü üzerinden ayrılınca otomatik kapat",
                Location = new Point(16, 32),
                AutoSize = true,
                Checked = _ayarlar.FareUzerindenCikincaKapat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.2F),
                Cursor = Cursors.Hand
            };
            chkOtoKapat.CheckedChanged += (s, e) => AyarlariGuncelle();

            chkAnindaAc = new CheckBox()
            {
                Text = "Fareyle üzerine gelince alt menüyü anında aç",
                Location = new Point(16, 56),
                AutoSize = true,
                Checked = _ayarlar.FareyleUzerineGelinceOtomatikAc,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.2F),
                Cursor = Cursors.Hand
            };
            chkAnindaAc.CheckedChanged += (s, e) => AyarlariGuncelle();

            chkDogrudanArama = new CheckBox()
            {
                Text = "🔍 Menü açılışında doğrudan Spotlight Arama Ekranını aç (İmleç aramada başlar)",
                Location = new Point(16, 82),
                AutoSize = true,
                Checked = _ayarlar.DogrudanAramaAc,
                ForeColor = Color.FromArgb(255, 215, 110),
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            chkDogrudanArama.CheckedChanged += (s, e) => AyarlariGuncelle();

            Label lblGecikme = new Label()
            {
                Text = "Kapanma Gecikmesi:",
                Location = new Point(16, 138),
                AutoSize = true,
                ForeColor = Color.FromArgb(200, 205, 215),
                Font = new Font("Segoe UI", 9F)
            };

            cmbGecikme = new ComboBox()
            {
                Location = new Point(150, 135),
                Size = new Size(190, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(45, 47, 58),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            cmbGecikme.Items.AddRange(new object[] {
                "200 ms (Çok Hızlı)",
                "350 ms (Önerilen)",
                "500 ms (Orta)",
                "800 ms (Rahat)"
            });

            if (_ayarlar.FareCikisGecikmesiMs <= 250) cmbGecikme.SelectedIndex = 0;
            else if (_ayarlar.FareCikisGecikmesiMs <= 400) cmbGecikme.SelectedIndex = 1;
            else if (_ayarlar.FareCikisGecikmesiMs <= 600) cmbGecikme.SelectedIndex = 2;
            else cmbGecikme.SelectedIndex = 3;

            cmbGecikme.SelectedIndexChanged += (s, e) => AyarlariGuncelle();

            lblAyarKaydedildi = new Label()
            {
                Text = "✔ Ayarlar kaydedildi",
                Location = new Point(580, 60),
                AutoSize = true,
                ForeColor = Color.FromArgb(74, 222, 128),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Visible = false
            };

            chkBaslangictaCalistir = new CheckBox()
            {
                Text = "🚀 Windows açılışında arka planda başlat",
                Location = new Point(440, 82),
                AutoSize = true,
                Checked = _ayarlar.BaslangictaCalistir,
                ForeColor = Color.FromArgb(230, 230, 240),
                Font = new Font("Segoe UI", 9.2F),
                Cursor = Cursors.Hand
            };
            chkBaslangictaCalistir.CheckedChanged += (s, e) => AyarlariGuncelle();

            // Kısayol Tuşu Yapılandırma Satırı
            chkKlavyeKisayolu = new CheckBox()
            {
                Text = "⌨️ Global Kısayol:",
                Location = new Point(16, 116),
                AutoSize = true,
                Checked = _ayarlar.GlobalKlavyeKisayolu,
                ForeColor = Color.FromArgb(120, 200, 255),
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            chkKlavyeKisayolu.CheckedChanged += (s, e) => { KisayolOnizlemeGuncelle(); AyarlariGuncelle(); };

            chkCtrl = new CheckBox()
            {
                Text = "Ctrl",
                Location = new Point(155, 116),
                AutoSize = true,
                Checked = _ayarlar.KisayolCtrl,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            chkCtrl.CheckedChanged += (s, e) => { KisayolOnizlemeGuncelle(); AyarlariGuncelle(); };

            chkShift = new CheckBox()
            {
                Text = "Shift",
                Location = new Point(210, 116),
                AutoSize = true,
                Checked = _ayarlar.KisayolShift,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            chkShift.CheckedChanged += (s, e) => { KisayolOnizlemeGuncelle(); AyarlariGuncelle(); };

            chkAlt = new CheckBox()
            {
                Text = "Alt",
                Location = new Point(270, 116),
                AutoSize = true,
                Checked = _ayarlar.KisayolAlt,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            chkAlt.CheckedChanged += (s, e) => { KisayolOnizlemeGuncelle(); AyarlariGuncelle(); };

            chkWin = new CheckBox()
            {
                Text = "Win",
                Location = new Point(320, 116),
                AutoSize = true,
                Checked = _ayarlar.KisayolWin,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand
            };
            chkWin.CheckedChanged += (s, e) => { KisayolOnizlemeGuncelle(); AyarlariGuncelle(); };

            Label lblArti = new Label()
            {
                Text = "+",
                Location = new Point(373, 116),
                AutoSize = true,
                ForeColor = Color.FromArgb(160, 170, 190),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            cmbTus = new ComboBox()
            {
                Location = new Point(390, 113),
                Size = new Size(75, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(45, 47, 58),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            string[] standartTuslar = new string[] {
                "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
                "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
                "0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
                "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12",
                "Space", "Tab"
            };
            cmbTus.Items.AddRange(standartTuslar);
            string seciliTus = _ayarlar.KisayolTus ?? "A";
            int tIdx = cmbTus.FindStringExact(seciliTus);
            if (tIdx >= 0)
            {
                cmbTus.SelectedIndex = tIdx;
            }
            else
            {
                cmbTus.Items.Add(seciliTus);
                cmbTus.SelectedItem = seciliTus;
            }
            cmbTus.SelectedIndexChanged += (s, e) => { KisayolOnizlemeGuncelle(); AyarlariGuncelle(); };

            lblKisayolOnizleme = new Label()
            {
                Location = new Point(16, 280),
                Size = new Size(200, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(24, 25, 34),
                ForeColor = Color.FromArgb(96, 165, 250),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };

            btnTusYakala = new Button()
            {
                Text = "🎙️ Tuşa Basarak Ata",
                Location = new Point(226, 280),
                Size = new Size(150, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 60, 95),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTusYakala.FlatAppearance.BorderSize = 0;
            btnTusYakala.Click += (s, e) =>
            {
                _tusYakaliyor = true;
                btnTusYakala.Text = "⌛ Bir Tuşa Basın...";
                btnTusYakala.BackColor = Color.FromArgb(180, 50, 50);
                btnTusYakala.Focus();
            };
            btnTusYakala.KeyDown += (s, e) =>
            {
                if (!_tusYakaliyor) return;
                e.SuppressKeyPress = true;
                e.Handled = true;

                if (e.KeyCode == Keys.Escape)
                {
                    _tusYakaliyor = false;
                    btnTusYakala.Text = "🎙️ Tuşa Basarak Ata";
                    btnTusYakala.BackColor = Color.FromArgb(45, 60, 95);
                    return;
                }

                if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || 
                    e.KeyCode == Keys.Menu || e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin)
                {
                    return;
                }

                chkCtrl.Checked = e.Control;
                chkShift.Checked = e.Shift;
                chkAlt.Checked = e.Alt;
                if (!e.Control && !e.Shift && !e.Alt && !chkWin.Checked)
                {
                    chkCtrl.Checked = true;
                }

                string keyStr = e.KeyCode.ToString();
                if (keyStr.Length == 2 && keyStr.StartsWith("D") && char.IsDigit(keyStr[1]))
                {
                    keyStr = keyStr.Substring(1);
                }

                int idx = cmbTus.FindStringExact(keyStr);
                if (idx >= 0)
                {
                    cmbTus.SelectedIndex = idx;
                }
                else
                {
                    cmbTus.Items.Add(keyStr);
                    cmbTus.SelectedItem = keyStr;
                }

                _tusYakaliyor = false;
                btnTusYakala.Text = "🎙️ Tuşa Basarak Ata";
                btnTusYakala.BackColor = Color.FromArgb(45, 60, 95);
                KisayolOnizlemeGuncelle();
                AyarlariGuncelle();
            };
            btnTusYakala.LostFocus += (s, e) =>
            {
                if (_tusYakaliyor)
                {
                    _tusYakaliyor = false;
                    btnTusYakala.Text = "🎙️ Tuşa Basarak Ata";
                    btnTusYakala.BackColor = Color.FromArgb(45, 60, 95);
                }
            };

            pnlAyarlar.Controls.Add(lblAyarBaslik);
            pnlAyarlar.Controls.Add(chkOtoKapat);
            pnlAyarlar.Controls.Add(chkAnindaAc);
            pnlAyarlar.Controls.Add(chkDogrudanArama);
            pnlAyarlar.Controls.Add(lblGecikme);
            pnlAyarlar.Controls.Add(cmbGecikme);
            pnlAyarlar.Controls.Add(lblAyarKaydedildi);
            pnlAyarlar.Controls.Add(chkBaslangictaCalistir);
            pnlAyarlar.Controls.Add(chkKlavyeKisayolu);
            pnlAyarlar.Controls.Add(chkCtrl);
            pnlAyarlar.Controls.Add(chkShift);
            pnlAyarlar.Controls.Add(chkAlt);
            pnlAyarlar.Controls.Add(chkWin);
            pnlAyarlar.Controls.Add(lblArti);
            pnlAyarlar.Controls.Add(cmbTus);
            pnlAyarlar.Controls.Add(lblKisayolOnizleme);
            pnlAyarlar.Controls.Add(btnTusYakala);

            KisayolOnizlemeGuncelle();

            Panel pnlGruplar = new Panel()
            {
                Location = new Point(16, 414),
                Size = new Size(532, 110),
                BackColor = Color.FromArgb(32, 33, 42)
            };

            Label lblGrupBaslik = new Label()
            {
                Text = "📁 GRUP TANIMLARI",
                Location = new Point(14, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(140, 200, 255)
            };

            ListBox lstGrupTanim = new ListBox()
            {
                Location = new Point(14, 34),
                Size = new Size(240, 64),
                BackColor = Color.FromArgb(24, 25, 34),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F)
            };
            foreach (string g in Yardimci.GruplariYukle()) lstGrupTanim.Items.Add(g);

            TextBox txtGrupAdi = new TextBox()
            {
                Location = new Point(266, 34),
                Size = new Size(155, 26),
                BackColor = Color.FromArgb(45, 47, 58),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F)
            };

            Button btnGrupEkle = ModernButon("+ Ekle", new Point(428, 33), new Size(88, 28), Color.FromArgb(0, 120, 212));
            btnGrupEkle.Click += (s, e) =>
            {
                string ad = (txtGrupAdi.Text ?? "").Trim();
                if (string.IsNullOrEmpty(ad)) return;
                var liste = Yardimci.GruplariYukle();
                if (!liste.Exists(x => string.Equals(x, ad, StringComparison.OrdinalIgnoreCase)))
                {
                    liste.Add(ad);
                    Yardimci.GruplariKaydet(liste);
                    lstGrupTanim.Items.Add(ad);
                }
                txtGrupAdi.Clear();
            };

            Button btnGrupSil = ModernButon("🗑 Seçili Grubu Sil", new Point(266, 68), new Size(250, 28), Color.FromArgb(170, 50, 60));
            btnGrupSil.Click += (s, e) =>
            {
                if (lstGrupTanim.SelectedItem == null) return;
                string secili = lstGrupTanim.SelectedItem.ToString();
                var liste = Yardimci.GruplariYukle();
                liste.RemoveAll(x => string.Equals(x, secili, StringComparison.OrdinalIgnoreCase));
                Yardimci.GruplariKaydet(liste);
                lstGrupTanim.Items.Remove(lstGrupTanim.SelectedItem);
            };

            pnlGruplar.Controls.AddRange(new Control[] { lblGrupBaslik, lstGrupTanim, txtGrupAdi, btnGrupEkle, btnGrupSil });

            Button btnYedekAl = ModernButon("💾 Yedek Al", new Point(16, 534), new Size(125, 36), Color.FromArgb(45, 90, 155));
            btnYedekAl.Click += (s, e) => Yedekle();

            Button btnYedekYukle = ModernButon("📂 Geri Yükle", new Point(149, 534), new Size(130, 36), Color.FromArgb(60, 70, 95));
            btnYedekYukle.Click += (s, e) => GeriYukle();

            Button btnUstGorevCubugu = ModernButon("📌 Görev Çubuğuna Sabitle", new Point(287, 534), new Size(261, 36), Color.FromArgb(0, 120, 212));
            btnUstGorevCubugu.Click += (s, e) => AnaMenuyuGorevCubugunaSabitle();

            this.Controls.AddRange(new Control[] {
                pnlUst,
                pnlAyarlar,
                pnlGruplar,
                btnYedekAl,
                btnYedekYukle,
                btnUstGorevCubugu
            });
        }

        private void KisayolOnizlemeGuncelle()
        {
            List<string> parts = new List<string>();
            if (chkCtrl.Checked) parts.Add("Ctrl");
            if (chkShift.Checked) parts.Add("Shift");
            if (chkAlt.Checked) parts.Add("Alt");
            if (chkWin.Checked) parts.Add("Win");
            string tus = cmbTus.SelectedItem != null ? cmbTus.SelectedItem.ToString() : (_ayarlar.KisayolTus ?? "Q");
            parts.Add(tus);
            lblKisayolOnizleme.Text = "[ " + string.Join(" + ", parts) + " ]";

            bool aktif = chkKlavyeKisayolu.Checked;
            chkCtrl.Enabled = aktif;
            chkShift.Enabled = aktif;
            chkAlt.Enabled = aktif;
            chkWin.Enabled = aktif;
            cmbTus.Enabled = aktif;
            btnTusYakala.Enabled = aktif;
            lblKisayolOnizleme.ForeColor = aktif ? Color.FromArgb(96, 165, 250) : Color.FromArgb(120, 120, 130);
        }

        private void AyarlariGuncelle()
        {
            bool eskiKisayol = _ayarlar.GlobalKlavyeKisayolu;
            bool yeniKisayol = chkKlavyeKisayolu.Checked;

            _ayarlar.FareUzerindenCikincaKapat = chkOtoKapat.Checked;
            _ayarlar.FareyleUzerineGelinceOtomatikAc = chkAnindaAc.Checked;
            _ayarlar.GlobalKlavyeKisayolu = yeniKisayol;
            _ayarlar.BaslangictaCalistir = chkBaslangictaCalistir.Checked;
            _ayarlar.DogrudanAramaAc = chkDogrudanArama.Checked;

            _ayarlar.KisayolCtrl = chkCtrl.Checked;
            _ayarlar.KisayolShift = chkShift.Checked;
            _ayarlar.KisayolAlt = chkAlt.Checked;
            _ayarlar.KisayolWin = chkWin.Checked;
            if (cmbTus.SelectedItem != null)
            {
                _ayarlar.KisayolTus = cmbTus.SelectedItem.ToString();
            }

            int secilenIndex = cmbGecikme.SelectedIndex;
            if (secilenIndex == 0) _ayarlar.FareCikisGecikmesiMs = 200;
            else if (secilenIndex == 1) _ayarlar.FareCikisGecikmesiMs = 350;
            else if (secilenIndex == 2) _ayarlar.FareCikisGecikmesiMs = 500;
            else _ayarlar.FareCikisGecikmesiMs = 800;

            _ayarlar.Kaydet();
            Yardimci.BaslangicKisayolGuncelle(_ayarlar.BaslangictaCalistir);

            if (yeniKisayol)
            {
                try
                {
                    string vbs = Path.Combine(Program.AppFolder, "HizliMenu.vbs");
                    ProcessStartInfo psi = new ProcessStartInfo("wscript.exe", "\"" + vbs + "\" hotkey")
                    {
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }
                catch { }
            }

            lblAyarKaydedildi.Visible = true;
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer { Interval = 1800 };
            t.Tick += (ts, te) =>
            {
                t.Stop();
                t.Dispose();
                lblAyarKaydedildi.Visible = false;
            };
            t.Start();
        }

        private Button ModernYonButon(string metin, Point konum, Size boyut)
        {
            Button btn = new Button()
            {
                Text = metin,
                Location = konum,
                Size = boyut,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(42, 45, 56),
                ForeColor = Color.FromArgb(220, 225, 240),
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(65, 70, 85);
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(0, 120, 212);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(42, 45, 56);
            return btn;
        }

        private Button ModernButon(string metin, Point konum, Size boyut, Color arkaPlan)
        {
            Button btn = new Button()
            {
                Text = metin,
                Location = konum,
                Size = boyut,
                FlatStyle = FlatStyle.Flat,
                BackColor = arkaPlan,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void AnaMenuyuGorevCubugunaSabitle()
        {
            try
            {
                string tbKlasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar");
                if (!Directory.Exists(tbKlasor))
                {
                    Directory.CreateDirectory(tbKlasor);
                }

                string wscriptExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "wscript.exe");
                string vbsYolu = Path.Combine(Program.AppFolder, "HizliMenu.vbs");
                string argumanlar = "\"" + vbsYolu + "\"";

                string kisayolYolu1 = Path.Combine(tbKlasor, "HizliMenuV4.lnk");
                Yardimci.MasaustuKisayolOlustur(kisayolYolu1, wscriptExe, "shell32.dll,43", argumanlar);

                string kisayolYolu2 = Path.Combine(tbKlasor, "HizliMenu.lnk");
                Yardimci.MasaustuKisayolOlustur(kisayolYolu2, wscriptExe, "shell32.dll,43", argumanlar);

                MessageBox.Show(
                    "✨ Hızlı Menü doğrudan Görev Çubuğunuza başarıyla eklendi!\n\n" +
                    "📍 Artık alt bardaki simgeye tıklayarak menünüzü doğrudan kullanabilirsiniz.\n" +
                    "(Masaüstünüz temiz tutuldu, masaüstüne kısayol oluşturulmadı).",
                    "Görev Çubuğuna Eklendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görev çubuğuna eklenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Yedekle()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Hızlı Menü Yedeğini Kaydet";
                sfd.Filter = "Hızlı Menü Yedeği (*.zip)|*.zip";
                sfd.FileName = "HizliMenu_Yedek_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".zip";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Yardimci.YedekAl(sfd.FileName);
                        MessageBox.Show("✨ Tüm ayarlar ve veriler başarıyla yedeklendi!", "Yedekleme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Yedekleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void GeriYukle()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Hızlı Menü Yedeğini Seç";
                ofd.Filter = "Hızlı Menü Yedeği (*.zip)|*.zip";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (MessageBox.Show("Mevcut ayarlar ve veriler bu yedek dosyası ile değiştirilecektir.\nDevam etmek istiyor musunuz?",
                        "Yedekten Geri Yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        try
                        {
                            Yardimci.YedekGeriYukle(ofd.FileName);
                            _ayarlar = MenuAyarlari.Yukle();
                            chkOtoKapat.Checked = _ayarlar.FareUzerindenCikincaKapat;
                            chkAnindaAc.Checked = _ayarlar.FareyleUzerineGelinceOtomatikAc;
                            chkKlavyeKisayolu.Checked = _ayarlar.GlobalKlavyeKisayolu;
                            chkBaslangictaCalistir.Checked = _ayarlar.BaslangictaCalistir;
                            chkDogrudanArama.Checked = _ayarlar.DogrudanAramaAc;
                            chkCtrl.Checked = _ayarlar.KisayolCtrl;
                            chkShift.Checked = _ayarlar.KisayolShift;
                            chkAlt.Checked = _ayarlar.KisayolAlt;
                            chkWin.Checked = _ayarlar.KisayolWin;
                            int bIdx = cmbTus.FindStringExact(_ayarlar.KisayolTus ?? "A");
                            if (bIdx >= 0) cmbTus.SelectedIndex = bIdx;
                            KisayolOnizlemeGuncelle();
                            MessageBox.Show("✨ Yedek başarıyla geri yüklendi!", "Geri Yükleme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Geri yükleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
    }
}

