using System;
using Telegram.Bot;
using Telegram.Bot.Args;

namespace Bot
{
    class Program
    {
        private static string token { get; set; } = "5145730507:AAH5kPmS5JNq_j1beUWNwQ5yt6fH9Sz42HI";
        private static TelegramBotClient client;

        static void Main(string[] args)
        {
            client = new TelegramBotClient(token);
            client.StartReceiving();
            client.OnMessage += OnMessageHandler;
            Console.ReadLine();
            client.StopReceiving();
        }

        private static async void OnMessageHandler(object sender, MessageEventArgs e)
        {
            var msg = e.Message;
            if (msg.Text != null)
            {
                await client.SendTextMessageAsync(msg.Chat.Id, msg.Text, replyToMessageId: msg.MessageId);
                var stic = await client.SendStickerAsync(
                    chatId: msg.Chat.Id,
                    sticker: "https://tlgrm.ru/_/stickers/ccd/a8d/ccda8d5d-d492-4393-8bb7-e33f77c24907/8.jpg",
                    replyToMessageId: msg.MessageId);
            }
        }
    }
}
