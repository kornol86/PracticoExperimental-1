namespace Clinica
{
    public struct RegistroTurno
    {
        // Id del paciente atendido
        public int IdPaciente;

        // Fecha 
        public string Fecha;

        // Hora
        public string Hora;

        public void Mostrar()
        {
            // Muestra la información del turno
            System.Console.WriteLine($"Paciente: {IdPaciente} - Fecha: {Fecha} - Hora: {Hora}");
        }
    }
}