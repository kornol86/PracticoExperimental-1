namespace Clinica
{
    public struct RegistroTurno
    {
        // Identificador del paciente atendido
        public int IdPaciente;

        // Fecha del turno
        public string Fecha;

        // Hora del turno
        public string Hora;

        public void Mostrar()
        {
            // Muestra la información del turno
            System.Console.WriteLine($"Paciente: {IdPaciente} - Fecha: {Fecha} - Hora: {Hora}");
        }
    }
}