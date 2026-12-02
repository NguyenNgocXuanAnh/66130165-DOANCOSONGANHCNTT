using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MoTaThuatToan_Dijkstra
{
    public partial class Form1 : Form
    {
        List<string[]> steps = new List<string[]>();
        List<(int u, int v, int w)> edges = new List<(int u, int v, int w)>();
        int[] dist = new int[0];            // dist[i] = khoảng cách hiện biết, -1 là chưa biết
        int stepIndex = 0;                  // đang ở bước thứ mấy
        int curNode = -1, relU = -1, relV = -1;
        int n = 0, u = 0, v = 0;            // n: số đỉnh, u: đỉnh bắt đầu, v: đỉnh kết thúc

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

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            string[] tok = txtInput.Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (tok.Length < 4)
            {
                MessageBox.Show("Dữ liệu đầu vào chưa đủ thông tin đồ thị.");
                return;
            }

            n = int.Parse(tok[0]);
            int m = int.Parse(tok[1]);
            u = int.Parse(tok[2]);
            v = int.Parse(tok[3]);

            edges.Clear();
            for (int i = 0; i < m; i++)
            {
                edges.Add((
                    int.Parse(tok[4 + 3 * i]),
                    int.Parse(tok[5 + 3 * i]),
                    int.Parse(tok[6 + 3 * i])
                ));
            }

            string dir = AppDomain.CurrentDomain.BaseDirectory;
            File.WriteAllText(Path.Combine(dir, "input.txt"), txtInput.Text);

            var psi = new ProcessStartInfo(Path.Combine(dir, "Dijkstra_algo.exe"));
            psi.WorkingDirectory = dir;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            using (Process p = Process.Start(psi))
            {
                p.WaitForExit();
            }

            string outPath = Path.Combine(dir, "output.txt");
            if (File.Exists(outPath))
                lblResult.Text = File.ReadAllText(outPath);

            steps.Clear();
            lstLog.Items.Clear();
            string stepsPath = Path.Combine(dir, "steps.txt");
            if (File.Exists(stepsPath))
            {
                foreach (string line in File.ReadAllLines(stepsPath))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    steps.Add(parts);
                    lstLog.Items.Add(line.Trim());
                }
            }

            dist = new int[n + 1];
            for (int i = 1; i <= n; i++) dist[i] = -1;
            if (u >= 1 && u <= n) dist[u] = 0;

            stepIndex = 0;
            curNode = -1;
            relU = -1;
            relV = -1;

            picGraph.Invalidate();
        }

        private Point[] GetPositions()
        {
            Point[] pos = new Point[n + 1];
            int cx = picGraph.Width / 2;
            int cy = picGraph.Height / 2;
            int R = Math.Max(20, Math.Min(cx, cy) - 60);

            for (int i = 1; i <= n; i++)
            {
                double ang = 2 * Math.PI * (i - 1) / n - Math.PI / 2;
                pos[i] = new Point(
                    cx + (int)(R * Math.Cos(ang)),
                    cy + (int)(R * Math.Sin(ang))
                );
            }
            return pos;
        }

        private void picGraph_Paint(object sender, PaintEventArgs e)
        {
            if (n <= 0 || dist == null || dist.Length != n + 1) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Point[] pos = GetPositions();

            using (Font boldFont = new Font(Font.FontFamily, 10, FontStyle.Bold))
            using (StringFormat center = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                foreach (var ed in edges)
                {
                    if (ed.u < 1 || ed.u > n || ed.v < 1 || ed.v > n) 
                        continue;

                    Pen edgePen = Pens.Gray;
                    bool isRelEdge = (ed.u == relU && ed.v == relV) || (ed.u == relV && ed.v == relU);
                    if (isRelEdge)
                        edgePen = new Pen(Color.OrangeRed, 4);

                    g.DrawLine(edgePen, pos[ed.u], pos[ed.v]);
                    if (isRelEdge) edgePen.Dispose();

                    int midX = (pos[ed.u].X + pos[ed.v].X) / 2;
                    int midY = (pos[ed.u].Y + pos[ed.v].Y) / 2;
                    g.DrawString(ed.w.ToString(), boldFont, Brushes.Red, midX, midY);
                }

                for (int i = 1; i <= n; i++)
                {
                    Brush fillBrush = Brushes.White;
                    if (i == curNode)
                        fillBrush = Brushes.Gold;
                    else if (dist[i] >= 0)
                        fillBrush = Brushes.LightSkyBlue;

                    g.FillEllipse(fillBrush, pos[i].X - 20, pos[i].Y - 20, 40, 40);
                    g.DrawEllipse(Pens.Black, pos[i].X - 20, pos[i].Y - 20, 40, 40);

                    Rectangle nodeRect = new Rectangle(pos[i].X - 20, pos[i].Y - 20, 40, 40);
                    g.DrawString(i.ToString(), boldFont, Brushes.Black, nodeRect, center);

                    string dText = dist[i] >= 0 ? "d=" + dist[i] : "d=∞";
                    g.DrawString(dText, boldFont, Brushes.DarkBlue, pos[i].X - 24, pos[i].Y + 22);
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

        }
    }
}