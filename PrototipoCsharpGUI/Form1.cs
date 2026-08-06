using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedIALocalGUI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    // ─── Colores del tema dark ────────────────────────────────────────────────
    static class Theme
    {
        public static Color BgDark     = Color.FromArgb(10, 10, 20);
        public static Color BgCard     = Color.FromArgb(18, 22, 38);
        public static Color BgPanel    = Color.FromArgb(24, 30, 50);
        public static Color Accent     = Color.FromArgb(99, 179, 237);
        public static Color AccentDark = Color.FromArgb(44, 82, 130);
        public static Color Red        = Color.FromArgb(252, 129, 129);
        public static Color Yellow     = Color.FromArgb(250, 204, 21);
        public static Color Green      = Color.FromArgb(74, 222, 128);
        public static Color TextMain   = Color.FromArgb(226, 232, 240);
        public static Color TextMuted  = Color.FromArgb(100, 116, 139);
        public static Color Border     = Color.FromArgb(48, 56, 80);
        public static Color Gold       = Color.FromArgb(251, 191, 36);
    }

    // ─── Formulario principal ─────────────────────────────────────────────────
    public class MainForm : Form
    {
        private Panel pnlSidebar, pnlMain, pnlHeader;
        private RichTextBox rtbOutput;
        private Panel pnlForm;
        private TextBox txtNombre, txtEdad, txtGenero, txtSintoma, txtDuracion, txtSignos, txtAntecedentes;
        private ComboBox cmbTecnica, cmbModelo;
        private Button btnEvaluar, btnBenchmark, btnCargarArchivo, btnLimpiar;
        private Label lblStatus;
        private Panel pnlResult;
        private Label lblNivelColor, lblNivelTexto, lblTiempo, lblTecnicaUsada;
        private readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        private PictureBox pbLogo;

        public MainForm()
        {
            InitializeComponent();
            _ = CheckOllamaStatusAsync();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Text = "MedIA-Local | Sebastián Luciano Aquino (MT-2024-00100) — INF-4350 UFHEC";
            this.Size = new Size(1280, 800);
            this.MinimumSize = new Size(1100, 700);
            this.BackColor = Theme.BgDark;
            this.ForeColor = Theme.TextMain;
            this.Font = new Font("Segoe UI", 9.5f);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = true;

            BuildSidebar();
            BuildMain();

            this.ResumeLayout(false);
        }

        // ── SIDEBAR ───────────────────────────────────────────────────────────
        private void BuildSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 270,
                BackColor = Theme.BgCard,
                Padding = new Padding(0)
            };
            this.Controls.Add(pnlSidebar);

            // Franja superior de acento
            var accentBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = Theme.Accent
            };
            pnlSidebar.Controls.Add(accentBar);

            // Logo / título
            var pnlBrand = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Theme.BgCard,
                Padding = new Padding(20, 18, 20, 10)
            };
            pnlSidebar.Controls.Add(pnlBrand);
            pnlBrand.BringToFront();

            var lblApp = new Label
            {
                Text = "MedIA-Local",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Theme.Accent,
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            pnlBrand.Controls.Add(lblApp);

            var lblSub = new Label
            {
                Text = "Sistema de Triaje Médico con IA Local",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Theme.TextMuted,
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            pnlBrand.Controls.Add(lblSub);

            var sep1 = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Theme.Border };
            pnlSidebar.Controls.Add(sep1);

            // Técnica de Prompting
            var pnlTecnica = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                Padding = new Padding(20, 10, 20, 0),
                BackColor = Theme.BgCard
            };
            pnlSidebar.Controls.Add(pnlTecnica);

            pnlTecnica.Controls.Add(new Label
            {
                Text = "TÉCNICA DE PROMPTING",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.BottomLeft
            });

            cmbTecnica = new ComboBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Theme.BgPanel,
                ForeColor = Theme.TextMain,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbTecnica.Items.AddRange(new[] {
                "1 · Role / System Prompting",
                "2 · Few-Shot Prompting",
                "3 · Chain-of-Thought (CoT)",
                "4 · Structured JSON Output"
            });
            cmbTecnica.SelectedIndex = 2;
            pnlTecnica.Controls.Add(cmbTecnica);

            // Modelo
            var pnlModelo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                Padding = new Padding(20, 6, 20, 0),
                BackColor = Theme.BgCard
            };
            pnlSidebar.Controls.Add(pnlModelo);

            pnlModelo.Controls.Add(new Label
            {
                Text = "MODELO OLLAMA LOCAL",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.BottomLeft
            });

            cmbModelo = new ComboBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Theme.BgPanel,
                ForeColor = Theme.TextMain,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbModelo.Items.AddRange(new[] { "llama3", "mistral", "phi3", "gemma" });
            cmbModelo.SelectedIndex = 0;
            pnlModelo.Controls.Add(cmbModelo);

            var sep2 = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Theme.Border };
            pnlSidebar.Controls.Add(sep2);

            // Botones de acción
            AddSideBtn("  Evaluar Paciente", Theme.Accent, (s, e) => _ = EvaluarAsync(), ref btnEvaluar);
            AddSideBtn("  Cargar Expediente .TXT", Theme.AccentDark, (s, e) => CargarArchivo(), ref btnCargarArchivo);
            AddSideBtn("  Benchmark 4 Técnicas", Color.FromArgb(88, 28, 135), (s, e) => _ = BenchmarkAsync(), ref btnBenchmark);
            AddSideBtn("  Limpiar Pantalla", Color.FromArgb(30, 41, 59), (s, e) => Limpiar(), ref btnLimpiar);

            // Estado Ollama en la parte inferior
            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(20, 40, 20),
                ForeColor = Theme.Green,
                Text = "● Verificando Ollama..."
            };
            pnlSidebar.Controls.Add(lblStatus);

            // Info estudiante en la parte inferior
            var pnlStudent = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                BackColor = Color.FromArgb(12, 16, 30),
                Padding = new Padding(16, 8, 16, 8)
            };
            pnlSidebar.Controls.Add(pnlStudent);

            pnlStudent.Controls.Add(new Label
            {
                Text = "Sebastián Alexander Luciano Aquino",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Theme.Gold,
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleLeft
            });
            pnlStudent.Controls.Add(new Label
            {
                Text = "MT-2024-00100 · INF-4350 UFHEC",
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 18,
                TextAlign = ContentAlignment.MiddleLeft
            });
            pnlStudent.Controls.Add(new Label
            {
                Text = "Prof. Luis Javiel Fortuna Uribe",
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 18,
                TextAlign = ContentAlignment.MiddleLeft
            });
        }

        private void AddSideBtn(string text, Color bg, EventHandler click, ref Button btnRef)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += click;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(bg, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = bg;
            pnlSidebar.Controls.Add(btn);
            btnRef = btn;
        }

        // ── ÁREA PRINCIPAL ────────────────────────────────────────────────────
        private void BuildMain()
        {
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.BgDark,
                Padding = new Padding(20, 14, 20, 14)
            };
            this.Controls.Add(pnlMain);
            pnlMain.BringToFront();

            // Header
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = Theme.BgCard,
                Padding = new Padding(16, 0, 16, 0)
            };
            pnlMain.Controls.Add(pnlHeader);

            pnlHeader.Controls.Add(new Label
            {
                Text = "Sistema de Triaje Médico Asistido por IA Local  |  INF-4350",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Theme.Accent,
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 600,
                TextAlign = ContentAlignment.MiddleLeft
            });

            pnlHeader.Controls.Add(new Label
            {
                Text = "Campus Metropolitano · UFHEC",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Right,
                AutoSize = false,
                Width = 220,
                TextAlign = ContentAlignment.MiddleRight
            });

            // Área de dos columnas: formulario izquierda, resultado derecha
            var pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.BgDark,
                Padding = new Padding(0, 12, 0, 0)
            };
            pnlMain.Controls.Add(pnlBody);

            // Panel derecho: resultado / output IA
            var pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 490,
                BackColor = Theme.BgCard,
                Padding = new Padding(14, 12, 14, 12)
            };
            pnlBody.Controls.Add(pnlRight);

            pnlRight.Controls.Add(new Label
            {
                Text = "RESPUESTA DEL MODELO DE IA LOCAL",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Tarjeta de resultado de triaje
            pnlResult = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Theme.BgPanel,
                Padding = new Padding(14, 10, 14, 10)
            };
            pnlRight.Controls.Add(pnlResult);

            lblNivelColor = new Label
            {
                Dock = DockStyle.Left,
                Width = 14,
                BackColor = Theme.TextMuted
            };
            pnlResult.Controls.Add(lblNivelColor);

            var pnlResultText = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(12, 0, 0, 0) };
            pnlResult.Controls.Add(pnlResultText);

            lblNivelTexto = new Label
            {
                Text = "Esperando evaluación...",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 32,
                AutoSize = false
            };
            pnlResultText.Controls.Add(lblNivelTexto);

            lblTecnicaUsada = new Label
            {
                Text = "Técnica: —",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 20
            };
            pnlResultText.Controls.Add(lblTecnicaUsada);

            lblTiempo = new Label
            {
                Text = "Tiempo: — s",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 20
            };
            pnlResultText.Controls.Add(lblTiempo);

            var sepRes = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Theme.Border };
            pnlRight.Controls.Add(sepRes);

            pnlRight.Controls.Add(new Label
            {
                Text = "ANÁLISIS CLÍNICO DETALLADO",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft
            });

            rtbOutput = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.BgDark,
                ForeColor = Theme.TextMain,
                Font = new Font("Cascadia Code", 9.5f),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Text = "\n  Ingresa los datos del paciente y haz clic en\n  'Evaluar Paciente' para comenzar el análisis.\n\n  También puedes cargar un expediente .TXT o\n  ejecutar el benchmark de las 4 técnicas de\n  Prompt Engineering."
            };
            pnlRight.Controls.Add(rtbOutput);

            // Panel izquierdo: formulario de datos del paciente
            var pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.BgCard,
                Padding = new Padding(16, 12, 16, 12)
            };
            pnlBody.Controls.Add(pnlLeft);

            pnlLeft.Controls.Add(new Label
            {
                Text = "DATOS DEL PACIENTE",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Fila 1: Nombre, Edad, Género
            var row1 = BuildRow();
            pnlLeft.Controls.Add(row1);
            txtNombre  = AddFormField(row1, "Nombre del Paciente", "Ej: Carlos Méndez", 260);
            txtEdad    = AddFormField(row1, "Edad", "52", 70);
            txtGenero  = AddFormField(row1, "Género", "Masculino", 110);

            var row2 = BuildRow();
            pnlLeft.Controls.Add(row2);
            txtSintoma  = AddFormField(row2, "Síntoma / Motivo de Consulta (describa detalladamente)", "Dolor opresivo en el pecho...", 480);

            var row3 = BuildRow();
            pnlLeft.Controls.Add(row3);
            txtDuracion = AddFormField(row3, "Tiempo de Evolución", "40 minutos", 200);
            txtSignos   = AddFormField(row3, "Signos Vitales (PA, FC, SpO2, Temp)", "PA:165/100, FC:112 bpm, SpO2:92%", 280);

            var row4 = BuildRow();
            pnlLeft.Controls.Add(row4);
            txtAntecedentes = AddFormField(row4, "Antecedentes Médicos Relevantes", "Hipertensión, Diabetes Tipo 2, Tabaquismo...", 480);

            // Botón principal grande
            var btnEval = new Button
            {
                Text = "▶  EVALUAR CON IA LOCAL",
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = Theme.Accent,
                ForeColor = Color.FromArgb(10, 20, 40),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 8, 0, 0)
            };
            btnEval.FlatAppearance.BorderSize = 0;
            btnEval.Click += (s, e) => _ = EvaluarAsync();
            btnEval.MouseEnter += (s, e) => btnEval.BackColor = Color.FromArgb(147, 210, 255);
            btnEval.MouseLeave += (s, e) => btnEval.BackColor = Theme.Accent;
            pnlLeft.Controls.Add(btnEval);

            // Técnicas info cards
            var pnlTecCards = BuildTechCards();
            pnlLeft.Controls.Add(pnlTecCards);
        }

        private Panel BuildRow()
        {
            return new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 0)
            };
        }

        private TextBox AddFormField(Panel parent, string label, string placeholder, int width)
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Left,
                Width = width + 4,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 8, 0)
            };
            parent.Controls.Add(pnl);

            pnl.Controls.Add(new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.BottomLeft
            });

            var txt = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Theme.BgPanel,
                ForeColor = Theme.TextMain,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f),
                Text = placeholder
            };
            txt.GotFocus += (s, e) => { if (txt.Text == placeholder) { txt.Text = ""; txt.ForeColor = Theme.TextMain; } };
            txt.LostFocus += (s, e) => { if (txt.Text == "") { txt.Text = placeholder; txt.ForeColor = Theme.TextMuted; } };
            txt.ForeColor = Theme.TextMuted;
            pnl.Controls.Add(txt);

            return txt;
        }

        private Panel BuildTechCards()
        {
            var pnl = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.Transparent, Padding = new Padding(0, 8, 0, 0) };
            pnl.Controls.Add(new Label
            {
                Text = "TÉCNICAS DE PROMPT ENGINEERING IMPLEMENTADAS",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 22
            });

            var row = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            pnl.Controls.Add(row);

            AddTechChip(row, "Role Prompting", Color.FromArgb(30, 58, 138));
            AddTechChip(row, "Few-Shot", Color.FromArgb(76, 29, 149));
            AddTechChip(row, "Chain-of-Thought", Color.FromArgb(6, 78, 59));
            AddTechChip(row, "JSON Output", Color.FromArgb(120, 53, 15));
            return pnl;
        }

        private void AddTechChip(FlowLayoutPanel parent, string text, Color bg)
        {
            var lbl = new Label
            {
                Text = "  " + text + "  ",
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = bg,
                Margin = new Padding(0, 2, 6, 0),
                Padding = new Padding(6, 4, 6, 4)
            };
            parent.Controls.Add(lbl);
        }

        // ── LÓGICA DE EVALUACIÓN ──────────────────────────────────────────────
        private async Task CheckOllamaStatusAsync()
        {
            try
            {
                var r = await _http.GetAsync("http://localhost:11434/api/tags");
                if (r.IsSuccessStatusCode)
                {
                    SetStatus(true);
                    return;
                }
            }
            catch { }
            SetStatus(false);
        }

        private void SetStatus(bool connected)
        {
            if (InvokeRequired) { Invoke(() => SetStatus(connected)); return; }
            if (connected)
            {
                lblStatus.Text = "● Ollama Conectado — Modelo Real";
                lblStatus.BackColor = Color.FromArgb(20, 40, 20);
                lblStatus.ForeColor = Theme.Green;
            }
            else
            {
                lblStatus.Text = "▲ Modo Simulación Activo";
                lblStatus.BackColor = Color.FromArgb(40, 30, 5);
                lblStatus.ForeColor = Theme.Yellow;
            }
        }

        private string GetFieldValue(TextBox txt, string placeholder) =>
            txt.Text == placeholder || string.IsNullOrWhiteSpace(txt.Text) ? placeholder : txt.Text;

        private async Task EvaluarAsync()
        {
            var nombre      = GetFieldValue(txtNombre, "Ej: Carlos Méndez");
            var edadStr     = GetFieldValue(txtEdad, "52");
            var genero      = GetFieldValue(txtGenero, "Masculino");
            var sintoma     = GetFieldValue(txtSintoma, "Dolor opresivo en el pecho...");
            var duracion    = GetFieldValue(txtDuracion, "40 minutos");
            var signos      = GetFieldValue(txtSignos, "PA:165/100, FC:112 bpm, SpO2:92%");
            var antec       = GetFieldValue(txtAntecedentes, "Hipertensión, Diabetes Tipo 2, Tabaquismo...");
            int.TryParse(edadStr, out int edad);

            int tecIdx      = cmbTecnica.SelectedIndex;
            string modelo   = cmbModelo.SelectedItem?.ToString() ?? "llama3";
            string contexto = "";

            SetOutputText("Procesando evaluación clínica con IA Local...\n\n", Theme.Accent);
            btnEvaluar.Enabled = false;

            var sw = System.Diagnostics.Stopwatch.StartNew();
            string resp = await RunInferenceAsync(nombre, edad, genero, sintoma, duracion, signos, antec, contexto, tecIdx, modelo);
            sw.Stop();

            SetOutputText(resp, Theme.TextMain);
            UpdateResultCard(resp, tecIdx, sw.Elapsed.TotalSeconds);
            btnEvaluar.Enabled = true;
        }

        private async Task BenchmarkAsync()
        {
            string nombre = "Carlos Mendoza (Benchmark)";
            string sintoma = "Dolor retroesternal opresivo irradiado a mandíbula y diaforesis";
            string signos  = "PA:165/102, FC:112 bpm, SpO2:92%, Temp:36.6°C";
            string antec   = "Hipertensión, Tabaquismo, Diabetes Tipo 2";

            var sb = new StringBuilder();
            sb.AppendLine("=== COMPARATIVA DE LAS 4 TÉCNICAS DE PROMPT ENGINEERING ===\n");

            string[] nombres = { "Role/System Prompting", "Few-Shot Prompting", "Chain-of-Thought (CoT)", "Structured JSON Output" };

            SetOutputText("Ejecutando benchmark de 4 técnicas...\n", Theme.Accent);
            btnBenchmark.Enabled = false;

            for (int i = 0; i < 4; i++)
            {
                sb.AppendLine($"─── TÉCNICA {i + 1}: {nombres[i]} ───────────────────────────────");
                var sw = System.Diagnostics.Stopwatch.StartNew();
                string r = await RunInferenceAsync(nombre, 58, "Masculino", sintoma, "40 minutos", signos, antec, "", i, cmbModelo.SelectedItem?.ToString() ?? "llama3");
                sw.Stop();
                sb.AppendLine(r);
                sb.AppendLine($"\n[Tiempo: {sw.Elapsed.TotalSeconds:F2}s]\n");
                SetOutputText(sb.ToString(), Theme.TextMain);
            }

            UpdateResultCard(sb.ToString(), 2, 0);
            btnBenchmark.Enabled = true;
        }

        private void CargarArchivo()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Seleccionar Expediente del Paciente (.txt)",
                Filter = "Archivos de Texto|*.txt|Todos|*.*",
                InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data")
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string contenido = File.ReadAllText(dlg.FileName);
                txtSintoma.Text = "Ver expediente adjunto";
                txtSintoma.ForeColor = Theme.TextMain;
                txtAntecedentes.Text = contenido.Length > 200 ? contenido[..200] + "..." : contenido;
                txtAntecedentes.ForeColor = Theme.TextMain;
                MessageBox.Show($"Expediente cargado correctamente:\n{dlg.FileName}", "Expediente Cargado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ = EvaluarAsync();
            }
        }

        private void Limpiar()
        {
            rtbOutput.Text = "";
            lblNivelTexto.Text = "Esperando evaluación...";
            lblNivelTexto.ForeColor = Theme.TextMuted;
            lblNivelColor.BackColor = Theme.TextMuted;
            lblTecnicaUsada.Text = "Técnica: —";
            lblTiempo.Text = "Tiempo: — s";
        }

        private async Task<string> RunInferenceAsync(string nombre, int edad, string genero, string sintoma, string duracion, string signos, string antec, string ctx, int tecIdx, string modelo)
        {
            bool ollamaOn = false;
            try { ollamaOn = (await _http.GetAsync("http://localhost:11434/api/tags")).IsSuccessStatusCode; } catch { }

            var (system, prompt) = BuildPrompt(nombre, edad, genero, sintoma, duracion, signos, antec, ctx, tecIdx);

            if (ollamaOn)
            {
                try
                {
                    var req = new { model = modelo, system, prompt, stream = false };
                    var content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");
                    var res = await _http.PostAsync("http://localhost:11434/api/generate", content);
                    var json = await res.Content.ReadAsStringAsync();
                    var doc = JsonDocument.Parse(json);
                    return doc.RootElement.GetProperty("response").GetString() ?? "Sin respuesta.";
                }
                catch { }
            }

            return SimularRespuesta(sintoma, antec, tecIdx, nombre, edad, signos);
        }

        private (string sys, string prompt) BuildPrompt(string nombre, int edad, string genero, string sintoma, string duracion, string signos, string antec, string ctx, int tecIdx)
        {
            switch (tecIdx)
            {
                case 0: // Role / System Prompting
                    return ("Eres MedIA-Local, un Asistente Médico especialista en Triaje de Urgencias (Sistema Manchester). Determina prioridad: NIVEL 1 (ROJO/Emergencia), NIVEL 2 (AMARILLO/Urgencia Alta), NIVEL 3 (VERDE/Ambulatorio). Tono clínico formal.",
                        $"Paciente: {nombre}, {edad}a, {genero}. Motivo: {sintoma} ({duracion}). Signos: {signos}. Antecedentes: {antec}.\nProporciona: 1) Nivel de prioridad. 2) Resumen clínico. 3) Plan de acción.");

                case 1: // Few-Shot
                    return ("Eres un sistema experto en triaje. Sigue exactamente el patrón de los ejemplos previos.",
                        $"EJEMPLO 1:\nPaciente: 68a, dolor opresivo, sudoración fría. PA:160/100, FC:115.\nRespuesta: PRIORIDAD: NIVEL 1 (ROJO). DX: SCA. ACCIÓN: Sala de Reanimación inmediata.\n\nEJEMPLO 2:\nPaciente: 24a, fiebre 38.2°C, tos. PA:115/75, FC:82.\nRespuesta: PRIORIDAD: NIVEL 3 (VERDE). DX: Faringitis. ACCIÓN: Triaje general.\n\nCASO ACTUAL:\nPaciente: {nombre}, {edad}a. Síntoma: {sintoma}. Signos: {signos}. Antecedentes: {antec}.\nResponde siguiendo la estructura de los ejemplos:");

                case 2: // Chain-of-Thought
                    return ("Eres un médico de emergencias. Razona PASO A PASO antes de concluir.",
                        $"Evalúa al paciente {nombre} ({edad}a, {genero}):\nCuadro: {sintoma} ({duracion}). Signos: {signos}. Antecedentes: {antec}.\n\nPASO 1 [Análisis de Signos Vitales]:\nPASO 2 [Banderas Rojas / Red Flags]:\nPASO 3 [Sinergia con Antecedentes]:\nPASO 4 [Conclusión de Triaje]:");

                case 3: // JSON
                    return ("Eres una API clínica. Responde ÚNICAMENTE en JSON válido sin texto adicional.",
                        $"Paciente: {nombre}, {edad}a, {genero}. Síntoma: {sintoma}. Signos: {signos}. Antecedentes: {antec}.\n\nJSON requerido:\n{{\"triage_level\":\"ROJO|AMARILLO|VERDE\",\"triage_score\":1,\"primary_diagnosis\":\"...\",\"vital_status\":\"...\",\"immediate_actions\":[\"...\"],\"summary\":\"...\"}}");

                default:
                    return ("", "");
            }
        }

        private string SimularRespuesta(string sintoma, string antec, int tecIdx, string nombre, int edad, string signos)
        {
            bool alto = sintoma.ToLower().Contains("pecho") || sintoma.ToLower().Contains("opresivo") ||
                        sintoma.ToLower().Contains("disnea") || sintoma.ToLower().Contains("inconsciente");

            switch (tecIdx)
            {
                case 0:
                    return alto
                        ? "[MedIA-Local — Modo Simulación]\n\nNIVEL DE PRIORIDAD: NIVEL 1 (ROJO — EMERGENCIA CRÍTICA)\n\nRESUMEN CLÍNICO:\nPaciente con sintomatología compatible con evento coronario agudo. Hemodinámica comprometida con hipertensión y taquicardia. Antecedentes de alto riesgo cardiovascular.\n\nPLAN DE ACCIÓN:\n1. Ingreso inmediato a Sala de Reanimación / Shock Room.\n2. ECG de 12 derivaciones en < 10 minutos.\n3. Canalización de vía venosa periférica de grueso calibre.\n4. Oxigenoterapia y evaluación por Cardiología de guardia."
                        : "[MedIA-Local — Modo Simulación]\n\nNIVEL DE PRIORIDAD: NIVEL 3 (VERDE — URGENCIA LEVE)\n\nRESUMEN CLÍNICO:\nCuadro de evolución subaguda con constantes vitales dentro de rangos aceptables. Sin banderas rojas detectadas.\n\nPLAN DE ACCIÓN:\n1. Asignar a triaje general.\n2. Reevaluación de signos vitales en 30 minutos.\n3. Consulta médica ambulatoria estándar.";

                case 1:
                    return alto
                        ? "PRIORIDAD: NIVEL 1 (ROJO — EMERGENCIA)\nDIAGNÓSTICO PRESUNTIVO: Sospecha de Síndrome Coronario Agudo.\nACCIÓN: Traslado a box vital. ECG urgente. Enzimas cardíacas. Evaluación Cardiología."
                        : "PRIORIDAD: NIVEL 3 (VERDE — URGENCIA LEVE)\nDIAGNÓSTICO PRESUNTIVO: Cuadro ambulatorio sin riesgo vital.\nACCIÓN: Atención en triaje general. Sintomáticos y reposo.";

                case 2:
                    return $"PASO 1 [Análisis de Signos Vitales]:\nSe registran: {signos}. Se detectan parámetros que requieren monitoreo hemodinámica estrecho.\n\nPASO 2 [Identificación de Banderas Rojas]:\nEl síntoma '{sintoma}' constituye una alerta primaria de compromiso vascular agudo.\n\nPASO 3 [Sinergia con Antecedentes]:\nLos antecedentes del paciente de {edad} años amplifican significativamente el riesgo de complicaciones graves.\n\nPASO 4 [Conclusión de Triaje]:\nNIVEL DE PRIORIDAD: {(alto ? "ROJO (CRÍTICO — EMERGENCIA INMEDIATA)" : "VERDE (ESTABLE — AMBULATORIO)")}\nJustificación: Análisis secuencial de riesgo clínico evidencia {(alto ? "alto riesgo vital con necesidad de atención emergente." : "cuadro de baja criticidad con seguimiento ambulatorio apropiado.")}";

                case 3:
                    return $"{{\n  \"triage_level\": \"{(alto ? "ROJO" : "VERDE")}\",\n  \"triage_score\": {(alto ? 1 : 3)},\n  \"primary_diagnosis\": \"{(alto ? "Sospecha Síndrome Coronario Agudo" : "Cuadro ambulatorio leve")}\",\n  \"vital_status\": \"{(alto ? "ALTERADO" : "ESTABLE")}\",\n  \"immediate_actions\": [\n    \"{(alto ? "Traslado a Shock Room" : "Triaje general")}\",\n    \"{(alto ? "ECG de emergencia" : "Indicación de analgésicos leves")}\"\n  ],\n  \"summary\": \"Evaluación realizada por MedIA-Local v1.0 — Motor local C# + Ollama.\"\n}}";

                default:
                    return "Evaluación completada.";
            }
        }

        private void UpdateResultCard(string resp, int tecIdx, double seconds)
        {
            if (InvokeRequired) { Invoke(() => UpdateResultCard(resp, tecIdx, seconds)); return; }

            string[] tecnicas = { "Role/System Prompting", "Few-Shot Prompting", "Chain-of-Thought", "Structured JSON" };

            if (resp.Contains("ROJO") || resp.Contains("NIVEL 1"))
            {
                lblNivelTexto.Text = "NIVEL 1 — EMERGENCIA CRÍTICA";
                lblNivelTexto.ForeColor = Theme.Red;
                lblNivelColor.BackColor = Theme.Red;
            }
            else if (resp.Contains("AMARILLO") || resp.Contains("NIVEL 2"))
            {
                lblNivelTexto.Text = "NIVEL 2 — URGENCIA ALTA";
                lblNivelTexto.ForeColor = Theme.Yellow;
                lblNivelColor.BackColor = Theme.Yellow;
            }
            else
            {
                lblNivelTexto.Text = "NIVEL 3 — URGENCIA LEVE";
                lblNivelTexto.ForeColor = Theme.Green;
                lblNivelColor.BackColor = Theme.Green;
            }

            lblTecnicaUsada.Text = $"Técnica: {(tecIdx >= 0 && tecIdx < 4 ? tecnicas[tecIdx] : "—")}";
            lblTiempo.Text = seconds > 0 ? $"Tiempo de proceso: {seconds:F2} s" : "Benchmark completado";
        }

        private void SetOutputText(string text, Color color)
        {
            if (InvokeRequired) { Invoke(() => SetOutputText(text, color)); return; }
            rtbOutput.Clear();
            rtbOutput.SelectionColor = color;
            rtbOutput.AppendText(text);
        }
    }
}

