using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace CajeroAutomatico
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ruta al archivo plano 
            string ruta = @"C:\Users\lenovo\Desktop\ArchivosPlanos\Cuentas.txt";

            // Lista de cuentas cargadas desde archivo
            var cuentas = new List<Cuenta>();

            try
            {
                foreach (var linea in File.ReadAllLines(ruta))
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue; // saltar líneas vacías

                    var datos = linea.Split(';'); 
                    if (datos.Length < 3) continue;

                    string usuario = datos[0].Trim();
                    string clave = datos[1].Trim();

                    decimal saldo;
                    if (!decimal.TryParse(datos[2].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out saldo))
                    {
                        Console.WriteLine($"Error: el saldo '{datos[2]}' no es válido para el usuario {usuario}. Se pondrá 0.");
                        saldo = 0;
                    }

                    cuentas.Add(new Cuenta(usuario, clave, saldo));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer el archivo: {ex.Message}");
                return;
            }

            Console.WriteLine("=== Cajero Automático ===");

            Console.Write("Usuario: ");
            string usuarioLogin = Console.ReadLine().Trim();

            Console.Write("Clave: ");
            string claveLogin = Console.ReadLine().Trim();

            var cuenta = cuentas.Find(c => c.Usuario.Equals(usuarioLogin, StringComparison.OrdinalIgnoreCase));

            if (cuenta == null || !cuenta.Login(usuarioLogin, claveLogin))
            {
                Console.WriteLine("Usuario o clave incorrectos. Fin.");
                Console.WriteLine("Presione ENTER para salir...");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"\nBienvenido {cuenta.Usuario}. Saldo: {cuenta.ConsultarSaldo():C}\n");

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("1) Depositar");
                Console.WriteLine("2) Retirar");
                Console.WriteLine("3) Consultar Saldo");
                Console.WriteLine("4) Últimos 5 Movimientos");
                Console.WriteLine("5) Cambiar Clave");
                Console.WriteLine("0) Salir");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine().Trim();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Monto a depositar: ");
                        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out var dep) && dep > 0)
                        {
                            cuenta.Depositar(dep);
                            Console.WriteLine($"Depósito OK. Nuevo saldo: {cuenta.ConsultarSaldo():C}\n");
                        }
                        else Console.WriteLine("Monto inválido.\n");
                        break;

                    case "2":
                        Console.Write("Monto a retirar: ");
                        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out var ret) && ret > 0)
                        {
                            if (cuenta.Retirar(ret))
                                Console.WriteLine($"Retiro OK. Nuevo saldo: {cuenta.ConsultarSaldo():C}\n");
                            else
                                Console.WriteLine("Fondos insuficientes.\n");
                        }
                        else Console.WriteLine("Monto inválido.\n");
                        break;

                    case "3":
                        Console.WriteLine($"Saldo actual: {cuenta.ConsultarSaldo():C}\n");
                        break;

                    case "4":
                        var movs = cuenta.ConsultarUltimosMovimientos();
                        if (movs.Count == 0) Console.WriteLine("No hay movimientos.\n");
                        else
                        {
                            Console.WriteLine("\nÚltimos movimientos (más reciente primero):");
                            foreach (var m in movs) Console.WriteLine(m);
                            Console.WriteLine();
                        }
                        break;

                    case "5":
                        Console.Write("Clave actual: ");
                        var clavActual = Console.ReadLine();
                        if (!cuenta.Login(cuenta.Usuario, clavActual))
                        {
                            Console.WriteLine("Clave incorrecta.\n");
                            break;
                        }

                        Console.Write("Nueva clave: ");
                        var nueva = Console.ReadLine();
                        try
                        {
                            cuenta.CambiarClave(nueva);
                            Console.WriteLine("Clave cambiada correctamente.\n");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}\n");
                        }
                        break;

                    case "0":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida.\n");
                        break;
                }
            }

            Console.WriteLine("Gracias por usar el cajero. ENTER para salir.");
            Console.ReadLine();
        }
    }
}


