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
        string cadenaConexion = "Server=(localdb)\\MSSQLLocalDB;Database=meteorologia;Trusted_Connection=True;";
        SqlConnection conexionBaseDatos;
        SqlCommand comandoBaseDatos;
        SqlDataReader lectorDataReader;

        public void ConectarBD()
        {
            try
            {
                conexionBaseDatos = new SqlConnection(cadenaConexion);
                conexionBaseDatos.Open();
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + error.Message);
            }
        }

        public void BuscarRegistroMeteorologico(DateTimePicker dateFecha, TreeView treeViewUbicaciones, ListView listViewTemperaturas)
        {
            listViewTemperaturas.Items.Clear();

            try 
            { 
                DateTime fechaSeleccionada = dateFecha.Value.Date;
                string provinciaSeleccionada = null;
                string localidadSeleccionada = null;

                var nodoSeleccionado = treeViewUbicaciones.SelectedNode;
                if (nodoSeleccionado == null) return;

                // Si el nodo seleccionado es el nodo de agrupación "Provincias" (el padre), ignorarlo.
                if (nodoSeleccionado.Text.Equals("Provincias", StringComparison.OrdinalIgnoreCase)) return;       // .Equals() compara la cadena resultante con "Provincias"
                                                                                                                  // Ignora si el usuario seleccionó "provincias"
                                                                                                                  // Sale del método si la condición es verdadera (nodo "Provincias" seleccionado).
                // Si tiene un abuelo, es una localidad (Ej: Capital -> Córdoba -> Provincias)
                if (nodoSeleccionado.Parent != null && nodoSeleccionado.Parent.Parent != null)
                {
                    localidadSeleccionada = nodoSeleccionado.Text;
                    provinciaSeleccionada = nodoSeleccionado.Parent.Text;
                }
                // Si tiene solo un padre, es una provincia (Ej: La Pampa -> Provincias)
                else if (nodoSeleccionado.Parent != null && nodoSeleccionado.Parent.Text.Equals("Provincias", StringComparison.OrdinalIgnoreCase))
                {
                    provinciaSeleccionada = nodoSeleccionado.Text;
                    localidadSeleccionada = null; // Buscamos localidad NULL o ''
                }
                else
                {
                    // Este caso puede ocurrir si tienes provincias directamente en la raíz (ej. Córdoba)
                    provinciaSeleccionada = nodoSeleccionado.Text;
                    localidadSeleccionada = null;
                }

                // Formatear la fecha para SQL Server (formato 'YYYY-MM-DD')
                string fechaSQL = fechaSeleccionada.ToString("yyyy-MM-dd");

                // Iniciar la consulta, usando comillas simples para la fecha y provincia (asumiendo son VARCHAR o NVARCHAR)
                string consulta = $"SELECT temp_min, temp_max FROM meteorologia WHERE fecha = '{fechaSQL}' AND provincia = '{provinciaSeleccionada}'";
                // -Indica qué columnas obtener-- ^ ^--Indica la tabla --^^--Filtra por la FECHA seleccionada --^^--Filtra por la PROVINCIA seleccionada --^

                if (!string.IsNullOrEmpty(localidadSeleccionada))
                {
                    // Concatenar la localidad
                    consulta += $" AND localidad = '{localidadSeleccionada}'";
                }
                else
                {
                    // La lógica de NULL/VACÍO se mantiene
                    consulta += " AND (localidad IS NULL OR localidad = '')";
                }

                // Declaramos los objetos fuera del try para que sean accesibles en el finally

                try
                {
                    comandoBaseDatos = new SqlCommand(consulta, conexionBaseDatos);
                    lectorDataReader = comandoBaseDatos.ExecuteReader();

                    if (lectorDataReader.Read())
                    {
                        string tempMin = lectorDataReader["temp_min"].ToString();
                        string tempMax = lectorDataReader["temp_max"].ToString();

                        listViewTemperaturas.Items.Clear();
                        listViewTemperaturas.Items.Add($"Temperatura mínima: {tempMin} °C");
                        listViewTemperaturas.Items.Add($"Temperatura máxima: {tempMax} °C");
                    }
                    else
                    {
                        listViewTemperaturas.Items.Clear();
                        listViewTemperaturas.Items.Add("No hay registros para esta fecha y ubicación.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error durante la ejecución de la consulta: " + ex.Message);
                }
                finally
                {
                    // Se debe verificar que el objeto no sea nulo antes de intentar cerrarlo/disponerlo.
                    if (lectorDataReader != null)
                    {
                        lectorDataReader.Close();
                        lectorDataReader.Dispose();
                    }
                    if (comandoBaseDatos != null)
                    {
                        comandoBaseDatos.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el registro: " + ex.Message);
            }
        }
    }

}