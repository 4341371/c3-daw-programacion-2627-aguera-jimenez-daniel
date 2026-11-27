namespace actividad_3_3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Introduzca su nueva contraseña (mínimo 8 caracteres, conteniendo letras mayúsculas y minúsculas):");
        string password = Console.ReadLine() ?? "";

        if (password.Length < 8)
        {
            Console.WriteLine("Demasiado corta, debe contener al menos 8 caracteres");
        }
        else
        {
            string pass_en_mayusculas = password.ToUpper();
            string pass_en_minusculas = password.ToLower();

            if (password == pass_en_mayusculas)
            {
                Console.WriteLine("Debería contener alguna minúscula");
            }
            else if (password == pass_en_minusculas)
            {
                Console.WriteLine("Debería contener alguna mayúscula");
            }
            else
            {
                Console.WriteLine("Repita la contraseña:");
                string password2 = Console.ReadLine() ?? "";

                if (password == password2)
                {
                    Console.WriteLine("Contraseña cambiada correctamente");
                }
                else
                {
                    Console.WriteLine("Las contraseñas no coinciden");
                }
            }
        }
    }
}
