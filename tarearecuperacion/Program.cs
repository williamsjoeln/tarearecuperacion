using tarearecuperacion.Base;
using tarearecuperacion.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.Design;


namespace tarearecuperacion
{
    internal class Program
    {
        static void Main(string[] args)
        {

            BaseDeDatos.cargarDatosDesdeArchivoVenta();
            BaseDeDatos.cargarDatosDesdeArchivoUsuario();
            BaseDeDatos.cargarDatosDesdeArchivoReparacion();
            BaseDeDatos.cargarDatosDesdeArchivoProveedor();
            BaseDeDatos.cargarDatosDesdeArchivoiPhone();
            BaseDeDatos.cargarDatosDesdeArchivoAplicacionInstalada();

            while (true) 
            {
                Menu();

            }
        }


        private static void Menu()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║            SISTEMA DE VENTAS iPHONE        ║");
            Console.WriteLine("╚════════════════════════════════════════════╝\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔═══════════════════╦════════════════════════╗");
            Console.WriteLine("║      MÓDULO       ║        OPCIONES        ║");
            Console.WriteLine("╠═══════════════════╬════════════════════════╣");

            Console.ResetColor();
            Console.WriteLine("║ Ventas            ║  1. Crear Venta        ║");
            Console.WriteLine("║                   ║  2. Consultar Ventas   ║");
            Console.WriteLine("║                   ║  3. Consultar Venta    ║");
            Console.WriteLine("║                   ║  4. Modificar Venta    ║");
            Console.WriteLine("║                   ║  5. Eliminar Venta     ║");

            Console.WriteLine("╠═══════════════════╬════════════════════════╣");
            Console.WriteLine("║ Usuarios          ║  6. Crear Usuario      ║");
            Console.WriteLine("║                   ║  7. Consultar Usuarios ║");
            Console.WriteLine("║                   ║  8. Consultar Usuario  ║");
            Console.WriteLine("║                   ║  9. Modificar Usuario  ║");
            Console.WriteLine("║                   ║ 10. Eliminar Usuario   ║");

            Console.WriteLine("╠═══════════════════╬════════════════════════╣");
            Console.WriteLine("║ Reparaciones      ║ 11. Crear Reparación   ║");
            Console.WriteLine("║                   ║ 12. Ver Reparaciones   ║");
            Console.WriteLine("║                   ║ 13. Consultar          ║");
            Console.WriteLine("║                   ║ 14. Modificar          ║");
            Console.WriteLine("║                   ║ 15. Eliminar           ║");

            Console.WriteLine("╠═══════════════════╬════════════════════════╣");
            Console.WriteLine("║ Proveedores       ║ 16. Crear Proveedor    ║");
            Console.WriteLine("║                   ║ 17. Ver Proveedores    ║");
            Console.WriteLine("║                   ║ 18. Consultar          ║");
            Console.WriteLine("║                   ║ 19. Modificar          ║");
            Console.WriteLine("║                   ║ 20. Eliminar           ║");

            Console.WriteLine("╠═══════════════════╬════════════════════════╣");
            Console.WriteLine("║ iPhones           ║ 21. Crear iPhone       ║");
            Console.WriteLine("║                   ║ 22. Ver iPhones        ║");
            Console.WriteLine("║                   ║ 23. Consultar          ║");
            Console.WriteLine("║                   ║ 24. Modificar          ║");
            Console.WriteLine("║                   ║ 25. Eliminar           ║");

            Console.WriteLine("╠═══════════════════╬════════════════════════╣");
            Console.WriteLine("║ Aplicaciones      ║ 26. Crear App Inst.    ║");
            Console.WriteLine("║ Instaladas        ║ 27. Ver Apps Inst.     ║");
            Console.WriteLine("║                   ║ 28. Consultar          ║");
            Console.WriteLine("║                   ║ 29. Modificar          ║");
            Console.WriteLine("║                   ║ 30. Eliminar           ║");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╠═══════════════════╬════════════════════════╣");
            Console.WriteLine("║ Salir             ║  0. Cerrar Programa    ║");
            Console.WriteLine("╚═══════════════════╩════════════════════════╝");
            Console.ResetColor();

            Console.Write("\nSeleccione una opción: ");
            string opcion = Console.ReadLine();
        
