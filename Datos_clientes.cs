using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlquilerAutos
{
    internal class Datos_clientes
    {
        int nit_clientes;
        string nombre_cliente;
        string direccion_cliente;

        public int Nit_clientes { get => nit_clientes; set => nit_clientes = value; }
        public string Nombre_cliente { get => nombre_cliente; set => nombre_cliente = value; }
        public string Direccion_cliente { get => direccion_cliente; set => direccion_cliente = value; }
    }
}
