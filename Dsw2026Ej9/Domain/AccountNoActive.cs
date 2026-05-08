using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej9.Domain
{
    internal class AccountNoActive : Exception
    {
        public AccountNoActive(Status status) : base($"No se puede operar con la cuenta. Estado actual: {status}") { }
    }
}
