using tarearecuperacion.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarearecuperacion.Clases
{
    [Serializable]
    public class iPhone
    {
        private int idiPhone;
        private string modelo;
        private string color;
        private string numeroSerie;
        private string procesador;
        private int memoriaRAM; // en GB
        private int almacenamiento; // en GB
        private double precioBase;
        private double impuestos;
        private DateTime fechaLanzamiento;
        private string disponible;
        private double costoProduccion;
        private double margenGanancia;

        public iPhone(int idiPhone, string modelo, string color, string numeroSerie, string procesador, int memoriaRAM, int almacenamiento, double precioBase, double impuestos, DateTime fechaLanzamiento, string disponible, double costoProduccion, double margenGanancia)
        {
            this.idiPhone = Base.BaseDeDatos.BaseDatosiPhone.Count + 1;
            this.modelo = modelo;
            this.color = color;
            this.numeroSerie = numeroSerie;
            this.procesador = procesador;
            this.memoriaRAM = memoriaRAM;
            this.almacenamiento = almacenamiento;
            this.precioBase = precioBase;
            this.impuestos = impuestos;
            this.fechaLanzamiento = fechaLanzamiento;
            this.disponible = disponible;
            this.costoProduccion = costoProduccion;
            this.margenGanancia = margenGanancia;
            BaseDeDatos.BaseDatosiPhone.Add(this);
        }

        public int getidiPhone()
        {
            return idiPhone;
        }
        public string getModelo()
        {
            return modelo;
        }
        public string getColor()
        {
            return color;
        }
        public string getNumeroSerie()
        {
            return numeroSerie;
        }
        public string getProcesador()
        {
            return procesador;
        }
        public int getMemoriaRAM()
        {
            return memoriaRAM;
        }
        public int getAlmacenamiento()
        {
            return almacenamiento;
        }
        public double getPrecioBase()
        {
            return precioBase;
        }
        public double getImpuestos()
        {
            return impuestos;
        }
        public DateTime getFechaLanzamiento()
        {
            return fechaLanzamiento;
        }
        public string getDisponible()
        {
            return disponible;
        }
        public double getCostoProduccion()
        {
            return costoProduccion;
        }
        public double getMargenGanancia()
        {
            return margenGanancia;
        }

        public void setidiPhone(int idiPhone)
        {
            this.idiPhone = idiPhone;
        }
        public void setModelo(string modelo)
        {
            this.modelo = modelo;
        }
        public void setColor(string color)
        {
            this.color = color;
        }
        public void setNumeroSerie(string numeroSerie)
        {
            this.numeroSerie = numeroSerie;
        }
        public void setProcesador(string procesador)
        {
            this.procesador = procesador;
        }
        public void setMemoriaRAM(int memoriaRAM)
        {
            this.memoriaRAM = memoriaRAM;
        }
        public void setAlmacenamiento(int almacenamiento)
        {
            this.almacenamiento = almacenamiento;
        }
        public void setPrecioBase(double precioBase)
        {
            this.precioBase = precioBase;
        }
        public void setImpuestos(double impuestos)
        {
            this.impuestos = impuestos;
        }
        public void setFechaLanzamiento(DateTime fechaLanzamiento)
        {
            this.fechaLanzamiento = fechaLanzamiento;
        }
        public void setDisponible(string disponible)
        {
            this.disponible = disponible;
        }
        public void setCostoProduccion(double costoProduccion)
        {
            this.costoProduccion = costoProduccion;
        }
        public void setMargenGanancia(double margenGanancia)
        {
            this.margenGanancia = margenGanancia;
        }

        public void ImprimiriPhone()
        {
            Console.WriteLine("Id iPhone: " + this.idiPhone.ToString());
            Console.WriteLine("Modelo: " + this.modelo);
            Console.WriteLine("Color: " + this.color);
            Console.WriteLine("Numero de Serie: " + this.numeroSerie);
            Console.WriteLine("Procesador: " + this.procesador);
            Console.WriteLine("Memoria RAM: " + this.memoriaRAM + " GB");
            Console.WriteLine("Almacenamiento: " + this.almacenamiento + " GB");
            Console.WriteLine("Precio Base: $" + this.precioBase);
            Console.WriteLine("Impuestos: $" + this.impuestos);
            Console.WriteLine("Fecha de Lanzamiento: " + this.fechaLanzamiento.ToString("dd/MM/yyyy"));
            Console.WriteLine("Disponible: " + this.disponible);
            Console.WriteLine("Costo de Produccion: $" + this.costoProduccion);
            Console.WriteLine("Margen de Ganancia: $" + this.margenGanancia);
            Console.WriteLine("----------------------------------------");
        }
    }

}
