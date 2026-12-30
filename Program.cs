using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Text;
using System.IO.Compression;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Net;
using System.Security.Cryptography;
using Microsoft.Win32;
[assembly:System.Reflection.AssemblyVersion("0.2.0.0")]
[assembly:System.Reflection.AssemblyCompany("Batuhan Keser")]
[assembly:System.Reflection.AssemblyProduct("PixelMint")]
namespace PixelMint
{
class App : Form
{
    const string Brand = "PixelMint";
    static string Home =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Brand);
    static bool en = File.Exists(Path.Combine(Home, "EN"));
    static string T(string tr, string eng) { return en ? eng : tr; }
    static string FileAt(string n)
    {
        Directory.CreateDirectory(Home);
        return Path.Combine(Home, n);
    }
    static void Keep(string n, string s)
    {
        string p = FileAt(n), tmp = p + ".new";
        File.WriteAllText(tmp, s);
        if (File.Exists(p))
            File.Replace(tmp, p, null);
        else
            File.Move(tmp, p);
    }
    static string Read(string n)
    {
        string p = FileAt(n);
        return File.Exists(p) ? File.ReadAllText(p) : "";
    }
    static Color Ink = Color.FromArgb(241, 244, 250), Stone = Color.FromArgb(166, 180, 201),
                 Navy = Color.FromArgb(15, 19, 29), Card = Color.FromArgb(30, 37, 52),
                 Accent = ColorTranslator.FromHtml("#acdf73");
    static Font Face(float s, bool b = false)
    {
        return new Font("Segoe UI", s, b ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
    }
    Label Info;
    static Color Mix(Color x, Color y, int f)
    {
        return Color.FromArgb((x.R * f + y.R * (100 - f)) / 100, (x.G * f + y.G * (100 - f)) / 100,
                              (x.B * f + y.B * (100 - f)) / 100);
    }
    U Put<U>(U c, int x, int y, int w, int h)
        where U : Control
    {
        c.SetBounds(x, y, w, h);
        Controls.Add(c);
        return c;
    }
    Label L(string s, int x, int y, int w, int h, int size = 15, bool bold = false, Color? color = null)
    {
        return Put(new Label { Text = s, ForeColor = color ?? Ink, BackColor = Color.Transparent,
                               Font = Face(size, bold), TextAlign = ContentAlignment.MiddleLeft,
                               AutoEllipsis = true, UseMnemonic = false },
                   x, y, w, h);
    }
    Button B(string s, int x, int y, int w, Action action, bool primary = false, int h = 41)
    {
        var b = Put(new Button { Font = Face(14, true), Text = s, FlatStyle = FlatStyle.Flat,
                                 BackColor = primary ? Accent : Card, ForeColor = primary ? Navy : Ink,
                                 Cursor = Cursors.Hand },
                    x, y, w, h);
        b.FlatAppearance.BorderSize = 0;
        b.Click += (o, e) => Run(action);
        return b;
    }
    void Run(Action a)
    {
        try
        {
            a();
        }
        catch (Exception e)
        {
            Error(e);
        }
    }
    void Error(Exception e)
    {
        if (!IsDisposed)
            MessageBox.Show(this, e.Message, Brand, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    void Say(string s) { Info.Text = s; }
    CheckBox Check(string s, int x, int y, int w, bool enabled = false)
    {
        return Put(new CheckBox { Text = s, ForeColor = Ink, Checked = enabled }, x, y, w, 32);
    }
    ComboBox Choices(int x, int y, int w, params string[] opts)
    {
        var c =
            Put(new ComboBox { BackColor = Card, ForeColor = Ink, DropDownStyle = ComboBoxStyle.DropDownList,
                               FlatStyle = FlatStyle.Flat, Font = Face(16) },
                x, y, w, 32);
        c.Items.AddRange(opts);
        if (opts.Length > 0)
            c.SelectedIndex = 0;
        return c;
    }
    Timer TickEvery(int t, Action a)
    {
        var z = new Timer { Interval = t };
        z.Tick += (s, e) =>
        {
            try
            {
                a();
            }
            catch (Exception err)
            {
                z.Stop();
                Error(err);
            }
        };
        FormClosed += (s, e) => z.Dispose();
        z.Start();
        return z;
    }
    string Folder(string heading)
    {
        using (var d = new FolderBrowserDialog { Description = heading }) return d.ShowDialog(this) ==
                DialogResult.OK
            ? d.SelectedPath
            : null;
    }
    string Pick(string filter)
    {
        using (var d = new OpenFileDialog { Filter = filter }) return d.ShowDialog(this) == DialogResult.OK
            ? d.FileName
            : null;
    }
    bool Ask(string message)
    {
        return MessageBox.Show(this, message, Brand, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                               MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }
    static void OpenDir(string dir)
    {
        if (Directory.Exists(dir))
            Process.Start(new ProcessStartInfo(dir) { UseShellExecute = true });
    }
    static GraphicsPath Round(Rectangle r, int d)
    {
        var p = new GraphicsPath();
        p.AddArc(r.Left, r.Top, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var p = Round(new Rectangle(28, 24, 53, 53), 25)) using (
            var brush = new LinearGradientBrush(new Rectangle(28, 24, 53, 53), Accent, Mix(Accent, Navy, 55),
                                                50)) g.FillPath(brush, p);
        using (var f = Face(31, true))
            TextRenderer.DrawText(g, "P", f, new Rectangle(28, 24, 53, 53), Navy,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        using (var h = Face(27, true)) TextRenderer.DrawText(g, Brand, h, new Point(95, 18), Ink);
        using (var pen = new Pen(Card))
        {
            g.DrawLine(pen, 28, 100, 792, 100);
            g.DrawLine(pen, 28, 490, 792, 490);
        }
    }
    App()
    {
        Text = Brand;
        if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        AutoScaleMode = AutoScaleMode.None;
        DoubleBuffered = true;
        ClientSize = new Size(820, 544);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Navy;
        ForeColor = Ink;
        Font = Face(15);
        L(T("Fotoğraflarınız bu bilgisayarda kalır.", "Your photos stay on this PC."), 99, 55, 575, 28, 15,
          true, Accent);
        B(en ? "TR" : "EN", 730, 29, 62,
          () =>
          {
              if (en)
                  File.Delete(FileAt("EN"));
              else
                  Keep("EN", "1");
              Say(T("Dil değişikliği için yeniden aç.", "Reopen to switch language."));
          },
          false, 36);
        Info = L(T("Hazır", "Ready"), 28, 495, 670, 44, 14, false, Stone);
        L("v0.2.0", 740, 495, 60, 44, 13, true, Accent);
        Setup();
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--test")
        {
            Test();
            Console.WriteLine(Brand + " OK");
            return;
        }

        if (args.Length == 2 && args[0] == "--test-model")
        {
            string path = Path.GetFullPath(args[1]);
            Assert(ValidModel(path));
            Task.Run(() => WithSession(path,
                                       infer =>
                                       {
                                           using (var sample = new Bitmap(128, 96))
                                           {
                                               using (var g = Graphics.FromImage(sample))
                                               {
                                                   g.Clear(Color.White);
                                                   g.FillEllipse(Brushes.DarkRed, 24, 8, 80, 80);
                                               }
                                               for (int i = 0; i < 2; i++)
                                                   using (var image = infer(sample))
                                                   {
                                                       Assert(image.Size == sample.Size);
                                                       Assert(image.GetPixel(64, 48).A >
                                                              image.GetPixel(0, 0).A);
                                                   }
                                           }
                                       }))
                .GetAwaiter()
                .GetResult();
            return;
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try
        {
            using (var single = new System.Threading.Mutex(true, @"Local\Batuhan." + Brand, out bool created))
            {
                if (!created)
                {
                    MessageBox.Show(Brand + T(" zaten açık.", " is already running."));
                    return;
                }
                Application.Run(new App());
            }
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message, Brand);
        }
    }
    static void Assert(bool ok, [System.Runtime.CompilerServices.CallerLineNumber] int line = 0)
    {
        if (!ok)
            throw new Exception(Brand + " test failed " + line);
    }

    const string Origin = "https://github.com/danielgatis/rembg/releases/download/v0.0.0/u2netp.onnx";
    const string Digest = "309c8469258dda742793dce0ebea8e6dd393174f89934733ecc8b14c76f4ddd8";
    const int Side = 320, N = 102400;
    Bitmap source, output;
    Canvas preview;
    bool busy;
    static bool ValidModel(string p)
    {
        if (!File.Exists(p))
            return false;
        using (var h = SHA256.Create()) using (var f = File.OpenRead(p)) return BitConverter
                .ToString(h.ComputeHash(f))
                .Replace("-", "")
                .ToLowerInvariant() == Digest;
    }
    static float[] Prepare(Bitmap src)
    {
        float[] x = new float[N * 3];
        using (var b = new Bitmap(src, Side, Side))
        {
            for (int i = 0; i < N; i++)
            {
                var c = b.GetPixel(i % Side, i / Side);
                x[i] = (c.R / 255f - .485f) / .229f;
                x[i + N] = (c.G / 255f - .456f) / .224f;
                x[i + 2 * N] = (c.B / 255f - .406f) / .225f;
            }
        }
        return x;
    }
    static float[] Infer(Windows.AI.MachineLearning.LearningModelSession sess, float[] data)
    {
        var bindings = new Windows.AI.MachineLearning.LearningModelBinding(sess);
        var tensor =
            Windows.AI.MachineLearning.TensorFloat.CreateFromArray(new long[] { 1, 3, Side, Side }, data);
        bindings.Bind("input.1", tensor);
        var result = sess.Evaluate(bindings, "PixelMint");
        return ((Windows.AI.MachineLearning.TensorFloat)result.Outputs["1959"]).GetAsVectorView().ToArray();
    }
    static Bitmap Apply(Bitmap src, float[] values)
    {
        if (values.Length != N)
            throw new InvalidDataException();
        using (var m = new Bitmap(Side, Side))
        {
            for (int i = 0; i < N; i++)
            {
                int c = Math.Max(0, Math.Min(255, (int)Math.Round(values[i] * 255)));
                m.SetPixel(i % Side, i / Side, Color.FromArgb(c, c, c));
            }
            using (var mask = new Bitmap(src.Width, src.Height))
            {
                using (var g = Graphics.FromImage(mask))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    using (var a = new ImageAttributes())
                    {
                        a.SetWrapMode(WrapMode.TileFlipXY);
                        g.DrawImage(m, new Rectangle(0, 0, src.Width, src.Height), 0, 0, Side, Side,
                                    GraphicsUnit.Pixel, a);
                    }
                }
                var b = new Bitmap(src);
                var rect = new Rectangle(Point.Empty, src.Size);
                var px = b.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
                var mp = mask.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try
                {
                    var row = new byte[src.Width * 4];
                    var alpha = new byte[row.Length];
                    for (int y = 0; y < src.Height; y++)
                    {
                        var pos = IntPtr.Add(px.Scan0, y * px.Stride);
                        Marshal.Copy(pos, row, 0, row.Length);
                        Marshal.Copy(IntPtr.Add(mp.Scan0, y * mp.Stride), alpha, 0, row.Length);
                        for (int k = 3; k < row.Length; k += 4)
                        {
                            row[k] = (byte)(row[k] * alpha[k - 3] / 255);
                            if (row[k] == 0)
                                row[k - 1] = row[k - 2] = row[k - 3] = 0;
                        }
                        Marshal.Copy(row, 0, pos, row.Length);
                    }
                }
                finally
                {
                    b.UnlockBits(px);
                    mask.UnlockBits(mp);
                }
                return b;
            }
        }
    }
    // The editor owns only history. The parent retains both bitmaps.
    sealed class Canvas : Control
    {
        public Bitmap original, cutout;
        public bool compare, restore;
        public int radius = 12;
        public float zoom = 1;
        public Action Changed, Edited;
        PointF offset, last;
        Point cursor, anchor;
        bool drawing, panning, hover;
        readonly List<byte[]> history = new List<byte[]>();
        public bool CanUndo
        {
            get {
                return history.Count != 0;
            }
        }
        public Canvas()
        {
            DoubleBuffered = true;
            BackColor = Card;
            Cursor = Cursors.Cross;
        }
        public void Set(Bitmap photo, Bitmap result)
        {
            history.Clear();
            original = photo;
            cutout = result;
            drawing = panning = compare = false;
            Zoom(1);
        }
        float ScaleFactor
        {
            get {
                return original == null
                           ? 1
                           : zoom * Math.Min(Width / (float)original.Width, Height / (float)original.Height);
            }
        }
        RectangleF BoundsOfPhoto()
        {
            float w = original.Width * ScaleFactor, h = original.Height * ScaleFactor;
            return new RectangleF((Width - w) / 2 + offset.X, (Height - h) / 2 + offset.Y, w, h);
        }
        static float Limit(float value, float max)
        {
            max = Math.Max(0, max);
            return Math.Max(-max, Math.Min(max, value));
        }
        void Clamp()
        {
            if (original == null)
                return;
            offset.X = Limit(offset.X, (original.Width * ScaleFactor - Width) / 2);
            offset.Y = Limit(offset.Y, (original.Height * ScaleFactor - Height) / 2);
        }
        public void Zoom(float value, Point? point = null)
        {
            float next = Math.Max(1, Math.Min(64, value));
            Point p = point ?? new Point(Width / 2, Height / 2);
            float x = p.X - Width / 2f, y = p.Y - Height / 2f;
            offset = new PointF(x + (offset.X - x) * next / zoom, y + (offset.Y - y) * next / zoom);
            zoom = next;
            Clamp();
            Changed?.Invoke();
            Invalidate();
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (!drawing && !panning)
                Zoom(zoom * (e.Delta > 0 ? 1.35f : 1 / 1.35f), e.Location);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            if (original == null)
            {
                using (var f = Face(19, true)) TextRenderer.DrawText(
                    g, T("JPG veya PNG aç", "Open a JPG or PNG"), f, ClientRectangle, Stone,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }
            var area = BoundsOfPhoto();
            g.SetClip(area);
            using (var tile = new HatchBrush(HatchStyle.LargeCheckerBoard, Color.FromArgb(72, 82, 99),
                                             Color.FromArgb(53, 62, 79)))
                g.FillRectangle(tile, ClientRectangle);
            g.InterpolationMode =
                ScaleFactor >= 2 ? InterpolationMode.NearestNeighbor : InterpolationMode.Bilinear;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(compare || cutout == null ? original : cutout, area);
            if (cutout == null || compare || !hover || panning)
                return;
            float r = Math.Max(2, radius * ScaleFactor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Navy, 3)) g.DrawEllipse(pen, cursor.X - r, cursor.Y - r, 2 * r, 2 * r);
            using (var pen = new Pen(restore ? Accent : Color.White, 1))
                g.DrawEllipse(pen, cursor.X - r, cursor.Y - r, 2 * r, 2 * r);
        }
        PointF Pixel(Point p)
        {
            var b = BoundsOfPhoto();
            return new PointF((p.X - b.Left) / ScaleFactor, (p.Y - b.Top) / ScaleFactor);
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (original == null || drawing || panning)
                return;
            Focus();
            if (e.Button == MouseButtons.Right)
            {
                anchor = e.Location;
                panning = Capture = true;
                return;
            }
            if (compare || cutout == null || e.Button != MouseButtons.Left ||
                !BoundsOfPhoto().Contains(e.Location))
                return;
            int cap = Math.Min(20, 48000000 / (cutout.Width * cutout.Height));
            while (history.Count >= cap)
                history.RemoveAt(0);
            history.Add(Alpha(cutout));
            Edited?.Invoke();
            drawing = Capture = true;
            last = Pixel(e.Location);
            Stroke(cutout, original, last, last, radius, restore);
            Changed?.Invoke();
            Invalidate();
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            hover = true;
            cursor = e.Location;
            if (panning)
            {
                offset.X += e.X - anchor.X;
                offset.Y += e.Y - anchor.Y;
                anchor = e.Location;
                Clamp();
            }
            if (drawing)
            {
                var end = Pixel(e.Location);
                Stroke(cutout, original, last, end, radius, restore);
                last = end;
            }
            Invalidate();
        }
        protected override void OnMouseUp(MouseEventArgs e) { Capture = drawing = panning = false; }
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            if (!Capture)
                drawing = panning = false;
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
        }
        public void Undo()
        {
            if (!CanUndo || drawing)
                return;
            Alpha(cutout, history[history.Count - 1], original);
            history.RemoveAt(history.Count - 1);
            Edited?.Invoke();
            compare = false;
            Changed?.Invoke();
            Invalidate();
        }
    }
    // PNG RGB is immutable. History stores only transparency, up to 48 MB.
    static byte[] Alpha(Bitmap b, byte[] saved = null, Bitmap source = null)
    {
        var data = saved ?? new byte[b.Width * b.Height];
        var rect = new Rectangle(Point.Empty, b.Size);
        var px = b.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        BitmapData orig = null;
        try
        {
            if (saved != null)
                orig = source.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var row = new byte[rect.Width * 4];
            for (int y = 0; y < rect.Height; y++)
            {
                var p = IntPtr.Add(px.Scan0, y * px.Stride);
                Marshal.Copy(orig == null ? p : IntPtr.Add(orig.Scan0, y * orig.Stride), row, 0, row.Length);
                for (int i = 0, j = y * rect.Width; i < rect.Width; i++, j++)
                    if (saved == null)
                        data[j] = row[4 * i + 3];
                    else
                    {
                        row[4 * i + 3] = data[j];
                        if (data[j] == 0)
                            row[4 * i] = row[4 * i + 1] = row[4 * i + 2] = 0;
                    }
                if (saved != null)
                    Marshal.Copy(row, 0, p, row.Length);
            }
        }
        finally
        {
            if (orig != null)
                source.UnlockBits(orig);
            b.UnlockBits(px);
        }
        return data;
    }
    // Distance to a line segment keeps fast drags continuous. Only touch intersecting rows.
    static void Stroke(Bitmap dst, Bitmap src, PointF a, PointF b, int radius, bool restore)
    {
        float dx = b.X - a.X, dy = b.Y - a.Y, length = dx * dx + dy * dy;
        var region = Rectangle.Intersect(new Rectangle(Point.Empty, dst.Size),
                                         Rectangle.FromLTRB((int)Math.Floor(Math.Min(a.X, b.X)) - radius,
                                                            (int)Math.Floor(Math.Min(a.Y, b.Y)) - radius,
                                                            (int)Math.Ceiling(Math.Max(a.X, b.X)) + radius,
                                                            (int)Math.Ceiling(Math.Max(a.Y, b.Y)) + radius));
        if (region.Width <= 0 || region.Height <= 0)
            return;
        var pixels = dst.LockBits(region, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        BitmapData original = null;
        try
        {
            if (restore)
                original = src.LockBits(region, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var row = new byte[region.Width * 4];
            var raw = new byte[row.Length];
            for (int j = 0; j < region.Height; j++)
            {
                float y = region.Top + j + .5f - a.Y;
                float u = dy == 0 ? 0 : (y - radius) / dy;
                float v = dy == 0 ? 1 : (y + radius) / dy;
                float x1 = a.X + dx * Math.Max(0, Math.Min(1, u));
                float x2 = a.X + dx * Math.Max(0, Math.Min(1, v));
                int start = Math.Max(region.Left, (int)Math.Floor(Math.Min(x1, x2)) - radius);
                int end = Math.Min(region.Right, (int)Math.Ceiling(Math.Max(x1, x2)) + radius);
                if (start >= end)
                    continue;
                int shift = (start - region.Left) * 4, bytes = (end - start) * 4;
                var pos = IntPtr.Add(pixels.Scan0, j * pixels.Stride + shift);
                Marshal.Copy(pos, row, 0, bytes);
                if (restore)
                    Marshal.Copy(IntPtr.Add(original.Scan0, j * original.Stride + shift), raw, 0, bytes);
                for (int i = 3; i < bytes; i += 4)
                {
                    float x = start + i / 4 + .5f - a.X;
                    float t = length == 0 ? 0 : Math.Max(0, Math.Min(1, (x * dx + y * dy) / length));
                    float ex = x - t * dx, ey = y - t * dy;
                    double coverage =
                        Math.Min(1, (radius - Math.Sqrt(ex * ex + ey * ey)) / Math.Max(.5, radius * .23));
                    if (coverage > 0)
                    {
                        row[i] = (byte)Math.Round(row[i] + (raw[i] - row[i]) * coverage);
                        if (row[i] == 0)
                            row[i - 1] = row[i - 2] = row[i - 3] = 0;
                        else if (restore)
                            Buffer.BlockCopy(raw, i - 3, row, i - 3, 3);
                    }
                }
                Marshal.Copy(row, 0, pos, bytes);
            }
        }
        finally
        {
            if (original != null)
                src.UnlockBits(original);
            dst.UnlockBits(pixels);
        }
    }
    Button open, remove, compare, export, batch, erase, recover, undo, minus, plus, fit;
    volatile bool cancel;
    bool batching, dirty;
    Label brushSize;
    TrackBar brush;
    const string Filter = "JPEG / PNG|*.jpg;*.jpeg;*.png";
    static Bitmap LoadPhoto(string path)
    {
        using (var img = Image.FromFile(path))
        {
            if ((long)img.Width * img.Height > 24000000 || img.Width > 32767 || img.Height > 32767)
                throw new InvalidDataException("Max 24 MP / 32767 px");
            return new Bitmap(img);
        }
    }
    static void WritePng(Bitmap result, string path)
    {
        using (var f = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            result.Save(f, ImageFormat.Png);
    }
    static string ExportCopy(Bitmap result, string dir, string path)
    {
        string stem = Path.GetFileNameWithoutExtension(path) + "-cutout";
        for (int i = 1;; i++)
        {
            string outputPath = Path.Combine(dir, stem + (i == 1 ? "" : "-" + i) + ".png");
            FileStream stream;
            try
            {
                stream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            }
            catch (IOException) when (File.Exists(outputPath))
            {
                continue;
            }
            try
            {
                using (stream) result.Save(stream, ImageFormat.Png);
            }
            catch
            {
                File.Delete(outputPath);
                throw;
            }
            return outputPath;
        }
    }
    async Task<string> ModelPath()
    {
        string path = FileAt("u2netp.onnx");
        if (ValidModel(path))
            return path;
        if (!Ask(T("GitHub’dan 4,4 MB model indirilsin mi? Fotoğraflar gönderilmez.",
                   "Download the 4.4 MB model from GitHub? Photos stay on this PC.")))
            return null;
        Say(T("Model indiriliyor…", "Downloading model…"));
        string tmp = path + ".download";
        try
        {
            using (var c = new WebClient()) await c.DownloadFileTaskAsync(new Uri(Origin), tmp);
            if (!ValidModel(tmp))
                throw new InvalidDataException("SHA-256 mismatch");
            if (File.Exists(path))
                File.Replace(tmp, path, null);
            else
                File.Move(tmp, path);
        }
        finally
        {
            if (File.Exists(tmp))
                File.Delete(tmp);
        }
        return path;
    }
    static void WithSession(string path, Action<Func<Bitmap, Bitmap>> run)
    {
        using (var model = Windows.AI.MachineLearning.LearningModel.LoadFromFilePath(path)) using (
            var session = new Windows.AI.MachineLearning.LearningModelSession(model))
            run(b => Apply(b, Infer(session, Prepare(b))));
    }
    bool Discard()
    {
        return !dirty || Ask(T("Kaydedilmemiş düzenlemeler silinsin mi?", "Discard unsaved brush edits?"));
    }
    async void Cut()
    {
        if (busy || source == null || !Discard())
            return;
        Busy(true);
        try
        {
            string path = await ModelPath();
            if (path == null)
                return;
            Say(T("Bu bilgisayarda işleniyor…", "Processing on this PC…"));
            Bitmap result = null;
            using (var input = (Bitmap)source.Clone())
                await Task.Run(() => WithSession(path, infer => result = infer(input)));
            var old = output;
            output = result;
            dirty = false;
            preview.Set(source, output);
            old?.Dispose();
            Say(T("Sol tuşla düzelt • Sağ tuşla kaydır • Tekerlekle yakınlaştır",
                  "Left drag to brush • Right drag to pan • Scroll to zoom"));
        }
        catch (Exception e)
        {
            Say(T("İşlem başarısız", "Operation failed"));
            Error(e);
        }
        finally
        {
            Busy(false);
        }
    }
    static int ProcessFiles(string[] paths, string dir, Func<Bitmap, Bitmap> infer, Func<bool> cancelled,
                            Action<int> progress, List<string> errors)
    {
        int saved = 0;
        for (int i = 0; i < paths.Length && !cancelled(); i++)
        {
            progress(i + 1);
            try
            {
                using (var photo = LoadPhoto(paths[i])) using (var result = infer(photo))
                    ExportCopy(result, dir, paths[i]);
                saved++;
            }
            catch (Exception e)
            {
                errors.Add(Path.GetFileName(paths[i]) + " — " + e.Message);
            }
        }
        return saved;
    }
    async void Batch()
    {
        if (batching)
        {
            cancel = true;
            batch.Enabled = false;
            Say(T("Bu görselden sonra duracak.", "Stopping after the current image."));
            return;
        }
        if (busy)
            return;
        string[] paths;
        using (var d = new OpenFileDialog { Filter = Filter, Multiselect = true })
        {
            if (d.ShowDialog(this) != DialogResult.OK)
                return;
            paths = d.FileNames;
        }
        string dir =
            Folder(T("Yeni PNG dosyalarının kaydedileceği klasör", "Choose an output folder for new PNGs"));
        if (dir == null)
            return;
        cancel = false;
        Busy(true, true);
        try
        {
            string model = await ModelPath();
            if (model == null || cancel)
                return;
            var errors = new List<string>();
            int saved = 0;
            await Task.Run(
                () => WithSession(
                    model, infer => saved = ProcessFiles(
                               paths, dir, infer, () => cancel,
                               index => Invoke((Action)(() => Say(index + " / " + paths.Length + "   " +
                                                                  Path.GetFileName(paths[index - 1])))),
                               errors)));
            string summary = (cancel ? T("Durduruldu • ", "Stopped • ") : "") + saved + " / " + paths.Length +
                             T(" PNG kaydedildi", " PNGs saved") + "   •   " + errors.Count +
                             T(" hata", " errors");
            Say(summary);
            if (errors.Count > 0)
                MessageBox.Show(this, summary + "\n\n" + string.Join("\n", errors.Take(8)), Brand);
            if (saved > 0 && Ask(summary + "\n" + T("Klasörü aç?", "Open folder?")))
                OpenDir(dir);
        }
        catch (Exception e)
        {
            Say(T("İşlem başarısız", "Operation failed"));
            Error(e);
        }
        finally
        {
            Busy(false);
        }
    }
    void Busy(bool value, bool group = false)
    {
        busy = value;
        batching = group;
        batch.Text = group ? T("Durdur", "Stop batch") : T("Toplu işlem…", "Batch export…");
        Sync();
    }
    void Sync()
    {
        bool loaded = !busy && source != null, editable = loaded && output != null;
        open.Enabled = !busy;
        batch.Enabled = !busy || batching && !cancel;
        remove.Enabled = fit.Enabled = minus.Enabled = plus.Enabled = loaded;
        export.Enabled = compare.Enabled = erase.Enabled = recover.Enabled = brush.Enabled = editable;
        undo.Enabled = editable && preview.CanUndo;
        fit.Text = Math.Round(preview.zoom * 100) + "%";
        compare.Text =
            preview.compare ? T("Sonucu göster", "Show cutout") : T("Önce / sonra", "Before / after");
        foreach (var b in new[] { erase, recover })
        {
            bool selected = editable && !preview.compare && (b == recover) == preview.restore;
            b.BackColor = selected ? Accent : Card;
            b.ForeColor = selected ? Navy : Ink;
        }
        preview.Enabled = !busy;
    }
    void Tool(bool restore)
    {
        preview.restore = restore;
        preview.compare = false;
        preview.Invalidate();
        Sync();
    }
    void Setup()
    {
        preview = Put(new Canvas(), 28, 119, 513, 284);
        open = B(T("Görsel aç", "Open image"), 562, 119, 230,
                 () =>
                 {
                     var path = Pick(Filter);
                     if (path == null || !Discard())
                         return;
                     var next = LoadPhoto(path);
                     var prev = source;
                     var old = output;
                     source = next;
                     output = null;
                     dirty = false;
                     preview.Set(source, null);
                     prev?.Dispose();
                     old?.Dispose();
                     Say(next.Width + " × " + next.Height + " px");
                 });
        remove = B(T("Arka planı kaldır", "Remove background"), 562, 170, 230, Cut, true);
        compare = B("", 562, 221, 230,
                    () =>
                    {
                        preview.compare = !preview.compare;
                        preview.Invalidate();
                        Sync();
                    });
        export = B(T("PNG kaydet", "Save PNG"), 562, 272, 230,
                   () =>
                   {
                       using (var d = new SaveFileDialog { Filter = "PNG|*.png", FileName = "PixelMint.png",
                                                           OverwritePrompt = false })
                       {
                           if (d.ShowDialog(this) != DialogResult.OK)
                               return;
                           WritePng(output, d.FileName);
                           dirty = false;
                           Say(d.FileName);
                       }
                   });
        batch = B("", 562, 339, 230, Batch);
        L(T("Bir kez model indir. Sonra çevrimdışı çalış.\nToplu işlem yeni PNG’ler üretir.",
            "One model download, then offline.\nBatch export creates new PNGs."),
          562, 389, 230, 87, 13, false, Stone);
        erase = B(T("Sil", "Erase"), 28, 413, 87, () => Tool(false), false, 32);
        recover = B(T("Geri getir", "Restore"), 121, 413, 105, () => Tool(true), false, 32);
        undo = B(T("Geri al", "Undo"), 232, 413, 92, preview.Undo, false, 32);
        minus = B("−", 352, 413, 45, () => preview.Zoom(preview.zoom / 1.5f), false, 32);
        fit = B("100%", 403, 413, 87, () => preview.Zoom(1), false, 32);
        plus = B("+", 496, 413, 45, () => preview.Zoom(preview.zoom * 1.5f), false, 32);
        brushSize = L("", 28, 450, 162, 33, 14, true, Stone);
        brush = Put(new TrackBar { Minimum = 1, Maximum = 100, Value = 12, TickStyle = TickStyle.None,
                                   AutoSize = false },
                    190, 451, 348, 31);
        Action update = () =>
        {
            preview.radius = brush.Value;
            brushSize.Text = T("Fırça", "Brush") + "   " + (brush.Value * 2) + " px";
            preview.Invalidate();
        };
        update();
        brush.ValueChanged += (o, e) => update();
        preview.Changed = Sync;
        preview.Edited = () => dirty = true;
        KeyPreview = true;
        KeyDown += (o, e) =>
        {
            if (e.Control && e.KeyCode == Keys.Z && undo.Enabled)
            {
                preview.Undo();
                e.SuppressKeyPress = true;
            }
        };
        FormClosing += (o, e) => e.Cancel = busy || !Discard();
        FormClosed += (o, e) =>
        {
            source?.Dispose();
            output?.Dispose();
        };
        Busy(false);
    }
    static void Test()
    {
        using (var b = new Bitmap(32, 32))
        {
            b.SetPixel(14, 14, Color.Red);
            Assert(Prepare(b).Length == N * 3);
            using (var dest = Apply(b, new float[N])) Assert(dest.GetPixel(14, 14).A == 0);
            using (var dest = Apply(b, Enumerable.Repeat(1f, N).ToArray()))
                Assert(dest.GetPixel(14, 14).A >= 250);
            using (var cut = Apply(b, new float[N]))
            {
                var pt = new PointF(14.5f, 14.5f);
                byte[] mask = Alpha(cut);
                Stroke(cut, b, pt, pt, 2, true);
                Assert(cut.GetPixel(14, 14).R == 255 && cut.GetPixel(14, 14).A == 255);
                Alpha(cut, mask, b);
                Assert(cut.GetPixel(14, 14).A == 0);
                var opaque = Alpha(b);
                Alpha(cut, opaque, b);
                Assert(cut.GetPixel(14, 14).R == 255 && cut.GetPixel(14, 14).A == 255);
                b.SetPixel(14, 14, Color.FromArgb(94, 255, 0, 0));
                Stroke(cut, b, new PointF(-5, -5), new PointF(40, 40), 2, true);
                Assert(cut.GetPixel(14, 14).A == 94 && cut.GetPixel(13, 14).A == 0);
                Stroke(cut, b, new PointF(30, 14), new PointF(-10, 14), 2, false);
                Assert(cut.GetPixel(14, 14).A == 0 && b.GetPixel(14, 14).A == 94);
            }
            using (var solid = new Bitmap(60, 60)) using (var cut = new Bitmap(60, 60))
            {
                using (var g = Graphics.FromImage(solid)) g.Clear(Color.Blue);
                Stroke(cut, solid, new PointF(1, 1), new PointF(58, 58), 5, true);
                for (int i = 1; i < 58; i++)
                    Assert(cut.GetPixel(i, i).A == 255);
                Assert(cut.GetPixel(1, 40).A == 0);
            }
            string dir = Path.Combine(Path.GetTempPath(), "PixelMint-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                string photo = Path.Combine(dir, "test.png"), bad = Path.Combine(dir, "bad.jpg");
                string previous = Path.Combine(dir, "test-cutout.png");
                WritePng(b, photo);
                File.WriteAllText(previous, "keep");
                File.WriteAllText(bad, "invalid");
                var errors = new List<string>();
                int count =
                    ProcessFiles(new[] { photo, bad, photo }, dir, img => new Bitmap(img), () => false,
                                 i =>
                                 {},
                                 errors);
                Assert(count == 2 && errors.Count == 1 && File.ReadAllText(previous) == "keep");
                using (var png = Image.FromFile(Path.Combine(dir, "test-cutout-3.png")))
                    Assert(png.Size == b.Size);
                int progress = 0;
                Assert(ProcessFiles(new[] { photo, photo }, dir, img => new Bitmap(img), () => progress > 0,
                                    i => progress = i, errors) == 1);
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }
    }
}
}
