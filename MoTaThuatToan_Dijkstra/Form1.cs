using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MoTaThuatToan_Dijkstra
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void picGraph_Click(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;   // thư mục chứa chương trình C#

            File.WriteAllText(Path.Combine(dir, "input.txt"), txtInput.Text);

            var psi = new ProcessStartInfo(Path.Combine(dir, "dijkstra.exe"));
            psi.WorkingDirectory = dir;   // để exe tìm đúng input.txt
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;    // không hiện cửa sổ đen
            Process p = Process.Start(psi);
            p.WaitForExit();              // đợi exe chạy xong

            lblResult.Text = File.ReadAllText(Path.Combine(dir, "output.txt"));

        }
    }
}
