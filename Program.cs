using System;
using System.Drawing;
using System.Windows.Forms;

namespace Alfa2FarmAssistant;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

public class MainForm : Form
{
    private readonly NumericUpDown leftX = Field(100);
    private readonly NumericUpDown topY = Field(100);
    private readonly NumericUpDown rightX = Field(500);
    private readonly NumericUpDown bottomY = Field(400);
    private readonly Label timerLabel = new();
    private readonly Label statusLabel = new();
    private readonly ListBox notes = new();
    private readonly TextBox noteInput = new();
    private readonly Timer timer = new() { Interval = 500 };
    private DateTime started;
    private TimeSpan elapsed = TimeSpan.Zero;
    private bool running;

    public MainForm()
    {
        Text = "Alfa2 Farm Assistant - Test Araci";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(620, 520);
        MinimumSize = new Size(600, 500);
        BackColor = Color.FromArgb(31, 36, 44);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var title = new Label {
            Text = "ALFA2 FARM ASSISTANT",
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(22, 18)
        };
        Controls.Add(title);
        Controls.Add(new Label {
            Text = "Bağımsız planlama ve test aracı — oyuna bağlanmaz.",
            ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(24, 58)
        });

        var area = new GroupBox {
            Text = "Farm alani notlari", ForeColor = Color.White,
            Location = new Point(22, 95), Size = new Size(575, 115)
        };
        Controls.Add(area);
        AddField(area, "Sol X", leftX, 18);
        AddField(area, "Üst Y", topY, 150);
        AddField(area, "Sağ X", rightX, 282);
        AddField(area, "Alt Y", bottomY, 414);

        var validate = new Button { Text = "Alan degerlerini kontrol et", Location = new Point(390, 72), Size = new Size(165, 28) };
        validate.Click += (_, _) => ValidateArea();
        area.Controls.Add(validate);

        var session = new GroupBox {
            Text = "Farm oturumu sayaci", ForeColor = Color.White,
            Location = new Point(22, 222), Size = new Size(575, 112)
        };
        Controls.Add(session);
        timerLabel.Text = "00:00:00";
        timerLabel.Font = new Font("Consolas", 25, FontStyle.Bold);
        timerLabel.AutoSize = true;
        timerLabel.Location = new Point(22, 32);
        session.Controls.Add(timerLabel);

        var start = new Button { Text = "Başlat", Location = new Point(290, 42), Size = new Size(80, 34) };
        var pause = new Button { Text = "Duraklat", Location = new Point(380, 42), Size = new Size(80, 34) };
        var reset = new Button { Text = "Sıfırla", Location = new Point(470, 42), Size = new Size(80, 34) };
        start.Click += (_, _) => StartTimer();
        pause.Click += (_, _) => PauseTimer();
        reset.Click += (_, _) => ResetTimer();
        session.Controls.AddRange(new Control[] { start, pause, reset });

        var logGroup = new GroupBox {
            Text = "Manuel hedef / not kaydi", ForeColor = Color.White,
            Location = new Point(22, 345), Size = new Size(575, 115)
        };
        Controls.Add(logGroup);
        noteInput.Location = new Point(16, 27);
        noteInput.Size = new Size(400, 28);
        var add = new Button { Text = "Not ekle", Location = new Point(425, 26), Size = new Size(125, 30) };
        add.Click += (_, _) => AddNote();
        notes.Location = new Point(16, 60);
        notes.Size = new Size(534, 45);
        logGroup.Controls.AddRange(new Control[] { noteInput, add, notes });

        statusLabel.Text = "Bilgi: Bu program oyunu algilamaz, tiklamaz veya otomatik saldiri yapmaz.";
        statusLabel.ForeColor = Color.Khaki;
        statusLabel.Location = new Point(24, 472);
        statusLabel.Size = new Size(570, 38);
        Controls.Add(statusLabel);

        timer.Tick += (_, _) => UpdateClock();
    }

    private static NumericUpDown Field(decimal value) => new() {
        Minimum = 0, Maximum = 100000, Value = value, Width = 105
    };

    private static void AddField(Control parent, string label, NumericUpDown field, int x)
    {
        var caption = new Label { Text = label, ForeColor = Color.White, Location = new Point(x, 28), AutoSize = true };
        field.Location = new Point(x, 48);
        parent.Controls.Add(caption);
        parent.Controls.Add(field);
    }

    private void ValidateArea()
    {
        if (rightX.Value <= leftX.Value || bottomY.Value <= topY.Value)
        {
            MessageBox.Show("Sag X, sol X'ten ve alt Y, üst Y'den büyük olmalidir.",
                "Gecersiz alan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        MessageBox.Show(
            $"Kaydedilen test alani:\nSol-ust: ({leftX.Value}, {topY.Value})\nSag-alt: ({rightX.Value}, {bottomY.Value})",
            "Alan kontrolü", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void StartTimer()
    {
        if (running) return;
        started = DateTime.Now;
        running = true;
        timer.Start();
    }

    private void PauseTimer()
    {
        if (!running) return;
        elapsed += DateTime.Now - started;
        running = false;
        timer.Stop();
        UpdateClock();
    }

    private void ResetTimer()
    {
        PauseTimer();
        elapsed = TimeSpan.Zero;
        timerLabel.Text = "00:00:00";
    }

    private void UpdateClock()
    {
        var value = elapsed + (running ? DateTime.Now - started : TimeSpan.Zero);
        timerLabel.Text = $"{(int)value.TotalHours:00}:{value.Minutes:00}:{value.Seconds:00}";
    }

    private void AddNote()
    {
        var value = noteInput.Text.Trim();
        if (value.Length == 0) return;
        notes.Items.Add($"{DateTime.Now:HH:mm:ss}  •  {value}");
        noteInput.Clear();
    }
}
