using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using pryCasagrandeGestionInventario;

namespace pryCasagrandeConsultasMeteorologicas
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            clsConexionBDSQL clsConexionBD = new clsConexionBDSQL();
            clsConexionBD.ConectarBD();
        }


        private void btnConsultar_Click(object sender, EventArgs e)
        {
            clsConexionBDSQL clsConexionBD = new clsConexionBDSQL();
            clsConexionBD.ConectarBD();
            clsConexionBD.BuscarRegistroMeteorologico(dateFecha, treeViewUbicaciones, listTemperaturas);
        }
    }
}
