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
        clsConexionBDSQL clsConexionBD = new clsConexionBDSQL();

        public Inicio()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            clsConexionBD.ConectarBD();

        }

        private void treeViewUbicaciones_AfterSelect_1(object sender, TreeViewEventArgs e)
        {
            clsConexionBD.BuscarRegistroMeteorologico(dateFecha, treeViewUbicaciones, listTemperaturas);
        }
    }
}