            switch (opcion)
            {
                case "1":
                    IngresarVenta();
                    BaseDeDatos.guardarDatosEnArchivoVenta();
                    break;
                case "2":
                    ConsultarVentasPorId();
                    break;
                case "3":
                    ConsultarVenta();
                    break;
                case "4":
                    ModificarVenta();
                    BaseDeDatos.guardarDatosEnArchivoVenta();
                    break;
                case "5":
                    EliminarVenta();
                    BaseDeDatos.guardarDatosEnArchivoVenta();
                    break;
                case "6":
                    IngresarUsuario();
                    BaseDeDatos.guardarDatosEnArchivoUsuario();
                    break;
                case "7":
                    ConsultarUsuariosPorId();
                    break;
                case "8":
                    ConsultarUsuario();
                    break;
                case "9":
                    ModificarUsuario();
                    BaseDeDatos.guardarDatosEnArchivoUsuario();
                    break;
                case "10":
                    EliminarUsuario();
                    BaseDeDatos.guardarDatosEnArchivoUsuario();
                    break;
                case "11":
                    IngresarReparacion();
                    BaseDeDatos.guardarDatosEnArchivoReparacion();
                    break;
                case "12":
                    ConsultarReparacionesPorId();
                    break;
                case "13":
                    ConsultarReparacion();
                    break;
                case "14":
                    ModificarReparacion();
                    BaseDeDatos.guardarDatosEnArchivoReparacion();
                    break;
                case "15":
                    EliminarReparacion();
                    BaseDeDatos.guardarDatosEnArchivoReparacion();
                    break;
                case "16":
                    IngresarProveedor();
                    BaseDeDatos.guardarDatosEnArchivoProveedor();
                    break;
                case "17":
                    ConsultarProveedoresPorId();
                    break;
                case "18":
                    ConsultarProveedor();
                    break;
                case "19":
                    ModificarProveedor();
                    BaseDeDatos.guardarDatosEnArchivoProveedor();
                    break;
                case "20":
                    EliminarProveedor();
                    BaseDeDatos.guardarDatosEnArchivoProveedor();
                    break;
                case "21":
                    IngresarIphone();
                    BaseDeDatos.guardarDatosEnArchivoiPhone();
                    break;
                case "22":
                    ConsultariPhonesPorId();
                    break;
                case "23":
                    ConsultarIphone();
                    break;
                case "24":
                    ModificarIphone();
                    BaseDeDatos.guardarDatosEnArchivoiPhone();
                    break;
                case "25":
                    EliminarIphone();
                    BaseDeDatos.guardarDatosEnArchivoiPhone();
                    break;
                case "26":
                    IngresarAplicacionInstalada();
                    BaseDeDatos.guardarDatosEnArchivoAplicacionInstalada();
                    break;
                case "27":
                    ConsultarAplicacionesInstaladasPorId();
                    break;
                case "28":
                    ConsultarAplicacionInstalada();
                    break;
                case "29":
                    ModificarAplicacionInstalada();
                    BaseDeDatos.guardarDatosEnArchivoAplicacionInstalada();
                    break;
                case "30":
                    EliminarAplicacionInstalada();
                    BaseDeDatos.guardarDatosEnArchivoAplicacionInstalada();
                    break;
                case "0":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Opcion no valida");
                    Console.ReadKey();
                    break;
            }
        }

