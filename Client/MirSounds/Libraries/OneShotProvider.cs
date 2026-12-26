using NAudio.Wave;

namespace Client.MirSounds.Libraries
{
    class OneShotProvider : ISampleProvider
    {
        private readonly CachedSound cachedSound;
        private int position; // [debug] <-- Must be 'int', not 'long' or 'float'

        public OneShotProvider(CachedSound cachedSound)
        {
            this.cachedSound = cachedSound;
        }

        public int Read(float[] buffer, int offset, int count)
        {
            var availableSamples = cachedSound.AudioData.Length - position;
            var samplesToCopy = Math.Min(availableSamples, count);
            Array.Copy(cachedSound.AudioData, position, buffer, offset, samplesToCopy);
            position += samplesToCopy;
            return (int)samplesToCopy;
        }
        // [debug] 'OneShotProvider' does not implement interface member 'ISampleProvider.Read(Span<float>)'
        public int Read(Span<float> buffer)
        {
            var availableSamples = cachedSound.AudioData.Length - position;
            var samplesToCopy = Math.Min(availableSamples, buffer.Length);

            if (samplesToCopy > 0)
            {
                new Span<float>(cachedSound.AudioData, (int) position, (int) samplesToCopy)
                    .CopyTo(buffer);

                position += samplesToCopy;
            }

            return (int) samplesToCopy;
        }
        public WaveFormat WaveFormat { get { return cachedSound.WaveFormat; } }
    }
}
