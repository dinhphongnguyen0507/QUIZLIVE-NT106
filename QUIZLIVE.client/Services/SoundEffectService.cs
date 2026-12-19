using System;
using System.Collections.Generic;
using System.IO;
using System.Media;

namespace QUIZLIVE.client.Services
{
    public static class SoundEffectService
    {
        private const int SampleRate = 44100;

        private readonly record struct ToneStep(double FrequencyHz, int DurationMs, double Volume);

        private static readonly object _playLock = new();
        private static SoundPlayer? _activePlayer;
        private static MemoryStream? _activeStream;
        private static bool _isMuted;

        public static event Action? MuteChanged;

        private static readonly byte[] _playerJoinWav = BuildSequenceWav(new[]
        {
            new ToneStep(523.25, 85, 0.28),
            new ToneStep(659.25, 130, 0.32)
        });

        private static readonly byte[] _gameStartWav = BuildSequenceWav(new[]
        {
            new ToneStep(523.25, 75, 0.30),
            new ToneStep(659.25, 75, 0.32),
            new ToneStep(783.99, 75, 0.34),
            new ToneStep(1046.50, 170, 0.36)
        });

        private static readonly byte[] _countdownTickWav = BuildSequenceWav(new[]
        {
            new ToneStep(880.00, 70, 0.28)
        });

        private static readonly byte[] _timeUpWav = BuildSequenceWav(new[]
        {
            new ToneStep(440.00, 120, 0.32),
            new ToneStep(329.63, 210, 0.34)
        });

        private static readonly byte[] _answerCorrectWav = BuildSequenceWav(new[]
        {
            new ToneStep(659.25, 70, 0.30),
            new ToneStep(830.61, 70, 0.32),
            new ToneStep(987.77, 70, 0.34),
            new ToneStep(1318.51, 170, 0.36)
        });

        private static readonly byte[] _answerWrongWav = BuildSequenceWav(new[]
        {
            new ToneStep(329.63, 125, 0.30),
            new ToneStep(261.63, 210, 0.32)
        });

        private static readonly byte[] _kickedWav = BuildSequenceWav(new[]
        {
            new ToneStep(392.00, 110, 0.32),
            new ToneStep(293.66, 200, 0.34)
        });

        private static readonly byte[] _mysteryGoodWav = BuildSequenceWav(new[]
        {
            new ToneStep(587.33, 70, 0.28),
            new ToneStep(783.99, 70, 0.30),
            new ToneStep(987.77, 70, 0.33),
            new ToneStep(1174.66, 150, 0.36)
        });

        private static readonly byte[] _victoryFanfareWav = BuildVictoryFanfareWav();

        public static bool IsMuted
        {
            get => _isMuted;
            set
            {
                if (_isMuted == value)
                    return;

                _isMuted = value;
                if (_isMuted)
                    StopActiveSound();

                MuteChanged?.Invoke();
            }
        }

        public static void ToggleMute()
        {
            IsMuted = !IsMuted;
        }

        public static void PlayPlayerJoin() => PlayWav(_playerJoinWav);
        public static void PlayGameStart() => PlayWav(_gameStartWav);
        public static void PlayCountdownTick() => PlayWav(_countdownTickWav);
        public static void PlayTimeUp() => PlayWav(_timeUpWav);
        public static void PlayAnswerCorrect() => PlayWav(_answerCorrectWav);
        public static void PlayAnswerWrong() => PlayWav(_answerWrongWav);
        public static void PlayVictoryFanfare() => PlayWav(_victoryFanfareWav);
        public static void PlayKicked() => PlayWav(_kickedWav);
        public static void PlayMysteryRevealGood() => PlayWav(_mysteryGoodWav);

        private static void StopActiveSound()
        {
            lock (_playLock)
            {
                try
                {
                    _activePlayer?.Stop();
                }
                catch
                {
                }

                _activePlayer?.Dispose();
                _activePlayer = null;
                _activeStream?.Dispose();
                _activeStream = null;
            }
        }

        private static void PlayWav(byte[] wavData)
        {
            if (_isMuted || wavData.Length == 0)
                return;

            lock (_playLock)
            {
                if (_isMuted)
                    return;

                try
                {
                    _activePlayer?.Stop();
                }
                catch
                {
                }

                _activePlayer?.Dispose();
                _activePlayer = null;
                _activeStream?.Dispose();
                _activeStream = null;

                try
                {
                    MemoryStream stream = new(wavData, writable: false);
                    SoundPlayer player = new(stream);
                    _activeStream = stream;
                    _activePlayer = player;
                    player.Play();
                }
                catch
                {
                    _activePlayer?.Dispose();
                    _activePlayer = null;
                    _activeStream?.Dispose();
                    _activeStream = null;
                }
            }
        }

