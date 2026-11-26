class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Ingresa tu edad: ");
            int edad = int.Parse(Console.ReadLine() ?? "");

            if (edad < 0 || edad > 120)
            {
                throw new EdadInvalidaException("La edad debe estar entre 0 y 120 años");
            }

            Console.WriteLine($"Edad válida: {edad} años");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Debes introducir un número válido");
        }
        catch (EdadInvalidaException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Proceso de validación finalizado");
        }
    }
}