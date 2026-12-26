using NAudio.Wave;
using System;

namespace Client.MirSounds.Libraries
{
    class CachedSound
    {
        public int Index { get; private set; }
        public long ExpireTime { get; set; }
        public float[] AudioData { get; private set; }
        public WaveFormat WaveFormat { get; private set; }
        public CachedSound(int index, string fileName)
        {
            Index = index;

            fileName = Path.Combine(Settings.SoundPath, fileName);
            string fileType = Path.GetExtension(fileName);

            // attempt to find file
            if (String.IsNullOrEmpty(fileType))
            {
                foreach (String ext in SoundManager.SupportedFileTypes)
                {
                    if (File.Exists($"{fileName}{ext}"))
                    {
                        fileName = $"{fileName}{ext}";
                        fileType = ext;

                        break;
                    }
                }
            }

            if (SoundManager.SupportedFileTypes.Contains(fileType) &&
                File.Exists(fileName))
            {
                using (var audioFileReader = new AudioFileReader(fileName))
                {
                    WaveFormat = audioFileReader.WaveFormat;
                    var wholeFile = new List<float>((int)(audioFileReader.Length / 4));
                    var readBuffer = new float[audioFileReader.WaveFormat.SampleRate * audioFileReader.WaveFormat.Channels];
                    int samplesRead;
                    // [debug] Argument 1: cannot convert from 'float[]' to 'byte[]'
                    //while ((samplesRead = audioFileReader.Read(readBuffer, 0, readBuffer.Length)) > 0)
                    //{
                    //    wholeFile.AddRange(readBuffer.Take(samplesRead));
                    //}
                    while ((samplesRead = audioFileReader.Read(readBuffer.AsSpan())) > 0)
                    {
                        wholeFile.AddRange(readBuffer.AsSpan(0, samplesRead)); // on .NET 8+
                    }
                    AudioData = wholeFile.ToArray();
                }
            }
        }
    }
}
