using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HW4
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, int> naturalFreq = new Dictionary<string, int>
        {
            { "Do", 523 },
            { "Re", 587 },
            { "Mi", 659 },
            { "Fa", 698 },
            { "Sol", 784 },
            { "La", 880 },
            { "Si", 988 },
            { "HighDo", 1047 }
        };

        private readonly Dictionary<string, int> sharpFreq = new Dictionary<string, int>
        {
            { "Do", 554 },
            { "Re", 622 },
            { "Mi", 698 },
            { "Fa", 740 },
            { "Sol", 831 },
            { "La", 932 },
            { "Si", 1047 },
            { "HighDo", 1109 }
        };

        private bool isSharpMode;

        public Form1()
        {
            InitializeComponent();
            UpdateModeLabel();
        }

        private void PlayNote(string note)
        {
            var source = isSharpMode ? sharpFreq : naturalFreq;
            if (!source.TryGetValue(note, out int freq))
            {
                return;
            }

            try
            {
                Console.Beep(freq, 220);
            }
            catch
            {
                System.Media.SystemSounds.Beep.Play();
            }
        }

        private void UpdateModeLabel()
        {
            lblMode.Text = isSharpMode ? "目前: #音模式" : "目前: 自然音模式";
            btnSharpToggle.Text = isSharpMode ? "切回自然音" : "切換 # 音模式";
        }

        private void btnSharpToggle_Click(object sender, EventArgs e)
        {
            isSharpMode = !isSharpMode;
            UpdateModeLabel();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.A:
                    PlayNote("Do");
                    break;
                case Keys.S:
                    PlayNote("Re");
                    break;
                case Keys.D:
                    PlayNote("Mi");
                    break;
                case Keys.F:
                    PlayNote("Fa");
                    break;
                case Keys.G:
                    PlayNote("Sol");
                    break;
                case Keys.H:
                    PlayNote("La");
                    break;
                case Keys.J:
                    PlayNote("Si");
                    break;
                case Keys.K:
                    PlayNote("HighDo");
                    break;
                case Keys.Space:
                    isSharpMode = !isSharpMode;
                    UpdateModeLabel();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void btnDo_Click(object sender, EventArgs e) => PlayNote("Do");
        private void btnRe_Click(object sender, EventArgs e) => PlayNote("Re");
        private void btnMi_Click(object sender, EventArgs e) => PlayNote("Mi");
        private void btnFa_Click(object sender, EventArgs e) => PlayNote("Fa");
        private void btnSol_Click(object sender, EventArgs e) => PlayNote("Sol");
        private void btnLa_Click(object sender, EventArgs e) => PlayNote("La");
        private void btnSi_Click(object sender, EventArgs e) => PlayNote("Si");
        private void btnHighDo_Click(object sender, EventArgs e) => PlayNote("HighDo");
    }
}
