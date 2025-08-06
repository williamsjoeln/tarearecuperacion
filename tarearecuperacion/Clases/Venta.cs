using tarearecuperacion.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarearecuperacion.Clases
{
    [Serializable]
    public class Venta
    {

        private int idVenta;
        private int idUsuario;
        private int idiPhone;
        private DateTime fechaVenta;
        private string pagado;
        private double subtotal;
        private double impuestos;
        private double total;
        private string metodoPago;
        private double descuento;
        private string envio;

        public Venta(int idVenta, int idUsuario, int idiPhone, DateTime fechaVenta, string pagado, double subtotal, double impuestos, double total, string metodoPago, double descuento, string envio)
        {
            this.idVenta = Base.BaseDeDatos.BaseDatosVentas.Count + 1; // Asigna un ID único basado en el conteo actual
            this.idUsuario = Base.BaseDeDatos.BaseDatosUsuario.Count + 1;
            this.idiPhone = Base.BaseDeDatos.BaseDatosiPhone.Count + 1;
            this.fechaVenta = fechaVenta;
            this.pagado = pagado;
            this.subtotal = subtotal;
            this.impuestos = impuestos;
            this.total = total;
            this.metodoPago = metodoPago;
            this.descuento = descuento;
            this.envio = envio;
            BaseDeDatos.BaseDatosVentas.Add(this);
        }

        public int getIdVenta()
        {
           return idVenta;   
        }

        public int getIdUsuario()
        {
            return idUsuario;
        }   

        public int getIdiPhone()
            {
            return idiPhone;
        }
        public DateTime getFechaVenta()
        {
            return fechaVenta;
        }

        public string getPagado()
        {
            return pagado;
        }

        public double getSubtotal()
        {
            return subtotal;
        }

        public double getImpuestos()
        {
            return impuestos;
        }

        public double getTotal()
        {
            return total;
        }

        public string getMetodoPago()
        {
            return metodoPago;
        }

        public double getDescuento()
        {
            return descuento;
        }

        public string getEnvio()
        {
            return envio;
        }

        public void setVenta(int idVenta)
        {
            this.idVenta = idVenta;
        }

        public void setUsuario(int idUsuario)
        {
            this.idUsuario = idUsuario;
        }

        public void setiPhone(int idiPhone)
        {
            this.idiPhone = idiPhone;
        }

        public void setFechaVenta(DateTime fechaVenta)
        {
            this.fechaVenta = fechaVenta;
        }

        public void setPagado(string pagado)
        {
            this.pagado = pagado;
        }

        public void setSubtotal(double subtotal)
        {
            this.subtotal = subtotal;
        }

        public void setImpuestos(double impuestos)
        {
            this.impuestos = impuestos;
        }

        public void setTotal(double total)
        {
            this.total = total;
        }

        public void setMetodoPago(string metodoPago)
        {
            this.metodoPago = metodoPago;
        }

        public void setDescuento(double descuento)
        {
            this.descuento = descuento;
        }

        public void setEnvio(string envio)
        {
            this.envio = envio;
        }


        public void ImprimirVenta()
        {
            Console.WriteLine("ID Venta: " + this.idVenta.ToString());
            Console.WriteLine("ID Usuario: " + this.idUsuario.ToString());
            Console.WriteLine("ID iPhone: " + this.idiPhone.ToString());
            Console.WriteLine("Fecha de Venta: " + this.fechaVenta);
            Console.WriteLine("Pagado: " + this.pagado);
            Console.WriteLine("Subtotal: " + this.subtotal);
            Console.WriteLine("Impuestos: " + this.impuestos);
            Console.WriteLine("Total: " + this.total);
            Console.WriteLine("Método de Pago: " + this.metodoPago);
            Console.WriteLine("Descuento: " + this.descuento);
            Console.WriteLine("Envío: " + this.envio);
        }









    }
}
