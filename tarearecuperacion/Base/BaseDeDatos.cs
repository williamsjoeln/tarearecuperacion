using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using tarearecuperacion.Clases;


namespace tarearecuperacion.Base
{
    public static class BaseDeDatos
    {
        public static List<Venta> BaseDatosVentas = new List<Venta>();
        private static string nombreBaseDatosVentas = "Ventas.dat";

        public static List<Usuario> BaseDatosUsuario = new List<Usuario>();
        private static string nombreBaseDatosUsuario = "Usuario.dat";

        public static List<Reparacion> BaseDatosReparacion = new List<Reparacion>();
        private static string nombreBaseDatosReparacion = "Reparacion.dat";

        public static List<Proveedor> BaseDatosProveedor = new List<Proveedor>();
        private static string nombreBaseDatosProveedor = "Proveedor.dat";

        public static List<iPhone> BaseDatosiPhone = new List<iPhone>();
        private static string nombreBaseDatosiPhone = "iPhone.dat";

        public static List<AplicacionInstalada> BaseDatosAplicacionInstalada = new List<AplicacionInstalada>();
        private static string nombreBaseDatosAplicacionInstalada = "AplicacionInstalada.dat";

        public static void guardarDatosEnArchivoVenta()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(nombreBaseDatosVentas, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosVentas);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoVenta()
        {
            if (File.Exists(nombreBaseDatosVentas))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(nombreBaseDatosVentas, FileMode.Open);
                BaseDatosVentas = (List<Venta>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }

        public static void guardarDatosEnArchivoUsuario()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(nombreBaseDatosUsuario, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosUsuario);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoUsuario()
        {
            if (File.Exists(nombreBaseDatosUsuario))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(nombreBaseDatosUsuario, FileMode.Open);
                BaseDatosUsuario = (List<Usuario>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }

        public static void guardarDatosEnArchivoReparacion()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(nombreBaseDatosReparacion, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosReparacion);
            archivoNuevo.Close();
        }
        public static void cargarDatosDesdeArchivoReparacion()
        {
            if (File.Exists(nombreBaseDatosReparacion))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(nombreBaseDatosReparacion, FileMode.Open);
                BaseDatosReparacion = (List<Reparacion>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }

        public static void guardarDatosEnArchivoProveedor()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(nombreBaseDatosProveedor, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosProveedor);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoProveedor()
        {
            if (File.Exists(nombreBaseDatosProveedor))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(nombreBaseDatosProveedor, FileMode.Open);
                BaseDatosProveedor = (List<Proveedor>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }

        public static void guardarDatosEnArchivoiPhone()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(nombreBaseDatosiPhone, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosiPhone);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoiPhone()
        {
            if (File.Exists(nombreBaseDatosiPhone))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(nombreBaseDatosiPhone, FileMode.Open);
                BaseDatosiPhone = (List<iPhone>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }

        public static void guardarDatosEnArchivoAplicacionInstalada()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream archivoNuevo = new FileStream(nombreBaseDatosAplicacionInstalada, FileMode.Create);
            bf.Serialize(archivoNuevo, BaseDatosAplicacionInstalada);
            archivoNuevo.Close();
        }

        public static void cargarDatosDesdeArchivoAplicacionInstalada()
        {
            if (File.Exists(nombreBaseDatosAplicacionInstalada))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream archivoExistente = new FileStream(nombreBaseDatosAplicacionInstalada, FileMode.Open);
                BaseDatosAplicacionInstalada = (List<AplicacionInstalada>)bf.Deserialize(archivoExistente);
                archivoExistente.Close();
            }
        }

        public static Venta getVentaxId(int id)
        {
            foreach (var Venta in BaseDatosVentas)
            {
                if (Venta.getIdVenta() == id)
                {
                    return Venta;
                }
            }
            return null; 
        }

        public static void ImprimirTodosVenta()
        {
            foreach (var Venta in BaseDatosVentas)
            {
                Venta.ImprimirVenta();
            }
        }

        public static Usuario getUsuarioxId(int id)
        {
            foreach (var usuario in BaseDatosUsuario)
            {
                if (usuario.getId() == id)
                {
                    return usuario;
                }
            }
            return null;
        }

        public static void ImprimirTodosUsuario()
        {
            foreach (var usuario in BaseDatosUsuario)
            {
                usuario.ImprimirUsuario();
            }
        }

        public static Reparacion getReparacionxId(int id)
        {
            foreach (var reparacion in BaseDatosReparacion)
            {
                if (reparacion.getReparacion() == id)
                {
                    return reparacion;
                }
            }
            return null;
        }

        public static void ImprimirTodosReparacion()
        {
            foreach (var reparacion in BaseDatosReparacion)
            {
                reparacion.ImprimirReparaccion();
            }
        }

        public static Proveedor getProveedorxId(int id)
        {
            foreach (var proveedor in BaseDatosProveedor)
            {
                if (proveedor.getidProveedor() == id)
                {
                    return proveedor;
                }
            }
            return null;
        }

        public static void ImprimirTodosProveedor()
        {
            foreach (var proveedor in BaseDatosProveedor)
            {
                proveedor.ImprimirProveedor();
            }
        }

        public static iPhone getiPhonexId(int id)
        {
            foreach (var iphone in BaseDatosiPhone)
            {
                if (iphone.getidiPhone() == id)

                {
                    return iphone;
                }
            }
            return null;
        }

        public static void ImprimirTodosiPhone()
        {
            foreach (var iphone in BaseDatosiPhone)
            {
                iphone.ImprimiriPhone();
            }
        }

        public static AplicacionInstalada getAplicacionInstaladaxId(int id)
        {
            foreach (var aplicacion in BaseDatosAplicacionInstalada)
            {
                if (aplicacion.getId() == id)
                {
                    return aplicacion;
                }
            }
            return null;
        }

        public static void ImprimirTodasAplicacionInstalada()
        {
            foreach (var aplicacion in BaseDatosAplicacionInstalada)
            {
                aplicacion.ImprimirAplicacionInstalada();
            }
        }
    }
}
