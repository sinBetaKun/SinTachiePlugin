using System.Buffers;
using System.IO;
using Windows.Storage.Streams;
using YukkuriMovieMaker.Plugin;
using YukkuriMovieMaker.Plugin.FileSource;

namespace SinTachiePlugin.Draw.DataAndOutput
{
    internal class AudioDataAndOutput : IDisposable
    {
        public readonly string FilePath;
        public readonly int TackIndex;
        public readonly TimeSpan Duration;
        public TimeSpan Time { get; private set; }
        private TimeSpan _nextTime;
        private readonly IAudioFileSource? _source;
        public bool Occupied { get; set; } = false;
        public float Value { get; private set; }

        public AudioDataAndOutput(string filePath, int trackIndex, int fluency)
        {
            if (Path.Exists(filePath) && AudioFileSourceFactory.Create(filePath, trackIndex) is IAudioFileSource source)
            {
                FilePath = filePath;
                TackIndex = trackIndex;
                Duration = source.Duration;
                _source = source;
            }
            else
            {
                FilePath = string.Empty;
            }
        }

        public void Reset()
        {
            Occupied = false;
            Time = _nextTime;
        }

        public void Update(TimeSpan time, int fluency)
        {
            if (_source is null)
                return;
            fluency = Math.Max(0, fluency);
            int sampleCount = fluency + 1;
            Time = time;
            _source.Seek(time);
            float[] f_a0 = ArrayPool<float>.Shared.Rent(sampleCount);

            try
            {
                int read = _source.Read(f_a0, 0, sampleCount);
                double sum = 0;
                int count = Math.Min(read, sampleCount);
                for (int i = 0; i < count; i++)
                    sum += f_a0[i] * f_a0[i];
                Value = count > 0 ? MathF.Sqrt((float)(sum / count)) : 0f;
            }
            finally
            {
                ArrayPool<float>.Shared.Return(f_a0);
            }

            if (_source.Hz > 0)
                _nextTime = time + TimeSpan.FromSeconds((double)sampleCount / _source.Hz);
        }

        public void Dispose()
        {
            _source?.Dispose();
        }
    }
}
