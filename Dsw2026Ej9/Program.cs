using Dsw2026Ej9.Domain;
using System.Security.Cryptography.X509Certificates;

namespace Dsw2026Ej9
{
    internal class Program
    {
    public record CuentaInfo(string Numero, string Tipo, decimal Saldo);
    static void Main(string[] args)
        {   
            bool runnig = true;
            while (runnig)
            {
                Console.WriteLine("Bienvenido a Banco Práctica. Por favor selecciones una opción:");
                Console.WriteLine("\n\n1. Crear cuenta");
                Console.WriteLine("\n2. Depositar dinero");
                Console.WriteLine("\n3. Retirar dinero");
                Console.WriteLine("\n4. Aplicar intereses");
                Console.WriteLine("\n5. Consultar Saldo");
                var option = Console.ReadLine();

                switch(option)
                    {
                        case "1":
                            Console.Clear();
                            Console.WriteLine("Crear cuenta");
                            Console.WriteLine("Que tipo de cuenta quieres crear? (1. Cuenta de Ahorros, 2. Cuenta Corriente)");
                            var accountType = Console.ReadLine();
                            if (accountType == "1")
                            {   
                                SavingsAccount.Create("1234", 100000, new string[] { "Tobias Juarez" }, 0.1m);
                            }
                            else
                            {
                                CheckingAccount.Create("5678", 20000, new string[] { "Anna Colman" }, 0.05m, 5000);
                            }                           
                        break;

                        case "2":
                            Console.Clear();
                            Console.WriteLine("Depositar dinero");
                            break;
                        case "3":
                            Console.Clear();
                            Console.WriteLine("Retirar dinero");
                            break;
                        case "4":
                            Console.Clear();
                            Console.WriteLine("Aplicar intereses");
                            break;
                        case "5":
                            Console.Clear();
                            Console.WriteLine("Consultar Saldo");
                            break;
                        default:
                            Console.Clear();
                            Console.WriteLine("Opción no válida. Por favor seleccione una opción del 1 al 5.");
                            break;
                }
            }
            

            var account1 = SavingsAccount.Create("1234", 100000, new string[] { "Tobias Juarez" }, 0.1m);

            var account2 = CheckingAccount.Create("5678", 20000, new string[] { "Anna Colman" }, 0.05m, 5000);

            var account3 = SavingsAccount.Create("9012", 50000, new string[] { "Tobias Juarez", "Anna Colman" }, 0.15m);

            var account4 = CheckingAccount.Create("3456", 15000, new string[] { "Tobias Juarez", "Anna Colman" }, 0.1m, 10000);



            var cuentas = new List<BankAccountBase> { account1, account2, account3, account4 };

            foreach (var cuenta in cuentas)
            {
                var info = new CuentaInfo(cuenta.Number, cuenta.GetType().Name, cuenta.Balance);
                Console.WriteLine(info);
            }

        }
    }
}
