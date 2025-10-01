using System;
using System.Collections.Generic;
using System.IO;

namespace CajeroAutomatico
{
    public class Cuenta
    {
        public string Usuario { get; private set; }
        private string _clave;
        public decimal Saldo { get; private set; }
        public List<Movimiento> Movimientos { get; private set; }

        // se cambia la ruta si es necesario

        private static string rutaMovimientos = @"C:\Users\lenovo\Desktop\ArchivosPlanos\Movimientos.txt";
        

        // Constructor
        public Cuenta(string usuario, string clave, decimal saldoInicial)
        {
            Usuario = usuario;
            _clave = clave;
            Saldo = saldoInicial;
            Movimientos = new List<Movimiento>();
        }

        public bool Login(string usuario, string clave)
        {
            return Usuario.Equals(usuario, StringComparison.OrdinalIgnoreCase) && VerificarClave(clave);
        }

        public bool VerificarClave(string intento)
        {
            return _clave == intento;
        }

        public void Depositar(decimal monto)
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser mayor que 0.");
            Saldo += monto;

            var mov = new Movimiento("Depósito", monto);
            Movimientos.Add(mov);

            GuardarMovimiento(mov);
        }

        public bool Retirar(decimal monto)
        {
            if (monto <= 0) return false;
            if (monto > Saldo) return false;
            Saldo -= monto;

            var mov = new Movimiento("Retiro", monto);
            Movimientos.Add(mov);

            GuardarMovimiento(mov);
            return true;
        }

        public decimal ConsultarSaldo()
        {
            return Saldo;
        }

        public List<Movimiento> ConsultarUltimosMovimientos()
        {
            int total = Movimientos.Count;
            int cantidad = Math.Min(5, total);
            var resultado = new List<Movimiento>();
            if (cantidad == 0) return resultado;
            for (int i = total - 1; i >= total - cantidad; i--)
                resultado.Add(Movimientos[i]);
            return resultado;
        }

        public void CambiarClave(string nuevaClave)
        {
            if (string.IsNullOrWhiteSpace(nuevaClave)) throw new ArgumentException("Clave inválida.");
            _clave = nuevaClave;

            var mov = new Movimiento("CambioClave", 0m);
            Movimientos.Add(mov);

            GuardarMovimiento(mov);
        }

        //Guardar el movimiento en archivo plano
        private void GuardarMovimiento(Movimiento mov)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(rutaMovimientos, true))
                {
                    sw.WriteLine($"{Usuario};{mov.Tipo};{mov.Monto};{mov.Fecha}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar movimiento: {ex.Message}");
            }
        }
    }
}


