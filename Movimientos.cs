using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CajeroAutomatico
{
   
    public class Movimiento
    {
    public string Tipo { get; set; } // Depósito, Retiro, CambioClave
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }

    public Movimiento(string tipo, decimal monto) // Constructor sencillo
        {
       Tipo = tipo;
       Monto = monto;
       Fecha = DateTime.Now;
      }

     public override string ToString()

      {

   return $"{Fecha:G} - {Tipo} - {Monto:C}";

      }

    }
}
