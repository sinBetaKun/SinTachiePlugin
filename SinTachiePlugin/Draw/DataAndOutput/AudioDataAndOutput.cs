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
            Time = time;
            _source.Seek(time);
            float[] f_a0 = ArrayPool<float>.Shared.Rent(fluency + 1);

            try
            {
                _source.Read(f_a0, 0, fluency + 1);
                Value = MathF.Sqrt(f_a0.Sum(x => x * x) / (fluency + 1));
            }
            finally
            {
                ArrayPool<float>.Shared.Return(f_a0);
            }

            _nextTime = time + TimeSpan.FromSeconds((double)(fluency + 1) / _source.Hz);
        }

        public void Dispose()
        {
            _source?.Dispose();
        }
    }
}
