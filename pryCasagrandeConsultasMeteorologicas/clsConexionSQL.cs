using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Sql;
using System.Data.SqlClient;

//para conexion de ACcess
using System.Data.OleDb;

using System.Windows.Forms;
using System.Data;

namespace pryCasagrandeGestionInventario
{
    internal class clsConexionBDSQL
    {
        //cadena de conexion
        //string cadenaConexion = "Server=localhost;Database=gestion;Trusted_Connection=True;";
        string cadenaConexion = "Server=(localdb)\\MSSQLLocalDB;Database=meteorologia;Trusted_Connection=True;";
        //string cadenaConexion = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\Alumno\\source\\repos\\pryCasagrandeGestionDeInventario2\\pryCasagrandeGestionDeInventario\\BasedeDatos\\dbGestionInventario1.accdb";
        //conector
        SqlConnection coneccionBaseDatos;
        //OleDbConnection coneccionBaseDatos;
        //comando
        SqlCommand comandoBaseDatos;
        //OleDbCommand comandoBaseDatos;

        SqlDataReader lectorDataReader;

        public string nombreBaseDeDatos;

        public void ConectarBD()
        {
            try
            {
                coneccionBaseDatos = new SqlConnection(cadenaConexion);
                //coneccionBaseDatos = new OleDbConnection(cadenaConexion);

                nombreBaseDeDatos = coneccionBaseDatos.DataSource;

                coneccionBaseDatos.Open();

                //MessageBox.Show("Conectado a " + nombreBaseDeDatos);
            }
            catch (Exception error)
            {
                MessageBox.Show("Tiene un errorcito - " + error.Message);
            }

        }
        //public bool BuscarRegistroMeteorologico(DateTimePicker dateFecha, TreeView treeViewUbicaciones,ListView listViewTemperaturas)
        //{
        //    listViewTemperaturas.Items.Clear();
        //    try
        //    {
        //        //Obtener los valores de los controles
        //        //Obtener los valores de los controles
        //        DateTime fechaSeleccionada = dateFecha.Value.Date;

        //        // Lógica para determinar Provincia y Localidad
        //        string localidadSeleccionada = null;
        //        string provinciaSeleccionada = null;

        //        var nodoSeleccionado = treeViewUbicaciones.SelectedNode;

        //        if (nodoSeleccionado != null)
        //        {
        //            // Si el nodo seleccionado tiene un padre (es una LOCALIDAD)
        //            if (nodoSeleccionado.Parent != null)
        //            {
        //                localidadSeleccionada = nodoSeleccionado.Text;
        //                provinciaSeleccionada = nodoSeleccionado.Parent.Text;
        //            }
        //            // Si el nodo seleccionado NO tiene padre (es una PROVINCIA o el nodo raíz)
        //            else
        //            {
        //                // Asume que si no tiene padre, es la provincia que se quiere consultar.
        //                // Verifica que no sea el nodo raíz "Provincias" si existe.
        //                if (nodoSeleccionado.Text != "Provincias")
        //                {
        //                    provinciaSeleccionada = nodoSeleccionado.Text;
        //                    // La localidad queda como NULL.
        //                }
        //            }
        //            // Armar la consulta concatenando los valores 
        //            string consulta = "SELECT temp_min, temp_max " +
        //                          "FROM meteorologia " +
        //                          "WHERE fecha = '" + fechaSeleccionada.ToString("yyyy-MM-dd") + "'" +
        //                          " AND provincia = '" + provinciaSeleccionada + "'" +
        //                          " AND localidad = '" + localidadSeleccionada + "'";

        //            // Ejecutar la consulta
        //            comandoBaseDatos = new SqlCommand(consulta, coneccionBaseDatos);
        //            lectorDataReader = comandoBaseDatos.ExecuteReader();

        //            //Si encuentra un registro, mostrar los datos
        //            if (lectorDataReader.Read())
        //            {
        //                string tempMin = lectorDataReader["temp_min"].ToString();
        //                string tempMax = lectorDataReader["temp_max"].ToString();

        //                listViewTemperaturas.Items.Add($"Temperatura Mínima: {tempMin}°C");
        //                listViewTemperaturas.Items.Add($"Temperatura Máxima: {tempMax}°C");


        //                lectorDataReader.Close();
        //                return true;
        //            }
        //            else
        //            {
        //                MessageBox.Show("No se encontraron registros para esa fecha y ubicación.");
        //                lectorDataReader.Close();
        //                return false;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error al buscar el registro: " + ex.Message);
        //        return false;
        //    }
        //}

    }

}