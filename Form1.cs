using NAudio.CoreAudioApi;
using NAudio.Dsp;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System;
using System.Windows.Forms;
using System.IO;
using System.Collections.Concurrent;
using System.Threading;
using System.Diagnostics; // tambahkan ini
using TagLib;

namespace music_player
{
    public partial class Form1 : Form
    {
        IWavePlayer outputDevice;
        AudioFileReader audioFile;
        AudioClientShareMode currentMode = AudioClientShareMode.Shared;
        string currentFilePath;
        float[] eqGains;
        int currentBands = 3;
        private ConcurrentQueue<float> sampleQueue = new ConcurrentQueue<float>();
        private Thread fftThread;
        private bool fftRunning = false;
        private float lastBass = 0;
        private float lastMid = 0;
        private float lastTreble = 0;
        // Tambahkan setelah variabel lastTreble
        private float smoothedBass = 0f;
        private float smoothedMid = 0f;
        private float smoothedTreble = 0f;
        private DateTime lastAdaptiveUpdate = DateTime.MinValue;
        // Tambah variabel baru di deklarasi Form1
        private float currentBassGain = 0f;
        private float currentMidGain = 0f;
        private float currentTrebleGain = 0f;
        private float targetBassGain = 0f;
        private float targetMidGain = 0f;
        private float targetTrebleGain = 0f;
        // Threshold rule-based
        private float dynBassLow = 0.10f;
        private float dynBassHigh = 0.25f;
        private float dynMidLow = 0.15f;
        private float dynMidHigh = 0.35f;
        private float dynTrebleLow = 0.15f;
        private float dynTrebleHigh = 0.35f;
        // ProcessFFT dipanggil ~43x/detik, 43×60 = ~2580 sampel
        private ConcurrentQueue<float> bassHistory = new ConcurrentQueue<float>();
        private ConcurrentQueue<float> midHistory = new ConcurrentQueue<float>();
        private ConcurrentQueue<float> trebleHistory = new ConcurrentQueue<float>();
        private const int HISTORY_SIZE = 2580; // ~60 detik
        private int fftLogCounter = 0;
        private float minBass = float.MaxValue, maxBass = float.MinValue, totalBass = 0;
        private float minMid = float.MaxValue, maxMid = float.MinValue, totalMid = 0;
        private float minTreble = float.MaxValue, maxTreble = float.MinValue, totalTreble = 0;
        private int fftCount = 0;
        private float overallEnergy = 0f;
        private float smoothedOverallEnergy = 0f;
        private float vocalEnergy = 0f;
        private float smoothedVocalEnergy = 0f;
        private Queue<float> energyHistory = new Queue<float>();
        private const int ENERGY_HISTORY_SIZE = 130; // ~3 detik (43 FFT/detik × 3)
        private float delayedAvgEnergy = 0f;
        private float energySpikeRatio = 1f;


        enum EQMode
        {
            Manual,
            Preset,
            Adaptive
        }

        enum SongContext { Quiet, Vocal, Drop, Rock, Balanced }
        private SongContext currentContext = SongContext.Balanced;

        enum FrequencyBand { Bass, Mid, Treble }

        EQMode currentEQMode = EQMode.Manual;

        int fftSize = 1024;
        float[] fftBuffer;
        int fftPos = 0;

        BiQuadFilter[] filters;
        ISampleProvider eqProvider;
        int sampleRate = 44100;
        bool isLooping = false;
        bool isEQEnabled = true;
        bool isPresetLocked = false;
        string[] freqs3 = { "100Hz", "1kHz", "10kHz" };
        string[] freqs5 = { "60Hz", "250Hz", "1kHz", "4kHz", "10kHz" };
        string[] freqs10 = { "31Hz", "62Hz", "125Hz", "250Hz", "500Hz", "1kHz", "2kHz", "4kHz", "8kHz", "16kHz" };

        bool isPaused = false;

        public Form1()
        {
            InitializeComponent();

            this.ContextMenuStrip = contextMenuStrip1;
            CreateEQ(3);

            comboBoxMode.SelectedIndex = 0;

            isLooping = true;

            comboBoxPreset.Items.Add("Flat");
            comboBoxPreset.Items.Add("Bass Boost");
            comboBoxPreset.Items.Add("Vocal");
            comboBoxPreset.Items.Add("Treble Boost");

            comboBoxPreset.SelectedIndex = 0;

            fftBuffer = new float[fftSize];
        }



