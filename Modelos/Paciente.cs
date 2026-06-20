namespace Clinica
{
    public class Paciente
    {
        // Identificador del paciente
        public int Id { get; set; }

        // Nombre del paciente
        public string Nombre { get; set; }

        // Edad del paciente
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