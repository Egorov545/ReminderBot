using Newtonsoft.Json.Linq;

namespace ReminderBot
{
    class Program
    {
        private static string token = "7534654233:AAEyAVAT-iXtBEya-a8ROirkfkYbGu27-HG";
        private static int update_id = 0;
        private static Dictionary<long, System.Timers.Timer> userTimers = new Dictionary<long, System.Timers.Timer>();

        static async Task Main(string[] args)
        {
            Console.WriteLine("Бот запущен!");
            GetUpdates();
            Console.ReadLine();
        }

        async static void SendMessage(Message message)
        {
            try
            {
                string result = await ApiService.Post(message, $"https://api.telegram.org/bot{token}/sendMessage");
                Console.WriteLine("Отправлено сообщение: " + result);
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка отправки: " + ex.Message);
            }
        }        

        async static void GetUpdates()
        {
            try
            {
                Update request = new Update
                {
                    offset = update_id + 1,
                    timeout = 100,
                    limit = 10
                };

                string response = await ApiService.Post(request, $"https://api.telegram.org/bot{token}/getUpdates");
                Console.WriteLine("Получены обновления: " + response);

                var json = JObject.Parse(response);
                var results = json["result"] as JArray;

                if (results != null && results.Count > 0)
                {
                    foreach (var update in results)
                    {
                        update_id = update["update_id"].Value<int>();
                        var message = update["message"];

                        if (message != null)
                        {
                            long chatId = message["chat"]["id"].Value<long>();
                            string text = message["text"]?.Value<string>() ?? "";

                            Console.WriteLine($"Обрабатываем: chatId={chatId}, text='{text}'");
                            
                            if (text.StartsWith("/remind"))
                            {
                                ProcessRemindCommand(chatId, text);
                            }
                            else if (text.StartsWith("/cancel"))
                            {
                                ProcessCancelCommand(chatId);
                            }
                            else
                            {
                                ProcessHelpCommand(chatId);
                            }
                        }
                    }
                }

                await Task.Delay(1000);
                GetUpdates();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка в GetUpdates: " + ex.Message);
                await Task.Delay(1000);
                GetUpdates();
            }
        }
        
        static void ProcessHelpCommand(long chatId)
        {
            Message response = new Message
            {
                chat_id = chatId,
                text = "Доступные команды:\n" +
                       "/remind <минуты> <текст> - установить напоминание\n" +
                       "/cancel - отменить напоминание"                       
            };
            SendMessage(response);
        }

        static void ProcessRemindCommand(long chatId, string text)
        {
            try
            {
                var parts = text.Split(' ', 3);

                if (parts.Length >= 3 && int.TryParse(parts[1], out int minutes))
                {
                    string reminderText = parts[2];

                    var timer = new System.Timers.Timer(minutes * 60 * 1000) { AutoReset = false };
                    timer.Elapsed += async (s, e) =>
                    {
                        Message reminder = new Message
                        {
                            chat_id = chatId,
                            text = $"Напоминание: {reminderText}"
                        };
                        await ApiService.Post(reminder, $"https://api.telegram.org/bot{token}/sendMessage");
                        userTimers.Remove(chatId);
                    };

                    if (userTimers.ContainsKey(chatId))
                    {
                        userTimers[chatId].Stop();
                        userTimers.Remove(chatId);
                    }

                    userTimers[chatId] = timer;
                    timer.Start();

                    Message response = new Message
                    {
                        chat_id = chatId,
                        text = $"Напоминание установлено на {minutes} минут: {reminderText}"
                    };
                    SendMessage(response);
                }
                else
                {
                    Message response = new Message
                    {
                        chat_id = chatId,
                        text = "Неправильный формат команды!\n" +
                               "Используйте: /remind <минуты> <текст>\n" +
                               "Пример: /remind 5 позвонить маме"
                    };
                    SendMessage(response);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка в ProcessRemindCommand: " + ex.Message);

                Message response = new Message
                {
                    chat_id = chatId,
                    text = "Ошибка при установке напоминания"
                };
                SendMessage(response);
            }
        }

        static void ProcessCancelCommand(long chatId)
        {
            if (userTimers.ContainsKey(chatId))
            {
                userTimers[chatId].Stop();
                userTimers.Remove(chatId);

                Message response = new Message
                {
                    chat_id = chatId,
                    text = "Напоминание отменено"
                };
                SendMessage(response);
            }
            else
            {
                Message response = new Message
                {
                    chat_id = chatId,
                    text = "Нет активных напоминаний для отмены"
                };
                SendMessage(response);
            }
        }
    }
}
