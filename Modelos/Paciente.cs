namespace Clinica
{
    public class Paciente
    {
        // Id dl paciente
        public int Id { get; set; }

        // Nombre
        public string Nombre { get; set; }

        // Edad
        public int Edad { get; set; }

        public Paciente(int id, string nombre, int edad)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
        }

        public void Mostrar()
        {
            // Muestra la información del paciente
            System.Console.WriteLine($"ID: {Id} - Nombre: {Nombre} - Edad: {Edad}");
        }
    }
}