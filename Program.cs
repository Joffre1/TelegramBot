using System;
using System.IO;
using Telegram.Bot;
using Telegram.Bot.Args;
using Telegram.Bot.Types;
using Telegram.Bot.Types.InputFiles;

namespace TelegramTestBot
{
    class Program
    {
        static ITelegramBotClient _botClient;
        private static bool _botActivo = true;

        static void Main(string[] args)
        {
            _botClient = new TelegramBotClient("7962318339:AAGOx8zVFeqoBqrUA8XokYLNNAKZAFzXmkQ");

            var me = _botClient.GetMeAsync().Result;

            Console.WriteLine($"Hola, soy {me.Id} y mi nombre es {me.FirstName}");

            _botClient.OnMessage += _botClient_OnMessage;
            _botClient.StartReceiving();

            Console.WriteLine("Por favor ingresa alguna tecla para salir");
            Console.ReadKey();

            _botClient.StopReceiving();
        }

        private static async void _botClient_OnMessage(object? sender, MessageEventArgs e)
        {
            if (e.Message?.Text == null) return;

            string texto = e.Message.Text.ToLower();

            // Si el bot está apagado y el mensaje no es /start, ignora el mensaje
            if (!_botActivo && !texto.Contains("/start"))
            {
                Console.WriteLine("Mensaje recibido pero el bot está apagado.");
                return;
            }

            Console.WriteLine($"Mensaje recibido: {texto}");

            if (texto.Contains("/start"))
            {
                if (!_botActivo)
                {
                    _botActivo = true;
                    Console.WriteLine("Bot reactivado por /start");
                    await _botClient.SendTextMessageAsync(
                        chatId: e.Message.Chat.Id,
                        text: $"¡Sistema reactivado! Soy Optimus Prime, preparado para conversar 🤖"
                    );
                    return;
                }

                await _botClient.SendTextMessageAsync(
                    chatId: e.Message.Chat.Id,
                    text: $"¡Hola! Soy Optimus Prime, preparado para conversar 🤖"
                );
                return;
            }

            if (texto.Contains("hola"))
            {
                await _botClient.SendTextMessageAsync(
                    chatId: e.Message.Chat.Id,
                    text: $"Hola, cómo te puedo ayudar"
                );
            }

            else if (texto.Contains("sticker"))
            {
                await _botClient.SendStickerAsync(
                    chatId: e.Message.Chat.Id,
                    sticker: "https://cdn.cdnstep.com/Ap0Drjq8pJBA4aNbjbjV/2-1.thumb128.png"
                );
            }

            else if (texto.Contains("contacto"))
            {
                await _botClient.SendContactAsync(
                    chatId: e.Message.Chat.Id,
                    phoneNumber: "+593 998080696",
                    firstName: "Raúl",
                    lastName: "Luna"
                );
            }

            else if (texto.Contains("cómo estás") || texto.Contains("como estas"))
            {
                await _botClient.SendTextMessageAsync(
                    chatId: e.Message.Chat.Id,
                    text: $"Bien"
                );
            }

            else if (texto.Contains("optimus") || texto.Contains("tuya"))
            {
                await _botClient.SendPhotoAsync(
                    chatId: e.Message.Chat.Id,
                    photo: "https://www.muralesyvinilos.com/murales/510000777_transformers_optimus_prime_la_era_de_la_extincion.jpg",
                    caption: "¡Aquí estoy en acción 🦾!"
                );
            }

            else if (texto.Contains("audio") || texto.Contains("voz"))
            {
                var ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OptimusPrimeAudio.mp3");
                using var stream = System.IO.File.OpenRead(ruta);

                await _botClient.SendAudioAsync(
                    chatId: e.Message.Chat.Id,
                    audio: new InputOnlineFile(stream, "OptimusPrimeAudio.mp3"),
                    caption: "Lo siento, me tropecé 😅"
                );
            }

            else if (texto.Contains("animacion") || texto.Contains("gif"))
            {
                await _botClient.SendAnimationAsync(
                    chatId: e.Message.Chat.Id,
                    animation: "https://i.pinimg.com/originals/ad/fa/ab/adfaab8941424e589851c2b0686edf4f.gif",
                    caption: "🤖 ¡Optimus Prime transformándose!"
                );
            }

            else if (texto.Contains("gracias"))
            {
                await _botClient.SendTextMessageAsync(
                    chatId: e.Message.Chat.Id,
                    text: $"¡De nada Autobot! Optimus Prime se despide 🚗💨"
                );

                _botActivo = false;
                Console.WriteLine("Optimus Prime apagado. Esperando reactivación con /start ");
                return;
            }

            else
            {
                await _botClient.SendTextMessageAsync(
                    chatId: e.Message.Chat.Id,
                    text: "Lo siento, no entiendo ese mensaje 😅. Prueba con palabras como: 'hola', 'sticker', 'contacto', 'cómo estás', 'optimus', 'tuya', 'audio', 'voz', 'animacion', 'gif' o 'gracias'."
                );
            }
        }
    }
}
