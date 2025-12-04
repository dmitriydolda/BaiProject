using NAudio.Wave;

namespace BaiProject;

public class Recorder
{
    public static async Task<string> RecordAudioAsync(string outputFile, int durationSeconds = 5)
    {
        using var wave = new WaveInEvent
        {
            WaveFormat = new WaveFormat(16000, 1) // 16kHz mono
        };

        using var writer = new WaveFileWriter(outputFile, wave.WaveFormat);

        wave.DataAvailable += (s, e) => writer.Write(e.Buffer, 0, e.BytesRecorded);

        Console.WriteLine("🎤 Recording...");
        wave.StartRecording();

        await Task.Delay(durationSeconds * 1000);

        wave.StopRecording();
        Console.WriteLine("✅ Done recording.");

        return outputFile;
    }
}