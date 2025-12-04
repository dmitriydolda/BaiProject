using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using NAudio.Wave;

namespace BaiProject
{
    class RealtimeTranscriber
    {
        private const string ApiKey =
            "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";

        private const string Endpoint = "wss://api.openai.com/v1/realtime?intent=transcription";
        private static ClientWebSocket? _ws = new();
        
        public event Action<string>? OnTranscriptReceived;

        public async Task StartTranscribing()
        {
            // Setup WebSocket
            _ws.Options.SetRequestHeader("Authorization", "Bearer " + ApiKey);
            _ws.Options.SetRequestHeader("OpenAI-Beta", "realtime=v1");
            await _ws.ConnectAsync(new Uri(Endpoint), CancellationToken.None);
            Console.WriteLine("✅ Connected to OpenAI Realtime API");

            var payload = new
            {
                type = "transcription_session.update",
                session = new
                {
                    input_audio_transcription = new
                    {
                        model = "gpt-4o-mini-transcribe",
                        language = "en"
                    }
                }
            };

            var serialize1 = JsonSerializer.Serialize(payload);

            await _ws.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(serialize1)), WebSocketMessageType.Text,
                true,
                CancellationToken.None);

            // Start listening for transcriptions
            _ = Task.Run(ListenForMessagesAsync);

            var wave = new WaveInEvent
            {
                WaveFormat = new WaveFormat(24000, 16, 1)
            };

            wave.DataAvailable += async (s, a) =>
            {
                var base64Audio = Convert.ToBase64String(a.Buffer, 0, a.BytesRecorded);
                var payload = new
                {
                    type = "input_audio_buffer.append",
                    audio = base64Audio,
                };

                if (_ws.State == WebSocketState.Open)
                {
                    var serialize = JsonSerializer.Serialize(payload);

                    await _ws.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(serialize)),
                        WebSocketMessageType.Text, true, CancellationToken.None);
                }
            };

            wave.StartRecording();
            Console.WriteLine("🎙️ Listening... Press ENTER to stop.");
            Console.ReadLine();

            wave.StopRecording();

            await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done", CancellationToken.None);
        }

        private async Task ListenForMessagesAsync()
        {
            var buffer = new byte[4096];

            while (_ws.State == WebSocketState.Open)
            {
                var result = await _ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);

                var root = JsonDocument.Parse(message).RootElement;

                var type = root.GetProperty("type").GetString();

                switch (type)
                {
                    case "conversation.item.input_audio_transcription.completed":
                        var transcript = root.GetProperty("transcript").GetString();
                        Console.WriteLine($"🗣️ {transcript}");
                        OnTranscriptReceived?.Invoke(transcript);
                        break;
                }
            }
        }
    }
}