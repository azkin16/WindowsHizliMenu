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
        public string KisayolTus { get; set; } = "Q";

        public string KisayolMetni
        {
            get
            {
                List<string> parts = new List<string>();
                if (KisayolCtrl) parts.Add("Ctrl");
                if (KisayolShift) parts.Add("Shift");
                if (KisayolAlt) parts.Add("Alt");
                if (KisayolWin) parts.Add("Win");
                string tus = string.IsNullOrEmpty(KisayolTus) ? "Q" : KisayolTus.Trim();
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
                if (string.IsNullOrEmpty(KisayolTus)) return Keys.Q;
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
                    return Keys.Q;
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
                                "KisayolTus=" + (KisayolTus ?? "Q") + "\r\n";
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
                    MenuHost.Goster(targetDir, isRoot: false, ayarlar: ayarlar);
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

            if (!string.IsNullOrEmpty(hedefKategori))
            {
                string targetDir = Path.Combine(BaseDir, hedefKategori);
                if (Directory.Exists(targetDir))
                {
                    MenuHost.Goster(targetDir, isRoot: false, ayarlar: ayarlar);
                    return;
                }
                else if (Directory.Exists(hedefKategori))
                {
                    MenuHost.Goster(hedefKategori, isRoot: false, ayarlar: ayarlar);
                    return;
                }
            }

            // 3. VARSAYILAN: SPOTLIGHT ARAMA VEYA KLASİK MENÜYÜ AÇ
            if (ayarlar.DogrudanAramaAc)
            {
                using (HizliMenuAramaFormu aramaForm = new HizliMenuAramaFormu(Cursor.Position, BaseDir, ayarlar))
                {
                    aramaForm.ShowDialog();
                }
            }
            else
            {
                MenuHost.Goster(BaseDir, isRoot: true, ayarlar: ayarlar);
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
                    sonuc = MagazaIkonuCiz();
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
            if (e.Item is HizliMenuAltCubukItem) return;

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
            if (e.Item is HizliMenuAltCubukItem) return;
            e.TextColor = e.Item.Enabled ? e.TextColor : KoyuMenuRenkleri.PasifYaziRengi;
            e.TextFont = e.Item.Font;
            e.TextFormat = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

            Rectangle textRect = e.TextRectangle;
            textRect.X += 2;
            TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, textRect, e.TextColor, e.TextFormat);
        }

        protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
        {
            if (e.Item is HizliMenuAltCubukItem) return;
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
            if (e.Item is HizliMenuAltCubukItem) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Point middle = new Point(e.ArrowRectangle.Left + e.ArrowRectangle.Width / 2,
                                     e.ArrowRectangle.Top + e.ArrowRectangle.Height / 2);

            using (Pen p = new Pen(Color.FromArgb(200, 205, 215), 1.6f))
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

    public class HizliMenuAltCubukItem : ToolStripMenuItem
    {
        private bool _solHover = false;
        private bool _sagHover = false;
        private bool _solBasildi = false;
        private bool _sagBasildi = false;

        public event EventHandler AramaTiklandi;
        public event EventHandler DuzenleTiklandi;

        public HizliMenuAltCubukItem()
        {
            this.AutoSize = true;
            this.Text = "          🔍  Ara...                  ";
            this.Padding = new Padding(0, 4, 0, 4);
        }

        public override Size GetPreferredSize(Size constrainingSize)
        {
            Size baseSize = base.GetPreferredSize(constrainingSize);
            return new Size(baseSize.Width, 38);
        }

        private int PadX { get { return 8; } }
        private int PadY { get { return 4; } }
        private int SagButonGenislik { get { return 34; } }
        private int Bosluk { get { return 6; } }

        private Rectangle SolButonRect
        {
            get
            {
                int w = this.Width;
                int h = this.Height;
                int sagW = SagButonGenislik;
                int x = PadX;
                int y = PadY;
                int solW = Math.Max(40, w - (PadX * 2) - sagW - Bosluk);
                int butonH = Math.Max(20, h - (PadY * 2));
                return new Rectangle(x, y, solW, butonH);
            }
        }

        private Rectangle SagButonRect
        {
            get
            {
                int w = this.Width;
                int h = this.Height;
                int sagW = SagButonGenislik;
                int x = w - PadX - sagW;
                int y = PadY;
                int butonH = Math.Max(20, h - (PadY * 2));
                return new Rectangle(x, y, sagW, butonH);
            }
        }

        protected override void OnMouseMove(MouseEventArgs mea)
        {
            base.OnMouseMove(mea);
            bool eskiSol = _solHover;
            bool eskiSag = _sagHover;

            _solHover = SolButonRect.Contains(mea.Location);
            _sagHover = SagButonRect.Contains(mea.Location);

            if (_solHover || _sagHover)
            {
                if (this.Owner != null) this.Owner.Cursor = Cursors.Hand;
            }
            else
            {
                if (this.Owner != null) this.Owner.Cursor = Cursors.Default;
            }

            if (_solHover != eskiSol || _sagHover != eskiSag)
            {
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (this.Owner != null) this.Owner.Cursor = Cursors.Default;
            if (_solHover || _sagHover || _solBasildi || _sagBasildi)
            {
                _solHover = false;
                _sagHover = false;
                _solBasildi = false;
                _sagBasildi = false;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs mea)
        {
            base.OnMouseDown(mea);
            if (mea.Button == MouseButtons.Left)
            {
                if (SolButonRect.Contains(mea.Location))
                {
                    _solBasildi = true;
                    Invalidate();
                }
                else if (SagButonRect.Contains(mea.Location))
                {
                    _sagBasildi = true;
                    Invalidate();
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs mea)
        {
            base.OnMouseUp(mea);
            bool solTik = _solBasildi && SolButonRect.Contains(mea.Location);
            bool sagTik = _sagBasildi && SagButonRect.Contains(mea.Location);

            _solBasildi = false;
            _sagBasildi = false;
            Invalidate();

            if (solTik)
            {
                AramaTiklandi?.Invoke(this, EventArgs.Empty);
            }
            else if (sagTik)
            {
                DuzenleTiklandi?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            // Menünün rastgele otomatik kapanmasını engellemek için base çağrılmaz.
            // Tıklamalar SolButonRect ve SagButonRect kontrolü ile OnMouseUp içinde işlenir.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Arka planı koyu menü rengiyle tamamen kapla (ShowImageMargin alanını da pürüzsüzce örter)
            using (SolidBrush bgBrush = new SolidBrush(KoyuMenuRenkleri.ArkaPlan))
            {
                g.FillRectangle(bgBrush, 0, 0, this.Width, this.Height);
            }

            Rectangle sol = SolButonRect;
            Rectangle sag = SagButonRect;

            // 1. SOL ARAMA BUTONU ("🔍  Ara...")
            Color solBg = _solBasildi ? Color.FromArgb(32, 34, 44) : (_solHover ? Color.FromArgb(50, 54, 70) : Color.FromArgb(38, 40, 50));
            Color solBorder = _solHover ? Color.FromArgb(0, 120, 212) : Color.FromArgb(60, 64, 78);
            Color solText = _solHover ? Color.FromArgb(245, 245, 255) : Color.FromArgb(185, 190, 205);

            using (GraphicsPath solPath = Yardimci.YuvarlakDikdortgen(sol.X, sol.Y, sol.Width, sol.Height, 5))
            {
                using (SolidBrush b = new SolidBrush(solBg))
                {
                    g.FillPath(b, solPath);
                }
                using (Pen p = new Pen(solBorder, 1f))
                {
                    g.DrawPath(p, solPath);
                }
            }

            using (Font fIkon = new Font("Segoe UI Emoji", 9.5F))
            using (Font fText = new Font("Segoe UI", 9.2F, FontStyle.Regular))
            using (SolidBrush tBrush = new SolidBrush(solText))
            {
                float iconY = sol.Y + (sol.Height - 16) / 2f;
                float textY = sol.Y + (sol.Height - 15) / 2f;
                g.DrawString("🔍", fIkon, tBrush, sol.X + 8, iconY);
                g.DrawString("Ara...", fText, tBrush, sol.X + 28, textY);
            }

            // 2. SAĞ DÜZENLE BUTONU (Sadece Logo ⚙)
            Color sagBg = _sagBasildi ? Color.FromArgb(32, 34, 44) : (_sagHover ? Color.FromArgb(52, 56, 72) : Color.FromArgb(38, 40, 50));
            Color sagBorder = _sagHover ? Color.FromArgb(255, 210, 90) : Color.FromArgb(60, 64, 78);
            Color sagIcon = _sagHover ? Color.FromArgb(255, 225, 120) : Color.FromArgb(255, 210, 90);

            using (GraphicsPath sagPath = Yardimci.YuvarlakDikdortgen(sag.X, sag.Y, sag.Width, sag.Height, 5))
            {
                using (SolidBrush b = new SolidBrush(sagBg))
                {
                    g.FillPath(b, sagPath);
                }
                using (Pen p = new Pen(sagBorder, 1f))
                {
                    g.DrawPath(p, sagPath);
                }
            }

            using (Font fGear = new Font("Segoe UI Emoji", 11.5F))
            using (SolidBrush gBrush = new SolidBrush(sagIcon))
            {
                SizeF sz = g.MeasureString("⚙", fGear);
                float gx = sag.X + (sag.Width - sz.Width) / 2f + 1f;
                float gy = sag.Y + (sag.Height - sz.Height) / 2f;
                g.DrawString("⚙", fGear, gBrush, gx, gy);
            }
        }
    }

    public static class MenuHost
    {
        public static void Goster(string hedefDizin, bool isRoot, MenuAyarlari ayarlar)
        {
            using (MenuTasiyiciForm hostForm = new MenuTasiyiciForm(hedefDizin, isRoot, ayarlar, trayMode: false))
            {
                Application.Run(hostForm);
            }
        }
    }

    public class MenuTasiyiciForm : Form
    {
        private readonly string _hedefDizin;
        private readonly bool _isRoot;
        private readonly MenuAyarlari _ayarlar;
        private readonly bool _trayMode;
        private Windows11ContextMenuStrip _menu;
        private Windows11ContextMenuStrip _aktifSagTikMenu;
        private System.Windows.Forms.Timer _fareKontrolTimer;
        private int _fareDisaridaGecenSureMs = 0;
        private bool _fareMenuyeGirdi = false;
        private int _bostaGecenSureMs = 0;
        private bool _aramaModu = false;

        public MenuTasiyiciForm(string hedefDizin, bool isRoot, MenuAyarlari ayarlar, bool trayMode = false)
        {
            _hedefDizin = hedefDizin;
            _isRoot = isRoot;
            _ayarlar = ayarlar ?? new MenuAyarlari();
            _trayMode = trayMode;

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(-3000, -3000);
            this.Size = new Size(1, 1);
            this.Opacity = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Activate();

            MenuyuHazirlaVeGoster();
        }

        private void MenuyuHazirlaVeGoster()
        {
            _menu = new Windows11ContextMenuStrip();
            _menu.Renderer = new Windows11DarkMenuRenderer();
            _menu.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            _menu.ForeColor = Color.White;
            _menu.ImageScalingSize = new Size(24, 24);
            _menu.ShowImageMargin = true;
            _menu.Padding = new Padding(3, 5, 3, 5);

            bool icerikVar = false;

            if (_isRoot)
            {
                if (Directory.Exists(_hedefDizin))
                {
                    List<string> kategoriler = Yardimci.SiraliKategorileriGetir(_hedefDizin);

                    foreach (string katKlasor in kategoriler)
                    {
                        string kategoriAdi = Path.GetFileName(katKlasor);
                        ToolStripMenuItem katItem = new ToolStripMenuItem(kategoriAdi);
                        katItem.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                        katItem.ForeColor = Color.White;
                        katItem.Padding = new Padding(4, 5, 4, 5);

                        string ozelIkon = Yardimci.KategoriIkonYoluGetir(katKlasor);
                        katItem.Image = Yardimci.IkonGetir(ozelIkon, @"C:\Windows\explorer.exe");

                        ToolStripDropDownMenu altMenu = (ToolStripDropDownMenu)katItem.DropDown;
                        altMenu.Renderer = new Windows11DarkMenuRenderer();
                        altMenu.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                        altMenu.ForeColor = Color.White;
                        altMenu.ImageScalingSize = new Size(24, 24);
                        altMenu.ShowImageMargin = true;
                        altMenu.Padding = new Padding(3, 5, 3, 5);

                        if (_ayarlar.FareyleUzerineGelinceOtomatikAc)
                        {
                            katItem.MouseEnter += (s, e) =>
                            {
                                foreach (ToolStripItem other in _menu.Items)
                                {
                                    if (other is ToolStripMenuItem otherKat && otherKat != katItem && otherKat.DropDown.Visible)
                                    {
                                        otherKat.DropDown.Close();
                                    }
                                }
                                katItem.ShowDropDown();
                            };
                        }

                        List<string> programDosyalari = Yardimci.SiraliProgramlariGetir(katKlasor);

                        foreach (string urlDosya in programDosyalari)
                        {
                            ToolStripMenuItem progItem = ProgramElemaniOlustur(urlDosya);
                            if (progItem != null)
                            {
                                katItem.DropDownItems.Add(progItem);
                            }
                        }

                        if (katItem.DropDownItems.Count == 0)
                        {
                            ToolStripMenuItem bosItem = new ToolStripMenuItem("(Bu kategori boş)");
                            bosItem.ForeColor = Color.FromArgb(130, 134, 148);
                            bosItem.Enabled = false;
                            katItem.DropDownItems.Add(bosItem);
                        }

                        _menu.Items.Add(katItem);
                        icerikVar = true;
                    }
                }
            }
            else
            {
                string kategoriAdi = Path.GetFileName(_hedefDizin);
                ToolStripLabel lblBaslik = new ToolStripLabel("📁 " + (kategoriAdi ?? "").ToUpper());
                lblBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                lblBaslik.ForeColor = Color.FromArgb(96, 165, 250);
                lblBaslik.Padding = new Padding(8, 4, 8, 4);
                _menu.Items.Add(lblBaslik);
                _menu.Items.Add(new ToolStripSeparator());

                if (Directory.Exists(_hedefDizin))
                {
                    List<string> programDosyalari = Yardimci.SiraliProgramlariGetir(_hedefDizin);

                    foreach (string urlDosya in programDosyalari)
                    {
                        ToolStripMenuItem progItem = ProgramElemaniOlustur(urlDosya);
                        if (progItem != null)
                        {
                            _menu.Items.Add(progItem);
                            icerikVar = true;
                        }
                    }
                }
            }

            if (!icerikVar)
            {
                ToolStripMenuItem bosUyari = new ToolStripMenuItem("(Henüz program eklenmemiş)");
                bosUyari.ForeColor = Color.FromArgb(130, 134, 148);
                bosUyari.Enabled = false;
                _menu.Items.Add(bosUyari);
            }

            _menu.Items.Add(new ToolStripSeparator());

            HizliMenuAltCubukItem altCubuk = new HizliMenuAltCubukItem();
            altCubuk.AramaTiklandi += (s, e) =>
            {
                _aramaModu = true;
                if (_fareKontrolTimer != null)
                {
                    _fareKontrolTimer.Stop();
                }
                Point imlec = Cursor.Position;
                if (_menu != null && _menu.Visible)
                {
                    _menu.Close();
                }

                using (HizliMenuAramaFormu aramaForm = new HizliMenuAramaFormu(imlec, Program.BaseDir))
                {
                    aramaForm.ShowDialog(this);
                }

                KapatVeCik();
            };

            altCubuk.DuzenleTiklandi += (s, e) =>
            {
                _aramaModu = true;
                if (_fareKontrolTimer != null)
                {
                    _fareKontrolTimer.Stop();
                }
                if (_menu != null && _menu.Visible)
                {
                    _menu.Close();
                }

                try
                {
                    using (YonetimFormu yf = new YonetimFormu())
                    {
                        yf.ShowDialog();
                    }
                }
                catch { }

                _aramaModu = false;
                KapatVeCik();
            };

            altCubuk.MouseEnter += (s, e) =>
            {
                foreach (ToolStripItem other in _menu.Items)
                {
                    if (other is ToolStripMenuItem otherKat && otherKat.DropDown.Visible)
                    {
                        otherKat.DropDown.Close();
                    }
                }
            };

            _menu.Items.Add(altCubuk);

            _menu.Closed += (s, e) =>
            {
                if (_aramaModu) return;

                if (_aktifSagTikMenu == null || !_aktifSagTikMenu.Visible)
                {
                    KapatVeCik();
                }
            };

            if (_ayarlar.FareUzerindenCikincaKapat)
            {
                _fareKontrolTimer = new System.Windows.Forms.Timer { Interval = 40 };
                _fareKontrolTimer.Tick += FareKontrolTick;
                _fareKontrolTimer.Start();
            }

            Point imlecKonumu = Cursor.Position;
            Point popKonumu = KonumHesapla(_menu, imlecKonumu);

            _menu.Show(popKonumu);
        }

        private void FareKontrolTick(object sender, EventArgs e)
        {
            if (_aramaModu) return;
            Point imlec = Cursor.Position;
            bool fareMenude = false;

            if (_menu != null && _menu.Visible)
            {
                Rectangle anaRect = new Rectangle(_menu.Location, _menu.Size);
                anaRect.Inflate(8, 8);
                if (anaRect.Contains(imlec))
                {
                    fareMenude = true;
                }
            }

            if (!fareMenude && _menu != null)
            {
                foreach (ToolStripItem item in _menu.Items)
                {
                    if (item is ToolStripMenuItem menuItem && menuItem.HasDropDownItems && menuItem.DropDown.Visible)
                    {
                        Rectangle altRect = new Rectangle(menuItem.DropDown.Location, menuItem.DropDown.Size);
                        altRect.Inflate(8, 8);
                        if (altRect.Contains(imlec))
                        {
                            fareMenude = true;
                            break;
                        }
                    }
                }
            }

            if (!fareMenude && _aktifSagTikMenu != null && _aktifSagTikMenu.Visible)
            {
                Rectangle ctxRect = new Rectangle(_aktifSagTikMenu.Location, _aktifSagTikMenu.Size);
                ctxRect.Inflate(8, 8);
                if (ctxRect.Contains(imlec))
                {
                    fareMenude = true;
                }
            }

            if (fareMenude)
            {
                _fareMenuyeGirdi = true;
                _fareDisaridaGecenSureMs = 0;
                _bostaGecenSureMs = 0;
            }
            else
            {
                if (!_fareMenuyeGirdi)
                {
                    _bostaGecenSureMs += (_fareKontrolTimer != null ? _fareKontrolTimer.Interval : 40);
                    if (_bostaGecenSureMs >= 8000)
                    {
                        KapatVeCik();
                    }
                }
                else
                {
                    _fareDisaridaGecenSureMs += (_fareKontrolTimer != null ? _fareKontrolTimer.Interval : 40);

                    if (_fareDisaridaGecenSureMs >= _ayarlar.FareCikisGecikmesiMs)
                    {
                        if (_fareKontrolTimer != null)
                        {
                            _fareKontrolTimer.Stop();
                            _fareKontrolTimer.Dispose();
                            _fareKontrolTimer = null;
                        }

                        if (_menu != null && _menu.Visible)
                        {
                            _menu.Close();
                        }
                        KapatVeCik();
                    }
                }
            }
        }

        private ToolStripMenuItem ProgramElemaniOlustur(string dosyaYolu)
        {
            string hedef = "";
            string ozelIkon = "";
            if (dosyaYolu.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
            {
                hedef = dosyaYolu;
            }
            else
            {
                Yardimci.UrlDosyasiOku(dosyaYolu, out hedef, out ozelIkon);
            }
            if (string.IsNullOrEmpty(hedef)) return null;

            string gorunenAd = Path.GetFileNameWithoutExtension(dosyaYolu);
            ToolStripMenuItem item = new ToolStripMenuItem(gorunenAd);
            item.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            item.ForeColor = Color.White;
            item.Padding = new Padding(4, 5, 12, 5);
            item.Image = Yardimci.IkonGetir(ozelIkon, hedef);

            item.Click += (s, e) =>
            {
                Yardimci.ProgramCalistir(hedef);
                KapatVeCik();
            };

            // 1. PROGRAM SAĞ TIK MENÜSÜ (Yönetici Olarak Çalıştır, Dosya Konumunu Aç, Hedef Yolu Kopyala)
            item.MouseDown += (s, me) =>
            {
                if (me.Button == MouseButtons.Right)
                {
                    try
                    {
                        if (_aktifSagTikMenu != null)
                        {
                            _aktifSagTikMenu.Close();
                            _aktifSagTikMenu.Dispose();
                            _aktifSagTikMenu = null;
                        }

                        Windows11ContextMenuStrip ctx = new Windows11ContextMenuStrip();
                        ctx.Renderer = new Windows11DarkMenuRenderer();
                        ctx.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                        ctx.ForeColor = Color.White;
                        ctx.ImageScalingSize = new Size(20, 20);
                        ctx.Padding = new Padding(3, 4, 3, 4);

                        ToolStripMenuItem miAdmin = new ToolStripMenuItem("⚡ Yönetici Olarak Çalıştır");
                        miAdmin.ForeColor = Color.FromArgb(255, 215, 100);
                        miAdmin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                        miAdmin.Click += (as_, ae_) =>
                        {
                            try
                            {
                                Yardimci.ProgramCalistir(hedef, yoneticiOlarak: true);
                            }
                            catch { }
                            KapatVeCik();
                        };

                        ToolStripMenuItem miExplorer = new ToolStripMenuItem("📂 Dosya Konumunu Aç");
                        miExplorer.ForeColor = Color.White;
                        miExplorer.Click += (as_, ae_) =>
                        {
                            try
                            {
                                if (File.Exists(hedef))
                                {
                                    Process.Start("explorer.exe", "/select,\"" + hedef + "\"");
                                }
                                else if (Directory.Exists(hedef))
                                {
                                    Process.Start("explorer.exe", "\"" + hedef + "\"");
                                }
                                else
                                {
                                    Process.Start(new ProcessStartInfo(hedef) { UseShellExecute = true });
                                }
                            }
                            catch { }
                            KapatVeCik();
                        };

                        ToolStripMenuItem miCopy = new ToolStripMenuItem("📋 Hedef Yolu Kopyala");
                        miCopy.ForeColor = Color.FromArgb(200, 210, 230);
                        miCopy.Click += (as_, ae_) =>
                        {
                            try
                            {
                                Clipboard.SetText(hedef);
                            }
                            catch { }
                            KapatVeCik();
                        };

                        ctx.Items.Add(miAdmin);
                        ctx.Items.Add(miExplorer);
                        ctx.Items.Add(new ToolStripSeparator());
                        ctx.Items.Add(miCopy);

                        ctx.Closed += (cs_, ce_) =>
                        {
                            _aktifSagTikMenu = null;
                        };

                        _aktifSagTikMenu = ctx;
                        ctx.Show(Cursor.Position);
                    }
                    catch { }
                }
            };

            return item;
        }

        private Point KonumHesapla(ContextMenuStrip menu, Point imlec)
        {
            Screen ekran = Screen.FromPoint(imlec);
            Rectangle calismaAlani = ekran.WorkingArea;
            Size menuBoyutu = menu.PreferredSize;

            int x = imlec.X;
            int y = imlec.Y - menuBoyutu.Height - 10;

            if (y < calismaAlani.Top)
            {
                y = imlec.Y + 12;
            }

            if (x + menuBoyutu.Width > calismaAlani.Right)
            {
                x = calismaAlani.Right - menuBoyutu.Width - 6;
            }

            if (x < calismaAlani.Left)
            {
                x = calismaAlani.Left + 6;
            }

            if (y + menuBoyutu.Height > calismaAlani.Bottom)
            {
                y = calismaAlani.Bottom - menuBoyutu.Height - 6;
            }

            return new Point(x, y);
        }

        private void KapatVeCik()
        {
            try
            {
                if (_fareKontrolTimer != null)
                {
                    _fareKontrolTimer.Stop();
                    _fareKontrolTimer.Dispose();
                    _fareKontrolTimer = null;
                }
                if (_menu != null && _menu.Visible)
                {
                    _menu.Close();
                }
                this.Hide();
            }
            catch { }

            if (!_trayMode)
            {
                ThreadPool.QueueUserWorkItem(state =>
                {
                    Thread.Sleep(150);
                    try
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            try
                            {
                                this.Close();
                                this.Dispose();
                            }
                            catch { }
                            Application.Exit();
                        });
                    }
                    catch
                    {
                        Environment.Exit(0);
                    }
                });
            }
        }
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

            Label lblIkon = new Label
            {
                Text = "🔍",
                Location = new Point(10, 10),
                Size = new Size(26, 22),
                Font = new Font("Segoe UI Emoji", 10.5F),
                ForeColor = Color.FromArgb(160, 170, 195)
            };

            _txtArama = new TextBox
            {
                Location = new Point(38, 10),
                Size = new Size(292, 24),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(36, 38, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F)
            };

            ToolTip tip = new ToolTip();

            Button btnMenu = new Button
            {
                Text = "📂",
                Location = new Point(334, 7),
                Size = new Size(28, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(180, 190, 215),
                Font = new Font("Segoe UI Emoji", 10F),
                Cursor = Cursors.Hand
            };
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 55, 75);
            tip.SetToolTip(btnMenu, "Klasik Kategori Menüsünü Aç [F1]");
            btnMenu.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                KlasikMenuyuAc();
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
            pnlArama.Controls.Add(btnMenu);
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
                            _lstSonuclar.SelectedIndex = index;
                            SecVeCalistir(yoneticiOlarak: false);
                        }
                    }
                }
            };
            _lstSonuclar.DoubleClick += (s, e) => SecVeCalistir(yoneticiOlarak: false);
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
                else if (e.KeyCode == Keys.F1)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    KlasikMenuyuAc();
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
                else if (e.KeyCode == Keys.F1)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    KlasikMenuyuAc();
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
                            Hedef = app.AppId,
                            IkonYolu = app.IkonYolu
                        });
                    }
                }
            }
            catch { }

            _filtrelenenler = new List<AramaOgesi>(_tumProgramlar);
            ListeyiGuncelle();
        }

        private void KlasikMenuyuAc()
        {
            Application.DoEvents();
            MenuAyarlari mAyarlar = _ayarlar ?? MenuAyarlari.Yukle();
            MenuHost.Goster(_baseDir, isRoot: true, ayarlar: mAyarlar);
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

        private void Filtrele()
        {
            try
            {
                string aranan = (_txtArama.Text ?? "").Trim();
                if (string.IsNullOrEmpty(aranan))
                {
                    _filtrelenenler = new List<AramaOgesi>(_tumProgramlar);
                }
                else
                {
                    _filtrelenenler = _tumProgramlar.FindAll(p =>
                    {
                        if (p.Ad != null && p.Ad.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0) return true;
                        if (p.Kategori != null && p.Kategori.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0) return true;
                        if (p.Hedef != null && p.Hedef.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0) return true;
                        if (p.DosyaYolu != null && p.DosyaYolu.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0) return true;
                        return false;
                    });

                    bool tamEslesti = _filtrelenenler.Exists(p =>
                        string.Equals(p.Ad, aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        string.Equals(GuvenliDosyaAdiAl(p.Hedef), aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        string.Equals(GuvenliDosyaAdiAl(p.DosyaYolu), aranan, StringComparison.CurrentCultureIgnoreCase));

                    if (!tamEslesti && aranan.Length >= 2 && !aranan.Contains(" "))
                    {
                        _filtrelenenler.Insert(0, new AramaOgesi
                        {
                            Ad = aranan + " (Komut Olarak Çalıştır)",
                            Kategori = "Sistem",
                            DosyaYolu = aranan,
                            Hedef = aranan,
                            IkonYolu = @"C:\Windows\System32\cmd.exe"
                        });
                    }
                    else
                    {
                        _filtrelenenler.Sort((a, b) =>
                        {
                            string aHedef = GuvenliDosyaAdiAl(a.Hedef);
                            string bHedef = GuvenliDosyaAdiAl(b.Hedef);

                            bool aTam = string.Equals(a.Ad, aranan, StringComparison.OrdinalIgnoreCase) || string.Equals(aHedef, aranan, StringComparison.OrdinalIgnoreCase);
                            bool bTam = string.Equals(b.Ad, aranan, StringComparison.OrdinalIgnoreCase) || string.Equals(bHedef, aranan, StringComparison.OrdinalIgnoreCase);
                            if (aTam && !bTam) return -1;
                            if (!aTam && bTam) return 1;

                            bool aBasliyor = (a.Ad ?? "").StartsWith(aranan, StringComparison.OrdinalIgnoreCase) || aHedef.StartsWith(aranan, StringComparison.OrdinalIgnoreCase);
                            bool bBasliyor = (b.Ad ?? "").StartsWith(aranan, StringComparison.OrdinalIgnoreCase) || bHedef.StartsWith(aranan, StringComparison.OrdinalIgnoreCase);
                            if (aBasliyor && !bBasliyor) return -1;
                            if (!aBasliyor && bBasliyor) return 1;

                            return string.Compare(a.Ad ?? "", b.Ad ?? "", StringComparison.CurrentCultureIgnoreCase);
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

            // İkon çizimi
            Bitmap icon = Yardimci.IkonGetir(prog.IkonYolu, prog.Hedef);
            if (icon != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(icon, e.Bounds.X + 10, e.Bounds.Y + 8, 24, 24);
            }

            // Program Adı
            TextRenderer.DrawText(g, prog.Ad, new Font("Segoe UI", 10F, FontStyle.Regular),
                new Point(e.Bounds.X + 44, e.Bounds.Y + 10), secili ? Color.FromArgb(120, 205, 255) : Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            // Kategori Rozeti
            if (!string.IsNullOrEmpty(prog.Kategori))
            {
                string katText = prog.Kategori;
                Font fKat = new Font("Segoe UI", 8.2F, FontStyle.Regular);
                Size katSz = TextRenderer.MeasureText(katText, fKat);
                int badgeW = katSz.Width + 12;
                int badgeH = 20;
                int badgeX = e.Bounds.Right - badgeW - 12;
                int badgeY = e.Bounds.Y + (e.Bounds.Height - badgeH) / 2;

                using (GraphicsPath pPill = Yardimci.YuvarlakDikdortgen(badgeX, badgeY, badgeW, badgeH, 4))
                {
                    using (SolidBrush bPill = new SolidBrush(Color.FromArgb(40, 43, 56)))
                    {
                        g.FillPath(bPill, pPill);
                    }
                    using (Pen penPill = new Pen(Color.FromArgb(65, 70, 88), 1))
                    {
                        g.DrawPath(penPill, pPill);
                    }
                }

                TextRenderer.DrawText(g, katText, fKat,
                    new Rectangle(badgeX, badgeY, badgeW, badgeH), Color.FromArgb(170, 175, 195),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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
                    try
                    {
                        Yardimci.ProgramCalistir(calistirilacak, yoneticiOlarak);
                    }
                    catch { }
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

                ctx.Items.Add(miAdmin);
                ctx.Items.Add(miNormal);
                ctx.Items.Add(new ToolStripSeparator());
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
                _trayIcon.Icon = Icon.ExtractAssociatedIcon(Program.MainExe) ?? SystemIcons.Application;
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
                if (_ayarlar.DogrudanAramaAc)
                {
                    using (HizliMenuAramaFormu aramaForm = new HizliMenuAramaFormu(Cursor.Position, Program.BaseDir, _ayarlar))
                    {
                        aramaForm.ShowDialog();
                    }
                }
                else
                {
                    using (MenuTasiyiciForm hostForm = new MenuTasiyiciForm(Program.BaseDir, isRoot: true, ayarlar: _ayarlar, trayMode: true))
                    {
                        hostForm.ShowDialog();
                    }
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

    public static class IsimSorDialog
    {
        public static string Goster(string baslik, string aciklama, string varsayilanDeger)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 460;
                prompt.Height = 205;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = baslik;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.ShowInTaskbar = false;
                prompt.BackColor = Color.FromArgb(28, 29, 36);
                prompt.ForeColor = Color.White;
                prompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

                Label lblAciklama = new Label()
                {
                    Left = 24,
                    Top = 22,
                    Width = 400,
                    Text = aciklama,
                    ForeColor = Color.FromArgb(220, 225, 235),
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular)
                };

                TextBox txtGirdi = new TextBox()
                {
                    Left = 24,
                    Top = 56,
                    Width = 396,
                    Text = varsayilanDeger ?? "",
                    BackColor = Color.FromArgb(40, 42, 52),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Regular)
                };

                Button btnKaydet = new Button()
                {
                    Text = "✔ Kaydet",
                    Left = 216,
                    Width = 100,
                    Top = 108,
                    Height = 36,
                    DialogResult = DialogResult.OK,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(0, 120, 212),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnKaydet.FlatAppearance.BorderSize = 0;

                Button btnIptal = new Button()
                {
                    Text = "İptal",
                    Left = 324,
                    Width = 96,
                    Top = 108,
                    Height = 36,
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(55, 58, 70),
                    ForeColor = Color.FromArgb(230, 230, 230),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                    Cursor = Cursors.Hand
                };
                btnIptal.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblAciklama);
                prompt.Controls.Add(txtGirdi);
                prompt.Controls.Add(btnKaydet);
                prompt.Controls.Add(btnIptal);
                prompt.AcceptButton = btnKaydet;
                prompt.CancelButton = btnIptal;

                prompt.Shown += (s, e) =>
                {
                    txtGirdi.Focus();
                    txtGirdi.SelectAll();
                };

                return prompt.ShowDialog() == DialogResult.OK ? txtGirdi.Text.Trim() : "";
            }
        }
    }

    public static class WebLinkiSorDialog
    {
        public static bool Goster(out string linkAdi, out string webAdresi)
        {
            linkAdi = "";
            webAdresi = "";

            using (Form prompt = new Form())
            {
                prompt.Width = 500;
                prompt.Height = 320;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = "🌐 Web Sitesi veya Mağaza Uygulaması Ekle";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.ShowInTaskbar = false;
                prompt.BackColor = Color.FromArgb(28, 29, 36);
                prompt.ForeColor = Color.White;
                prompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

                Label lblAd = new Label()
                {
                    Left = 24,
                    Top = 16,
                    Width = 440,
                    Text = "Görünecek Ad (Örn: WhatsApp, Spotify, Google):",
                    ForeColor = Color.FromArgb(220, 225, 235)
                };

                TextBox txtAd = new TextBox()
                {
                    Left = 24,
                    Top = 40,
                    Width = 436,
                    Text = "",
                    BackColor = Color.FromArgb(40, 42, 52),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10.5F)
                };

                Label lblUrl = new Label()
                {
                    Left = 24,
                    Top = 78,
                    Width = 440,
                    Text = "Web Adresi veya Uygulama Protokolü (URL):",
                    ForeColor = Color.FromArgb(220, 225, 235)
                };

                TextBox txtUrl = new TextBox()
                {
                    Left = 24,
                    Top = 102,
                    Width = 436,
                    Text = "https://",
                    BackColor = Color.FromArgb(40, 42, 52),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10.5F)
                };

                Label lblHazir = new Label()
                {
                    Left = 24,
                    Top = 142,
                    Width = 440,
                    Text = "Hazır Mağaza Uygulamaları (Tıkla ve Doldur):",
                    ForeColor = Color.FromArgb(150, 160, 180),
                    Font = new Font("Segoe UI", 8.8F, FontStyle.Regular)
                };

                FlowLayoutPanel pnlHizli = new FlowLayoutPanel()
                {
                    Left = 24,
                    Top = 165,
                    Width = 436,
                    Height = 36,
                    BackColor = Color.Transparent
                };

                Action<string, string> HizliAyarla = (ad, url) =>
                {
                    txtAd.Text = ad;
                    txtUrl.Text = url;
                };

                Func<string, string, Button> HizliBtn = (metin, hedefUrl) =>
                {
                    Button b = new Button()
                    {
                        Text = metin,
                        AutoSize = true,
                        Height = 28,
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(45, 48, 62),
                        ForeColor = Color.FromArgb(220, 230, 245),
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                        Cursor = Cursors.Hand,
                        Margin = new Padding(0, 0, 6, 0)
                    };
                    b.FlatAppearance.BorderColor = Color.FromArgb(65, 70, 88);
                    b.Click += (s, e) => HizliAyarla(metin.Substring(metin.IndexOf(' ') + 1), hedefUrl);
                    return b;
                };

                pnlHizli.Controls.Add(HizliBtn("💬 WhatsApp", @"shell:AppsFolder\5319275A.WhatsAppDesktop_cv1g1gvanyjgm!App"));
                pnlHizli.Controls.Add(HizliBtn("🎵 Spotify", "spotify:"));
                pnlHizli.Controls.Add(HizliBtn("⚙️ Ayarlar", "ms-settings:"));
                pnlHizli.Controls.Add(HizliBtn("🧮 Hesap Makinesi", "calculator:"));

                Button btnKaydet = new Button()
                {
                    Text = "✔ Ekle",
                    Left = 256,
                    Width = 100,
                    Top = 220,
                    Height = 36,
                    DialogResult = DialogResult.OK,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(16, 130, 100),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnKaydet.FlatAppearance.BorderSize = 0;

                Button btnIptal = new Button()
                {
                    Text = "İptal",
                    Left = 364,
                    Width = 96,
                    Top = 220,
                    Height = 36,
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(55, 58, 70),
                    ForeColor = Color.FromArgb(230, 230, 230),
                    Font = new Font("Segoe UI", 9.5F),
                    Cursor = Cursors.Hand
                };
                btnIptal.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblAd);
                prompt.Controls.Add(txtAd);
                prompt.Controls.Add(lblUrl);
                prompt.Controls.Add(txtUrl);
                prompt.Controls.Add(lblHazir);
                prompt.Controls.Add(pnlHizli);
                prompt.Controls.Add(btnKaydet);
                prompt.Controls.Add(btnIptal);
                prompt.AcceptButton = btnKaydet;
                prompt.CancelButton = btnIptal;

                prompt.Shown += (s, e) =>
                {
                    txtAd.Focus();
                };

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    linkAdi = Yardimci.DosyaAdiTemizle(txtAd.Text.Trim());
                    webAdresi = txtUrl.Text.Trim();
                    if (string.IsNullOrEmpty(webAdresi)) return false;

                    if (!webAdresi.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                        !webAdresi.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
                        !webAdresi.Contains(":"))
                    {
                        webAdresi = "https://" + webAdresi;
                    }

                    if (string.Equals(webAdresi, "whatsapp:", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(webAdresi, "whatsapp://", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(webAdresi, "whatsapp", StringComparison.OrdinalIgnoreCase))
                    {
                        webAdresi = @"shell:AppsFolder\5319275A.WhatsAppDesktop_cv1g1gvanyjgm!App";
                    }

                    if (string.IsNullOrEmpty(linkAdi))
                    {
                        if (webAdresi.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        {
                            try
                            {
                                Uri uri = new Uri(webAdresi);
                                linkAdi = uri.Host.Replace("www.", "");
                            }
                            catch { linkAdi = "Web Linki"; }
                        }
                        else if (webAdresi.Contains(":"))
                        {
                            linkAdi = webAdresi.Split(':')[0];
                        }
                        else
                        {
                            linkAdi = "Bağlantı";
                        }
                    }
                    return true;
                }
                return false;
            }
        }
    }

    public static class KategoriSecimDialog
    {
        public static string Goster(string programAdi, string mevcutKategori, List<string> tumKategoriler)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 320;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = "🔀 Programı Başka Kategoriye Taşı";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.ShowInTaskbar = false;
                prompt.BackColor = Color.FromArgb(28, 29, 36);
                prompt.ForeColor = Color.White;
                prompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

                Label lblAciklama = new Label()
                {
                    Left = 24,
                    Top = 16,
                    Width = 360,
                    Text = "'" + programAdi + "' programını taşımak istediğiniz hedef kategoriyi seçin:",
                    ForeColor = Color.FromArgb(220, 225, 235)
                };

                ListBox lst = new ListBox()
                {
                    Left = 24,
                    Top = 50,
                    Width = 356,
                    Height = 170,
                    BackColor = Color.FromArgb(40, 42, 52),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10F),
                    ItemHeight = 28
                };

                foreach (string k in tumKategoriler)
                {
                    if (!string.Equals(k, mevcutKategori, StringComparison.OrdinalIgnoreCase))
                    {
                        lst.Items.Add(k);
                    }
                }

                if (lst.Items.Count > 0) lst.SelectedIndex = 0;

                Button btnTasi = new Button()
                {
                    Text = "✔ Taşı",
                    Left = 176,
                    Width = 100,
                    Top = 236,
                    Height = 34,
                    DialogResult = DialogResult.OK,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(0, 120, 212),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnTasi.FlatAppearance.BorderSize = 0;

                Button btnIptal = new Button()
                {
                    Text = "İptal",
                    Left = 284,
                    Width = 96,
                    Top = 236,
                    Height = 34,
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(55, 58, 70),
                    ForeColor = Color.FromArgb(230, 230, 230),
                    Font = new Font("Segoe UI", 9.5F),
                    Cursor = Cursors.Hand
                };
                btnIptal.FlatAppearance.BorderSize = 0;

                prompt.Controls.Add(lblAciklama);
                prompt.Controls.Add(lst);
                prompt.Controls.Add(btnTasi);
                prompt.Controls.Add(btnIptal);
                prompt.AcceptButton = btnTasi;
                prompt.CancelButton = btnIptal;

                if (prompt.ShowDialog() == DialogResult.OK && lst.SelectedItem != null)
                {
                    return lst.SelectedItem.ToString();
                }
                return null;
            }
        }
    }

    public class MagazaUygulamaBilgisi
    {
        public string Ad { get; set; }
        public string AppId { get; set; }
        public string IkonYolu { get; set; }
        public override string ToString() { return Ad; }
    }

    public class MagazaUygulamalariDialog : Form
    {
        private List<MagazaUygulamaBilgisi> _tumUygulamalar;
        private List<MagazaUygulamaBilgisi> _filtrelenenUygulamalar;
        private TextBox _txtArama;
        private ListBox _lstUygulamalar;
        private Label _lblDurum;
        public MagazaUygulamaBilgisi SecilenUygulama { get; private set; }

        public MagazaUygulamalariDialog()
        {
            this.Text = "Windows Mağaza Uygulamaları";
            this.ClientSize = new Size(500, 520);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(24, 25, 32);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5F);

            // Başlık Paneli
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(30, 32, 42)
            };
            pnlUst.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(50, 52, 65)))
                {
                    e.Graphics.DrawLine(p, 0, pnlUst.Height - 1, pnlUst.Width, pnlUst.Height - 1);
                }
            };

            Label lblBaslik = new Label
            {
                Text = "🛍️ Windows Mağaza ve Sistem Uygulamaları",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(240, 240, 250),
                Location = new Point(16, 10),
                AutoSize = true
            };

            Label lblAltBaslik = new Label
            {
                Text = "Menüye eklemek istediğiniz modern uygulamayı seçin veya arayın",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(160, 165, 180),
                Location = new Point(18, 33),
                AutoSize = true
            };

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);

            // Arama Kutusu
            Panel pnlArama = new Panel
            {
                Location = new Point(16, 72),
                Size = new Size(468, 36),
                BackColor = Color.FromArgb(36, 38, 48)
            };
            pnlArama.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(65, 70, 85)))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, pnlArama.Width - 1, pnlArama.Height - 1);
                }
            };

            Label lblAraIkon = new Label
            {
                Text = "🔍",
                Location = new Point(8, 8),
                Size = new Size(24, 20),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(180, 180, 195)
            };

            _txtArama = new TextBox
            {
                Location = new Point(36, 7),
                Size = new Size(424, 22),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(36, 38, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F)
            };
            _txtArama.TextChanged += (s, e) => Filtrele();
            _txtArama.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Down)
                {
                    if (_lstUygulamalar.SelectedIndex < _lstUygulamalar.Items.Count - 1)
                        _lstUygulamalar.SelectedIndex++;
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Up)
                {
                    if (_lstUygulamalar.SelectedIndex > 0)
                        _lstUygulamalar.SelectedIndex--;
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    SecVeKapat();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            pnlArama.Controls.Add(lblAraIkon);
            pnlArama.Controls.Add(_txtArama);

            // Liste
            _lstUygulamalar = new ListBox
            {
                Location = new Point(16, 116),
                Size = new Size(468, 335),
                BackColor = Color.FromArgb(32, 33, 42),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 34,
                Font = new Font("Segoe UI", 10F)
            };
            _lstUygulamalar.DrawItem += LstUygulamalar_DrawItem;
            _lstUygulamalar.DoubleClick += (s, e) => SecVeKapat();
            _lstUygulamalar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    SecVeKapat();
                    e.Handled = true;
                }
            };

            // Alt Bilgi ve Butonlar
            _lblDurum = new Label
            {
                Location = new Point(16, 460),
                AutoSize = true,
                ForeColor = Color.FromArgb(160, 165, 180),
                Font = new Font("Segoe UI", 8.8F)
            };

            Button btnSec = new Button
            {
                Text = "➕ Menüye Ekle",
                Location = new Point(236, 462),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(0, 120, 212),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSec.FlatAppearance.BorderSize = 0;
            btnSec.Click += (s, e) => SecVeKapat();

            Button btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(384, 462),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(50, 52, 65),
                ForeColor = Color.FromArgb(230, 230, 240),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(pnlUst);
            this.Controls.Add(pnlArama);
            this.Controls.Add(_lstUygulamalar);
            this.Controls.Add(_lblDurum);
            this.Controls.Add(btnSec);
            this.Controls.Add(btnIptal);

            UygulamalariYukle();
        }

        private void LstUygulamalar_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _filtrelenenUygulamalar.Count) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bg = secili ? Color.FromArgb(48, 52, 68) : (e.Index % 2 == 0 ? Color.FromArgb(32, 33, 42) : Color.FromArgb(28, 29, 37));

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

            MagazaUygulamaBilgisi app = _filtrelenenUygulamalar[e.Index];

            Bitmap appIcon = Yardimci.IkonGetir(app.IkonYolu, app.AppId);
            if (appIcon != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(appIcon, e.Bounds.X + 10, e.Bounds.Y + 5, 24, 24);
            }
            else
            {
                using (SolidBrush badge = new SolidBrush(Color.FromArgb(60, 65, 80)))
                {
                    g.FillEllipse(badge, e.Bounds.X + 12, e.Bounds.Y + 7, 20, 20);
                }
                TextRenderer.DrawText(g, "🛍️", new Font("Segoe UI Emoji", 8.5F),
                    new Point(e.Bounds.X + 13, e.Bounds.Y + 7), Color.White);
            }

            TextRenderer.DrawText(g, app.Ad, new Font("Segoe UI", 9.8F, FontStyle.Regular),
                new Point(e.Bounds.X + 42, e.Bounds.Y + 7), secili ? Color.FromArgb(120, 200, 255) : Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        private void UygulamalariYukle()
        {
            _tumUygulamalar = Yardimci.TumMagazaUygulamalariniGetir();
            _filtrelenenUygulamalar = new List<MagazaUygulamaBilgisi>(_tumUygulamalar);
            ListeyiGuncelle();
        }

        private void Filtrele()
        {
            string arama = (_txtArama.Text ?? "").Trim();
            if (string.IsNullOrEmpty(arama))
            {
                _filtrelenenUygulamalar = new List<MagazaUygulamaBilgisi>(_tumUygulamalar);
            }
            else
            {
                _filtrelenenUygulamalar = _tumUygulamalar.FindAll(a =>
                    a.Ad.IndexOf(arama, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    a.AppId.IndexOf(arama, StringComparison.CurrentCultureIgnoreCase) >= 0);
            }
            ListeyiGuncelle();
        }

        private void ListeyiGuncelle()
        {
            _lstUygulamalar.BeginUpdate();
            _lstUygulamalar.Items.Clear();
            foreach (var app in _filtrelenenUygulamalar)
            {
                _lstUygulamalar.Items.Add(app);
            }
            _lstUygulamalar.EndUpdate();

            _lblDurum.Text = _filtrelenenUygulamalar.Count + " uygulama listelendi";
            if (_lstUygulamalar.Items.Count > 0)
            {
                _lstUygulamalar.SelectedIndex = 0;
            }
        }

        private void SecVeKapat()
        {
            if (_lstUygulamalar.SelectedIndex >= 0 && _lstUygulamalar.SelectedIndex < _filtrelenenUygulamalar.Count)
            {
                SecilenUygulama = _filtrelenenUygulamalar[_lstUygulamalar.SelectedIndex];
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        public static MagazaUygulamaBilgisi Goster(IWin32Window parent = null)
        {
            using (MagazaUygulamalariDialog dlg = new MagazaUygulamalariDialog())
            {
                if (dlg.ShowDialog(parent) == DialogResult.OK)
                {
                    return dlg.SecilenUygulama;
                }
            }
            return null;
        }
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

        private ListBox lstGruplar;
        private ListBox lstProgramlar;
        private TextBox txtYeniGrup;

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
            GruplariListele();
        }

        private void InitializeComponent()
        {
            this.Text = "⚡ Hızlı Menü ve İkon Yöneticisi - Windows 11 Dark Studio Pro";
            this.Size = new Size(860, 770);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.BackColor = Color.FromArgb(24, 24, 29);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel pnlUst = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(32, 33, 40)
            };

            Label lblBaslik = new Label()
            {
                Text = "✨ HIZLI MENÜ VE İKON YÖNETİCİSİ",
                Location = new Point(24, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(96, 165, 250)
            };

            Label lblAltBaslik = new Label()
            {
                Text = "Windows 11 Görev Çubuğu Hızlı Başlatıcı & İkon Stüdyosu",
                Location = new Point(25, 36),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(156, 163, 175)
            };

            // Yedekle & Geri Yükle & Görev Çubuğuna Sabitle
            Button btnYedekAl = ModernButon("💾 Yedek Al", new Point(365, 12), new Size(105, 36), Color.FromArgb(45, 90, 155));
            btnYedekAl.Click += (s, e) => Yedekle();

            Button btnYedekYukle = ModernButon("📂 Geri Yükle", new Point(478, 12), new Size(108, 36), Color.FromArgb(60, 70, 95));
            btnYedekYukle.Click += (s, e) => GeriYukle();

            Button btnUstGorevCubugu = ModernButon("📌 Görev Çubuğuna Sabitle", new Point(595, 12), new Size(230, 36), Color.FromArgb(0, 120, 212));
            btnUstGorevCubugu.Click += (s, e) => AnaMenuyuGorevCubugunaSabitle();

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);
            pnlUst.Controls.Add(btnYedekAl);
            pnlUst.Controls.Add(btnYedekYukle);
            pnlUst.Controls.Add(btnUstGorevCubugu);

            // 1. KATEGORİLER
            Label lblGrup = new Label()
            {
                Text = "📁 1. KATEGORİLER (ARAÇ ÇUBUKLARI)",
                Location = new Point(25, 76),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 225, 235)
            };

            Button btnGrupYukari = ModernYonButon("▲", new Point(325, 68), new Size(38, 30));
            btnGrupYukari.Click += (s, e) => KategoriYukariTasi();

            Button btnGrupAsagi = ModernYonButon("▼", new Point(367, 68), new Size(38, 30));
            btnGrupAsagi.Click += (s, e) => KategoriAsagiTasi();

            ToolTip tt = new ToolTip();
            tt.SetToolTip(btnGrupYukari, "Seçili kategoriyi yukarı taşı");
            tt.SetToolTip(btnGrupAsagi, "Seçili kategoriyi aşağı taşı");

            lstGruplar = new ListBox()
            {
                Location = new Point(25, 104),
                Size = new Size(380, 270),
                BackColor = Color.FromArgb(34, 35, 43),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 36,
                AllowDrop = true
            };
            lstGruplar.DrawItem += LstGruplar_DrawItem;
            lstGruplar.SelectedIndexChanged += (s, e) =>
            {
                lstGruplar.Invalidate();
                ProgramlariListele();
            };

            int dragGrupIdx = -1;
            Point dragGrupStart = Point.Empty;

            lstGruplar.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    int idx = lstGruplar.IndexFromPoint(e.X, e.Y);
                    if (idx >= 0 && idx < lstGruplar.Items.Count)
                    {
                        lstGruplar.SelectedIndex = idx;
                        dragGrupIdx = idx;
                        dragGrupStart = e.Location;
                    }
                }
            };
            lstGruplar.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && dragGrupIdx >= 0)
                {
                    if (Math.Abs(e.X - dragGrupStart.X) > 6 || Math.Abs(e.Y - dragGrupStart.Y) > 6)
                    {
                        int dIdx = dragGrupIdx;
                        dragGrupIdx = -1;
                        lstGruplar.DoDragDrop("GRUP:" + dIdx, DragDropEffects.Move);
                    }
                }
            };
            lstGruplar.MouseUp += (s, e) =>
            {
                dragGrupIdx = -1;
            };
            lstGruplar.DragOver += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.StringFormat))
                {
                    string str = (string)e.Data.GetData(DataFormats.StringFormat);
                    if (str != null && (str.StartsWith("GRUP:") || str.StartsWith("PROG:")))
                    {
                        e.Effect = DragDropEffects.Move;
                        return;
                    }
                }
                e.Effect = DragDropEffects.None;
            };
            lstGruplar.DragDrop += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.StringFormat))
                {
                    string str = (string)e.Data.GetData(DataFormats.StringFormat);
                    if (str != null)
                    {
                        if (str.StartsWith("GRUP:"))
                        {
                            int srcIdx;
                            if (int.TryParse(str.Substring(5), out srcIdx))
                            {
                                Point p = lstGruplar.PointToClient(new Point(e.X, e.Y));
                                int targetIdx = lstGruplar.IndexFromPoint(p);
                                if (targetIdx < 0) targetIdx = lstGruplar.Items.Count - 1;

                                if (srcIdx >= 0 && srcIdx < lstGruplar.Items.Count && srcIdx != targetIdx)
                                {
                                    object item = lstGruplar.Items[srcIdx];
                                    lstGruplar.Items.RemoveAt(srcIdx);
                                    lstGruplar.Items.Insert(targetIdx, item);
                                    lstGruplar.SelectedIndex = targetIdx;
                                    KategoriSirasiniKaydet();
                                }
                            }
                        }
                        else if (str.StartsWith("PROG:"))
                        {
                            int progIdx;
                            if (int.TryParse(str.Substring(5), out progIdx) && lstGruplar.SelectedItem != null)
                            {
                                Point p = lstGruplar.PointToClient(new Point(e.X, e.Y));
                                int targetKatIdx = lstGruplar.IndexFromPoint(p);
                                if (targetKatIdx >= 0 && targetKatIdx < lstGruplar.Items.Count)
                                {
                                    string hedefKategori = lstGruplar.Items[targetKatIdx].ToString();
                                    string mevcutKategori = lstGruplar.SelectedItem.ToString();
                                    if (!string.Equals(hedefKategori, mevcutKategori, StringComparison.OrdinalIgnoreCase))
                                    {
                                        if (progIdx >= 0 && progIdx < lstProgramlar.Items.Count)
                                        {
                                            string progAd = lstProgramlar.Items[progIdx].ToString();
                                            ProgramiKategoriyeTasi(mevcutKategori, hedefKategori, progAd);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            txtYeniGrup = new TextBox()
            {
                Location = new Point(25, 386),
                Size = new Size(275, 32),
                BackColor = Color.FromArgb(42, 43, 52),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F)
            };
            txtYeniGrup.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    KategoriEkle();
                }
            };

            Button btnGrupEkle = ModernButon("➕ Ekle", new Point(306, 385), new Size(99, 32), Color.FromArgb(0, 120, 212));
            btnGrupEkle.Click += (s, e) => KategoriEkle();

            Button btnKatIkon = ModernButon("🎨 Kategori İkonu Seç", new Point(25, 427), new Size(185, 36), Color.FromArgb(110, 65, 195));
            btnKatIkon.Click += (s, e) => KategoriIkonuSec();

            Button btnGrupSil = ModernButon("🗑️ Kategoriyi Sil", new Point(220, 427), new Size(185, 36), Color.FromArgb(185, 40, 50));
            btnGrupSil.Click += (s, e) => KategoriSil();

            Button btnGorevCubuguKisayol = ModernButon("📌 Bu Kategoriyi Görev Çubuğu İçin Ayrı Kısayol Yap", new Point(25, 469), new Size(380, 80), Color.FromArgb(20, 140, 85));
            btnGorevCubuguKisayol.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGorevCubuguKisayol.Click += (s, e) => KategoriKisayoluOlustur();

            // 2. KATEGORİDEKİ PROGRAMLAR
            Label lblProg = new Label()
            {
                Text = "🚀 2. KATEGORİDEKİ PROGRAMLAR",
                Location = new Point(435, 76),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 225, 235)
            };

            Button btnProgYukari = ModernYonButon("▲", new Point(745, 68), new Size(38, 30));
            btnProgYukari.Click += (s, e) => ProgramYukariTasi();

            Button btnProgAsagi = ModernYonButon("▼", new Point(787, 68), new Size(38, 30));
            btnProgAsagi.Click += (s, e) => ProgramAsagiTasi();

            tt.SetToolTip(btnProgYukari, "Seçili programı yukarı taşı");
            tt.SetToolTip(btnProgAsagi, "Seçili programı aşağı taşı");

            lstProgramlar = new ListBox()
            {
                Location = new Point(435, 104),
                Size = new Size(390, 270),
                BackColor = Color.FromArgb(34, 35, 43),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 36,
                AllowDrop = true
            };
            lstProgramlar.DrawItem += LstProgramlar_DrawItem;
            lstProgramlar.SelectedIndexChanged += (s, e) => lstProgramlar.Invalidate();

            int dragProgIdx = -1;
            Point dragProgStart = Point.Empty;

            lstProgramlar.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    int idx = lstProgramlar.IndexFromPoint(e.X, e.Y);
                    if (idx >= 0 && idx < lstProgramlar.Items.Count)
                    {
                        lstProgramlar.SelectedIndex = idx;
                        dragProgIdx = idx;
                        dragProgStart = e.Location;
                    }
                }
            };
            lstProgramlar.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && dragProgIdx >= 0)
                {
                    if (Math.Abs(e.X - dragProgStart.X) > 6 || Math.Abs(e.Y - dragProgStart.Y) > 6)
                    {
                        int dIdx = dragProgIdx;
                        dragProgIdx = -1;
                        lstProgramlar.DoDragDrop("PROG:" + dIdx, DragDropEffects.Move);
                    }
                }
            };
            lstProgramlar.MouseUp += (s, e) =>
            {
                dragProgIdx = -1;
            };
            lstProgramlar.DragOver += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.StringFormat))
                {
                    string str = (string)e.Data.GetData(DataFormats.StringFormat);
                    if (str != null && str.StartsWith("PROG:"))
                    {
                        e.Effect = DragDropEffects.Move;
                        return;
                    }
                }
                e.Effect = DragDropEffects.None;
            };
            lstProgramlar.DragDrop += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.StringFormat))
                {
                    string str = (string)e.Data.GetData(DataFormats.StringFormat);
                    if (str != null && str.StartsWith("PROG:"))
                    {
                        int srcIdx;
                        if (int.TryParse(str.Substring(5), out srcIdx))
                        {
                            Point p = lstProgramlar.PointToClient(new Point(e.X, e.Y));
                            int targetIdx = lstProgramlar.IndexFromPoint(p);
                            if (targetIdx < 0) targetIdx = lstProgramlar.Items.Count - 1;

                            if (srcIdx >= 0 && srcIdx < lstProgramlar.Items.Count && srcIdx != targetIdx)
                            {
                                object item = lstProgramlar.Items[srcIdx];
                                lstProgramlar.Items.RemoveAt(srcIdx);
                                lstProgramlar.Items.Insert(targetIdx, item);
                                lstProgramlar.SelectedIndex = targetIdx;
                                ProgramSirasiniKaydet();
                            }
                        }
                    }
                }
            };
            lstProgramlar.DoubleClick += (s, e) =>
            {
                if (lstGruplar.SelectedItem != null && lstProgramlar.SelectedItem != null)
                {
                    string seciliGrup = lstGruplar.SelectedItem.ToString();
                    string seciliProg = lstProgramlar.SelectedItem.ToString();
                    string grupKlasoru = Path.Combine(Program.BaseDir, seciliGrup);
                    string dosyaYolu = Yardimci.ProgramDosyaYoluBul(grupKlasoru, seciliProg);
                    if (string.IsNullOrEmpty(dosyaYolu) || !File.Exists(dosyaYolu)) return;

                    if (dosyaYolu.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                    {
                        Yardimci.ProgramCalistir(dosyaYolu);
                    }
                    else
                    {
                        string hedef, ozelIkon;
                        Yardimci.UrlDosyasiOku(dosyaYolu, out hedef, out ozelIkon);
                        if (!string.IsNullOrEmpty(hedef))
                        {
                            Yardimci.ProgramCalistir(hedef);
                        }
                    }
                }
            };

            // Program Butonları Satır 1: Program (.exe / .lnk), Mağaza Uygulaması
            Button btnProgEkle = ModernButon("➕ Program (.exe / .lnk)", new Point(435, 385), new Size(190, 36), Color.FromArgb(0, 120, 212));
            btnProgEkle.Click += (s, e) => ProgramEkle();

            Button btnMagazaEkle = ModernButon("🛍️ Mağaza Uygulaması", new Point(631, 385), new Size(194, 36), Color.FromArgb(130, 45, 190));
            btnMagazaEkle.Click += (s, e) => MagazaUygulamasiEkle();

            // Program Butonları Satır 2: Web Linki, Klasör, Kategoriye Taşı
            Button btnWebEkle = ModernButon("🌐 Web Linki", new Point(435, 427), new Size(126, 36), Color.FromArgb(16, 130, 100));
            btnWebEkle.Click += (s, e) => WebLinkiEkle();

            Button btnKlasorEkle = ModernButon("📁 Klasör", new Point(567, 427), new Size(126, 36), Color.FromArgb(195, 120, 20));
            btnKlasorEkle.Click += (s, e) => KlasorEkle();

            Button btnProgTasi = ModernButon("🔀 Kat. Taşı", new Point(699, 427), new Size(126, 36), Color.FromArgb(45, 110, 160));
            btnProgTasi.Click += (s, e) => ProgramTasiButonTiklandi();

            // Program Butonları Satır 3: Ad Değiştir, İkon Seç
            Button btnProgAdDegistir = ModernButon("✏️ Ad Değiştir", new Point(435, 469), new Size(190, 36), Color.FromArgb(60, 64, 78));
            btnProgAdDegistir.Click += (s, e) => ProgramAdiDegistir();

            Button btnProgIkonDegistir = ModernButon("🎨 İkon Seç", new Point(631, 469), new Size(194, 36), Color.FromArgb(110, 65, 195));
            btnProgIkonDegistir.Click += (s, e) => ProgramIkonuDegistir();

            // Program Butonları Satır 4: Sil
            Button btnProgSil = ModernButon("🗑️ Seçili Programı Listeden Çıkar", new Point(435, 511), new Size(390, 38), Color.FromArgb(185, 40, 50));
            btnProgSil.Click += (s, e) => ProgramSil();

            // 3. PARAMETRİK AYARLAR PANELİ
            Panel pnlAyarlar = new Panel()
            {
                Location = new Point(25, 560),
                Size = new Size(800, 155),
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
                Location = new Point(440, 34),
                AutoSize = true,
                ForeColor = Color.FromArgb(200, 205, 215),
                Font = new Font("Segoe UI", 9F)
            };

            cmbGecikme = new ComboBox()
            {
                Location = new Point(580, 31),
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
            string seciliTus = _ayarlar.KisayolTus ?? "Q";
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
                Location = new Point(475, 113),
                Size = new Size(160, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(24, 25, 34),
                ForeColor = Color.FromArgb(96, 165, 250),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };

            btnTusYakala = new Button()
            {
                Text = "🎙️ Tuşa Basarak Ata",
                Location = new Point(645, 112),
                Size = new Size(142, 28),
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

            this.Controls.AddRange(new Control[] {
                pnlUst,
                lblGrup, btnGrupYukari, btnGrupAsagi, lstGruplar, txtYeniGrup, btnGrupEkle, btnKatIkon, btnGrupSil, btnGorevCubuguKisayol,
                lblProg, btnProgYukari, btnProgAsagi, lstProgramlar, btnProgEkle, btnMagazaEkle, btnWebEkle, btnKlasorEkle, btnProgAdDegistir, btnProgIkonDegistir, btnProgTasi, btnProgSil,
                pnlAyarlar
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

        private void LstGruplar_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bg = secili ? Color.FromArgb(50, 54, 68) : Color.FromArgb(34, 35, 43);

            using (SolidBrush sb = new SolidBrush(bg))
            {
                g.FillRectangle(sb, e.Bounds);
            }

            if (secili)
            {
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(0, 120, 212)))
                {
                    g.FillRectangle(accent, e.Bounds.X, e.Bounds.Y + 2, 4, e.Bounds.Height - 4);
                }
            }

            string grupAdi = lstGruplar.Items[e.Index].ToString();
            string klasor = Path.Combine(Program.BaseDir, grupAdi);
            string ikonYol = Yardimci.KategoriIkonYoluGetir(klasor);
            Bitmap ico = Yardimci.IkonGetir(ikonYol, @"C:\Windows\explorer.exe");

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(ico, e.Bounds.X + 12, e.Bounds.Y + 6, 24, 24);

            TextRenderer.DrawText(g, grupAdi, new Font("Segoe UI", 10F, FontStyle.Bold),
                new Point(e.Bounds.X + 46, e.Bounds.Y + 8), Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        private void LstProgramlar_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || lstGruplar.SelectedItem == null) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bg = secili ? Color.FromArgb(50, 54, 68) : Color.FromArgb(34, 35, 43);

            using (SolidBrush sb = new SolidBrush(bg))
            {
                g.FillRectangle(sb, e.Bounds);
            }

            if (secili)
            {
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(0, 120, 212)))
                {
                    g.FillRectangle(accent, e.Bounds.X, e.Bounds.Y + 2, 4, e.Bounds.Height - 4);
                }
            }

            string progAdi = lstProgramlar.Items[e.Index].ToString();
            string grupAdi = lstGruplar.SelectedItem.ToString();
            string grupKlasoru = Path.Combine(Program.BaseDir, grupAdi);
            string dosyaYolu = Yardimci.ProgramDosyaYoluBul(grupKlasoru, progAdi);
            string hedef = "", ozelIkon = "";
            if (dosyaYolu.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
            {
                hedef = dosyaYolu;
            }
            else
            {
                Yardimci.UrlDosyasiOku(dosyaYolu, out hedef, out ozelIkon);
            }

            Bitmap ico = Yardimci.IkonGetir(ozelIkon, hedef);

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(ico, e.Bounds.X + 12, e.Bounds.Y + 6, 24, 24);

            TextRenderer.DrawText(g, progAdi, new Font("Segoe UI", 10F, FontStyle.Regular),
                new Point(e.Bounds.X + 46, e.Bounds.Y + 8), Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        private void KategoriEkle()
        {
            string ad = Yardimci.DosyaAdiTemizle(txtYeniGrup.Text.Trim());
            if (string.IsNullOrEmpty(ad))
            {
                MessageBox.Show("Lütfen eklenecek kategori için geçerli bir ad yazın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string yeniKlasor = Path.Combine(Program.BaseDir, ad);
            if (Directory.Exists(yeniKlasor))
            {
                MessageBox.Show("Bu isimde bir kategori zaten mevcut!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Directory.CreateDirectory(yeniKlasor);
                txtYeniGrup.Clear();
                GruplariListele();

                int index = lstGruplar.Items.IndexOf(ad);
                if (index >= 0) lstGruplar.SelectedIndex = index;
                KategoriSirasiniKaydet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori oluşturulamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KategoriSil()
        {
            if (lstGruplar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kategoriyi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string secili = lstGruplar.SelectedItem.ToString();
            DialogResult dr = MessageBox.Show(
                "'" + secili + "' kategorisini ve içindeki tüm kısayolları silmek istediğinize emin misiniz?",
                "Kategori Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    string klasor = Path.Combine(Program.BaseDir, secili);
                    if (Directory.Exists(klasor))
                    {
                        Directory.Delete(klasor, true);
                    }
                    GruplariListele();
                    KategoriSirasiniKaydet();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kategori silinirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void KategoriIkonuSec()
        {
            if (lstGruplar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen soldaki listeden ikon seçmek istediğiniz kategoriyi seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "İkon ve Resim Dosyaları (*.ico;*.png;*.jpg;*.exe)|*.ico;*.png;*.jpg;*.jpeg;*.bmp;*.exe|Tüm Dosyalar (*.*)|*.*";
                ofd.Title = "Kategori İçin Özel İkon Seçin (.ico, .png, .exe)";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string grup = lstGruplar.SelectedItem.ToString();
                        string temizGrupAdi = Yardimci.DosyaAdiTemizle(grup).Replace(" ", "_");

                        string icoYolu = Yardimci.GercekIcoOlustur(ofd.FileName, "kat_" + temizGrupAdi);
                        if (string.IsNullOrEmpty(icoYolu))
                        {
                            icoYolu = ofd.FileName;
                        }

                        string cfgYol = Path.Combine(Program.BaseDir, grup, "kategori.cfg");
                        File.WriteAllText(cfgYol, icoYolu);

                        Yardimci.OnbellegiTemizle();
                        lstGruplar.Invalidate();
                        lstGruplar.Refresh();

                        try
                        {
                            string tbKlasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar");
                            string tbKisayol = Path.Combine(tbKlasor, grup + ".lnk");
                            if (File.Exists(tbKisayol))
                            {
                                string wscriptExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "wscript.exe");
                                string vbsYolu = Path.Combine(Program.AppFolder, "HizliMenu.vbs");
                                string argumanlar = "\"" + vbsYolu + "\" \"" + grup + "\"";
                                Yardimci.MasaustuKisayolOlustur(tbKisayol, wscriptExe, icoYolu, argumanlar);
                            }
                        }
                        catch { }

                        MessageBox.Show("'" + grup + "' kategorisinin ikonu başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("İkon kaydedilirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void KategoriKisayoluOlustur()
        {
            if (lstGruplar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen önce soldaki listeden bir kategori seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string grup = lstGruplar.SelectedItem.ToString();

            try
            {
                string temizGrupAdi = Yardimci.DosyaAdiTemizle(grup).Replace(" ", "_");
                string katKlasor = Path.Combine(Program.BaseDir, grup);
                string seciliIkon = Yardimci.KategoriIkonYoluGetir(katKlasor);
                string gercekIco = "";
                if (!string.IsNullOrEmpty(seciliIkon))
                {
                    gercekIco = Yardimci.GercekIcoOlustur(seciliIkon, "kat_" + temizGrupAdi);
                }

                string tbKlasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar");
                if (!Directory.Exists(tbKlasor))
                {
                    Directory.CreateDirectory(tbKlasor);
                }

                string kisayolYolu = Path.Combine(tbKlasor, grup + ".lnk");
                string wscriptExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "wscript.exe");
                string vbsYolu = Path.Combine(Program.AppFolder, "HizliMenu.vbs");
                string argumanlar = "\"" + vbsYolu + "\" \"" + grup + "\"";

                Yardimci.MasaustuKisayolOlustur(kisayolYolu, wscriptExe, gercekIco, argumanlar);

                MessageBox.Show(
                    "✨ '" + grup + "' kategorisi doğrudan Görev Çubuğunuza sabitlendi!\n\n" +
                    "📍 Konum: Görev Çubuğu (" + grup + ")\n\n" +
                    "Masaüstünüze hiçbir kısayol atılmadı, doğrudan alt bara eklendi.",
                    "Kategori Görev Çubuğuna Eklendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görev çubuğu kısayolu oluşturulurken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        // 4. TOPLU PROGRAM EKLEME (.exe, .bat, .lnk)
        private void ProgramEkle()
        {
            if (lstGruplar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen önce soldan bir kategori seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Programlar ve Kısayollar (*.exe;*.bat;*.cmd;*.lnk)|*.exe;*.bat;*.cmd;*.lnk|Tüm Dosyalar (*.*)|*.*";
                ofd.Title = "Menüye Eklenecek Programları Seçin (Çoklu Seçim Yapabilirsiniz)";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string seciliGrup = lstGruplar.SelectedItem.ToString();
                    string hedefKlasor = Path.Combine(Program.BaseDir, seciliGrup);

                    if (ofd.FileNames.Length == 1)
                    {
                        string dosya = ofd.FileName;
                        string varsayilanAd = Path.GetFileNameWithoutExtension(dosya);
                        string yeniAd = IsimSorDialog.Goster("Program Adı Belirle", "Bu program menüde hangi isimle görünsün?", varsayilanAd);
                        yeniAd = Yardimci.DosyaAdiTemizle(yeniAd);

                        if (string.IsNullOrEmpty(yeniAd)) return;

                        if (dosya.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                        {
                            string kayitYolu = Path.Combine(hedefKlasor, yeniAd + ".lnk");
                            File.Copy(dosya, kayitYolu, true);
                        }
                        else
                        {
                            string kayitYolu = Path.Combine(hedefKlasor, yeniAd + ".url");
                            Yardimci.UrlDosyasiYaz(kayitYolu, dosya, "");
                        }

                        ProgramlariListele();

                        int index = lstProgramlar.Items.IndexOf(yeniAd);
                        if (index >= 0) lstProgramlar.SelectedIndex = index;
                        ProgramSirasiniKaydet();
                    }
                    else
                    {
                        int eklenenSayisi = 0;
                        foreach (string dosya in ofd.FileNames)
                        {
                            string ad = Yardimci.DosyaAdiTemizle(Path.GetFileNameWithoutExtension(dosya));
                            if (string.IsNullOrEmpty(ad)) continue;

                            if (dosya.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                            {
                                string kayitYolu = Path.Combine(hedefKlasor, ad + ".lnk");
                                int sayac = 2;
                                while (File.Exists(kayitYolu))
                                {
                                    kayitYolu = Path.Combine(hedefKlasor, ad + " (" + sayac + ").lnk");
                                    sayac++;
                                }
                                File.Copy(dosya, kayitYolu, true);
                            }
                            else
                            {
                                string kayitYolu = Path.Combine(hedefKlasor, ad + ".url");
                                int sayac = 2;
                                while (File.Exists(kayitYolu))
                                {
                                    kayitYolu = Path.Combine(hedefKlasor, ad + " (" + sayac + ").url");
                                    sayac++;
                                }
                                Yardimci.UrlDosyasiYaz(kayitYolu, dosya, "");
                            }
                            eklenenSayisi++;
                        }

                        ProgramlariListele();
                        ProgramSirasiniKaydet();

                        MessageBox.Show(eklenenSayisi + " adet program başarıyla '" + seciliGrup + "' kategorisine eklendi!", "Toplu Ekleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void MagazaUygulamasiEkle()
        {
            if (lstGruplar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen önce soldan bir kategori seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MagazaUygulamaBilgisi secilen = MagazaUygulamalariDialog.Goster(this);
            if (secilen != null && !string.IsNullOrEmpty(secilen.AppId))
            {
                string seciliGrup = lstGruplar.SelectedItem.ToString();
                string hedefKlasor = Path.Combine(Program.BaseDir, seciliGrup);
                string yeniAd = Yardimci.DosyaAdiTemizle(secilen.Ad);

                // 1. WhatsApp için masaüstü kısayolu varsa doğrudan .lnk kopyala
                if (secilen.AppId.IndexOf("WhatsAppDesktop", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    secilen.Ad.IndexOf("WhatsApp", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    string masaustuLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "WhatsApp.lnk");
                    if (File.Exists(masaustuLnk))
                    {
                        string kayitLnk = Path.Combine(hedefKlasor, yeniAd + ".lnk");
                        File.Copy(masaustuLnk, kayitLnk, true);
                        ProgramlariListele();
                        int idx = lstProgramlar.Items.IndexOf(yeniAd);
                        if (idx >= 0) lstProgramlar.SelectedIndex = idx;
                        ProgramSirasiniKaydet();
                        return;
                    }
                }

                // 2. Win32 programı (dosya yolu çözülmüş)
                if (File.Exists(secilen.AppId))
                {
                    string kayitYolu = Path.Combine(hedefKlasor, yeniAd + ".url");
                    int sayac = 2;
                    while (File.Exists(kayitYolu) || File.Exists(Path.Combine(hedefKlasor, (sayac == 2 ? yeniAd : yeniAd + " (" + sayac + ")") + ".lnk")))
                    {
                        kayitYolu = Path.Combine(hedefKlasor, yeniAd + " (" + sayac + ").url");
                        sayac++;
                    }
                    string ozelIkon = !string.IsNullOrEmpty(secilen.IkonYolu) ? secilen.IkonYolu : secilen.AppId;
                    Yardimci.UrlDosyasiYaz(kayitYolu, secilen.AppId, ozelIkon);
                    ProgramlariListele();
                    int idx = lstProgramlar.Items.IndexOf(Path.GetFileNameWithoutExtension(kayitYolu));
                    if (idx >= 0) lstProgramlar.SelectedIndex = idx;
                    ProgramSirasiniKaydet();
                    return;
                }

                // 3. Modern Store uygulaması veya Windows Sistem Aracı
                string kayitYoluStore = Path.Combine(hedefKlasor, yeniAd + ".url");
                int sayacStore = 2;
                while (File.Exists(kayitYoluStore) || File.Exists(Path.Combine(hedefKlasor, (sayacStore == 2 ? yeniAd : yeniAd + " (" + sayacStore + ")") + ".lnk")))
                {
                    kayitYoluStore = Path.Combine(hedefKlasor, yeniAd + " (" + sayacStore + ").url");
                    sayacStore++;
                }

                string hedef;
                if (secilen.AppId.StartsWith("shell:::", StringComparison.OrdinalIgnoreCase) ||
                    secilen.AppId.StartsWith("shell:", StringComparison.OrdinalIgnoreCase) ||
                    secilen.AppId.StartsWith("ms-settings:", StringComparison.OrdinalIgnoreCase) ||
                    secilen.AppId.EndsWith(".msc", StringComparison.OrdinalIgnoreCase) ||
                    secilen.AppId.EndsWith(".cpl", StringComparison.OrdinalIgnoreCase) ||
                    secilen.AppId.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    hedef = secilen.AppId;
                }
                else
                {
                    hedef = secilen.AppId.StartsWith("shell:AppsFolder\\", StringComparison.OrdinalIgnoreCase)
                        ? secilen.AppId
                        : "shell:AppsFolder\\" + secilen.AppId;
                }

                string ozelIkonStore = !string.IsNullOrEmpty(secilen.IkonYolu) ? secilen.IkonYolu : "";
                Yardimci.UrlDosyasiYaz(kayitYoluStore, hedef, ozelIkonStore);

                ProgramlariListele();
                int index = lstProgramlar.Items.IndexOf(Path.GetFileNameWithoutExtension(kayitYoluStore));
                if (index >= 0) lstProgramlar.SelectedIndex = index;
                ProgramSirasiniKaydet();
            }
        }

        // 3. WEB SİTESİ VE KLASÖR DESTEĞİ
        private void WebLinkiEkle()
        {
            if (lstGruplar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen önce soldan bir kategori seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string linkAdi, webAdresi;
            if (WebLinkiSorDialog.Goster(out linkAdi, out webAdresi))
            {
                string seciliGrup = lstGruplar.SelectedItem.ToString();
                string kayitYolu = Path.Combine(Program.BaseDir, seciliGrup, linkAdi + ".url");
                Yardimci.UrlDosyasiYaz(kayitYolu, webAdresi, "");

                ProgramlariListele();
                int index = lstProgramlar.Items.IndexOf(linkAdi);
                if (index >= 0) lstProgramlar.SelectedIndex = index;
                ProgramSirasiniKaydet();
            }
        }

        private void KlasorEkle()
        {
            if (lstGruplar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen önce soldan bir kategori seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Menüye eklenecek klasörü seçin:";
                fbd.ShowNewFolderButton = false;

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string seciliKlasor = fbd.SelectedPath;
                    string varsayilanAd = Path.GetFileName(seciliKlasor);
                    if (string.IsNullOrEmpty(varsayilanAd)) varsayilanAd = seciliKlasor.Replace(":", "").Replace("\\", "_");

                    string yeniAd = IsimSorDialog.Goster("Klasör Adı Belirle", "Bu klasör menüde hangi isimle görünsün?", varsayilanAd);
                    yeniAd = Yardimci.DosyaAdiTemizle(yeniAd);
                    if (string.IsNullOrEmpty(yeniAd)) return;

                    string seciliGrup = lstGruplar.SelectedItem.ToString();
                    string kayitYolu = Path.Combine(Program.BaseDir, seciliGrup, yeniAd + ".url");
                    Yardimci.UrlDosyasiYaz(kayitYolu, seciliKlasor, "");

                    ProgramlariListele();
                    int index = lstProgramlar.Items.IndexOf(yeniAd);
                    if (index >= 0) lstProgramlar.SelectedIndex = index;
                    ProgramSirasiniKaydet();
                }
            }
        }

        // 5. KATEGORİLER ARASI PROGRAM TAŞIMA
        private void ProgramiKategoriyeTasi(string kaynakGrup, string hedefGrup, string progAdi)
        {
            try
            {
                string kaynakKlasor = Path.Combine(Program.BaseDir, kaynakGrup);
                string hedefKlasor = Path.Combine(Program.BaseDir, hedefGrup);
                string eskiYol = Yardimci.ProgramDosyaYoluBul(kaynakKlasor, progAdi);

                if (!File.Exists(eskiYol)) return;

                string ext = Path.GetExtension(eskiYol);
                if (string.IsNullOrEmpty(ext)) ext = ".url";

                string yeniYol = Path.Combine(hedefKlasor, progAdi + ext);

                if (File.Exists(yeniYol))
                {
                    int sayac = 2;
                    while (File.Exists(Path.Combine(hedefKlasor, progAdi + " (" + sayac + ")" + ext)))
                    {
                        sayac++;
                    }
                    yeniYol = Path.Combine(hedefKlasor, progAdi + " (" + sayac + ")" + ext);
                }

                File.Move(eskiYol, yeniYol);

                ProgramSirasiniKaydet();

                int targetIdx = lstGruplar.Items.IndexOf(hedefGrup);
                if (targetIdx >= 0)
                {
                    lstGruplar.SelectedIndex = targetIdx;
                }
                else
                {
                    ProgramlariListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Program taşınırken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProgramTasiButonTiklandi()
        {
            if (lstGruplar.SelectedItem == null || lstProgramlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen taşımak istediğiniz programı seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string mevcutGrup = lstGruplar.SelectedItem.ToString();
            string progAdi = lstProgramlar.SelectedItem.ToString();

            List<string> tumGruplar = new List<string>();
            foreach (object item in lstGruplar.Items)
            {
                tumGruplar.Add(item.ToString());
            }

            if (tumGruplar.Count <= 1)
            {
                MessageBox.Show("Taşınabilecek başka bir kategori bulunmuyor. Önce yeni bir kategori oluşturun.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string hedefGrup = KategoriSecimDialog.Goster(progAdi, mevcutGrup, tumGruplar);
            if (!string.IsNullOrEmpty(hedefGrup))
            {
                ProgramiKategoriyeTasi(mevcutGrup, hedefGrup, progAdi);
                MessageBox.Show("'" + progAdi + "' programı başarıyla '" + hedefGrup + "' kategorisine taşındı!", "Taşıma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 6. TEK TIKLA YEDEK AL & GERİ YÜKLE
        private void Yedekle()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Hızlı Menü Yedek Dosyası Kaydet (.zip)";
                sfd.Filter = "Hızlı Menü Yedeği (*.zip)|*.zip|Tüm Dosyalar (*.*)|*.*";
                sfd.FileName = "HizliMenu_Yedek_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".zip";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Yardimci.YedekAl(sfd.FileName);
                        MessageBox.Show("✨ Tüm kategoriler, programlar, ikonlar ve ayarlar başarıyla yedeklendi!\n\nDosya: " + sfd.FileName, "Yedekleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Yedekleme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void GeriYukle()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Yüklenecek Hızlı Menü Yedek Dosyasını Seçin (.zip)";
                ofd.Filter = "Hızlı Menü Yedeği (*.zip)|*.zip|Tüm Dosyalar (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    DialogResult dr = MessageBox.Show(
                        "Mevcut tüm kategoriler, programlar ve ayarlar bu yedek dosyası ile güncellenecektir.\n\nDevam etmek istiyor musunuz?",
                        "Geri Yükleme Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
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
                            int bIdx = cmbTus.FindStringExact(_ayarlar.KisayolTus ?? "Q");
                            if (bIdx >= 0) cmbTus.SelectedIndex = bIdx;
                            KisayolOnizlemeGuncelle();

                            GruplariListele();
                            MessageBox.Show("✨ Yedek başarıyla geri yüklendi! Menünüz ve kategorileriniz güncellendi.", "Geri Yükleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Geri yükleme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void ProgramAdiDegistir()
        {
            if (lstGruplar.SelectedItem == null || lstProgramlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen sağdaki listeden adını değiştirmek istediğiniz programı seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string grup = lstGruplar.SelectedItem.ToString();
            string eskiAd = lstProgramlar.SelectedItem.ToString();
            string grupKlasoru = Path.Combine(Program.BaseDir, grup);
            string eskiYol = Yardimci.ProgramDosyaYoluBul(grupKlasoru, eskiAd);

            string yeniAd = IsimSorDialog.Goster("Program Adını Değiştir", "Programın menüdeki yeni görünen adını yazın:", eskiAd);
            yeniAd = Yardimci.DosyaAdiTemizle(yeniAd);

            if (string.IsNullOrEmpty(yeniAd) || string.Equals(yeniAd, eskiAd, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string ext = Path.GetExtension(eskiYol);
            if (string.IsNullOrEmpty(ext)) ext = ".url";

            string yeniYol = Path.Combine(grupKlasoru, yeniAd + ext);
            if (File.Exists(yeniYol))
            {
                MessageBox.Show("Bu isimde bir kısayol bu kategoride zaten var!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                File.Move(eskiYol, yeniYol);
                ProgramlariListele();

                int index = lstProgramlar.Items.IndexOf(yeniAd);
                if (index >= 0) lstProgramlar.SelectedIndex = index;
                ProgramSirasiniKaydet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yeniden adlandırma sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProgramIkonuDegistir()
        {
            if (lstGruplar.SelectedItem == null || lstProgramlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen sağdaki listeden ikonunu değiştirmek istediğiniz programı seçin!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "İkon ve Resim Dosyaları (*.ico;*.png;*.jpg;*.exe)|*.ico;*.png;*.jpg;*.jpeg;*.bmp;*.exe|Tüm Dosyalar (*.*)|*.*";
                ofd.Title = "Program İçin Özel İkon Seçin (.ico, .png, .exe)";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string grup = lstGruplar.SelectedItem.ToString();
                        string progAd = lstProgramlar.SelectedItem.ToString();
                        string grupKlasoru = Path.Combine(Program.BaseDir, grup);
                        string dosyaYolu = Yardimci.ProgramDosyaYoluBul(grupKlasoru, progAd);

                        string temizProgAd = Yardimci.DosyaAdiTemizle(progAd).Replace(" ", "_");
                        string icoYolu = Yardimci.GercekIcoOlustur(ofd.FileName, "prog_" + temizProgAd);
                        if (string.IsNullOrEmpty(icoYolu))
                        {
                            icoYolu = ofd.FileName;
                        }

                        if (dosyaYolu.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                        {
                            string urlYolu = Path.Combine(grupKlasoru, progAd + ".url");
                            Yardimci.UrlDosyasiYaz(urlYolu, dosyaYolu, icoYolu);
                            try { File.Delete(dosyaYolu); } catch { }
                        }
                        else
                        {
                            string hedef, eskiIkon;
                            Yardimci.UrlDosyasiOku(dosyaYolu, out hedef, out eskiIkon);
                            Yardimci.UrlDosyasiYaz(dosyaYolu, hedef, icoYolu);
                        }

                        lstProgramlar.Invalidate();
                        lstProgramlar.Refresh();
                        MessageBox.Show("'" + progAd + "' programının ikonu güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("İkon güncellenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ProgramSil()
        {
            if (lstGruplar.SelectedItem == null || lstProgramlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen listeden kaldırmak istediğiniz programı seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string progAd = lstProgramlar.SelectedItem.ToString();
            DialogResult dr = MessageBox.Show(
                "'" + progAd + "' programını bu kategoriden kaldırmak istediğinize emin misiniz?",
                "Programı Kaldır",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    string grupKlasoru = Path.Combine(Program.BaseDir, lstGruplar.SelectedItem.ToString());
                    string yol = Yardimci.ProgramDosyaYoluBul(grupKlasoru, progAd);
                    if (File.Exists(yol))
                    {
                        File.Delete(yol);
                    }
                    ProgramlariListele();
                    ProgramSirasiniKaydet();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Program kaldırılırken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GruplariListele()
        {
            string secili = lstGruplar.SelectedItem != null ? lstGruplar.SelectedItem.ToString() : null;
            lstGruplar.Items.Clear();

            if (Directory.Exists(Program.BaseDir))
            {
                List<string> klasorler = Yardimci.SiraliKategorileriGetir(Program.BaseDir);

                foreach (string d in klasorler)
                {
                    lstGruplar.Items.Add(Path.GetFileName(d));
                }
            }

            if (lstGruplar.Items.Count > 0)
            {
                if (!string.IsNullOrEmpty(secili) && lstGruplar.Items.Contains(secili))
                {
                    lstGruplar.SelectedItem = secili;
                }
                else
                {
                    lstGruplar.SelectedIndex = 0;
                }
            }
            else
            {
                lstProgramlar.Items.Clear();
            }
        }

        private void ProgramlariListele()
        {
            lstProgramlar.Items.Clear();
            if (lstGruplar.SelectedItem == null) return;

            string yol = Path.Combine(Program.BaseDir, lstGruplar.SelectedItem.ToString());
            if (Directory.Exists(yol))
            {
                List<string> dosyalar = Yardimci.SiraliProgramlariGetir(yol);

                foreach (string f in dosyalar)
                {
                    lstProgramlar.Items.Add(Path.GetFileNameWithoutExtension(f));
                }
            }

            if (lstProgramlar.Items.Count > 0)
            {
                lstProgramlar.SelectedIndex = 0;
            }
            lstProgramlar.Invalidate();
        }

        private void KategoriYukariTasi()
        {
            int index = lstGruplar.SelectedIndex;
            if (index <= 0) return;

            object item = lstGruplar.Items[index];
            lstGruplar.Items.RemoveAt(index);
            lstGruplar.Items.Insert(index - 1, item);
            lstGruplar.SelectedIndex = index - 1;

            KategoriSirasiniKaydet();
        }

        private void KategoriAsagiTasi()
        {
            int index = lstGruplar.SelectedIndex;
            if (index < 0 || index >= lstGruplar.Items.Count - 1) return;

            object item = lstGruplar.Items[index];
            lstGruplar.Items.RemoveAt(index);
            lstGruplar.Items.Insert(index + 1, item);
            lstGruplar.SelectedIndex = index + 1;

            KategoriSirasiniKaydet();
        }

        private void KategoriSirasiniKaydet()
        {
            List<string> sirali = new List<string>();
            foreach (object item in lstGruplar.Items)
            {
                sirali.Add(item.ToString());
            }
            Yardimci.KategoriSirasiniKaydet(Program.BaseDir, sirali);
        }

        private void ProgramYukariTasi()
        {
            int index = lstProgramlar.SelectedIndex;
            if (index <= 0) return;

            object item = lstProgramlar.Items[index];
            lstProgramlar.Items.RemoveAt(index);
            lstProgramlar.Items.Insert(index - 1, item);
            lstProgramlar.SelectedIndex = index - 1;

            ProgramSirasiniKaydet();
        }

        private void ProgramAsagiTasi()
        {
            int index = lstProgramlar.SelectedIndex;
            if (index < 0 || index >= lstProgramlar.Items.Count - 1) return;

            object item = lstProgramlar.Items[index];
            lstProgramlar.Items.RemoveAt(index);
            lstProgramlar.Items.Insert(index + 1, item);
            lstProgramlar.SelectedIndex = index + 1;

            ProgramSirasiniKaydet();
        }

        private void ProgramSirasiniKaydet()
        {
            if (lstGruplar.SelectedItem == null) return;
            string katKlasor = Path.Combine(Program.BaseDir, lstGruplar.SelectedItem.ToString());

            List<string> sirali = new List<string>();
            foreach (object item in lstProgramlar.Items)
            {
                sirali.Add(item.ToString());
            }
            Yardimci.ProgramSirasiniKaydet(katKlasor, sirali);
        }
    }
}