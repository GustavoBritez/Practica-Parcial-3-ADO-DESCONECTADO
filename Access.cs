using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_Productos
{
    public class Access
    {
        private readonly string cadena = "C:\\Users\\Danie\\Documents\\Nueva carpeta\\Gestion_Productos\\Lopo.xml";
        private readonly DataSet ds = new();
        private DataTable tablaProductos = new("Productos");
        private DataTable tablaCliente = new("Clientes");
        private DataTable tablaCarrito = new("Carrito");

        public DataTable GetTable_Productos => tablaProductos;
        public DataTable GetTable_Cliente => tablaCliente;
        public DataTable GetTable_Carrito => tablaCarrito;
        public DataTable GetTable_Producto => tablaCarrito;

        public void Comprar( int id , int dni )
        {
            try
            {
                DataRow dr = tablaCarrito.NewRow();
                dr["ID"] = id;
                dr["DNI"] = dni;

                tablaCarrito.Rows.Add(dr);

            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Guardar();
            }
        }

        public void CrearRelaciones()
        {
            try
            {
                DataRelation relacion_Cliente = new(
                    "FK_CLIENTE_CARRITO",
                    tablaCliente.Columns["DNI"],
                    tablaCarrito.Columns["DNI"]
                    );
                ds.Relations.Add(relacion_Cliente);
                 
                DataRelation relacion_Productos = new(
                    "FK_PRODUCTOS_CARRITO",
                    tablaProductos.Columns["ID"],
                    tablaCarrito.Columns["ID"]
                    );

                ds.Relations.Add(relacion_Productos);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Guardar();
            }
        }

        public void LevantarArchivo()
        {
            try
            {
                if ( !File.Exists(cadena) )
                {

                    tablaProductos.Columns.Add("ID",typeof(int));
                    tablaProductos.Columns.Add("NOMBRE", typeof(string));
                    tablaProductos.Columns.Add("PRECIO", typeof(decimal));
                    tablaProductos.Columns.Add("FECHA", typeof(DateTime));

                    ds.Tables.Add(tablaProductos);

                    tablaCliente.Columns.Add("DNI",typeof(int));
                    tablaCliente.Columns.Add("Nombre", typeof(string));

                    ds.Tables.Add(tablaCliente);

                    tablaCarrito.Columns.Add("DNI", typeof(int));
                    tablaCarrito.Columns.Add("ID", typeof(int));

                    ds.Tables.Add(tablaCarrito);
                }
                else
                {
                    ds.ReadXml(cadena);
                    tablaProductos = ds.Tables["Productos"];
                    tablaCliente = ds.Tables["Clientes"];
                    tablaCarrito = ds.Tables["Carrito"];

                }
            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if ( !ds.Relations.Contains("FK_CLIENTE_CARRITO"))
                {
                    CrearRelaciones();
                }

                Guardar();
            }
        }

        public void Agregar_Cliente(int dni , string nombre )

        {
            try
            {
                DataRow dr = tablaCliente.NewRow();

                dr["DNI"] = dni;
                dr["NOMBRE"] = nombre;

                tablaCliente.Rows.Add(dr);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Guardar();
            }
        }

        public void Agregar_Producto( int id , string nombre , decimal precio , DateTimePicker piker)
        {
            try
            {
                DataRow nuevaRow = tablaProductos.NewRow();

                nuevaRow["ID"] = id;
                nuevaRow["NOMBRE"] = nombre;
                nuevaRow["PRECIO"] = precio;
                nuevaRow["FECHA"] = piker.Value;

                tablaProductos.Rows.Add(nuevaRow);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Guardar();
            }
        }

        public void Eliminar_Cliente(int dni)
        {
            try
            {
                DataRow[] fila = tablaCliente.Select($"DNI = {dni}");

                if ( fila.Length > 0)
                    fila[0].Delete();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Guardar();
            }
        }

        public void Eliminar_Producto( int id )
        {
            try
            {
                DataRow[] fila = tablaProductos.Select($"ID = {id}");

                if ( fila.Length > 0 )
                {
                    fila[0].Delete();
                    
                }
                else
                {
                    throw new ArgumentException("No se encontro nada para eliminar");
                }

            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Guardar();  
            }
        }

        public void Editar_Cliente( int dni , string nuevoNombre )
        {
            try
            {
                DataRow[] fila = tablaCliente.Select($"DNI = {dni}");

                fila[0]["DNI"] = nuevoNombre;

            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void Editar_Producto( int id , string nuevoNombre , decimal nuevoPrecio, DateTimePicker piker )
        {
            try
            {
                DataRow[] dataRow = tablaProductos.Select($"ID = {id}");

                dataRow[0]["NOMBRE"] = nuevoNombre;
                dataRow[0]["PRECIO"] = nuevoPrecio;
                dataRow[0]["FECHA"] = piker.Value;
            }
            catch( Exception ex )
            {
                throw new ArgumentException(ex.Message);
            }
            finally
            {
                Guardar();
            }
        }

        public void Guardar()
        {
            ds.WriteXml(cadena,XmlWriteMode.WriteSchema);
        }

    }
}