        private void buttonPlay_Click(object sender, EventArgs e)
        {
            PlaySelectedSong();
        }

        private void buttonPause_Click(object sender, EventArgs e)
        {
            if (outputDevice != null)
            {
                if (!isPaused)
                {
                    outputDevice.Pause();
                    isPaused = true;
                    buttonPause.Text = "Resume";
                }
                else
                {
                    outputDevice.Play();
                    isPaused = false;
                    buttonPause.Text = "Pause";
                }
            }
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            StopFFTThread();

            if (outputDevice != null)
            {
                outputDevice.Stop();
                audioFile.Position = 0;

                audioFile = null;
                outputDevice = null;
            }

            isPaused = false;
            buttonPause.Text = "Pause";
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    listBoxSongs.Items.Clear(); // tetap clear untuk open folder manual
                    AddSongsFromFolder(fbd.SelectedPath);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (audioFile == null || outputDevice == null)
                return;

            if (audioFile.WaveFormat == null)
                return;

            if (audioFile.TotalTime.TotalSeconds == 0)
                return;

            var currentTime = audioFile.CurrentTime;
            var totalTime = audioFile.TotalTime;

            labelTime.Text = $"{currentTime:mm\\:ss} / {totalTime:mm\\:ss}";

            trackBar1.Maximum = (int)totalTime.TotalSeconds;
            trackBar1.Value = Math.Min((int)currentTime.TotalSeconds, trackBar1.Maximum);

            if (audioFile.Position >= audioFile.Length)
            {
                if (isLooping)
                {
                    audioFile.Position = 0;
                    outputDevice.Play();
                }
                else
                {
                    PlayNextSong();
                }
            }

            // TAMBAHKAN di paling bawah timer1_Tick
            if (currentEQMode == EQMode.Adaptive)
            {
                SmoothGainStep();
                ApplyEQ();
                UpdateSlidersUI();
            }

            // TAMBAHKAN ini
            UpdateAdaptiveIndicator();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                audioFile.CurrentTime = TimeSpan.FromSeconds(trackBar1.Value);
            }
        }

