using InterfazNotifica;

List<INotificador> notificadores = new()
{
    new EmailNoticador(),
    new SmsNotificador(),
    new TeamsNotificador()
};

Console.WriteLine("=== Notificaciones ===");

foreach (var notificador in notificadores)
{
    notificador.Enviar("La capacitación empieza a las 9:00.");
}
