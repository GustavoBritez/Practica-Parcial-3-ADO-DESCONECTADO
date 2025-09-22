using Microsoft.VisualBasic;
using System.Data;

namespace Gestion_Productos
{
    public partial class Form1 : Form
    {
        private Access acceso = new();
        BindingSource bdCarrito = new();
        public Form1()
        {
            InitializeComponent();
            acceso.LevantarArchivo();
            RefrescarGRILLA();
        }

        public void RefrescarGRILLA()
        {

            Grilla_Producos.DataSource = null;
            Grilla_Producos.DataSource = acceso.GetTable_Productos;

            Grilla_Clientes.DataSource = null;
            Grilla_Clientes.DataSource = acceso.GetTable_Cliente;

        }

        private void BTN_AGREGAR_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(Interaction.InputBox("Ingrese un id "));
                string nombre = Interaction.InputBox("Ingrese nombre");
                decimal precio = Convert.ToDecimal(Interaction.InputBox("Ingrese un precio "));

                acceso.Agregar_Producto(id, nombre, precio, dateTimePicker1);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                RefrescarGRILLA();
            }
        }

        private void BTN_ELIMINAR_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(Grilla_Producos.SelectedRows[0].Cells["ID"].Value);

                acceso.Eliminar_Producto(id);

            }
            catch (Exception ex)
            {

            }
            finally
            {
                RefrescarGRILLA();
            }
        }

        private void BTN_MODIFICAR_Click(object sender, EventArgs e)
        {
            try
            {
                string nuevoNombre = Interaction.InputBox(" Ingrese nuevo nombre ");
                string nuevoPrecio = Interaction.InputBox(" Ingrese nuevo precio ");
                int id = Convert.ToInt32(Grilla_Producos.SelectedRows[0].Cells["ID"].Value);
                acceso.Editar_Producto(id, nuevoNombre, Convert.ToDecimal(nuevoPrecio), dateTimePicker1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BTN_AGREGAR_CLIENTE_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(Interaction.InputBox("INgrese nuevo id "));
                string nuevoNombre = Interaction.InputBox("Ingrese nuevo nombre cliente");
                acceso.Agregar_Cliente(id, nuevoNombre);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BTN_ELIMINAR_CLIENTE_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(Grilla_Clientes.SelectedRows[0].Cells["DNI"].Value);
                acceso.Eliminar_Cliente(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BTN_ASIGNAR_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(Grilla_Producos.SelectedRows[0].Cells["ID"].Value);
                int dni = Convert.ToInt32(Grilla_Clientes.SelectedRows[0].Cells["DNI"].Value);

                acceso.Comprar(id, dni);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Grilla_Clientes_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                List<string> lista = new();
                if (Grilla_Clientes.Rows.Count == 0) 
                    return;

                int dni = Convert.ToInt32(Grilla_Clientes.Rows[e.RowIndex].Cells["DNI"].Value);

                DataView dv = new DataView(acceso.GetTable_Carrito);
                DataView productosPorCOMPRAR = new DataView(acceso.GetTable_Productos);
                dv.RowFilter = $"DNI = {dni}";

                Grilla_Carrito.DataSource = dv;

                foreach ( DataRow fila in acceso.GetTable_Carrito.Select($"DNI = {dni}") )
                {
                    lista.Add(fila["ID"].ToString());
                }
                if ( lista.Count > 0)
                {
                    string ids = string.Join(",",lista);
                    productosPorCOMPRAR.RowFilter = $"ID NOT IN ({ids})";
                }


                Grilla_Productos_PorComprar.DataSource = productosPorCOMPRAR;
                
            }
            catch(Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
