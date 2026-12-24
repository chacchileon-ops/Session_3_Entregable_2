namespace InterfazNotifica
{
    public class EmailNoticador : INotificador
    {
        public void Enviar(string mensaje) => Console.WriteLine($"[Email] {mensaje}");

        
    }
}
