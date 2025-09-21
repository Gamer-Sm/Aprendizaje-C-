int totalJugador = 20;
int totalDealer = 15;
string  message = "";

//Black jack

if (totalJugador > totalDealer)
{
    message = "Venciste al dealer, felicidades";
}
else if (totalJugador <= totalDealer )
{
    message = "Perdiste vs el dealer, lo lamento";
}
else
{
    message = "Condicion no valida";
}
Console.WriteLine(message);