        private static void EliminarVenta()
        {
            Console.Clear();
            Console.WriteLine("Eliminar Venta");
            Console.Write("Ingrese el ID de la Venta a eliminar: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Venta objArticuloConsultado = BaseDeDatos.getVentaxId(id);
            if (objArticuloConsultado == null)
            {
                Console.WriteLine("Venta no encontrada");
            }
            else
            {
                objArticuloConsultado.ImprimirVenta();
                Console.WriteLine("¿Está seguro que desea eliminar esta Venta? (S/N): ");
                string confirmacion = Console.ReadLine();
                if (confirmacion == "S")
                {
                    BaseDeDatos.BaseDatosVentas.Remove(objArticuloConsultado);
                    Console.WriteLine("Venta eliminada exitosamente");
                }
            }
            Console.ReadLine();
        }


        private static void ModificarVenta()
        {
            Console.Clear();
            Console.WriteLine("Modificar Venta");
            Console.Write("Ingrese el ID de la Venta a actualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Venta objArticuloConsultado = BaseDeDatos.getVentaxId(id);
            if (objArticuloConsultado == null)
            {
                Console.WriteLine("Venta no encontrada");
            }
            else
            {
                objArticuloConsultado.ImprimirVenta();
                /*int idVenta;
                int idUsuario;
                int iPhone;*/
                DateTime fechaVenta;
                string pagado;
                double subtotal;
                double impuestos;
                double total;
                string metodoPago;
                double descuento;
                string envio;
                Console.WriteLine("Ingrese los nuevos datos de la Venta");
                Console.Write("Nombre de la Venta: ");
                 /*idVenta = Console.ReadLine();
                objArticuloConsultado.setVenta(idVenta);

                Console.Write("ID Usuario: ");
                idUsuario = Console.ReadLine();
                objArticuloConsultado.setUsuario(idUsuario);

                Console.Write("ID iPhone: ");
                iPhone = Console.ReadLine();
                objArticuloConsultado.setiPhone(iPhone); */

                Console.Write("Fecha de Venta (dd/mm/yyyy): ");
                fechaVenta = DateTime.Parse(Console.ReadLine());
                objArticuloConsultado.setFechaVenta(fechaVenta);

                Console.Write("Pagado (Si/No): ");
                pagado = Console.ReadLine();
                objArticuloConsultado.setPagado(pagado);

                Console.Write("Subtotal: ");
                subtotal = Convert.ToDouble(Console.ReadLine());
                objArticuloConsultado.setSubtotal(subtotal);

                Console.Write("Impuestos: ");
                impuestos = Convert.ToDouble(Console.ReadLine());
                objArticuloConsultado.setImpuestos(impuestos);

                Console.Write("Total: ");
                total = Convert.ToDouble(Console.ReadLine());
                objArticuloConsultado.setTotal(total);

                Console.Write("Metodo de Pago: ");
                metodoPago = Console.ReadLine();
                objArticuloConsultado.setMetodoPago(metodoPago);

                Console.Write("Descuento: ");
                descuento = Convert.ToDouble(Console.ReadLine());
                objArticuloConsultado.setDescuento(descuento);

                Console.Write("Envio: ");
                envio = Console.ReadLine();
                objArticuloConsultado.setEnvio(envio);

                Console.WriteLine("Venta modificada exitosamente");
            }
            Console.ReadLine();
        }

        private static void ConsultarVenta()
        {
            Console.Clear();
            Console.WriteLine("Lista de ventas: ");
            BaseDeDatos.ImprimirTodosVenta();

            Console.ReadLine();
        }

        private static void ConsultarVentasPorId()
        {
            Console.Clear();
            Console.WriteLine("Consultar Ventas por ID");
            Console.Write("Ingrese el ID de la Venta a consultar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Venta objArticuloConsultado = BaseDeDatos.getVentaxId(id);
            if (objArticuloConsultado == null)
            {
                Console.WriteLine("Venta no encontrada");
            }
            else
            {
                objArticuloConsultado.ImprimirVenta();
            }
            Console.ReadLine();
        }

        private static void IngresarVenta()
        {
            int idVenta;
            int idUsuario;
            int idiPhone;
            DateTime fechaVenta;
            string pagado;
            double subtotal;
            double impuestos;
            double total;
            string metodoPago;
            double descuento;
            string envio;
            Console.Clear();
            Console.WriteLine("Ingresar Venta");
            Console.WriteLine();
            Console.Write("ID Venta: ");
            idVenta = int.Parse(Console.ReadLine());

            Console.Write("ID Usuario: ");
            idUsuario = int.Parse(Console.ReadLine());

            Console.Write("ID iPhone: ");
            idiPhone = int.Parse(Console.ReadLine());

            Console.Write("Fecha de Venta (dd/mm/yyyy): ");
            fechaVenta = DateTime.Parse(Console.ReadLine());

            Console.Write("Pagado (Si/No): ");
            pagado = Console.ReadLine();

            Console.Write("Subtotal: ");
            subtotal = Convert.ToDouble(Console.ReadLine());

            Console.Write("Impuestos: ");
            impuestos = Convert.ToDouble(Console.ReadLine());

            Console.Write("Total: ");
            total = Convert.ToDouble(Console.ReadLine());

            Console.Write("Metodo de Pago: ");
            metodoPago = Console.ReadLine();

            Console.Write("Descuento: ");
            descuento = Convert.ToDouble(Console.ReadLine());

            Console.Write("Envio: ");
            envio = Console.ReadLine();
            Venta objVenta = new Venta(idVenta, idUsuario, idiPhone, fechaVenta, pagado, subtotal, impuestos, total, metodoPago, descuento, envio);
            Console.WriteLine("Venta ingresada exitosamente");
            Console.ReadLine();
        }
        
        private static void EliminarUsuario()
        {
            Console.Clear();
            Console.WriteLine("Eliminar Usuario");
            Console.Write("Ingrese el ID del Usuario a eliminar: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Usuario objUsuarioConsultado = BaseDeDatos.getUsuarioxId(id);
            if (objUsuarioConsultado == null)
            {
                Console.WriteLine("Usuario no encontrado");
            }
            else
            {
                objUsuarioConsultado.ImprimirUsuario();
                Console.WriteLine("¿Está seguro que desea eliminar este Usuario? (S/N): ");
                string confirmacion = Console.ReadLine();
                if (confirmacion == "S")
                {
                    BaseDeDatos.BaseDatosUsuario.Remove(objUsuarioConsultado);
                    Console.WriteLine("Usuario eliminado exitosamente");
                }
            }
            Console.ReadLine();
        }

        private static void ModificarUsuario()
        {
            Console.Clear();
            Console.WriteLine("Modificar Usuario");
            Console.Write("Ingrese el ID del Usuario a actualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Usuario objUsuarioConsultado = BaseDeDatos.getUsuarioxId(id);
            if (objUsuarioConsultado == null)
            {
                Console.WriteLine("Usuario no encontrada");
            }
            else
            {
                objUsuarioConsultado.ImprimirUsuario();
                string nombre;
                string apellido;
                string correo;
                string telefono;
                string direccion;
                string ciudad;
                string pais;
                string dni;
                DateTime fechaRegistro;
                string esPremium;
                int comprasRealizadas;
                double totalGastado;
                Console.WriteLine("Ingrese los nuevos datos del Usuario");
                Console.Write("Nombre: ");
                nombre = Console.ReadLine();
                objUsuarioConsultado.setNombre(nombre);
                Console.Write("Apellido: ");
                apellido = Console.ReadLine();
                objUsuarioConsultado.setApellido(apellido);
                Console.Write("Correo: ");
                correo = Console.ReadLine();
                objUsuarioConsultado.setCorreo(correo);
                Console.Write("Telefono: ");
                telefono = Console.ReadLine();
                objUsuarioConsultado.setTelefono(telefono);
                Console.Write("Direccion: ");
                direccion = Console.ReadLine();
                objUsuarioConsultado.setDireccion(direccion);
                Console.Write("Ciudad: ");
                ciudad = Console.ReadLine();
                objUsuarioConsultado.setCiudad(ciudad);
                Console.Write("Pais: ");
                pais = Console.ReadLine();
                objUsuarioConsultado.setPais(pais);
                Console.Write("DNI: ");
                dni = Console.ReadLine();
                objUsuarioConsultado.setDni(dni);
                Console.Write("Fecha de Registro (dd/mm/yyyy): ");
                fechaRegistro = DateTime.Parse(Console.ReadLine());
                objUsuarioConsultado.setFechaRegistro(fechaRegistro);
                Console.Write("Es Premium (Si/No): ");
                esPremium = Console.ReadLine();
                objUsuarioConsultado.setEsPremium(esPremium);
                Console.Write("Compras Realizadas: ");
                comprasRealizadas = Convert.ToInt32(Console.ReadLine());
                objUsuarioConsultado.setComprasRealizadas(comprasRealizadas);

                Console.Write("Total Gastado: ");
                totalGastado = Convert.ToDouble(Console.ReadLine());
                objUsuarioConsultado.setTotalGastado(totalGastado);
                Console.WriteLine("Usuario modificado exitosamente");
            }
            Console.ReadLine();
        }

        private static void ConsultarUsuario()
        {
            Console.Clear();
            Console.WriteLine("Lista de Usuarios: ");
            BaseDeDatos.ImprimirTodosUsuario();
            Console.ReadLine();
        }

        private static void ConsultarUsuariosPorId()
        {
            Console.Clear();
            Console.WriteLine("Consultar Usuarios por ID");
            Console.Write("Ingrese el ID del Usuario a consultar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Usuario objUsuarioConsultado = BaseDeDatos.getUsuarioxId(id);
            if (objUsuarioConsultado == null)
            {
                Console.WriteLine("Usuario no encontrado");
            }
            else
            {
                objUsuarioConsultado.ImprimirUsuario();
            }
            Console.ReadLine();
        }

        private static void IngresarUsuario()
        {
            string nombre;
            string apellido;
            string correo;
            string telefono;
            string direccion;
            string ciudad;
            string pais;
            string dni;
            DateTime fechaRegistro;
            string esPremium;
            int comprasRealizadas;
            double totalGastado;
            Console.Clear();
            Console.WriteLine("Ingresar Usuario");
            Console.WriteLine();
            Console.Write("Nombre: ");
            nombre = Console.ReadLine();
            Console.Write("Apellido: ");
            apellido = Console.ReadLine();
            Console.Write("Correo: ");
            correo = Console.ReadLine();
            Console.Write("Telefono: ");
            telefono = Console.ReadLine();
            Console.Write("Direccion: ");
            direccion = Console.ReadLine();
            Console.Write("Ciudad: ");
            ciudad = Console.ReadLine();
            Console.Write("Pais: ");
            pais = Console.ReadLine();
            Console.Write("DNI: ");
            dni = Console.ReadLine();
            Console.Write("Fecha de Registro (dd/mm/yyyy): ");
            fechaRegistro = DateTime.Parse(Console.ReadLine());
            Console.Write("Es Premium (Si/No): ");
            esPremium = Console.ReadLine();
            Console.Write("Compras Realizadas: ");
            comprasRealizadas = Convert.ToInt32(Console.ReadLine());
            Console.Write("Total Gastado: ");
            totalGastado = Convert.ToDouble(Console.ReadLine());
            Usuario objUsuario = new Usuario(nombre, apellido, correo, telefono, direccion, ciudad, pais, dni, fechaRegistro, esPremium, comprasRealizadas, totalGastado);
            Console.WriteLine("Usuario ingresado exitosamente");
            Console.ReadLine();
        }
        private static void EliminarReparacion()
            {
            Console.Clear();
            Console.WriteLine("Eliminar Reparacion");
            Console.Write("Ingrese el ID de la Reparacion a eliminar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Reparacion objReparacionConsultada = BaseDeDatos.getReparacionxId(id);
            if (objReparacionConsultada == null)
            {
                Console.WriteLine("Reparacion no encontrada");
            }
            else
            {
                objReparacionConsultada.ImprimirReparaccion();
                Console.WriteLine("¿Está seguro que desea eliminar esta Reparacion? (S/N): ");
                string confirmacion = Console.ReadLine();
                if (confirmacion == "S")
                {
                    BaseDeDatos.BaseDatosReparacion.Remove(objReparacionConsultada);
                    Console.WriteLine("Reparacion eliminada exitosamente");
                }  
            }
            Console.ReadLine();
        }

        private static void ModificarReparacion()
        {
            Console.Clear();
            Console.WriteLine("Modificar Reparacion");
            Console.Write("Ingrese el ID de la Reparacion a actualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Reparacion objReparacionConsultada = BaseDeDatos.getReparacionxId(id);
            if (objReparacionConsultada == null)
            {
                Console.WriteLine("Reparacion no encontrada");
            }
            else
            {
                objReparacionConsultada.ImprimirReparaccion();
                
                string problema;
                string tecnico;
                DateTime fechaIngreso;
                string reparado;
                double costoReparacion; 
                double tiempoHoras;
                double repuestosCosto;
                double precioCobrado;
                DateTime fechaEntrega;
                Console.WriteLine("Ingrese los nuevos datos de la Reparacion");
                Console.Write("Problema: ");
                problema = Console.ReadLine();
                objReparacionConsultada.setProblema(problema);
                Console.Write("Tecnico: ");
                tecnico = Console.ReadLine();
                objReparacionConsultada.setTecnico(tecnico);
                Console.Write("Fecha de Ingreso (dd/mm/yyyy): ");
                fechaIngreso = DateTime.Parse(Console.ReadLine());
                objReparacionConsultada.setFechaIngreso(fechaIngreso);
                Console.Write("Reparado (Si/No): ");
                reparado = Console.ReadLine();
                objReparacionConsultada.setReparado(reparado);
                Console.Write("Costo de Reparacion: ");
                costoReparacion = Convert.ToDouble(Console.ReadLine());
                objReparacionConsultada.setCostoReparacion(costoReparacion);
                Console.Write("Tiempo en Horas: ");
                tiempoHoras = Convert.ToDouble(Console.ReadLine());
                objReparacionConsultada.setTiempoHoras(tiempoHoras);
                Console.Write("Costo de Repuestos: ");
                repuestosCosto = Convert.ToDouble(Console.ReadLine());
                objReparacionConsultada.setRepuestosCosto(repuestosCosto);
                Console.Write("Precio Cobrado: ");
                precioCobrado = Convert.ToDouble(Console.ReadLine());
                objReparacionConsultada.setPrecioCobrado(precioCobrado);
                Console.Write("Fecha de Entrega (dd/mm/yyyy): ");
                fechaEntrega = DateTime.Parse(Console.ReadLine());
                objReparacionConsultada.setFechaEntrega(fechaEntrega);
                Console.WriteLine("Reparacion modificada exitosamente");
            }
            Console.ReadLine();
        }

        private static void ConsultarReparacion()
        {
            Console.Clear();
            Console.WriteLine("Lista de Reparaciones: ");
            BaseDeDatos.ImprimirTodosReparacion();
            Console.ReadLine();
        }

        private static void ConsultarReparacionesPorId()
        {
            Console.Clear();
            Console.WriteLine("Consultar Reparaciones por ID");
            Console.Write("Ingrese el ID de la Reparacion a consultar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Reparacion objReparacionConsultada = BaseDeDatos.getReparacionxId(id);
            if (objReparacionConsultada == null)
            {
                Console.WriteLine("Reparacion no encontrada");
            }
            else
            {
                objReparacionConsultada.ImprimirReparaccion();
            }
            Console.ReadLine();
        }

        private static void IngresarReparacion()
        {
            int idReparacion;
            //int idiPhone;
            string problema;
            string tecnico;
            DateTime fechaIngreso;
            string reparado;
            double costoReparacion;
            double tiempoHoras;
            double repuestosCosto;
            double precioCobrado;
            DateTime fechaEntrega;
            Console.Clear();
            Console.WriteLine("Ingresar Reparacion");
            Console.WriteLine();
            Console.Write("ID Reparación: ");
            idReparacion = int.Parse(Console.ReadLine());
            //Console.Write("ID iPhone: ");
            //idiPhone = int.Parse(Console.ReadLine());
            Console.Write("Problema: ");
            problema = Console.ReadLine();
            Console.Write("técnico: ");
            tecnico = Console.ReadLine();
            Console.Write("Fecha de Ingreso (dd/mm/yyyy): ");
            fechaIngreso = DateTime.Parse(Console.ReadLine());
            Console.Write("Reparado (Si/No): ");
            reparado = Console.ReadLine();
            Console.Write("Costo de Reparación: ");
            costoReparacion = Convert.ToDouble(Console.ReadLine());
            Console.Write("Tiempo de horas: ");
            tiempoHoras = Convert.ToDouble(Console.ReadLine());
            Console.Write("Costo del repuesto: ");
            repuestosCosto = Convert.ToDouble(Console.ReadLine());
            Console.Write("Precio Cobrado: ");
            precioCobrado = Convert.ToDouble(Console.ReadLine());
            Console.Write("Fecha de Entrega (dd/mm/yyyy): ");
            fechaEntrega = DateTime.Parse(Console.ReadLine());
            
            Reparacion objReparacion = new Reparacion(idReparacion, problema, tecnico, fechaIngreso, reparado, costoReparacion, tiempoHoras, repuestosCosto, precioCobrado, fechaEntrega);
            BaseDeDatos.BaseDatosReparacion.Add(objReparacion);
            Console.WriteLine("Reparacion ingresada exitosamente");
            Console.ReadLine();
        }

        private static void EliminarProveedor()
        {
            Console.Clear();
            Console.WriteLine("Eliminar Proveedor");
            Console.Write("Ingrese el ID del Proveedor a eliminar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Proveedor objProveedorConsultado = BaseDeDatos.getProveedorxId(id);
            if (objProveedorConsultado == null)
            {
                Console.WriteLine("Proveedor no encontrado");
            }
            else
            {
                objProveedorConsultado.ImprimirProveedor();
                Console.WriteLine("¿Está seguro que desea eliminar este Proveedor? (S/N): ");
                string confirmacion = Console.ReadLine();
                if (confirmacion == "S")
                {
                    BaseDeDatos.BaseDatosProveedor.Remove(objProveedorConsultado);
                    Console.WriteLine("Proveedor eliminado exitosamente");
                }
            }
            Console.ReadLine();
        }

        private static void ModificarProveedor()
        {
            Console.Clear();
            Console.WriteLine("Modificar Proveedor");
            Console.Write("Ingrese el ID del Proveedor a actualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Proveedor objProveedorConsultado = BaseDeDatos.getProveedorxId(id);
            if (objProveedorConsultado == null)
            {
                Console.WriteLine("Proveedor no encontrado");
            }
            else
            {
                objProveedorConsultado.ImprimirProveedor();
                string nombre;
                string empresa;
                string direccion;
                string telefono;
                string correo;
                string pais;
                DateTime fechaRegistro;
                string activo;
                double totalProveido;
                int pedidosEntregados;
                double costoTotal;
                Console.WriteLine("Ingrese los nuevos datos del Proveedor");
                Console.Write("Nombre: ");
                nombre = Console.ReadLine();
                objProveedorConsultado.setNombre(nombre);
                Console.Write("Empresa: ");
                empresa = Console.ReadLine();
                objProveedorConsultado.setEmpresa(empresa);
                Console.Write("Direccion: ");
                direccion = Console.ReadLine();
                objProveedorConsultado.setDireccion(direccion);
                Console.Write("Telefono: ");
                telefono = Console.ReadLine();
                objProveedorConsultado.setTelefono(telefono);
                Console.Write("Correo: ");
                correo = Console.ReadLine();
                objProveedorConsultado.setCorreo(correo);
                Console.Write("Pais: ");
                pais = Console.ReadLine();
                objProveedorConsultado.setPais(pais);
                Console.Write("Fecha de Registro (dd/mm/yyyy): ");
                fechaRegistro = DateTime.Parse(Console.ReadLine());
                objProveedorConsultado.setFechaRegistro(fechaRegistro);
                Console.Write("Activo (Si/No): ");
                activo = Console.ReadLine();
                objProveedorConsultado.setActivo(activo);
                Console.Write("Total Proveido: ");
                totalProveido = Convert.ToDouble(Console.ReadLine());
                objProveedorConsultado.setTotalProveido(totalProveido);
                Console.Write("Pedidos Entregados: ");
                pedidosEntregados = Convert.ToInt32(Console.ReadLine());
                objProveedorConsultado.setPedidosEntregados(pedidosEntregados);
                Console.Write("Costo Total: ");
                costoTotal = Convert.ToDouble(Console.ReadLine());
                objProveedorConsultado.setTotalProveido(costoTotal);
                Console.WriteLine("Proveedor modificado exitosamente");
            }
            Console.ReadLine();
        }

        private static void ConsultarProveedor()
        {
            Console.Clear();
            Console.WriteLine("Lista de Proveedores: ");
            BaseDeDatos.ImprimirTodosProveedor();
            Console.ReadLine();
        }

        private static void ConsultarProveedoresPorId()
        {
            Console.Clear();
            Console.WriteLine("Consultar Proveedores por ID");
            Console.Write("Ingrese el ID del Proveedor a consultar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Proveedor objProveedorConsultado = BaseDeDatos.getProveedorxId(id);
            if (objProveedorConsultado == null)
            {
                Console.WriteLine("Proveedor no encontrado");
            }
            else
            {
                objProveedorConsultado.ImprimirProveedor();
            }
            Console.ReadLine();
        }

        private static void IngresarProveedor()
        {
            int idProveedor;
            string nombre;
            string empresa;
            string direccion;
            string telefono;
            string correo;
            string pais;
            DateTime fechaRegistro;
            string activo;
            double totalProveido;
            int pedidosEntregados;
            double costoTotal;
            Console.Clear();
            Console.WriteLine("Ingresar Proveedor");
            Console.WriteLine();
            Console.WriteLine("ID Del Proveedor: ");
            idProveedor = int.Parse(Console.ReadLine());
            Console.Write("Nombre: ");
            nombre = Console.ReadLine();
            Console.Write("Empresa: ");
            empresa = Console.ReadLine();
            Console.Write("Direccion: ");
            direccion = Console.ReadLine();
            Console.Write("Telefono: ");
            telefono = Console.ReadLine();
            Console.Write("Correo: ");
            correo = Console.ReadLine();
            Console.Write("Pais: ");
            pais = Console.ReadLine();
            Console.Write("Fecha de Registro (dd/mm/yyyy): ");
            fechaRegistro = DateTime.Parse(Console.ReadLine());
            Console.Write("Activo (Si/No): ");
            activo = Console.ReadLine();
            Console.Write("Total Proveido: ");
            totalProveido = Convert.ToDouble(Console.ReadLine());
            Console.Write("Pedidos Entregados: ");
            pedidosEntregados = Convert.ToInt32(Console.ReadLine());
            Console.Write("Costo Total: ");
            costoTotal = Convert.ToDouble(Console.ReadLine());
            Proveedor objProveedor = new Proveedor(idProveedor, nombre, empresa, direccion, telefono, correo, pais, fechaRegistro, activo, totalProveido, pedidosEntregados, costoTotal);
            Console.WriteLine("Proveedor ingresado exitosamente");
            Console.ReadLine();
        }

        private static void EliminarIphone()
        {
            Console.Clear();
            Console.WriteLine("Eliminar iPhone");
            Console.Write("Ingrese el ID del iPhone a eliminar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            iPhone objIphoneConsultado = BaseDeDatos.getiPhonexId(id);
            if (objIphoneConsultado == null)
            {
                Console.WriteLine("iPhone no encontrado");
            }
            else
            {
                objIphoneConsultado.ImprimiriPhone();
                Console.WriteLine("¿Está seguro que desea eliminar este iPhone? (S/N): ");
                string confirmacion = Console.ReadLine();
                if (confirmacion == "S")
                {
                    BaseDeDatos.BaseDatosiPhone.Remove(objIphoneConsultado);
                    Console.WriteLine("iPhone eliminado exitosamente");
                }
            }
            Console.ReadLine();
        }

        private static void ModificarIphone()
        {
            Console.Clear();
            Console.WriteLine("Modificar iPhone");
            Console.Write("Ingrese el ID del iPhone a actualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            iPhone objIphoneConsultado = BaseDeDatos.getiPhonexId(id);
            if (objIphoneConsultado == null)
            {
                Console.WriteLine("iPhone no encontrado");
            }
            else
            {
                objIphoneConsultado.ImprimiriPhone();
                string modelo;
                string color;
                string numeroSerie;
                string procesador;
                int memoriaRAM;
                int almacenamiento;
                double precioBase;
                double impuestos;
                DateTime fechaLanzamiento;
                string disponible;
                double costoProduccion;
                double margenGanancia;
                Console.WriteLine("Ingrese los nuevos datos del iPhone");
                Console.Write("Modelo: ");
                modelo = Console.ReadLine();
                objIphoneConsultado.setModelo(modelo);
                Console.Write("Color: ");
                color = Console.ReadLine();
                objIphoneConsultado.setColor(color);
                Console.Write("Numero de Serie: ");
                numeroSerie = Console.ReadLine();
                objIphoneConsultado.setNumeroSerie(numeroSerie);
                Console.Write("Procesador: ");
                procesador = Console.ReadLine();
                objIphoneConsultado.setProcesador(procesador);
                Console.Write("Memoria RAM (GB): ");
                memoriaRAM = Convert.ToInt32(Console.ReadLine());
                objIphoneConsultado.setMemoriaRAM(memoriaRAM);
                Console.Write("Almacenamiento (GB): ");
                almacenamiento = Convert.ToInt32(Console.ReadLine());
                objIphoneConsultado.setAlmacenamiento(almacenamiento);
                Console.Write("Precio Base: ");
                precioBase = Convert.ToDouble(Console.ReadLine());
                objIphoneConsultado.setPrecioBase(precioBase);
                Console.Write("Impuestos: ");
                impuestos = Convert.ToDouble(Console.ReadLine());
                objIphoneConsultado.setImpuestos(impuestos);
                Console.Write("Fecha de Lanzamiento (dd/mm/yyyy): ");
                fechaLanzamiento = DateTime.Parse(Console.ReadLine());
                objIphoneConsultado.setFechaLanzamiento(fechaLanzamiento);
                Console.Write("Disponible (Si/No): ");
                disponible = Console.ReadLine();
                objIphoneConsultado.setDisponible(disponible);
                Console.Write("Costo de Produccion: ");
                costoProduccion = Convert.ToDouble(Console.ReadLine());
                objIphoneConsultado.setCostoProduccion(costoProduccion);
                Console.Write("Margen de Ganancia: ");
                margenGanancia = Convert.ToDouble(Console.ReadLine());
                objIphoneConsultado.setMargenGanancia(margenGanancia);
                Console.WriteLine("iPhone modificado exitosamente");
            }
            Console.ReadLine();
        }

        private static void ConsultarIphone()
        {
            Console.Clear();
            Console.WriteLine("Lista de iPhones: ");
            BaseDeDatos.ImprimirTodosiPhone();
            Console.ReadLine();
        }
        private static void ConsultariPhonesPorId()
        {
            Console.Clear();
            Console.WriteLine("Consultar iPhones por ID");
            Console.Write("Ingrese el ID del iPhone a consultar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            iPhone objIphoneConsultado = BaseDeDatos.getiPhonexId(id);
            if (objIphoneConsultado == null)
            {
                Console.WriteLine("iPhone no encontrado");
            }
            else
            {
                objIphoneConsultado.ImprimiriPhone();
            }
            Console.ReadLine();
        }
        private static void IngresarIphone()
            
        {
            int idiPhone;
            string modelo;
            string color;
            string numeroserie;
            string procesador;
            int memoriaRAM; // en GB
            int almacenamiento; // en GB
            double precioBase;
            double impuestos;
            DateTime fechaLanzamiento;
            string disponible;
            double costoProduccion;
            double margenGanancia;
            Console.Clear();
            Console.WriteLine("Ingresar iPhone");
            Console.Write("ID del Iphone: ");
            idiPhone = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Modelo: ");
            modelo = Console.ReadLine();
            Console.Write("Color: ");
            color = Console.ReadLine();
            Console.Write("Numero de Serie: ");
            numeroserie = Console.ReadLine();
            Console.Write("Procesador: ");
            procesador = Console.ReadLine();
            Console.Write("Memoria RAM (GB): ");
            memoriaRAM = Convert.ToInt32(Console.ReadLine());
            Console.Write("Almacenamiento (GB): ");
            almacenamiento = Convert.ToInt32(Console.ReadLine());
            Console.Write("Precio Base: ");
            precioBase = Convert.ToDouble(Console.ReadLine());
            Console.Write("Impuestos: ");
            impuestos = Convert.ToDouble(Console.ReadLine());
            Console.Write("Fecha de Lanzamiento (dd/mm/yyyy): ");
            fechaLanzamiento = DateTime.Parse(Console.ReadLine());
            Console.Write("Disponible (Si/No): ");
            disponible = Console.ReadLine(); 
            Console.Write("Costo de Produccion: ");
            costoProduccion = Convert.ToDouble(Console.ReadLine());
            Console.Write("Margen de Ganancia: ");
            margenGanancia = Convert.ToDouble(Console.ReadLine());
            iPhone objIphone = new iPhone(idiPhone, modelo, color, numeroserie, procesador, memoriaRAM, almacenamiento, precioBase, impuestos, fechaLanzamiento, disponible, costoProduccion, margenGanancia);
            Console.WriteLine("iPhone ingresado exitosamente");
            Console.ReadLine();
        }

        private static void EliminarAplicacionInstalada()
        {
            Console.Clear();
            Console.WriteLine("Eliminar Aplicacion Instalada");
            Console.Write("Ingrese el ID de la Aplicacion a eliminar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            AplicacionInstalada objAplicacionConsultada = BaseDeDatos.getAplicacionInstaladaxId(id);
            if (objAplicacionConsultada == null )
            {
                Console.WriteLine("Aplicacion no encontrada");
            }
            else
            {
                objAplicacionConsultada.ImprimirAplicacionInstalada();
                Console.WriteLine("¿Está seguro que desea eliminar esta Aplicacion? (S/N): ");
                string confirmacion = Console.ReadLine();
                if (confirmacion == "S")
                {
                    BaseDeDatos.BaseDatosAplicacionInstalada.Remove(objAplicacionConsultada);
                    Console.WriteLine("Aplicacion eliminada exitosamente");
                }
            }
            Console.ReadLine();
        }

        private static void ModificarAplicacionInstalada()
        {
            Console.Clear();
            Console.WriteLine("Modificar Aplicacion Instalada");
            Console.Write("Ingrese el ID de la Aplicacion a actualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            AplicacionInstalada objAplicacionConsultada = BaseDeDatos.getAplicacionInstaladaxId(id);
            if (objAplicacionConsultada == null)
            {
                Console.WriteLine("Aplicacion no encontrada");
            }
            else
            {
                objAplicacionConsultada.ImprimirAplicacionInstalada();
                string nombreApp;
                string version;
                string desarrollador;
                double tamanoMB;
                DateTime fechaInstalacion;
                string esGratuita;
                double precio;
                double tiempoUsoHoras;
                string categoria;
                double calificacion;
                int vecesUsada;
                string idioma;
                Console.WriteLine("Ingrese los nuevos datos de la Aplicacion");
                Console.Write("Nombre de la Aplicación: ");
                nombreApp = Console.ReadLine();
                objAplicacionConsultada.setNombreApp(nombreApp);
                Console.Write("Versión: ");
                version = Console.ReadLine();
                objAplicacionConsultada.setVersion(version);
                Console.Write("Desarrollador: ");
                desarrollador = Console.ReadLine();
                objAplicacionConsultada.setDesarrollador(desarrollador);
                Console.Write("Tamaño (MB): ");
                tamanoMB = Convert.ToDouble(Console.ReadLine());
                objAplicacionConsultada.setTamanoMB(tamanoMB);
                Console.Write("Fecha de Instalación (dd/mm/yyyy): ");
                fechaInstalacion = DateTime.Parse(Console.ReadLine());
                objAplicacionConsultada.setFechaInstalacion(fechaInstalacion);
                Console.Write("Es Gratuita (Si/No): ");
                esGratuita = Console.ReadLine();
                objAplicacionConsultada.setEsGratuita(esGratuita);
                Console.Write("Precio: ");
                precio = Convert.ToDouble(Console.ReadLine());
                objAplicacionConsultada.setPrecio(precio);
                Console.Write("Tiempo de Uso (Horas): ");
                tiempoUsoHoras = Convert.ToDouble(Console.ReadLine());
                objAplicacionConsultada.setTiempoUsoHoras(tiempoUsoHoras);
                Console.Write("Categoria: ");
                categoria = Console.ReadLine();
                objAplicacionConsultada.setCategoria(categoria);
                Console.Write("Calificacion: ");
                calificacion = Convert.ToDouble(Console.ReadLine());
                objAplicacionConsultada.setCalificacion(calificacion);
                Console.Write("Veces Usada: ");
                vecesUsada = Convert.ToInt32(Console.ReadLine());
                objAplicacionConsultada.setVecesUsada(vecesUsada);
                Console.Write("Idioma: ");
                idioma = Console.ReadLine();
                objAplicacionConsultada.setIdioma(idioma);
                Console.WriteLine("Aplicacion modificada exitosamente");
            }
            Console.ReadLine();
        }
        private static void ConsultarAplicacionInstalada()
        {
            Console.Clear();
            Console.WriteLine("Lista de Aplicaciones Instaladas: ");
            BaseDeDatos.ImprimirTodasAplicacionInstalada();
            Console.ReadLine();
        }
        private static void ConsultarAplicacionesInstaladasPorId()
        {
            Console.Clear();
            Console.WriteLine("Consultar Aplicaciones Instaladas por ID");
            Console.Write("Ingrese el ID de la Aplicacion a consultar: ");
            int id = Convert.ToInt32(Console.ReadLine());
            AplicacionInstalada objAplicacionConsultada = BaseDeDatos.getAplicacionInstaladaxId(id);
            if (objAplicacionConsultada == null)
            {
                Console.WriteLine("Aplicacion no encontrada");
            }
            else
            {
                objAplicacionConsultada.ImprimirAplicacionInstalada();
            }
            Console.ReadLine();
        }
        private static void IngresarAplicacionInstalada()
        {
            int id;
            string nombreApp;
            string version;
            string desarrollador;
            double tamanoMB;
            DateTime fechaInstalacion;
            string esGratuita;
            double precio;
            double tiempoUsoHoras;
            string categoria;
            double calificacion;
            int vecesUsada;
            string idioma;
            Console.Clear();
            Console.WriteLine("Ingresar Aplicacion Instalada");
            Console.WriteLine();
            Console.WriteLine("Id de la Aplicación: ");
            id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nombre de la Aplicación: ");
            nombreApp = Console.ReadLine();
            Console.Write("Versión: ");
            version = Console.ReadLine();
            Console.Write("Desarrollador: ");
            desarrollador = Console.ReadLine();
            Console.Write("Tamaño (MB): ");
            tamanoMB = Convert.ToDouble(Console.ReadLine());
            Console.Write("Fecha de Instalación (dd/mm/yyyy): ");
            fechaInstalacion = DateTime.Parse(Console.ReadLine());
            Console.Write("Es Gratuita (Si/No): ");
            esGratuita = Console.ReadLine();
            Console.Write("Precio: ");
            precio = Convert.ToDouble(Console.ReadLine());
            Console.Write("Tiempo de Uso (Horas): ");
            tiempoUsoHoras = Convert.ToDouble(Console.ReadLine());
            Console.Write("Categoria: ");
            categoria = Console.ReadLine();
            Console.Write("Calificacion: ");
            calificacion = Convert.ToDouble(Console.ReadLine());
            Console.Write("Veces Usada: ");
            vecesUsada = Convert.ToInt32(Console.ReadLine());
            Console.Write("Idioma: ");
            idioma = Console.ReadLine();
            
            AplicacionInstalada objAplicacionInstalada = new AplicacionInstalada(id, nombreApp, version, desarrollador, tamanoMB, fechaInstalacion, esGratuita, precio, tiempoUsoHoras, categoria, calificacion, vecesUsada, idioma);
            Console.WriteLine("Aplicacion Instalada ingresada exitosamente");
            Console.ReadLine();
        }
    }
}

