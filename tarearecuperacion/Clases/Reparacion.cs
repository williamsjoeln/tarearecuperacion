using tarearecuperacion.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarearecuperacion.Clases
{
    [Serializable]
    public class Reparacion
    {
        private int idReparacion;
        private int idiPhone;
        private string problema;
        private string tecnico;
        private DateTime fechaIngreso;
        private string reparado;
        private double costoReparacion;
        private double tiempoHoras;
        private double repuestosCosto;
        private double precioCobrado;
        private DateTime fechaEntrega;

        public Reparacion(int idiPhone, string problema, string tecnico, DateTime fechaIngreso, string reparado, double costoReparacion, double tiempoHoras, double repuestosCosto, double precioCobrado, DateTime fechaEntrega)
        {
            this.idReparacion = Base.BaseDeDatos.BaseDatosReparacion.Count + 1;
            this.idiPhone = Base.BaseDeDatos.BaseDatosiPhone.Count + 1;
            this.problema = problema;
            this.tecnico = tecnico;
            this.fechaIngreso = fechaIngreso;
            this.reparado = reparado;
            this.costoReparacion = costoReparacion;
            this.tiempoHoras = tiempoHoras;
            this.repuestosCosto = repuestosCosto;
            this.precioCobrado = precioCobrado;
            this.fechaEntrega = fechaEntrega;
            BaseDeDatos.BaseDatosReparacion.Add(this);

        }

        public int getReparacion()
        {
            return idReparacion;
        }

        public int getIphone()
        {
            return idiPhone;
        }
        public string getProblema()
        {
            return problema;
        }
        public string getTecnico()
        {
            return tecnico;
        }
        public DateTime getFechaIngreso()
        {
            return fechaIngreso;
        }
        public string getReparado()
        {
            return reparado;
        }
        public double getCostoReparacion()
        {
            return costoReparacion;
        }
        public double getTiempoHoras()
        {
            return tiempoHoras;
        }
        public double getRepuestosCosto()
        {
            return repuestosCosto;
        }
        public double getPrecioCobrado()
        {
            return precioCobrado;
        }
        public DateTime getFechaEntrega()
        {
            return fechaEntrega;
        }

        public void setReparacion(int idReparacion)
        {
            this.idReparacion = idReparacion;
        }
        public void setIphone(int idiPhone)
        {
            this.idiPhone = idiPhone;
        }
        public void setProblema(string problema)
        {
            this.problema = problema;
        }
        public void setTecnico(string tecnico)
        {
            this.tecnico = tecnico;
        }
        public void setFechaIngreso(DateTime fechaIngreso)
        {
            this.fechaIngreso = fechaIngreso;
        }
        public void setReparado(string reparado)
        {
            this.reparado = reparado;
        }
        public void setCostoReparacion(double costoReparacion)
        {
            this.costoReparacion = costoReparacion;
        }
        public void setTiempoHoras(double tiempoHoras)
        {
            this.tiempoHoras = tiempoHoras;
        }
        public void setRepuestosCosto(double repuestosCosto)
        {
            this.repuestosCosto = repuestosCosto;
        }
        public void setPrecioCobrado(double precioCobrado)
        {
            this.precioCobrado = precioCobrado;
        }
        public void setFechaEntrega(DateTime fechaEntrega)
        {
            this.fechaEntrega = fechaEntrega;

        }

        public void ImprimirReparaccion()
        {
            Console.WriteLine("ID Reparacion: " + this.idReparacion.ToString());
            Console.WriteLine("ID iPhone: " + this.idiPhone.ToString());
            Console.WriteLine("Problema: " + this.problema);
            Console.WriteLine("Tecnico: " + this.tecnico);
            Console.WriteLine("Fecha de Ingreso: " + this.fechaIngreso.ToShortDateString());
            Console.WriteLine("Reparado: " + this.reparado);
            Console.WriteLine("Costo de Reparacion: $" + this.costoReparacion);
            Console.WriteLine("Tiempo Estimado (Horas): " + this.tiempoHoras);
            Console.WriteLine("Costo de Repuestos: $" + this.repuestosCosto);
            Console.WriteLine("Precio Cobrado: $" + this.precioCobrado);
            Console.WriteLine("Fecha de Entrega: " + this.fechaEntrega.ToShortDateString());
        }

    }
}
