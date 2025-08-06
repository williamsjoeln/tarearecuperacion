using tarearecuperacion.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarearecuperacion.Clases
{

    [Serializable]
    public class Proveedor
    {
        private int idProveedor;
        private string nombre;
        private string empresa;
        private string direccion;
        private string telefono;
        private string correo;
        private string pais;
        private DateTime fechaRegistro;
        private string activo;
        private double totalProveido;
        private int pedidosEntregados;
        private double costoTotal;

        public Proveedor(int idProveedor, string nombre, string empresa, string direccion, string telefono, string correo, string pais, DateTime fechaRegistro, string activo, double totalProveido, int pedidosEntregados, double costoTotal)
        {
            this.idProveedor = Base.BaseDeDatos.BaseDatosProveedor.Count + 1;
            this.nombre = nombre;
            this.empresa = empresa;
            this.direccion = direccion;
            this.telefono = telefono;
            this.correo = correo;
            this.pais = pais;
            this.fechaRegistro = fechaRegistro;
            this.activo = activo;
            this.totalProveido = totalProveido;
            this.pedidosEntregados = pedidosEntregados;
            this.costoTotal = costoTotal;
            BaseDeDatos.BaseDatosProveedor.Add(this);
        }

        public int getidProveedor()
        {
            return idProveedor;
        }

        public string getNombre()
        {
            return nombre;
        }

        public string getEmpresa()
        {
            return empresa;
        }
        public string getDireccion()
        {
            return direccion;
        }
        public string getTelefono()
        {
            return telefono;
        }
        public string getCorreo()
        {
            return correo;
        }
        public string getPais()
        {
            return pais;
        }
        
        public DateTime getFechaRegistro()
        {
            return fechaRegistro;
        }
        public string getActivo()
        {
            return activo;
        }
        public double getTotalProveido()
        {
            return totalProveido;
        }
        public int getPedidosEntregados()
        {
            return pedidosEntregados;
        }
        public double getCostoTotal()
        {
            return costoTotal;
        }

        public void setNombre(string nombre)
        {
            this.nombre = nombre;
        }
        public void setEmpresa(string empresa)
        {
            this.empresa = empresa;
        }
        public void setDireccion(string direccion)
        {
            this.direccion = direccion;
        }
        public void setTelefono(string telefono)
        {
            this.telefono = telefono;
        }
        public void setCorreo(string correo)
        {
            this.correo = correo;
        }
        public void setPais(string pais)
        {
            this.pais = pais;
        }
        public void setIdProveedor(int idProveedor)
        {
            this.idProveedor = idProveedor;
        }
        public void setFechaRegistro(DateTime fechaRegistro)
        {
            this.fechaRegistro = fechaRegistro;
        }
        public void setActivo(string activo)
        {
            this.activo = activo;
        }
        public void setTotalProveido(double totalProveido)
        {
            this.totalProveido = totalProveido;
        }
        public void setPedidosEntregados(int pedidosEntregados)
        {
            this.pedidosEntregados = pedidosEntregados;
        }
        public void setCostoTotal(double costoTotal)
        {
            this.costoTotal = costoTotal;
        }
        public void ImprimirProveedor()
        {
            Console.WriteLine("Id Proveedor: " + this.idProveedor.ToString());
            Console.WriteLine("Nombre: " + this.nombre);
            Console.WriteLine("Empresa: " + this.empresa);
            Console.WriteLine("Direccion: " + this.direccion);
            Console.WriteLine("Telefono: " + this.telefono);
            Console.WriteLine("Correo: " + this.correo);
            Console.WriteLine("Pais: " + this.pais);
            Console.WriteLine("Fecha de Registro: " + this.fechaRegistro.ToString("dd/MM/yyyy"));
            Console.WriteLine("Activo: " + this.activo);
            Console.WriteLine("Total Proveido: " + this.totalProveido.ToString("C"));
            Console.WriteLine("Pedidos Entregados: " + this.pedidosEntregados);
            Console.WriteLine("Costo Total: " + this.costoTotal.ToString("C"));
            Console.WriteLine("----------------------------------------");
        }



    }
}
