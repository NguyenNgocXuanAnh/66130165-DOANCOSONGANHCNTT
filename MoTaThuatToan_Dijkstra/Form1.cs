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
        private Point[] nodePos = new Point[0];
        private readonly Random rng = new Random();
        //thực hiện tô màu đường đi 
        List<int> path = new List<int>();
        bool finished = false;
        string resultText = "";
        bool isAutoRunning = false;
        const int NodeR = 22;      // bán kính đỉnh (đổi cho khớp bán kính bạn vẽ)
        int dragIdx = -1;          // chỉ số đỉnh đang được kéo (-1 là không kéo đỉnh nào)
        Point dragOff;             // độ lệch giữa vị trí chuột và tâm đỉnh
        List<int> stepHistory = new List<int>(); // lưu stepIndex sau mỗi lần bấm Bước tiếp
        public Form1()
        {
            InitializeComponent();

            typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
            )?.SetValue(picGraph, true, null);

            picGraph.MouseDown += picGraph_MouseDown;
            picGraph.MouseMove += picGraph_MouseMove;
            picGraph.MouseUp += picGraph_MouseUp;
        }

        private int HitNode(Point p)
        {
            if (nodePos == null || nodePos.Length <= 1) return -1;

            // Duyệt ngược từ đỉnh vẽ sau cùng (nằm trên) về 1
            for (int i = Math.Min(n, nodePos.Length - 1); i >= 1; i--)
            {
                int dx = p.X - nodePos[i].X;
                int dy = p.Y - nodePos[i].Y;
                if (dx * dx + dy * dy <= NodeR * NodeR)
                    return i;
            }
            return -1;
        }

        private void picGraph_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            dragIdx = HitNode(e.Location);
            if (dragIdx >= 1)
            {
                dragOff = new Point(nodePos[dragIdx].X - e.X, nodePos[dragIdx].Y - e.Y);
                picGraph.Cursor = Cursors.SizeAll;
            }
        }

        private void picGraph_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragIdx >= 1 && dragIdx < nodePos.Length)
            {
                int x = Math.Max(NodeR, Math.Min(picGraph.Width - NodeR, e.X + dragOff.X));
                int y = Math.Max(NodeR, Math.Min(picGraph.Height - NodeR, e.Y + dragOff.Y));
                nodePos[dragIdx] = new Point(x, y);
                picGraph.Invalidate();
            }
            else
            {
                picGraph.Cursor = HitNode(e.Location) >= 1 ? Cursors.Hand : Cursors.Default;
            }
        }

        private void picGraph_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragIdx = -1;
                picGraph.Cursor = HitNode(e.Location) >= 1 ? Cursors.Hand : Cursors.Default;
            }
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void timeline_Tick(object sender, EventArgs e)
        {
            btnNext_Click(sender, e);   // giống như người dùng bấm "Bước tiếp"
        }
        private void btnAuto_Click(object sender, EventArgs e)
        {
            if (timeline.Enabled)        // đang chạy -> dừng
            {
                timeline.Stop();
                btnAuto.Text = "Tự chạy";
            }
            else                         // đang dừng -> chạy
            {
                if (steps.Count == 0)
                {
                    MessageBox.Show("Hãy bấm \"Chạy thuật toán\" trước.");
                    return;
                }
                timeline.Start();
                btnAuto.Text = "Dừng";
            }
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            nodePos = new Point[0];
            path.Clear();
            finished = false;
            resultText = "";
            lblResult.Text = "";
            timeline.Stop();
            btnAuto.Text = "Tự chạy";
            nodePos = new Point[0];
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
            {
                lblResult.Text = File.ReadAllText(outPath);
                string[] outLines = File.ReadAllLines(outPath);
                if (outLines.Length == 0 || outLines[0].Trim() == "-1")
                {
                    resultText = "Không có đường đi";
                    MessageBox.Show("Không có đường đi từ đỉnh " + u + " đến đỉnh " + v + ".", "Thông báo");
                }
                else
                {
                    string minDist = outLines[0].Trim();
                    if (outLines.Length >= 2)
                    {
                        string[] pTokens = outLines[1].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string item in pTokens)
                        {
                            path.Add(int.Parse(item));
                        }
                    }
                    resultText = "Độ dài ngắn nhất = " + minDist + "\nĐường đi: " + string.Join(" → ", path);
                }
            }
                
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

        private void btnReturn_Click(object sender, EventArgs e)
        {
            timeline.Stop();
            btnAuto.Text = "Tự chạy";

            if (stepHistory.Count == 0 || dist == null || dist.Length != n + 1)
                return;

            int target = stepHistory[stepHistory.Count - 1];
            stepHistory.RemoveAt(stepHistory.Count - 1);

            // Đặt lại dist, trạng thái và nhật ký từ đầu đến đúng mốc 'target'
            for (int i = 1; i <= n; i++) dist[i] = -1;
            if (u >= 1 && u <= n) dist[u] = 0;

            curNode = -1;
            relU = -1;
            relV = -1;
            finished = false;
            lblResult.Text = "";
            lstLog.Items.Clear();

            for (int i = 0; i < target && i < steps.Count; i++)
            {
                string[] st = steps[i];
                relU = -1;
                relV = -1;

                if (st[0] == "POP")
                {
                    curNode = int.Parse(st[1]);
                    lstLog.Items.Add("Lấy đỉnh " + st[1] + " ra xét");
                }
                else if (st[0] == "UPDATE")
                {
                    relU = int.Parse(st[1]);
                    relV = int.Parse(st[2]);
                    dist[int.Parse(st[2])] = int.Parse(st[3]);
                    lstLog.Items.Add("Cập nhật khoảng cách từ " + st[1] + " đến " + st[2] + " = " + st[3]);
                }
                else if (st[0] == "SKIP")
                {
                    lstLog.Items.Add("Bỏ qua đỉnh " + st[1] + " vì đã xét rồi");
                }
                else if (st[0] == "DONE")
                {
                    curNode = -1;
                    finished = true;
                    lblResult.Text = resultText;
                    lstLog.Items.Add("Hoàn tất mô tả thuật toán - Định tuyến đường đi");
                }
            }

            stepIndex = target;
            if (lstLog.Items.Count > 0)
                lstLog.TopIndex = lstLog.Items.Count - 1;

            picGraph.Invalidate();
        }

        private Point[] GetPositions()
        {
            if (n <= 0) return new Point[0];

            if (nodePos == null || nodePos.Length != n + 1)
            {
                nodePos = new Point[n + 1];
                int pad = 50;
                int maxX = Math.Max(pad + 20, picGraph.Width - pad);
                int maxY = Math.Max(pad + 20, picGraph.Height - pad);
                int minDist = 90;

                for (int i = 1; i <= n; i++)
                {
                    Point best = new Point(rng.Next(pad, maxX), rng.Next(pad, maxY));
                    for (int attempt = 0; attempt < 300; attempt++)
                    {
                        Point c = new Point(rng.Next(pad, maxX), rng.Next(pad, maxY));
                        bool ok = true;
                        for (int j = 1; j < i; j++)
                        {
                            int dx = c.X - nodePos[j].X;
                            int dy = c.Y - nodePos[j].Y;
                            if (dx * dx + dy * dy < minDist * minDist)
                            {
                                ok = false;
                                break;
                            }
                        }
                        best = c;
                        if (ok) break;
                    }
                    nodePos[i] = best;
                }
            }

            return nodePos;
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
                    bool disposedPen = false;

                    if (IsPathEdge(ed.u, ed.v))
                    {
                        edgePen = new Pen(Color.Green, 5f);
                        disposedPen = true;
                    }
                    else if (isRelEdge)
                    {
                        edgePen = new Pen(Color.OrangeRed, 4);
                        disposedPen = true;
                    }

                    g.DrawLine(edgePen, pos[ed.u], pos[ed.v]);
                    if (disposedPen) edgePen.Dispose();
                }

                for (int i = 1; i <= n; i++)
                {
                    Brush fillBrush = Brushes.White;
                    if (i == v)
                        fillBrush = Brushes.LimeGreen;
                    else if (finished && path.Contains(i))
                        fillBrush = Brushes.LightGreen;
                    else if (i == curNode)
                        fillBrush = Brushes.Gold;
                    else if (dist[i] >= 0)
                        fillBrush = Brushes.LightSkyBlue;

                    g.FillEllipse(fillBrush, pos[i].X - 20, pos[i].Y - 20, 40, 40);
                    g.DrawEllipse(Pens.Black, pos[i].X - 20, pos[i].Y - 20, 40, 40);

                    Rectangle nodeRect = new Rectangle(pos[i].X - 20, pos[i].Y - 20, 40, 40);
                    g.DrawString(i.ToString(), boldFont, Brushes.Black, nodeRect, center);

                    string dText = dist[i] >= 0 ? "d=" + dist[i] : "d=1e9";
                    g.DrawString(dText, boldFont, Brushes.DarkBlue, pos[i].X - 24, pos[i].Y + 22);
                   
                }


            }
            
        }

        private bool IsPathEdge(int a, int b)
        {
            if (!finished || path.Count < 2) return false;
            for (int i = 0; i + 1 < path.Count; i++)
            {
                if ((path[i] == a && path[i + 1] == b) || (path[i] == b && path[i + 1] == a))
                    return true;
            }
            return false;
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (stepIndex >= steps.Count)    // hết bước thì dừng đồng hồ
            {
                timeline.Stop();
                btnAuto.Text = "Tự chạy";
                return;
            }
            string[] st = steps[stepIndex];
            stepIndex++;
            relU = -1; relV = -1;

            if (st[0] == "POP")
            {
                curNode = int.Parse(st[1]);
                lstLog.Items.Add("Lấy đỉnh " + st[1] + " ra xét");
            }
            // TODO: xử lý "UPDATE", "SKIP", "DONE"
            else if (st[0] == "UPDATE")
            {
                relU = int.Parse(st[1]);
                relV = int.Parse(st[2]);
                int w = int.Parse(st[3]);
                lstLog.Items.Add("Cập nhật khoảng cách từ " + st[1] + " đến " + st[2] + " = " + st[3]);
                dist[int.Parse(st[2])] = int.Parse(st[3]);
            }
            else if (st[0] == "SKIP")
            {

                lstLog.Items.Add("Bỏ qua đỉnh " + st[1] + " vì đã xét rồi");
            }
            else if (st[0] == "DONE")
            {
                lstLog.Items.Add("Hoàn tất mô tả thuật toán - Định tuyến đường đi");
                curNode = -1;
                finished = true;
                lblResult.Text = resultText;
                timeline.Stop();
                btnAuto.Text = "Tự chạy";
            }
            lstLog.TopIndex = lstLog.Items.Count - 1;
            picGraph.Invalidate();
            stepHistory.Add(stepIndex - 1); 
        }
    }
}