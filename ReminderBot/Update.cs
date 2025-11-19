namespace ReminderBot
{
    public class Update
    {
        public int offset { get; set; }     // С какого номера сообщения начинать
        public int timeout { get; set; }    // Сколько секунд ждать новые сообщения
        public int limit { get; set; }      // Сколько сообщений максимум прислать за раз
    }
}
