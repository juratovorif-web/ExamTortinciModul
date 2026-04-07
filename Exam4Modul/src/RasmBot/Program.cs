using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;


class Program
{
    
    private static ITelegramBotClient botClient = new TelegramBotClient("8653689990:AAGXqZyLxoiGED8qkDoqyxypXQmO-mmZWVo");

   
    private static HashSet<long> users = new HashSet<long>();

    static async Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource();

        botClient.StartReceiving(
            updateHandler: HandleUpdateAsync,
            errorHandler: HandlePollingErrorAsync,
            receiverOptions: new ReceiverOptions { AllowedUpdates = Array.Empty<UpdateType>() },
            cancellationToken: cts.Token
        );

        Console.WriteLine("Bot ishga tushdi...");
        Console.ReadLine();
        cts.Cancel();
    }

    static async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        if (update.Message is not { Text: { } messageText } message) return;
        long chatId = message.Chat.Id;

        // 1. /start bosilganda foydalanuvchini saqlash
        if (messageText == "/start")
        {
            if (!users.Contains(chatId))
            {
                users.Add(chatId);
                Console.WriteLine($"Yangi foydalanuvchi qo'shildi: {chatId}. Jami: {users.Count}");
            }
            await botClient.SendMessage(chatId, "Salom! Biror narsaning nomini yozing (masalan: 'nature'), men sizga 3 ta rasm topib beraman.");
            return;
        }

        // 2. Rasm qidirish va yuborish
        await botClient.SendMessage(chatId, "Rasmlar qidirilmoqda...");
        var images = await GetImagesFromApi(messageText);

        if (images.Count > 0)
        {
            foreach (var url in images)
            {
                await botClient.SendPhoto(chatId, InputFile.FromUri(url));
            }
        }
        else
        {
            await botClient.SendMessage(chatId, "Afsus, rasmlar topilmadi.");
        }
    }

   
    static async Task<List<string>> GetImagesFromApi(string query)
    {
        var imageUrls = new List<string>();
       
        for (int i = 0; i < 3; i++)
        {
            
            imageUrls.Add($"https://unsplash.com?{query}&sig={Guid.NewGuid()}");
        }
        return imageUrls;
    }

    static Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        Console.WriteLine("Xato yuz berdi: " + exception.Message);
        return Task.CompletedTask;
    }
}


