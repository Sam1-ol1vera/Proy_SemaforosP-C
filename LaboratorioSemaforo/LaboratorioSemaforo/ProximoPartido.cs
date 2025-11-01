using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratorioSemaforo
{
    public partial class ProximoPartido : Form
    {

        public ProximoPartido(string club1, string club2)
        {
            InitializeComponent();
            colocarPartido(club1, club2);

           
        }



        private void colocarPartido(string c1, string c2)
        {
            // Colocoar imagen en lugar 1
            if (c1 == "Nacional")
            {
                picBClub1.Location = new Point(63, 29);
            }
            if (c1 == "Peñarol")
            {
                picBClub3.Location = new Point(63, 29);
            }
            if (c1 == "Chacarita")
            {
                picBClub2.Location = new Point(63, 29);
            }
            if (c1 == "Juventud")
            {
                picBClub4.Location = new Point(63, 29);
            }


            // Colocar imagen en lugar 2
            if (c2 == "Nacional")
            {
                picBClub1.Location = new Point(248, 29);
            }
            if (c2 == "Peñarol")
            {
                picBClub3.Location = new Point(248, 29);
            }
            if (c2 == "Chacarita")
            {
                picBClub2.Location = new Point(248, 29);
            }
            if (c2 == "Juventud")
            {
                picBClub4.Location = new Point(248, 29);
            }
        }

        private void ProximoPartido_Load(object sender, EventArgs e)
        {

        }
    }
}
