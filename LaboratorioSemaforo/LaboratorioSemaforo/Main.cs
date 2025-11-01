using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LaboratorioSemaforo
{
    public partial class Main : Form
    {
        private int contador = 0;
        private bool esperandoPartido = false;
        // private bool lleno = true;
        private string club1 = "";
        private string club2 = "";
        private int golesC1 = 0;
        private int golesC2 = 0;

        int pos = 0;
        int indice = 0;

        //   private string clubEspera1 = "";
        //   private string clubEspera2 = "";


        // --- Campos (añadir / reemplazar los ya existentes) ---
        private string[] bufferPartidos = new string[10];
        private int pai = 0; // próximo a insertar (inserción)
        private int pae = 0; // próximo a extraer (extracción)
        private int bufferCount = 0; // cantidad de elementos actualmente en buffer

        private bool partidoEnCurso = false; // indica si hay partido en curso
        private string pendienteClub = null; // para armar los pares visuales
        private int cola = 0; // cantidad de partidos en espera

        public Main()
        {
            InitializeComponent();
        }

        public void cargarProximoPartido()
        {
            
            if (partidoEnCurso) return;

            if (bufferCount >= 2)
            {
                // Extraer dos clubes del buffer circular
                club1 = bufferPartidos[pae];
                pae = (pae + 1) % bufferPartidos.Length;

                club2 = bufferPartidos[pae];
                pae = (pae + 1) % bufferPartidos.Length;

                bufferCount -= 2; // Se consumieron dos entradas
                if (cola > 0) cola--;

                // Mostrar en pantalla
                lblClub1.Text = club1;
                lblClub2.Text = club2;
                setearImagen(club1, 1);
                setearImagen(club2, 2);

                EliminarPrimerFormulario();
                empiezaPartidoAync();
            }
            else
            {
                contador = 0;
                esperandoPartido = false;
            }
        }


        private void setearImagen(string nombre, int pos)
        {
            switch (nombre)
            {
                case "Nacional":
                    if (pos == 1)
                    {
                        picBClub1.Location = new Point(496, 118);
                    }
                    else
                    {
                        picBClub1.Location = new Point(921, 118);
                    }

                    break;
                case "Peñarol":
                    if (pos == 1)
                    {
                        picBClub2.Location = new Point(496, 118);
                    }
                    else
                    {
                        picBClub2.Location = new Point(921, 118);
                    }

                    break;
                case "Chacarita":
                    if (pos == 1)
                    {
                        picBClub3.Location = new Point(496, 118);
                    }
                    else
                    {
                        picBClub3.Location = new Point(921, 118);
                    }

                    break;
                case "Juventud":
                    if (pos == 1)
                    {
                        picBClub4.Location = new Point(496, 118);
                    }
                    else
                    {
                        picBClub4.Location = new Point(921, 118);
                    }

                    break;
            }
        }
        public void AgregarClub(string club)
        {
            if (pendienteClub == club)
            {
                return;
            }
            // Verificar si el buffer está lleno
            if (bufferCount >= bufferPartidos.Length)
            {
                MessageBox.Show("El buffer está lleno. Espere a que termine un partido.");
                return;
            }

            // Insertar club en el buffer circular
            bufferPartidos[pai] = club;
            pai = (pai + 1) % bufferPartidos.Length;
            bufferCount++;

            // Visualización de partidos pendientes
            if (pendienteClub == null)
            {
                pendienteClub = club;
            }
            else
            {
                AgregarFormularioEnFlowLayout(new ProximoPartido(pendienteClub, club));
                pendienteClub = null;
                cola++;
                lblListaDeEsperaTitulo.Text = $"Partidos en espera {cola}";
            }

            // Si no hay partido en curso y hay al menos 2 clubes → comenzar
            if (!partidoEnCurso && bufferCount >= 2)
            {
                cargarProximoPartido();
            }
        }
        private async Task colocarAnimacion(PictureBox pic)
        {
            var originalColor = pic.BackColor;
            pic.BackColor = Color.Yellow;
            await Task.Delay(300);
            pic.BackColor = originalColor;
        }

        private async Task AnimarGol(string pic)
        {
            if (pic == "Nacional")
            {
                colocarAnimacion(picBClub1);
            }
            if (pic == "Peñarol")
            {
                colocarAnimacion(picBClub2);
            }
            if (pic == "Chacarita")
            {
                colocarAnimacion(picBClub3);
            }
            if (pic == "Juventud")
            {
                colocarAnimacion(picBClub4);
            }



        }


        private async Task empiezaPartidoAync()
        {
            if (partidoEnCurso) return;

            partidoEnCurso = true;
            await partidoAsync();
            partidoEnCurso = false;

            // Si quedan más partidos → cargar automáticamente el siguiente
            if (bufferCount >= 2)
                cargarProximoPartido();
        }


        private readonly Dictionary<string, double> fuerzaEquipos = new Dictionary<string, double>()
        {
            { "Nacional", 0.65 },
            { "Peñarol", 0.60 },
            { "Chacarita", 0.40 },
            { "Juventud", 0.35 }
        };

        public async Task partidoAsync()
        {
            Random random = new Random();
            golesC1 = 0;
            golesC2 = 0;

            lblGolC1.Text = " ";
            lblGolC2.Text = " ";
            lblResultadoClub1.Text = "0";
            lblResultadoClub2.Text = "0";
            lblMinutero.Text = "0'";

            double fuerza1 = fuerzaEquipos.ContainsKey(club1) ? fuerzaEquipos[club1] : 0.5;
            double fuerza2 = fuerzaEquipos.ContainsKey(club2) ? fuerzaEquipos[club2] : 0.5;

            for (int minuto = 1; minuto <= 90; minuto++)
            {
                lblMinutero.Text = minuto + "'";

                double baseProb = 0.02;
                if (minuto > 75) baseProb = 0.04;

                double chanceGolC1 = fuerza1 * baseProb;
                double chanceGolC2 = fuerza2 * baseProb;

                if (random.NextDouble() < chanceGolC1)
                {
                    golesC1++;
                    lblGolC1.Text += $"\n⚽ Gol al {minuto}'";
                    lblResultadoClub1.Text = golesC1.ToString();
                    lblResultadoClub2.Text = $"{golesC2}";
                    await AnimarGol(lblClub1.Text);
                }
                if (random.NextDouble() < chanceGolC2)
                {
                    golesC2++;
                    lblGolC2.Text += $"\n⚽ Gol al {minuto}'";
                    lblResultadoClub1.Text = golesC1.ToString();
                    lblResultadoClub2.Text = $"{golesC2}";
                    await AnimarGol(lblClub2.Text);
                }

                await Task.Delay(300);
            }

            MessageBox.Show($"Final del partido!\n\n{club1} {golesC1} - {golesC2} {club2}");

            resetearControles();
        }



        private async Task ActualizarMinuteroAsync()
        {
            for (int minuto = 1; minuto <= 90; minuto++)
            {
                lblMinutero.Text = minuto.ToString() + "'";
                await Task.Delay(375);
            }
        }

    

        private void resetearControles()
        {

            lblResultadoClub1.Text = "0";
            lblResultadoClub2.Text = " -  0";
            lblClub1.Text = "--";
            lblClub2.Text = "--";
            picBClub1.Location = new Point(1000, 1000);
            picBClub2.Location = new Point(1000, 1000);
            picBClub3.Location = new Point(1000, 1000);
            picBClub4.Location = new Point(1000, 1000);
            lblMinutero.Text = "0'";
            club1 = "";
            club2 = "";
            lblGolC1.Text = "";
            lblGolC2.Text = "";
            golesC1 = 0;
            golesC2 = 0;
            esperandoPartido = false;
        }

        private void AgregarFormularioEnFlowLayout(Form formHijo)
        {
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Size = new Size(400, 150); // Tamaño de cada formulario hijo
            flowLayoutPanel1.Controls.Add(formHijo);
            formHijo.Show();
        }

        private void EliminarPrimerFormulario()
        {
            if (flowLayoutPanel1.Controls.Count > 0)
            {
                Control primerControl = flowLayoutPanel1.Controls[0];
                flowLayoutPanel1.Controls.RemoveAt(0);
                primerControl.Dispose(); // Libera los recursos del form eliminado
            }
        }


        #region control de ventana
        // Esto se usa en los métodos de cerrar, arrastrar, minimizar, maximizar
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMenssage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        // Evento para poder arrastrar la ventana desde el pnlTopPanel
        private void pnlTopPanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMenssage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Dispose();
            GC.Collect();
        }

        #endregion

        #region BotonesClubes
        private void btnClub1_Click(object sender, EventArgs e)
        {
            AgregarClub("Nacional");
        }
        private void btnClub2_Click(object sender, EventArgs e)
        {
            AgregarClub("Peñarol");
        }

        private void btnClub3_Click(object sender, EventArgs e)
        {
            AgregarClub("Chacarita");
        }

        private void btnClub4_Click(object sender, EventArgs e)
        {
            AgregarClub("Juventud");
        }

        #endregion

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
