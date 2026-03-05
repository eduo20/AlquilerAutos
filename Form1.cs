using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlquilerAutos
{
    public partial class Form1 : Form
    {
        List<Datos_clientes> clientes2 = new List<Datos_clientes>();

        public Form1()
        {   
            InitializeComponent();
        }
        private void Leer_DatosCliente()
        {
            string fileName = @"C:\Users\hp\Desktop\UMES 2025\3 semestre ing\Progra III\Alquiler_de_autos\Datos_del_cliente.txt";

            if (File.Exists(fileName))
            {
                FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                StreamReader reader = new StreamReader(stream);

                while (reader.Peek() > -1)
                {
                    Datos_clientes clientes = new Datos_clientes();
                    clientes.Nit_clientes = Convert.ToInt32(reader.ReadLine());
                    clientes.Nombre_cliente = reader.ReadLine();
                    clientes.Direccion_cliente = reader.ReadLine();

                    clientes2.Add(clientes);

                }

                reader.Close();


            }

        }
        private void Guardad_DatosCliente()
        {
            FileStream Stream = new FileStream(@"C:\Users\hp\Desktop\UMES 2025\3 semestre ing\Progra III\Alquiler_de_autos\Datos_del_cliente.txt", FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer = new StreamWriter(Stream);
            foreach (Datos_clientes clientes in clientes2)
            {
                writer.WriteLine(clientes.Nit_clientes);
                writer.WriteLine(clientes.Nombre_cliente);
                writer.WriteLine(clientes.Direccion_cliente);
            }
            writer.Close();
        }

        private void buttonIngresar_Datos_cliente_Click(object sender, EventArgs e)
        {
            Datos_clientes clientes = new Datos_clientes();

            clientes.Nit_clientes = Convert.ToInt32(numericUpDownNIT.Value);
            clientes.Nombre_cliente = textBoxNombre.Text;
            clientes.Direccion_cliente = textBoxDireccion.Text;

            clientes2.Add(clientes);

            Guardad_DatosCliente();

            Leer_DatosCliente();
            Mostrar();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Leer_DatosCliente();
            Mostrar();
            
        }

        private void Mostrar()
        {
            dataGridViewClientes_Datos.DataSource = null;
            dataGridViewClientes_Datos.DataSource = clientes2;
        }
    }
}
