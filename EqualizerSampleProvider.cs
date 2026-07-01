using music_player;
using NAudio.Dsp;
using NAudio.Wave;

public class EqualizerSampleProvider : ISampleProvider
{
    private readonly ISampleProvider source;
    private readonly BiQuadFilter[] filters;
    private readonly Form1 form;

    public EqualizerSampleProvider(ISampleProvider source, BiQuadFilter[] filters, Form1 form)
    {
        this.source = source;
        this.filters = filters;
        this.form = form;
        WaveFormat = source.WaveFormat;
    }

    public WaveFormat WaveFormat { get; }

    public int Read(float[] buffer, int offset, int count)
    {

        int samplesRead = source.Read(buffer, offset, count);

        for (int n = 0; n < samplesRead; n++)
        {
            float sample = buffer[offset + n];

            form.CaptureSample(sample);

            for (int i = 0; i < filters.Length; i++)
            {
                sample = filters[i].Transform(sample);
            }

            buffer[offset + n] = sample;
        }

        return samplesRead;
    }
}