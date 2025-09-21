int totalJugador = 20;
int totalDealer = 15;
string message = "";
string switchControl = "menu";

// Black jack
while (true)
{
    switch (switchControl)
    {
        case "menu":
            Console.WriteLine("Bienvenido al c a s i n o");
            Console.WriteLine("Escriba '21' para jugar 21");
            Console.WriteLine("Escriba 'salir' para cerrar");
            switchControl = Console.ReadLine() ?? ""; // ✅ evitar null
            break;

        case "21":
            if (totalJugador > totalDealer)
            {
                message = "Venciste al dealer, felicidades";
            }
            else if (totalJugador <= totalDealer)
            {
                message = "Perdiste vs el dealer, lo lamento";
            }
            else
            {
                message = "Condición no válida";
            }
            Console.WriteLine(message);
            switchControl = "menu"; // volver al menú
            break;

        case "salir":
            Console.WriteLine("¡Gracias por jugar en el casino!");
            return; // ✅ salir del programa

        default:
            Console.WriteLine("Valor ingresado en c a s i n o no se reconoce");
            switchControl = "menu"; // volver al menú
            break;
    }
}
