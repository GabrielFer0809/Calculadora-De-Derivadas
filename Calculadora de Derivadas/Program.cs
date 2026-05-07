using System;

namespace CalculadoraDerivadas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ── CARÁTULA ──────────────────────────────────────────
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║  ██████╗ ███████╗██████╗ ██╗██╗   ██╗  █████╗ ║");
            Console.WriteLine("║  ██╔══██╗██╔════╝██╔══██╗██║██║   ██║██╔══██╗ ║");
            Console.WriteLine("║  ██║  ██║█████╗  ██████╔╝██║██║   ██║███████║ ║");
            Console.WriteLine("║  ██║  ██║██╔══╝  ██╔══██╗██║╚██╗ ██╔╝██╔══██║ ║");
            Console.WriteLine("║  ██████╔╝███████╗██║  ██║██║ ╚████╔╝ ██║  ██║ ║");
            Console.WriteLine("║  ╚═════╝ ╚══════╝╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═╝  ╚═╝ ║");
            Console.WriteLine("╠══════════════════════════════════════════════╣");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("║      CALCULADORA DE DERIVADAS — C#           ║");
            Console.WriteLine("║      Materia : Cálculo II                    ║");
            Console.WriteLine("║      Alumno  : [Tu Nombre]                   ║");
            Console.WriteLine("║      Docente : [Nombre Docente]              ║");
            Console.WriteLine("║      Fecha   : " + DateTime.Now.ToString("dd/MM/yyyy") + "                    ║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╚══════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\nPresione ENTER para continuar...");
            Console.ReadLine();

            // ── MENÚ PRINCIPAL ────────────────────────────────────
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║     CALCULADORA DE DERIVADAS         ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.ResetColor();
                Console.WriteLine("║  1. Regla de la Potencia             ║");
                Console.WriteLine("║  2. Regla del Producto               ║");
                Console.WriteLine("║  3. Regla del Cociente               ║");
                Console.WriteLine("║  4. Regla de la Cadena               ║");
                Console.WriteLine("║  0. Salir                            ║");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.ResetColor();
                Console.Write("\nElige una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": ReglaPotencia(); break;
                    case "2": ReglaProducto(); break;
                    case "3": ReglaCociente(); break;
                    case "4": ReglaCadena(); break;
                    case "0": salir = true; break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opción no válida.");
                        Console.ResetColor();
                        Console.ReadLine();
                        break;
                }
            }

            Console.WriteLine("\n¡Hasta luego!");
            Console.ReadLine();
        }

        // ══════════════════════════════════════════════════════════
        // REGLA DE LA POTENCIA
        // f(x) = a * x^n   →   f'(x) = a*n * x^(n-1)
        // ══════════════════════════════════════════════════════════
        static void ReglaPotencia()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("══ REGLA DE LA POTENCIA ══════════════════════");
            Console.WriteLine("   f(x) = a * x^n   →   f'(x) = a*n * x^(n-1)");
            Console.WriteLine("═════════════════════════════════════════════");
            Console.ResetColor();

            Console.Write("\nCoeficiente (a): ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Exponente   (n): ");
            double n = double.Parse(Console.ReadLine());

            double nuevoCoef = a * n;
            double nuevoExp = n - 1;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n─────────────────────────────────────────────");
            Console.Write("  f (x) = ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(Termino(a, n));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("  f'(x) = ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(Termino(nuevoCoef, nuevoExp));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("─────────────────────────────────────────────");
            Console.ResetColor();

            Volver();
        }

        // ══════════════════════════════════════════════════════════
        // REGLA DEL PRODUCTO
        // f(x) = u * v   →   f'(x) = u'v + uv'
        // u = a*x^n  ,  v = b*x^m
        // ══════════════════════════════════════════════════════════
        static void ReglaProducto()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("══ REGLA DEL PRODUCTO ════════════════════════");
            Console.WriteLine("   f(x) = u(x) * v(x)");
            Console.WriteLine("   f'(x) = u'(x)*v(x) + u(x)*v'(x)");
            Console.WriteLine("   Forma: u = a*x^n   y   v = b*x^m");
            Console.WriteLine("═════════════════════════════════════════════");
            Console.ResetColor();

            Console.WriteLine("\n-- u(x) = a*x^n --");
            Console.Write("Coeficiente a: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Exponente   n: "); double n = double.Parse(Console.ReadLine());

            Console.WriteLine("\n-- v(x) = b*x^m --");
            Console.Write("Coeficiente b: "); double b = double.Parse(Console.ReadLine());
            Console.Write("Exponente   m: "); double m = double.Parse(Console.ReadLine());

            // u' y v'
            double uPC = a * n; double uPE = n - 1;
            double vPC = b * m; double vPE = m - 1;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n─────────────────────────────────────────────");
            Console.Write("  f (x) = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"({Termino(a, n)}) * ({Termino(b, m)})");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("  u'(x) = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(Termino(uPC, uPE));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("  v'(x) = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(Termino(vPC, vPE));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\n  f'(x) = "); Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"({Termino(uPC, uPE)})*({Termino(b, m)}) + ({Termino(a, n)})*({Termino(vPC, vPE)})");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("─────────────────────────────────────────────");
            Console.ResetColor();

            Volver();
        }

        // ══════════════════════════════════════════════════════════
        // REGLA DEL COCIENTE
        // f(x) = u/v   →   f'(x) = (u'v - uv') / v^2
        // ══════════════════════════════════════════════════════════
        static void ReglaCociente()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("══ REGLA DEL COCIENTE ════════════════════════");
            Console.WriteLine("   f(x) = u(x) / v(x)");
            Console.WriteLine("   f'(x) = ( u'v - uv' ) / v^2");
            Console.WriteLine("   Forma: u = a*x^n   y   v = b*x^m");
            Console.WriteLine("═════════════════════════════════════════════");
            Console.ResetColor();

            Console.WriteLine("\n-- u(x) = a*x^n --");
            Console.Write("Coeficiente a: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Exponente   n: "); double n = double.Parse(Console.ReadLine());

            Console.WriteLine("\n-- v(x) = b*x^m --");
            Console.Write("Coeficiente b: "); double b = double.Parse(Console.ReadLine());
            Console.Write("Exponente   m: "); double m = double.Parse(Console.ReadLine());

            double uPC = a * n; double uPE = n - 1;
            double vPC = b * m; double vPE = m - 1;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n─────────────────────────────────────────────");
            Console.Write("  f (x) = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"({Termino(a, n)}) / ({Termino(b, m)})");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("  u'(x) = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(Termino(uPC, uPE));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("  v'(x) = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(Termino(vPC, vPE));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\n  Numerador  = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"({Termino(uPC, uPE)})*({Termino(b, m)}) - ({Termino(a, n)})*({Termino(vPC, vPE)})");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("  Denominador = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"({Termino(b, m)})^2");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\n  f'(x) = "); Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[ ({Termino(uPC, uPE)})*({Termino(b, m)}) - ({Termino(a, n)})*({Termino(vPC, vPE)}) ]  /  ({Termino(b, m)})^2");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("─────────────────────────────────────────────");
            Console.ResetColor();

            Volver();
        }

        // ══════════════════════════════════════════════════════════
        // REGLA DE LA CADENA
        // f(g(x))' = f'(g(x)) * g'(x)
        // g(x) = a*x^n  (el usuario elige la función exterior)
        // ══════════════════════════════════════════════════════════
        static void ReglaCadena()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("══ REGLA DE LA CADENA ════════════════════════");
            Console.WriteLine("   f(g(x))' = f'(g(x)) * g'(x)");
            Console.WriteLine("═════════════════════════════════════════════");
            Console.ResetColor();

            Console.WriteLine("\nElige la función exterior f:");
            Console.WriteLine("  1. sin(u)  →  cos(u)");
            Console.WriteLine("  2. cos(u)  →  -sin(u)");
            Console.WriteLine("  3. tan(u)  →  1/cos²(u)");
            Console.WriteLine("  4. e^u     →  e^u");
            Console.WriteLine("  5. ln(u)   →  1/u");
            Console.Write("\nOpción: ");
            string tipo = Console.ReadLine();

            Console.WriteLine("\n-- Función interior g(x) = a*x^n --");
            Console.Write("Coeficiente a: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Exponente   n: "); double n = double.Parse(Console.ReadLine());

            string g = Termino(a, n);
            string gP = Termino(a * n, n - 1);

            string fDeG = "";
            string fPrimeDeG = "";

            switch (tipo)
            {
                case "1": fDeG = $"sin({g})"; fPrimeDeG = $"cos({g})"; break;
                case "2": fDeG = $"cos({g})"; fPrimeDeG = $"-sin({g})"; break;
                case "3": fDeG = $"tan({g})"; fPrimeDeG = $"1/cos²({g})"; break;
                case "4": fDeG = $"e^({g})"; fPrimeDeG = $"e^({g})"; break;
                case "5": fDeG = $"ln({g})"; fPrimeDeG = $"1/({g})"; break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opción no válida.");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n─────────────────────────────────────────────");
            Console.Write("  f (x) = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(fDeG);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("  g'(x) = "); Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(gP);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\n  f'(x) = "); Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{fPrimeDeG} * {gP}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("─────────────────────────────────────────────");
            Console.ResetColor();

            Volver();
        }

        // ── Formatea un término  coef * x^exp  de forma limpia ────
        static string Termino(double coef, double exp)
        {
            if (exp == 0) return $"{coef}";
            if (exp == 1) return coef == 1 ? "x" : $"{coef}x";
            return coef == 1 ? $"x^{exp}" : $"{coef}x^{exp}";
        }

        // ── Pausa y vuelve al menú ────────────────────────────────
        static void Volver()
        {
            Console.WriteLine("\nPresione ENTER para volver al menú...");
            Console.ReadLine();
        }
    }
}