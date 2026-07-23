using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.IO.Compression;
using System.Drawing;

namespace ZenBladeInstaller
{
    public class SetupForm : Form
    {
        private TextBox txtPath;
        private Button btnInstall;
        private ProgressBar progressBar;
        private Label lblStatus;
        private CheckBox chkShortcut;
        private CheckBox chkLaunch;

        public SetupForm()
        {
            this.Text = "ZenBlade AR Setup Wizard";
            this.Size = new Size(500, 360);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Title Label
            Label lblTitle = new Label() {
                Text = "ZenBlade AR: Spatial Fruit Master",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                Location = new Point(20, 20),
                Size = new Size(460, 35)
            };
            this.Controls.Add(lblTitle);

            // Subtitle
            Label lblSub = new Label() {
                Text = "Installer ini akan memasang game ZenBlade AR beserta seluruh modul penjejak tangan (MediaPipe) di laptop Anda.",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(20, 60),
                Size = new Size(440, 45)
            };
            this.Controls.Add(lblSub);

            // Install Path Label
            Label lblPath = new Label() {
                Text = "Pilih Lokasi Pemasangan:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(20, 115),
                Size = new Size(440, 20)
            };
            this.Controls.Add(lblPath);

            // Textbox for Path (Pasang ke LocalAppData agar tidak perlu admin rights!)
            string defaultPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZenBladeAR");
            txtPath = new TextBox() {
                Text = defaultPath,
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, 140),
                Size = new Size(350, 25)
            };
            this.Controls.Add(txtPath);

            // Browse button
            Button btnBrowse = new Button() {
                Text = "Telusuri...",
                Font = new Font("Segoe UI", 9),
                Location = new Point(380, 138),
                Size = new Size(90, 26)
            };
            btnBrowse.Click += (s, e) => {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    fbd.SelectedPath = txtPath.Text;
                    if (fbd.ShowDialog() == DialogResult.OK)
                    {
                        txtPath.Text = fbd.SelectedPath;
                    }
                }
            };
            this.Controls.Add(btnBrowse);

            // Checkbox for Shortcut
            chkShortcut = new CheckBox() {
                Text = "Buat Pintasan di Desktop (Desktop Shortcut)",
                Checked = true,
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, 180),
                Size = new Size(440, 20)
            };
            this.Controls.Add(chkShortcut);

            // Checkbox for Launch
            chkLaunch = new CheckBox() {
                Text = "Jalankan ZenBlade AR setelah pemasangan selesai",
                Checked = true,
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, 205),
                Size = new Size(440, 20)
            };
            this.Controls.Add(chkLaunch);

            // Progress bar
            progressBar = new ProgressBar() {
                Location = new Point(20, 240),
                Size = new Size(450, 20),
                Visible = false
            };
            this.Controls.Add(progressBar);

            // Status label
            lblStatus = new Label() {
                Text = "Siap untuk memasang.",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                Location = new Point(20, 265),
                Size = new Size(450, 20),
                Visible = false
            };
            this.Controls.Add(lblStatus);

            // Install button
            btnInstall = new Button() {
                Text = "Pasang (Install)",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(330, 275),
                Size = new Size(140, 35)
            };
            btnInstall.FlatAppearance.BorderSize = 0;
            btnInstall.Click += BtnInstall_Click;
            this.Controls.Add(btnInstall);
        }

        private void BtnInstall_Click(object sender, EventArgs e)
        {
            string installPath = txtPath.Text.Trim();
            if (string.IsNullOrEmpty(installPath))
            {
                MessageBox.Show("Lokasi pemasangan tidak boleh kosong!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnInstall.Enabled = false;
            progressBar.Visible = true;
            lblStatus.Visible = true;
            txtPath.Enabled = false;
            chkBrowseEnabled(false);
            chkShortcut.Enabled = false;
            chkLaunch.Enabled = false;

            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = "Mengekstrak file permainan (proses ini memerlukan waktu beberapa detik)...";

            // Jalankan ekstraksi di background thread agar GUI tidak freeze
            System.Threading.ThreadPool.QueueUserWorkItem((state) => {
                try
                {
                    if (!Directory.Exists(installPath))
                    {
                        Directory.CreateDirectory(installPath);
                    }

                    // Membaca file ZIP yang tertanam sebagai resource installer
                    Assembly assembly = Assembly.GetExecutingAssembly();
                    using (Stream resourceStream = assembly.GetManifestResourceStream("game.zip"))
                    {
                        if (resourceStream == null)
                        {
                            throw new Exception("File arsip game.zip tidak ditemukan di dalam installer!");
                        }
                        
                        using (ZipArchive archive = new ZipArchive(resourceStream))
                        {
                            foreach (ZipArchiveEntry entry in archive.Entries)
                            {
                                string fullPath = Path.Combine(installPath, entry.FullName);
                                string directoryPath = Path.GetDirectoryName(fullPath);
                                
                                if (!Directory.Exists(directoryPath))
                                {
                                    Directory.CreateDirectory(directoryPath);
                                }
                                
                                if (!string.IsNullOrEmpty(entry.Name)) // Jika merupakan file
                                {
                                    entry.ExtractToFile(fullPath, true); // true = overwrite
                                }
                            }
                        }
                    }

                    // Buat shortcut desktop jika dicentang
                    if (chkShortcut.Checked)
                    {
                        CreateDesktopShortcut(installPath);
                    }

                    this.Invoke((Action)(() => {
                        lblStatus.Text = "Pemasangan selesai!";
                        progressBar.Style = ProgressBarStyle.Blocks;
                        progressBar.Value = 100;
                        MessageBox.Show("Pemasangan ZenBlade AR selesai dengan sukses!", "Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (chkLaunch.Checked)
                        {
                            string batPath = Path.Combine(installPath, "run_game.bat");
                            if (File.Exists(batPath))
                            {
                                System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo() {
                                    FileName = batPath,
                                    WorkingDirectory = installPath
                                };
                                System.Diagnostics.Process.Start(psi);
                            }
                        }
                        this.Close();
                    }));
                }
                catch (Exception ex)
                {
                    this.Invoke((Action)(() => {
                        MessageBox.Show("Terjadi kesalahan saat pemasangan:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnInstall.Enabled = true;
                        progressBar.Visible = false;
                        lblStatus.Text = "Pemasangan gagal.";
                        txtPath.Enabled = true;
                        chkBrowseEnabled(true);
                        chkShortcut.Enabled = true;
                        chkLaunch.Enabled = true;
                    }));
                }
            });
        }

        private void chkBrowseEnabled(bool enable)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button && ctrl.Text == "Telusuri...")
                {
                    ctrl.Enabled = enable;
                }
            }
        }

        private void CreateDesktopShortcut(string targetDir)
        {
            try
            {
                string desktopFolder = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string shortcutPath = Path.Combine(desktopFolder, "ZenBlade AR.lnk");
                
                // COM interop dinamis untuk WScript.Shell (membuat shortcut .lnk)
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(shellType);
                object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcutPath });
                
                Type shortcutType = shortcut.GetType();
                shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { Path.Combine(targetDir, "run_game.bat") });
                shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { targetDir });
                shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { "Mainkan ZenBlade AR" });
                
                // Assign icon game jika diinginkan
                string exePath = Path.Combine(targetDir, "ZenBladeAR.exe");
                if (File.Exists(exePath))
                {
                    shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { exePath + ",0" });
                }
                
                shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gagal membuat shortcut: " + ex.Message);
            }
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SetupForm());
        }
    }
}
