using static System.Runtime.InteropServices.JavaScript.JSType;

class Password
{
    static void Main(string[] args)
    {
        bool isValid = false;
        do
        {
            Console.WriteLine("Ingrese una contraseña: ");
            string password = Console.ReadLine();
            bool correctLength = password.Length >= 8;
            /*bool hasMayus = false;
            bool hasMinus = false;
            bool hasNumber = false;*/
            byte countMayus = 0;
            byte countMinus = 0;
            byte countNumber = 0;
            byte countSimbol = 0;
            for (int digit = 0; digit < password.Length; digit++)
            {
                char c = password[digit];
                if (c >= 'a' && c <= 'z') countMinus++;

                if (c >= 'A' && c <= 'Z') countMayus++;

                if (c >= '0' && c <= '9') countNumber++;

                if (isSimbol(c)) countSimbol++;

                if (countMayus >= 2 && countMinus >= 2 && countNumber >= 2 && countSimbol >= 2 && correctLength) break;

            }
            if (countMayus >= 2 && countMinus >= 2 && countNumber >= 2 && countSimbol >= 2 && correctLength) isValid = true;

            if (isValid) Console.WriteLine("Contraseña correcta");
            else
            {
                Console.WriteLine("✗ Contraseña inválida. Debe tener:");
                if (!correctLength) Console.WriteLine("  - Mínimo 8 caracteres");
                if (countMayus < 2) Console.WriteLine("  - Debe tener al menos dos mayusculas, [ahora tiene: " +countMayus+ " ]");
                if (countMinus < 2) Console.WriteLine("  - Debe tener al menos dos minusculas, [ahora tiene: " +countMinus+ " ]");
                if (countNumber < 2) Console.WriteLine("  - Debe tener al menos dos numeros, [ahora tiene: " +countNumber+ " ]");
                if (countSimbol < 2) Console.WriteLine("  - Debe tener al menos dos simbolos, [ahora tiene: "+countSimbol+" ]");
                Console.WriteLine();
            }
        } while (!isValid);
    }
    public static bool isSimbol (char c)
    {
        const string simbol = "!@#$%^&*()-_+=[]{}|;:',.<>?/~`";
        for(int i = 0; i < simbol.Length; i++)
        {
            if (c == simbol[i]) return true;
        }
        return false;
    }
}