        private static byte[] BuildSequenceWav(IReadOnlyList<ToneStep> steps)
        {
            int gapSamples = (int)(SampleRate * 0.015);
            int totalSamples = 0;

            for (int i = 0; i < steps.Count; i++)
            {
                totalSamples += (int)(SampleRate * (steps[i].DurationMs / 1000.0));
                if (i < steps.Count - 1)
                    totalSamples += gapSamples;
            }

            short[] pcm = new short[totalSamples];
            int cursor = 0;

            for (int i = 0; i < steps.Count; i++)
            {
                ToneStep step = steps[i];
                int sampleCount = (int)(SampleRate * (step.DurationMs / 1000.0));
                WriteTone(pcm, cursor, sampleCount, step.FrequencyHz, step.Volume);
                cursor += sampleCount;

                if (i < steps.Count - 1)
                    cursor += gapSamples;
            }

            return EncodePcmWav(pcm);
        }

        private static byte[] BuildVictoryFanfareWav()
        {
            ToneStep[] intro =
            {
                new(523.25, 95, 0.30),
                new(659.25, 95, 0.32),
                new(783.99, 95, 0.34),
                new(1046.50, 140, 0.36),
                new(783.99, 100, 0.32)
            };

            int gapSamples = (int)(SampleRate * 0.018);
            int chordSamples = (int)(SampleRate * 0.42);
            int introSamples = 0;
            foreach (ToneStep step in intro)
                introSamples += (int)(SampleRate * (step.DurationMs / 1000.0)) + gapSamples;

            short[] pcm = new short[introSamples + chordSamples];
            int cursor = 0;

            foreach (ToneStep step in intro)
            {
                int sampleCount = (int)(SampleRate * (step.DurationMs / 1000.0));
                WriteTone(pcm, cursor, sampleCount, step.FrequencyHz, step.Volume);
                cursor += sampleCount + gapSamples;
            }

            double[] chordNotes = { 523.25, 659.25, 783.99, 1046.50 };
            int attack = Math.Min(350, chordSamples / 8);
            int release = Math.Min(4500, chordSamples / 2);

            for (int i = 0; i < chordSamples; i++)
            {
                double env = 1.0;
                if (i < attack)
                    env = (double)i / attack;
                else if (i > chordSamples - release)
                    env = (double)(chordSamples - i) / release;

                double t = (double)i / SampleRate;
                double sum = 0;
                foreach (double freq in chordNotes)
                    sum += Math.Sin(2.0 * Math.PI * freq * t);

                double sample = (sum / chordNotes.Length) * 0.42 * env;
                pcm[cursor + i] = (short)Math.Clamp(sample * short.MaxValue, short.MinValue, short.MaxValue);
            }

            return EncodePcmWav(pcm);
        }

        private static void WriteTone(short[] buffer, int offset, int count, double frequencyHz, double volume)
        {
            if (count <= 0)
                return;

            int attack = Math.Max(1, Math.Min(220, count / 6));
            int release = Math.Max(1, Math.Min(900, count / 3));

            for (int i = 0; i < count; i++)
            {
                double env = 1.0;
                if (i < attack)
                    env = (double)i / attack;
                else if (i > count - release)
                    env = (double)(count - i) / release;

                double t = (double)i / SampleRate;
                double wave = 0.80 * Math.Sin(2.0 * Math.PI * frequencyHz * t)
                            + 0.20 * Math.Sin(4.0 * Math.PI * frequencyHz * t);

                double sample = wave * volume * env;
                buffer[offset + i] = (short)Math.Clamp(sample * short.MaxValue, short.MinValue, short.MaxValue);
            }
        }

        private static byte[] EncodePcmWav(short[] samples)
        {
            int dataBytes = samples.Length * 2;
            byte[] wav = new byte[44 + dataBytes];

            using MemoryStream ms = new(wav);
            using BinaryWriter writer = new(ms);

            writer.Write("RIFF"u8);
            writer.Write(36 + dataBytes);
            writer.Write("WAVE"u8);
            writer.Write("fmt "u8);
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(SampleRate);
            writer.Write(SampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write("data"u8);
            writer.Write(dataBytes);

            for (int i = 0; i < samples.Length; i++)
                writer.Write(samples[i]);

            return wav;
        }
    }
}
