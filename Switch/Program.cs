List<string> nombres2 = new List<string>();
nombres2.Add("Oscar");
nombres2.Add("Felipe");
nombres2.Add("Sebas");
nombres2.Add("Leonardo");


switch (nombres2[2])
{
    case "Oscar":
        Console.WriteLine("El nombre es Oscar");
        break;
    case "Felipe":
        Console.WriteLine("El nombre es Felipe");
        break;
    case "Sebas":
        Console.WriteLine("El nombre es Sebas");
        break;
    case "Leonardo":
        Console.WriteLine("El nombre es Leonardo");
        break;
    default:
        Console.WriteLine("No se encontro el nombre");
        break;
    
}