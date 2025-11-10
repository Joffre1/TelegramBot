using System;
using System.IO;
using Telegram.Bot;
using Telegram.Bot.Args;
using Telegram.Bot.Types;
using Telegram.Bot.Types.InputFiles;
using static System.Net.WebRequestMethods;

namespace TelegramTestBot
{
    class Program
    {
        static ITelegramBotClient _botClient;
        private static Stream stream;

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
            if (e.Message.Text != null)
            {
                Console.WriteLine("Mensaje recivido");

                string texto = e.Message.Text.ToLower();

                if (e.Message.Text.ToLower().Contains("hola"))
                {
                    await _botClient.SendTextMessageAsync(
                    chatId: e.Message.Chat.Id,
                    text: $"Hola, cómo te puedo ayudar"
                    );
                }

                else if (e.Message.Text.ToLower().Contains("sticker"))
                {
                    await _botClient.SendStickerAsync(
                    chatId: e.Message.Chat.Id,
                    sticker: "https://cdn.cdnstep.com/Ap0Drjq8pJBA4aNbjbjV/2-1.thumb128.png"
                    );
                }

                else if (e.Message.Text.ToLower().Contains("contacto"))
                {
                    await _botClient.SendContactAsync(
                        chatId: e.Message.Chat.Id,
                        phoneNumber: "+593 998080696",
                        firstName: "Raúl",
                        lastName: "Luna"
                        );
                }

                else if (e.Message.Text.ToLower().Contains("cómo estás") || e.Message.Text.ToLower().Contains("como estas"))
                {
                    await _botClient.SendTextMessageAsync(
                    chatId: e.Message.Chat.Id,
                    text: $"Bien"
                    );

                }

                else if (e.Message.Text.ToLower().Contains("optimus") || e.Message.Text.ToLower().Contains("tuya"))
                {
                    await _botClient.SendPhotoAsync(
                        chatId: e.Message.Chat.Id,
                        photo: "https://www.muralesyvinilos.com/murales/510000777_transformers_optimus_prime_la_era_de_la_extincion.jpg",
                        caption: "¡Aquí estoy en acción 🦾!"
                    );
                }


                else if (e.Message.Text.ToLower().Contains("audio")|| e.Message.Text.ToLower().Contains("voz"))
                {
                    var ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OptimusPrimeAudio.mp3");
                    using var stream = System.IO.File.OpenRead(ruta);
                    
                    await _botClient.SendAudioAsync(
                    chatId: e.Message.Chat.Id,
                    audio: new InputOnlineFile(stream, "OptimusPrimeAudio.mp3"),
                    caption: "Lo siento, me tropecé 😅"
                    );
                }

                else if (e.Message.Text.ToLower().Contains("animacion") || e.Message.Text.ToLower().Contains("gif"))
                {
                    await _botClient.SendAnimationAsync(
                        chatId: e.Message.Chat.Id,
                        animation: "https://i.pinimg.com/originals/ad/fa/ab/adfaab8941424e589851c2b0686edf4f.gif",
                        caption: "🤖 ¡Optimus Prime transformándose!"
                    );
                }

                else if (e.Message.Text.ToLower().Contains("gracias"))
                {
                    await _botClient.SendTextMessageAsync(
                        chatId: e.Message.Chat.Id,
                        text: $"¡De nada Autobot, regresa pronto! 🚗💨"
                    );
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
}

