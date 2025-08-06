using tarearecuperacion.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarearecuperacion.Clases
{

    [Serializable]
    public class Usuario
    {
        private int idUsuario;
        private string nombre;
        private string apellido;
        private string correo;
        private string telefono;
        private string direccion;
        private string ciudad;
        private string pais;
        private string dni;
        private DateTime fechaRegistro;
        private string esPremium;
        private int comprasRealizadas;
        private double totalGastado;

        public Usuario(string nombre, string apellido, string correo, string telefono, string direccion, string ciudad, string pais, string dni, DateTime fechaRegistro, string esPremium, int comprasRealizadas, double totalGastado)
        {
            this.idUsuario = Base.BaseDeDatos.BaseDatosUsuario.Count + 1;
            this.nombre = nombre;
            this.apellido = apellido;
            this.correo = correo;
            this.telefono = telefono;
            this.direccion = direccion;
            this.ciudad = ciudad;
            this.pais = pais;
            this.dni = dni;
            this.fechaRegistro = fechaRegistro;
            this.esPremium = esPremium;
            this.comprasRealizadas = comprasRealizadas;
            this.totalGastado = totalGastado;
            BaseDeDatos.BaseDatosUsuario.Add(this);
        }
        public int getId()
        {
            return idUsuario;
        }

        public string getNombre()
        {
            return nombre;
        }

        public string getApellido()
        {
            return apellido;
        }

        public string getCorreo()
        {
            return correo;
        }

        public string getTelefono()
        {
            return telefono;
        }

        public string getDireccion()
        {
            return direccion;
        }

        public string getCiudad()
        {
            return ciudad;
        }

        public string getPais()
        {
            return pais;
        }

        public string getDni()
        {
            return dni;
        }

        public DateTime getFechaRegistro()
        {
            return fechaRegistro;
        }

        public string getEsPremium()
        {
            return esPremium;
        }

        public int getComprasRealizadas()
        {
            return comprasRealizadas;
        }

        public double getTotalGastado()
        {
            return totalGastado;
        }

        public void setNombre(string nombre)
        {
            this.nombre = nombre;
        }

        public void setApellido(string apellido)
        {
            this.apellido = apellido;
        }

        public void setCorreo(string correo)
        {
            this.correo = correo;
        }

        public void setTelefono(string telefono)
        {
            this.telefono = telefono;
        }

        public void setDireccion(string direccion)
        {
            this.direccion = direccion;
        }

        public void setCiudad(string ciudad)
        {
            this.ciudad = ciudad;
        }

        public void setPais(string pais)
        {
            this.pais = pais;
        }

        public void setDni(string dni)
        {
            this.dni = dni;
        }

        public void setFechaRegistro(DateTime fechaRegistro)
        {
            this.fechaRegistro = fechaRegistro;
        }

        public void setEsPremium(string esPremium)
        {
            this.esPremium = esPremium;
        }

        public void setComprasRealizadas(int comprasRealizadas)
        {
            this.comprasRealizadas = comprasRealizadas;
        }

        public void setTotalGastado(double totalGastado)
        {
            this.totalGastado = totalGastado;
        }

        public void ImprimirUsuario()
        {
            Console.WriteLine("Id: " + this.idUsuario.ToString());
            Console.WriteLine("Nombre: " + this.nombre);
            Console.WriteLine("Apellido: " + this.apellido);
            Console.WriteLine("Correo: " + this.correo);
            Console.WriteLine("Telefono: " + this.telefono);
            Console.WriteLine("Direccion: " + this.direccion);
            Console.WriteLine("Ciudad: " + this.ciudad);
            Console.WriteLine("Pais: " + this.pais);
            Console.WriteLine("DNI: " + this.dni);
            Console.WriteLine("Fecha de Registro: " + this.fechaRegistro.ToString("dd/MM/yyyy"));
            Console.WriteLine("Es Premium: " + this.esPremium);
            Console.WriteLine("Compras Realizadas: " + this.comprasRealizadas);
            Console.WriteLine("Total Gastado: " + this.totalGastado.ToString("C2"));
            Console.WriteLine("-----------------------------------");
        }
    }
}
