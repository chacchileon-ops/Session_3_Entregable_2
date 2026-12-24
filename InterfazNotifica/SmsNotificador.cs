using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfazNotifica
{
    public class SmsNotificador : INotificador
    {
        public void Enviar(string mensaje) => Console.WriteLine($"[SMS] {mensaje}");

    }
}
