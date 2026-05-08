using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej9.Domain
{
    public class InvalidAmount : Exception
    {
        public InvalidAmount() : base("El monto ingresado no es válido para la operación solicitada") { }
    }
}
