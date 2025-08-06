using tarearecuperacion.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarearecuperacion.Clases
{
    [Serializable]
    public class AplicacionInstalada
    {
        private int id;
        private string nombreApp;
        private string version;
        private string desarrollador;
        private double tamanoMB;
        private DateTime fechaInstalacion;
        private string esGratuita;
        private double precio;
        private double tiempoUsoHoras;
        private string categoria;
        private double calificacion;
        private int vecesUsada;
        private string idioma;

        public AplicacionInstalada(int id, string nombreApp, string version, string desarrollador, double tamanoMB, DateTime fechaInstalacion, string esGratuita, double precio, double tiempoUsoHoras, string categoria, double calificacion, int vecesUsada, string idioma)
        {
            this.id = Base.BaseDeDatos.BaseDatosAplicacionInstalada.Count + 1;
            this.nombreApp = nombreApp;
            this.version = version;
            this.desarrollador = desarrollador;
            this.tamanoMB = tamanoMB;
            this.fechaInstalacion = fechaInstalacion;
            this.esGratuita = esGratuita;
            this.precio = precio;
            this.tiempoUsoHoras = tiempoUsoHoras;
            this.categoria = categoria;
            this.calificacion = calificacion;
            this.vecesUsada = vecesUsada;
            this.idioma = idioma;
            BaseDeDatos.BaseDatosAplicacionInstalada.Add(this);
        }

        public int getId()
        {
            return id;
        }
        public string getNombreApp()
        {
            return nombreApp;
        }
        public string getVersion()
        {
            return version;
        }
        public string getDesarrollador()
        {
            return desarrollador;
        }
        public double getTamanoMB()
        {
            return tamanoMB;
        }
        public DateTime getFechaInstalacion()
        {
            return fechaInstalacion;
        }
        public string getEsGratuita()
        {
            return esGratuita;
        }
        public double getPrecio()
        {
            return precio;
        }
        public double getTiempoUsoHoras()
        {
            return tiempoUsoHoras;
        }
        public string getCategoria()
        {
            return categoria;
        }
        public double getCalificacion()
        {
            return calificacion;
        }
        public int getVecesUsada()
        {
            return vecesUsada;
        }
        public string getIdioma()
        {
            return idioma;
        }

        public void setid(int id)
        {
            this.id = id;
        }
        public void setNombreApp(string nombreApp)
        {
            this.nombreApp = nombreApp;
        }
        public void setVersion(string version)
        {
            this.version = version;
        }
        public void setDesarrollador(string desarrollador)
        {
            this.desarrollador = desarrollador;
        }
        public void setTamanoMB(double tamanoMB)
        {
            this.tamanoMB = tamanoMB;
        }
        public void setFechaInstalacion(DateTime fechaInstalacion)
        {
            this.fechaInstalacion = fechaInstalacion;
        }
        public void setEsGratuita(string esGratuita)
        {
            this.esGratuita = esGratuita;
        }
        public void setPrecio(double precio)
        {
            this.precio = precio;
        }
        public void setTiempoUsoHoras(double tiempoUsoHoras)
        {
            this.tiempoUsoHoras = tiempoUsoHoras;
        }
        public void setCategoria(string categoria)
        {
            this.categoria = categoria;
        }
        public void setCalificacion(double calificacion)
        {
            this.calificacion = calificacion;
        }
        public void setVecesUsada(int vecesUsada)
        {
            this.vecesUsada = vecesUsada;
        }
        public void setIdioma(string idioma)
        {
            this.idioma = idioma;
        }

        public void ImprimirAplicacionInstalada()
        {
            Console.WriteLine("Id Aplicación Instalada: " + this.id.ToString());
            Console.WriteLine("Nombre de la Aplicación: " + this.nombreApp);
            Console.WriteLine("Versión: " + this.version);
            Console.WriteLine("Desarrollador: " + this.desarrollador);
            Console.WriteLine("Tamaño (MB): " + this.tamanoMB);
            Console.WriteLine("Fecha de Instalación: " + this.fechaInstalacion.ToShortDateString());
            Console.WriteLine("Es Gratuita: " + this.esGratuita);
            Console.WriteLine("Precio: $" + this.precio);
            Console.WriteLine("Tiempo de Uso (Horas): " + this.tiempoUsoHoras);
            Console.WriteLine("Categoría: " + this.categoria);
            Console.WriteLine("Calificación: " + this.calificacion);
            Console.WriteLine("Veces Usada: " + this.vecesUsada);
            Console.WriteLine("Idioma: " + this.idioma);

        }
    }

}