        private void trackBarVolume_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                audioFile.Volume = trackBarVolume.Value / 100f;
            }
        }

        private void CreateEQ(int bands)
        {
            panelEq.Controls.Clear();

            currentBands = bands;
            if (!isPresetLocked || eqGains == null || eqGains.Length != bands)
            {
                eqGains = new float[bands];
            }

            string[] freqs;

            if (bands == 3)
                freqs = freqs3;
            else if (bands == 5)
                freqs = freqs5;
            else
                freqs = freqs10;

            int spacing = 60;

            for (int i = 0; i < bands; i++)
            {

                TrackBar tb = new TrackBar();
                tb.Orientation = Orientation.Vertical;
                tb.Minimum = -10;
                tb.Maximum = 10;
                tb.Value = (int)(eqGains[i] * 10);
                tb.Height = 120;
                tb.Left = i * spacing;
                tb.Top = 10;

                int bandIndex = i;

                tb.Scroll += (s, e) =>
                {
                    eqGains[bandIndex] = tb.Value / 10f;
                    ApplyEQ();
                };

                panelEq.Controls.Add(tb);


                Label lbl = new Label();
                lbl.Text = freqs[i];
                lbl.AutoSize = false;
                lbl.Width = 50;
                lbl.TextAlign = ContentAlignment.MiddleCenter;

                lbl.Left = tb.Left - 5;
                lbl.Top = tb.Bottom;

                panelEq.Controls.Add(lbl);
            }
        }

        private void ApplyEQ()
        {
            if (filters == null || eqGains == null) return;

            for (int i = 0; i < filters.Length; i++)
            {
                float gainDb = isEQEnabled ? eqGains[i] * 10f : 0f;

                filters[i] = BiQuadFilter.PeakingEQ(
                    sampleRate,
                    GetFrequency(i),
                    1f,
                    gainDb
                        );
            }
        }

        public void CaptureSample(float sample)
        {

            sampleQueue.Enqueue(sample);
        }

        void ProcessFFT(float[] buffer)
        {
            Complex[] fftData = new Complex[fftSize];
            for (int i = 0; i < fftSize; i++)
            {
                fftData[i].X = (float)(buffer[i] * FastFourierTransform.HammingWindow(i, fftSize));
                fftData[i].Y = 0;
            }
            FastFourierTransform.FFT(true, (int)Math.Log(fftSize, 2), fftData);

            float bass = 0, mid = 0, treble = 0, vocal = 0;

            for (int i = 0; i < fftSize / 2; i++)
            {
                float magnitude = (float)Math.Sqrt(
                    fftData[i].X * fftData[i].X +
                    fftData[i].Y * fftData[i].Y
                );
                float freq = i * sampleRate / (float)fftSize;

                if (freq < 250)
                    bass += magnitude;
                else if (freq < 4000)
                    mid += magnitude;
                else
                    treble += magnitude;

                if (freq >= 500 && freq <= 2000)
                    vocal += magnitude;
            }

            // Smoothing semua nilai
            smoothedBass = smoothedBass * 0.9f + bass * 0.1f;
            smoothedMid = smoothedMid * 0.9f + mid * 0.1f;
            smoothedTreble = smoothedTreble * 0.9f + treble * 0.1f;
            smoothedVocalEnergy = smoothedVocalEnergy * 0.9f + vocal * 0.1f;
            smoothedOverallEnergy = smoothedOverallEnergy * 0.9f + (bass + mid + treble) * 0.1f;

            UpdateDynamicThreshold(smoothedBass, smoothedMid, smoothedTreble);

            lastBass = smoothedBass;
            lastMid = smoothedMid;
            lastTreble = smoothedTreble;

            // ── DELAYED AVERAGE — untuk deteksi spike/drop ──────────
            float currentEnergy = smoothedBass + smoothedMid + smoothedTreble;

            energyHistory.Enqueue(currentEnergy);
            if (energyHistory.Count > ENERGY_HISTORY_SIZE)
                energyHistory.Dequeue();

            if (energyHistory.Count >= ENERGY_HISTORY_SIZE)
            {
                float[] arr = energyHistory.ToArray();
                float sum = 0;
                int halfSize = arr.Length / 2;

                for (int i = 0; i < halfSize; i++)
                    sum += arr[i];

                delayedAvgEnergy = sum / halfSize;

                energySpikeRatio = (delayedAvgEnergy > 0.01f)
                                   ? currentEnergy / delayedAvgEnergy
                                   : 1f;
            }
            else
            {
                // Belum cukup data, anggap normal
                energySpikeRatio = 1f;
            }

            // Deteksi konteks
            currentContext = DetectContext(
                smoothedBass, smoothedMid, smoothedTreble,
                smoothedVocalEnergy, smoothedOverallEnergy
            );

            if (currentEQMode == EQMode.Adaptive)
                ApplyAdaptiveEQ(smoothedBass, smoothedMid, smoothedTreble);

            fftLogCounter++;
            if (fftLogCounter >= 20)
            {
                fftLogCounter = 0;
                Debug.WriteLine($"[{currentContext}] Bass:{smoothedBass:F2} Mid:{smoothedMid:F2} Treble:{smoothedTreble:F2} Vocal:{smoothedVocalEnergy:F2} Energy:{smoothedOverallEnergy:F2}");
            }
        }

        SongContext DetectContext(float bass, float mid, float treble,
                          float vocal, float energy)
        {
            float total = bass + mid + treble;
            float bassRatio = (total > 0) ? bass / total : 0;
            float midRatio = (total > 0) ? mid / total : 0;
            float trebleRatio = (total > 0) ? treble / total : 0;
            float vocalRatio = (mid > 0) ? vocal / mid : 0;

            if (fftLogCounter == 0)
                Debug.WriteLine($"[DETECT] energy:{energy:F3} " +
                                $"delayed:{delayedAvgEnergy:F3} " +
                                $"spike:{energySpikeRatio:F2} " +
                                $"bassR:{bassRatio:F2} " +
                                $"midR:{midRatio:F2} " +
                                $"vocalR:{vocalRatio:F2}");

            // QUIET
            if (energy < 0.05f)
                return SongContext.Quiet;

            // DROP — energi sekarang jauh lebih tinggi dari 3 detik lalu
            if (energySpikeRatio > 1.25f &&  // 25% lebih tinggi dari 3 detik lalu
                energy > 0.15f &&
                bassRatio > 0.10f &&
                energyHistory.Count >= ENERGY_HISTORY_SIZE) // pastikan data cukup
                return SongContext.Drop;

            // ROCK
            if (midRatio > 0.40f &&
                bassRatio < 0.22f &&
                trebleRatio < 0.45f &&
                vocalRatio > 0.75f &&
                energy > 0.05f)
                return SongContext.Rock;

            // VOCAL
            if (vocalRatio > 0.82f &&
                midRatio > 0.28f &&
                bassRatio < 0.25f &&
                energySpikeRatio < 1.25f)
                return SongContext.Vocal;

            return SongContext.Balanced;
        }

        void StartFFTThread()
        {
            fftRunning = true;


            fftThread = new Thread(() =>
            {

                float[] localBuffer = new float[fftSize];
                int localPos = 0;

                while (fftRunning)
                {
                    while (sampleQueue.TryDequeue(out float sample))
                    {

                        localBuffer[localPos++] = sample;

                        if (localPos >= fftSize)
                        {
                            localPos = 0;
                            ProcessFFT(localBuffer);
                        }
                    }

                    Thread.Sleep(20);
                }
            });

            fftThread.IsBackground = true;
            fftThread.Start();
        }

        void StopFFTThread()
        {
            fftRunning = false;

            while (sampleQueue.TryDequeue(out _)) { }

            // Tampilkan statistik setelah stop
            if (fftCount > 0)
            {
                //Debug.WriteLine("=== STATISTIK FFT ==="); 
                //Debug.WriteLine($"Bass   — Min: {minBass:F3} | Max: {maxBass:F3} | Avg: {totalBass / fftCount:F3}");
                //Debug.WriteLine($"Mid    — Min: {minMid:F3} | Max: {maxMid:F3} | Avg: {totalMid / fftCount:F3}");
                //Debug.WriteLine($"Treble — Min: {minTreble:F3} | Max: {maxTreble:F3} | Avg: {totalTreble / fftCount:F3}");

                // Reset untuk lagu berikutnya
                fftCount = 0;
                minBass = float.MaxValue; maxBass = float.MinValue; totalBass = 0;
                minMid = float.MaxValue; maxMid = float.MinValue; totalMid = 0;
                minTreble = float.MaxValue; maxTreble = float.MinValue; totalTreble = 0;
            }
        }

        private readonly object historyLock = new object();

        void UpdateDynamicThreshold(float bass, float mid, float treble)
        {
            lock (historyLock)
            {
                bassHistory.Enqueue(bass);
                midHistory.Enqueue(mid);
                trebleHistory.Enqueue(treble);

                // Buang data lama
                while (bassHistory.Count > HISTORY_SIZE) bassHistory.TryDequeue(out _);
                while (midHistory.Count > HISTORY_SIZE) midHistory.TryDequeue(out _);
                while (trebleHistory.Count > HISTORY_SIZE) trebleHistory.TryDequeue(out _);

                if (bassHistory.Count < 215) return;

                // Hitung rata-rata dengan aman
                float avgBass = 0, avgMid = 0, avgTreble = 0;
                float[] bassArr = bassHistory.ToArray();
                float[] midArr = midHistory.ToArray();
                float[] trebArr = trebleHistory.ToArray();

                foreach (var v in bassArr) avgBass += v;
                foreach (var v in midArr) avgMid += v;
                foreach (var v in trebArr) avgTreble += v;

                avgBass /= bassArr.Length;
                avgMid /= midArr.Length;
                avgTreble /= trebArr.Length;

                dynBassHigh = avgBass * 1.4f;
                dynBassLow = avgBass * 0.6f;
                dynMidHigh = avgMid * 1.4f;
                dynMidLow = avgMid * 0.6f;
                dynTrebleHigh = avgTreble * 1.4f;
                dynTrebleLow = avgTreble * 0.6f;
            }
        }

        void ApplyAdaptiveEQ(float bass, float mid, float treble)
        {
            if ((DateTime.Now - lastAdaptiveUpdate).TotalMilliseconds < 2500)
                return;

            lastAdaptiveUpdate = DateTime.Now;

            if (eqGains == null || filters == null) return;

            switch (currentContext)
            {
                case SongContext.Quiet:
                    // Sunyi — flat
                    SetBandGain(FrequencyBand.Bass, 0f);
                    SetBandGain(FrequencyBand.Mid, 0f);
                    SetBandGain(FrequencyBand.Treble, 0f);
                    //Debug.WriteLine("[ADAPTIVE] QUIET → Flat");
                    break;

                case SongContext.Drop:
                    // EDM Drop — bass berisi, lead luas, treble shimmer
                    SetBandGain(FrequencyBand.Bass, 0.6f);
                    SetBandGain(FrequencyBand.Mid, 0.6f);
                    SetBandGain(FrequencyBand.Treble, 0.5f);
                    //Debug.WriteLine("[ADAPTIVE] DROP → Boost all");
                    break;

                case SongContext.Rock:
                    // Rock — bass dikurangi (filler saja),
                    // mid diangkat (gitar + vokal), treble dijaga presence
                    SetBandGain(FrequencyBand.Bass, -0.1f); // bass filler, kurangi
                    SetBandGain(FrequencyBand.Mid, 0.5f); // gitar + vokal naik
                    SetBandGain(FrequencyBand.Treble, 0.4f); // presence gitar
                    //Debug.WriteLine("[ADAPTIVE] ROCK → Cut bass, Boost mid+treble");
                    break;

                case SongContext.Vocal:
                    // Vokal dominan — angkat vokal, kurangi bass sedikit
                    SetBandGain(FrequencyBand.Bass, -0.1f);
                    SetBandGain(FrequencyBand.Mid, 0.25f);
                    SetBandGain(FrequencyBand.Treble, 0.2f);
                    //Debug.WriteLine("[ADAPTIVE] VOCAL → Natural vocal");
                    break;

                case SongContext.Balanced:
                default:
                    // Pakai dynBassLow/High, bukan konstanta
                    if (bass < dynBassLow)
                        SetBandGain(FrequencyBand.Bass, 0.5f);
                    else if (bass > dynBassHigh)
                        SetBandGain(FrequencyBand.Bass, -0.3f);
                    else
                        SetBandGain(FrequencyBand.Bass, 0f);

                    if (mid < dynMidLow)
                        SetBandGain(FrequencyBand.Mid, 0.6f);
                    else if (mid > dynMidHigh)
                        SetBandGain(FrequencyBand.Mid, 0.3f);
                    else
                        SetBandGain(FrequencyBand.Mid, 0f);

                    if (treble < dynTrebleLow)
                        SetBandGain(FrequencyBand.Treble, 0.5f);
                    else if (treble > dynTrebleHigh)
                        SetBandGain(FrequencyBand.Treble, -0.5f);
                    else
                        SetBandGain(FrequencyBand.Treble, 0f);
                    break;
            }
        }

        void SetBandGain(FrequencyBand band, float gain)
        {
            switch (band)
            {
                case FrequencyBand.Bass: targetBassGain = gain; break;
                case FrequencyBand.Mid: targetMidGain = gain; break;
                case FrequencyBand.Treble: targetTrebleGain = gain; break;
            }
        }

        void SmoothGainStep()
        {
            float speed = 0.2f;

            currentBassGain += (targetBassGain - currentBassGain) * speed;
            currentMidGain += (targetMidGain - currentMidGain) * speed;
            currentTrebleGain += (targetTrebleGain - currentTrebleGain) * speed;

            ApplySmoothedGain(FrequencyBand.Bass, currentBassGain);
            ApplySmoothedGain(FrequencyBand.Mid, currentMidGain);
            ApplySmoothedGain(FrequencyBand.Treble, currentTrebleGain);
        }

        void ApplySmoothedGain(FrequencyBand band, float gain)
        {
            if (eqGains == null) return;

            if (currentBands == 3)
            {
                switch (band)
                {
                    case FrequencyBand.Bass: eqGains[0] = gain; break;
                    case FrequencyBand.Mid: eqGains[1] = gain; break;
                    case FrequencyBand.Treble: eqGains[2] = gain; break;
                }
            }
            else if (currentBands == 5)
            {
                switch (band)
                {
                    case FrequencyBand.Bass:
                        eqGains[0] = gain; eqGains[1] = gain; break;
                    case FrequencyBand.Mid:
                        eqGains[2] = gain; break;
                    case FrequencyBand.Treble:
                        eqGains[3] = gain; eqGains[4] = gain; break;
                }
            }
            else // 10 band
            {
                switch (band)
                {
                    case FrequencyBand.Bass:
                        eqGains[0] = gain;
                        eqGains[1] = gain;
                        eqGains[2] = gain;
                        break;
                    case FrequencyBand.Mid:
                        eqGains[3] = gain;
                        eqGains[4] = gain;
                        eqGains[5] = gain;
                        eqGains[6] = gain;
                        break;
                    case FrequencyBand.Treble:
                        eqGains[7] = gain;
                        eqGains[8] = gain;
                        eqGains[9] = gain;
                        break;
                }
            }
        }

        void UpdateMetadata()
        {
            if (audioFile == null) return;

            string format = System.IO.Path.GetExtension(currentFilePath).Replace(".", "").ToUpper();

            int sampleRate = audioFile.WaveFormat.SampleRate;
            int channels = audioFile.WaveFormat.Channels;

            string channelText = channels == 1 ? "mono" : "stereo";

            // bitrate (perkiraan)
            int bitrate = audioFile.WaveFormat.AverageBytesPerSecond * 8 / 1000;

            labelMeta.Text = $"{format} | {bitrate} kbps | {sampleRate} Hz | {channelText}";
        }

        void UpdateAlbumInfo()
        {
            if (currentFilePath == null) return;

            try
            {
                using (var tagFile = TagLib.File.Create(currentFilePath))
                {
                    // Metadata teks
                    string title = tagFile.Tag.Title ??
                                    Path.GetFileNameWithoutExtension(currentFilePath);
                    string artist = tagFile.Tag.FirstPerformer ?? "Unknown Artist";
                    string album = tagFile.Tag.Album ?? "Unknown Album";

                    labelTitle.Text = $"🎵 {title}";
                    labelArtist.Text = $"👤 {artist}";
                    labelAlbum.Text = $"💿 {album}";

                    // Album cover
                    if (tagFile.Tag.Pictures != null &&
                        tagFile.Tag.Pictures.Length > 0)
                    {
                        var pic = tagFile.Tag.Pictures[0];
                        using (var ms = new System.IO.MemoryStream(pic.Data.Data))
                        {
                            pictureBoxCover.Image = System.Drawing.Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        pictureBoxCover.Image = null;
                        pictureBoxCover.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
                    }
                }
            }
            catch
            {
                labelTitle.Text = $"🎵 {Path.GetFileNameWithoutExtension(currentFilePath)}";
                labelArtist.Text = "👤 Unknown Artist";
                labelAlbum.Text = "💿 Unknown Album";
                pictureBoxCover.Image = null;
            }
        }

        void UpdateAdaptiveIndicator()
        {
            if (audioFile == null) return;

            // Update context label & warna
            string contextText = currentContext switch
            {
                SongContext.Quiet => "🔇 QUIET",
                SongContext.Vocal => "🎤 VOCAL",
                SongContext.Drop => "🔊 DROP",
                SongContext.Rock => "🎸 ROCK",
                SongContext.Balanced => "⚖️ BALANCED",
                _ => "⚖️ BALANCED"
            };

            labelContext.Text = contextText;

            labelContext.ForeColor = currentContext switch
            {
                SongContext.Quiet => System.Drawing.Color.Gray,
                SongContext.Vocal => System.Drawing.Color.DeepSkyBlue,
                SongContext.Drop => System.Drawing.Color.OrangeRed,
                SongContext.Rock => System.Drawing.Color.MediumPurple,
                SongContext.Balanced => System.Drawing.Color.LimeGreen,
                _ => System.Drawing.Color.Black
            };

            // Update progress bar
            // normalisasi — anggap 0.5f sebagai nilai maksimum "penuh"
            float maxVal = 0.5f;

            progressBass.Value = Math.Min(100,
                (int)(smoothedBass / maxVal * 100));
            progressMid.Value = Math.Min(100,
                (int)(smoothedMid / maxVal * 100));
            progressTreble.Value = Math.Min(100,
                (int)(smoothedTreble / maxVal * 100));

            // Update label nilai
            labelBassVal.Text = smoothedBass.ToString("F2");
            labelMidVal.Text = smoothedMid.ToString("F2");
            labelTrebleVal.Text = smoothedTreble.ToString("F2");

            // Update EQ action
            string bassAction = targetBassGain > 0.1f ? "BOOST" :
                                targetBassGain < -0.1f ? "CUT" : "STAY";
            string midAction = targetMidGain > 0.1f ? "BOOST" :
                               targetMidGain < -0.1f ? "CUT" : "STAY";
            string trebleAction = targetTrebleGain > 0.1f ? "BOOST" :
                                  targetTrebleGain < -0.1f ? "CUT" : "STAY";

            labelAction.Text = $"B:{bassAction} | M:{midAction} | T:{trebleAction}";
        }

        void PlaySelectedSong()
        {
            // TAMBAHKAN di awal method — reset history lagu sebelumnya
            lock (historyLock)
            {
                while (bassHistory.TryDequeue(out _)) { }
                while (midHistory.TryDequeue(out _)) { }
                while (trebleHistory.TryDequeue(out _)) { }
            }

            // Reset threshold ke default dulu
            dynBassLow = 0.10f; dynBassHigh = 0.25f;
            dynMidLow = 0.15f; dynMidHigh = 0.35f;
            dynTrebleLow = 0.15f; dynTrebleHigh = 0.35f;
            while (energyHistory.Count > 0) energyHistory.Dequeue();
            delayedAvgEnergy = 0f;
            energySpikeRatio = 1f;

            if (listBoxSongs.SelectedItem == null) return;

            string selectedFile = listBoxSongs.SelectedItem.ToString();
            listBoxSongs.SelectedItem = selectedFile;
            listBoxSongs.TopIndex = listBoxSongs.SelectedIndex;

            timer1.Stop();

            try
            {
                if (outputDevice != null)
                {
                    outputDevice.Stop();
                    outputDevice.Dispose();
                    outputDevice = null;
                }

                if (audioFile != null)
                {
                    audioFile.Dispose();
                    audioFile = null;
                }

                audioFile = new AudioFileReader(selectedFile);

                currentFilePath = selectedFile;
                sampleRate = audioFile.WaveFormat.SampleRate;

                filters = new BiQuadFilter[currentBands];
                for (int i = 0; i < currentBands; i++)
                {
                    filters[i] = BiQuadFilter.PeakingEQ(
                        sampleRate,
                        GetFrequency(i),
                        1f,
                        0f
                    );
                }

                var sampleProvider = audioFile.ToSampleProvider();
                eqProvider = new EqualizerSampleProvider(sampleProvider, filters, this);

                outputDevice = new WasapiOut(currentMode, false, 50);
                outputDevice.Init(eqProvider);
                StopFFTThread();
                StartFFTThread();
                outputDevice.Play();

                label1.Text = System.IO.Path.GetFileName(selectedFile);

                UpdateMetadata();
                UpdateAlbumInfo(); 

                isPaused = false;
                buttonPause.Text = "Pause";

                timer1.Start();
            }
            catch
            {

                PlayNextSong();
            }
        }

        void PlayNextSong()
        {
            if (listBoxSongs.Items.Count == 0) return;

            int currentIndex = listBoxSongs.SelectedIndex;

            if (currentIndex < listBoxSongs.Items.Count - 1)
            {
                listBoxSongs.SelectedIndex = currentIndex + 1;
                PlaySelectedSong();
            }
        }

        void UpdateLoopUI()
        {
            buttonLoop.Text = isLooping ? "Loop: ON" : "Loop: OFF";
        }

        private float GetFrequency(int index)
        {
            float[] freqs;

            if (currentBands == 3)
                freqs = new float[] { 100, 1000, 10000 };
            else if (currentBands == 5)
                freqs = new float[] { 60, 250, 1000, 4000, 10000 };
            else
                freqs = new float[] { 31, 62, 125, 250, 500, 1000, 2000, 4000, 8000, 16000 };

            return freqs[index];
        }
        private void band3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateEQ(3);
        }

        private void band5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateEQ(5);
        }

        private void band10ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateEQ(10);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void panelEq_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBoxMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxMode.SelectedItem.ToString() == "Shared")
                currentMode = AudioClientShareMode.Shared;
            else
                currentMode = AudioClientShareMode.Exclusive;
        }

        private void listBoxSongs_DoubleClick(object sender, EventArgs e)
        {
            PlaySelectedSong();
        }

        private void buttonLoop_Click(object sender, EventArgs e)
        {
            isLooping = !isLooping;

            UpdateLoopUI();

            Console.WriteLine("Loop status: " + isLooping);
        }

        private void listBoxSongs_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void playToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listBoxSongs.SelectedItem == null) return;

            string selectedFile = listBoxSongs.SelectedItem.ToString();

            listBoxSongs_DoubleClick(null, null);
        }

        private void loopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isLooping = !isLooping;

            UpdateLoopUI();

            Console.WriteLine("Loop status: " + isLooping);
        }

        private void contextMenuSongs_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int index = listBoxSongs.IndexFromPoint(e.Location);

                if (index != ListBox.NoMatches)
                {
                    listBoxSongs.SelectedIndex = index;
                }
            }
        }

        private void buttonEQ_Click(object sender, EventArgs e)
        {
            isEQEnabled = !isEQEnabled;

            buttonEQ.Text = isEQEnabled ? "EQ: ON" : "EQ: OFF";

            ApplyEQ(); // refresh efek langsung
        }

        void ApplyPreset(string preset)
        {
            if (eqGains == null) return;

            for (int i = 0; i < eqGains.Length; i++)
                eqGains[i] = 0;

            switch (preset)
            {
                case "Bass Boost":
                    for (int i = 0; i < eqGains.Length / 3; i++)
                        eqGains[i] = 1.0f;
                    break;

                case "Vocal":
                    for (int i = eqGains.Length / 3; i < 2 * eqGains.Length / 3; i++)
                        eqGains[i] = 0.8f;
                    break;

                case "Treble Boost":
                    for (int i = 2 * eqGains.Length / 3; i < eqGains.Length; i++)
                        eqGains[i] = 1.0f;
                    break;

                case "Flat":
                default:
                    break;
            }

            ApplyEQ();
            UpdateSlidersUI();
        }

        void UpdateSlidersUI()
        {
            int index = 0;

            foreach (Control c in panelEq.Controls)
            {
                if (c is TrackBar tb)
                {
                    tb.Value = (int)(eqGains[index] * 10);
                    index++;
                }
            }
        }

        private void comboBoxPreset_SelectedIndexChanged(object sender, EventArgs e)
        {
            string preset = comboBoxPreset.SelectedItem.ToString();
            ApplyPreset(preset);
        }

        private void buttonLockPreset_Click(object sender, EventArgs e)
        {
            isPresetLocked = !isPresetLocked;

            buttonLockPreset.Text = isPresetLocked ? "Lock: ON" : "Lock: OFF";
        }

        private void buttonAdaptive_Click(object sender, EventArgs e)
        {
            if (currentEQMode != EQMode.Adaptive)
            {
                currentEQMode = EQMode.Adaptive;
                buttonAdaptive.Text = "Adaptive: ON";
                isEQEnabled = true;
                buttonEQ.Text = "EQ: ON";
            }
            else
            {
                currentEQMode = EQMode.Manual;
                buttonAdaptive.Text = "Adaptive: OFF";
            }
        }

        private void listBoxSongs_DragEnter(object sender, DragEventArgs e)
        {
            // Cek apakah yang di-drag adalah file/folder
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void listBoxSongs_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            string[] droppedItems = (string[])e.Data.GetData(DataFormats.FileDrop);

            foreach (string item in droppedItems)
            {
                if (System.IO.Directory.Exists(item))
                {
                    AddSongsFromFolder(item);
                }
                else if (System.IO.File.Exists(item)) // GANTI di sini
                {
                    AddSongIfValid(item);
                }
            }
        }

        void AddSongsFromFolder(string folderPath)
        {
            try
            {
                string[] files = System.IO.Directory.GetFiles(folderPath); // GANTI di sini

                foreach (var file in files)
                {
                    AddSongIfValid(file);
                }
            }
            catch
            {
            }
        }

        void AddSongIfValid(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();

            if (ext == ".mp3" || ext == ".wav" || ext == ".flac")
            {
                // Validasi ukuran file — maksimum 500 MB
                FileInfo fileInfo = new FileInfo(filePath);
                long maxSizeBytes = 500L * 1024 * 1024; // 500 MB

                if (fileInfo.Length > maxSizeBytes)
                {
                    MessageBox.Show(
                        $"File terlalu besar (maks. 500 MB):\n{Path.GetFileName(filePath)}",
                        "File Ditolak",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Hindari duplikat
                if (!listBoxSongs.Items.Contains(filePath))
                {
                    listBoxSongs.Items.Add(filePath);
                }
            }
        }


    }

}