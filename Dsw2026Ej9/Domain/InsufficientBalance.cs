using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej9.Domain
{
    internal class InsufficientBalance : Exception
    {
        public InsufficientBalance() : base ("El saldo de la cuenta es insuficiente para realizar la operación. Fue suspendida.") { }
    }
}
