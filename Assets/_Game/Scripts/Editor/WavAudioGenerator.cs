using System;
using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace CityAdventure.Editor
{
    public static class WavAudioGenerator
    {
        public static void GenerateAllAudioFiles(string outputFolder)
        {
            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }

            GenerateMenuMusic(Path.Combine(outputFolder, "BGM_Menu.wav"));
            GenerateGameplayMusic(Path.Combine(outputFolder, "BGM_Gameplay.wav"));
            GenerateButtonClick(Path.Combine(outputFolder, "SFX_ButtonClick.wav"));
            GenerateCoinPickup(Path.Combine(outputFolder, "SFX_CoinPickup.wav"));
            GenerateObstacleDamage(Path.Combine(outputFolder, "SFX_ObstacleDamage.wav"));
            GenerateEnemyWarning(Path.Combine(outputFolder, "SFX_EnemyWarning.wav"));
            GenerateGameOver(Path.Combine(outputFolder, "SFX_GameOver.wav"));
            GenerateVictory(Path.Combine(outputFolder, "SFX_Victory.wav"));
            GenerateJump(Path.Combine(outputFolder, "SFX_Jump.wav"));
            GenerateFootstep(Path.Combine(outputFolder, "SFX_Footstep.wav"));

#if UNITY_EDITOR
            AssetDatabase.Refresh();
#endif
            Debug.Log("[CityAdventure] All 10 audio WAV files generated successfully in " + outputFolder);
        }

        private static void WriteWavFile(string filePath, float[] samples, int sampleRate = 44100)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                int channels = 1;
                short bitsPerSample = 16;
                int byteRate = sampleRate * channels * (bitsPerSample / 8);
                short blockAlign = (short)(channels * (bitsPerSample / 8));
                int dataSize = samples.Length * (bitsPerSample / 8);

                // RIFF chunk
                bw.Write(new char[4] { 'R', 'I', 'F', 'F' });
                bw.Write(36 + dataSize);
                bw.Write(new char[4] { 'W', 'A', 'V', 'E' });

                // fmt sub-chunk
                bw.Write(new char[4] { 'f', 'm', 't', ' ' });
                bw.Write(16); // subchunk1size (16 for PCM)
                bw.Write((short)1); // audio format (1 = PCM)
                bw.Write((short)channels);
                bw.Write(sampleRate);
                bw.Write(byteRate);
                bw.Write(blockAlign);
                bw.Write(bitsPerSample);

                // data sub-chunk
                bw.Write(new char[4] { 'd', 'a', 't', 'a' });
                bw.Write(dataSize);

                for (int i = 0; i < samples.Length; i++)
                {
                    float clamped = Mathf.Clamp(samples[i], -1f, 1f);
                    short pcmSample = (short)(clamped * 32767f);
                    bw.Write(pcmSample);
                }
            }
        }

        private static void GenerateMenuMusic(string path)
        {
            int sampleRate = 44100;
            float duration = 12.0f; // 12-second seamless chill loop
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            // Chords: Cmaj7 - Am7 - Fmaj7 - G7 (3 seconds each)
            float[][] chordFreqs = new float[][]
            {
                new float[] { 261.63f, 329.63f, 392.00f, 493.88f }, // Cmaj7
                new float[] { 220.00f, 261.63f, 329.63f, 392.00f }, // Am7
                new float[] { 174.61f, 220.00f, 261.63f, 329.63f }, // Fmaj7
                new float[] { 196.00f, 246.94f, 293.66f, 349.23f }  // G7
            };

            float[] bassNotes = new float[] { 65.41f, 55.00f, 43.65f, 49.00f }; // C2, A1, F1, G1

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int chordIndex = (int)(t / 3.0f) % 4;
                float chordTime = t % 3.0f;

                // Warm synth pad
                float pad = 0f;
                float[] freqs = chordFreqs[chordIndex];
                for (int f = 0; f < freqs.Length; f++)
                {
                    pad += Mathf.Sin(2f * Mathf.PI * freqs[f] * t) * 0.08f;
                    pad += Mathf.Sin(2f * Mathf.PI * freqs[f] * 2.01f * t) * 0.02f;
                }

                // Smooth pluck melody (every 0.75s)
                float melodyTime = t % 0.75f;
                float melodyEnv = Mathf.Exp(-melodyTime * 5.0f);
                int notePick = ((int)(t / 0.75f) * 2) % freqs.Length;
                float melody = Mathf.Sin(2f * Mathf.PI * freqs[notePick] * 2f * t) * melodyEnv * 0.14f;

                // Deep warm sub bass
                float bassFreq = bassNotes[chordIndex];
                float bass = Mathf.Sin(2f * Mathf.PI * bassFreq * t) * 0.18f;

                // Subtle percussion groove (soft hi-hat tick every 0.375s)
                float hatTime = t % 0.375f;
                float hatEnv = Mathf.Exp(-hatTime * 45f);
                float noise = (float)(new System.Random(i).NextDouble() * 2.0 - 1.0);
                float hat = noise * hatEnv * 0.04f;

                samples[i] = pad + melody + bass + hat;
            }

            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateGameplayMusic(string path)
        {
            int sampleRate = 44100;
            float duration = 16.0f; // 16-second energetic urban exploration groove
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            // 120 BPM => 0.5s per beat, 0.125s per 16th note
            // Progression: Dm - Bb - F - C (4 seconds each)
            float[][] chordArps = new float[][]
            {
                new float[] { 293.66f, 349.23f, 440.00f, 587.33f }, // Dm
                new float[] { 233.08f, 293.66f, 349.23f, 466.16f }, // Bb
                new float[] { 174.61f, 220.00f, 261.63f, 349.23f }, // F
                new float[] { 261.63f, 329.63f, 392.00f, 523.25f }  // C
            };

            float[] bassPitches = new float[] { 73.42f, 58.27f, 43.65f, 65.41f };

            System.Random rand = new System.Random(42);

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int section = (int)(t / 4.0f) % 4;

                // 16th note arpeggio
                float arpStepTime = t % 0.125f;
                int arpIndex = (int)(t / 0.125f) % 4;
                float arpFreq = chordArps[section][arpIndex];
                float arpEnv = Mathf.Exp(-arpStepTime * 14f);
                float arp = (Mathf.Sin(2f * Mathf.PI * arpFreq * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * arpFreq * t)) * arpEnv * 0.12f;

                // Bass pulse on eighth notes
                float bassStepTime = t % 0.25f;
                float bassEnv = Mathf.Exp(-bassStepTime * 9f);
                float bass = Mathf.Sin(2f * Mathf.PI * bassPitches[section] * t) * bassEnv * 0.22f;

                // Kick drum on beats 1 and 3 (every 0.5s)
                float beatTime = t % 0.5f;
                float kickPitch = Mathf.Lerp(140f, 45f, Mathf.Clamp01(beatTime * 18f));
                float kickEnv = Mathf.Exp(-beatTime * 12f);
                float kick = Mathf.Sin(2f * Mathf.PI * kickPitch * beatTime) * kickEnv * 0.24f;

                // Snare on beat 2 and 4 (offset by 0.25s)
                float snareTime = (t + 0.25f) % 0.5f;
                float snareEnv = Mathf.Exp(-snareTime * 16f);
                float snareNoise = (float)(rand.NextDouble() * 2.0 - 1.0);
                float snareTone = Mathf.Sin(2f * Mathf.PI * 190f * snareTime);
                float snare = (snareNoise * 0.6f + snareTone * 0.4f) * snareEnv * 0.14f;

                // Hi-hat groove
                float hatTime = t % 0.125f;
                float hatEnv = Mathf.Exp(-hatTime * 40f);
                float hatNoise = (float)(rand.NextDouble() * 2.0 - 1.0);
                float hat = hatNoise * hatEnv * 0.035f;

                samples[i] = (arp + bass + kick + snare + hat) * 0.85f;
            }

            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateButtonClick(string path)
        {
            int sampleRate = 44100;
            float duration = 0.08f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = Mathf.Lerp(900f, 400f, t / duration);
                float env = Mathf.Exp(-t * 50f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.5f;
            }
            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateCoinPickup(string path)
        {
            int sampleRate = 44100;
            float duration = 0.4f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                // Dual tone chime: starts at B5 (987.77Hz), jumps to E6 (1318.5Hz)
                float freq = t < 0.08f ? 987.77f : 1318.51f;
                float env = Mathf.Exp(-t * 7.5f);
                // Fundamental + harmonic sparkle
                float tone = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.6f
                           + Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.3f
                           + Mathf.Sin(2f * Mathf.PI * freq * 3f * t) * 0.1f;
                samples[i] = tone * env * 0.6f;
            }
            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateObstacleDamage(string path)
        {
            int sampleRate = 44100;
            float duration = 0.35f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];
            System.Random rand = new System.Random(1337);

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Exp(-t * 9f);
                float lowImpact = Mathf.Sin(2f * Mathf.PI * 85f * t);
                float crunch = (float)(rand.NextDouble() * 2.0 - 1.0);
                samples[i] = (lowImpact * 0.6f + crunch * 0.4f) * env * 0.75f;
            }
            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateEnemyWarning(string path)
        {
            int sampleRate = 44100;
            float duration = 0.8f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                // Modulated siren sweep
                float freq = 420f + Mathf.Sin(2f * Mathf.PI * 4f * t) * 160f;
                float env = Mathf.Sin(Mathf.PI * (t / duration));
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.5f;
            }
            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateGameOver(string path)
        {
            int sampleRate = 44100;
            float duration = 2.4f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            // 4 descending minor notes: F4 (349), D4 (293), C4 (261), Bb3 (233)
            float[] notes = new float[] { 349.23f, 293.66f, 261.63f, 233.08f };

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int step = Mathf.Clamp((int)(t / 0.6f), 0, 3);
                float stepTime = t % 0.6f;
                float env = Mathf.Exp(-stepTime * 3.5f);
                float tone = Mathf.Sin(2f * Mathf.PI * notes[step] * t);
                samples[i] = tone * env * 0.55f;
            }
            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateVictory(string path)
        {
            int sampleRate = 44100;
            float duration = 2.6f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            // Triumphant ascending fanfare: C5, E5, G5, C6 (sustain)
            float[] notes = new float[] { 523.25f, 659.25f, 783.99f, 1046.50f };
            float[] times = new float[] { 0.25f, 0.25f, 0.25f, 1.85f };

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int step = 0;
                float accum = 0f;
                float noteLocalTime = t;

                for (int n = 0; n < times.Length; n++)
                {
                    if (t >= accum && t < accum + times[n])
                    {
                        step = n;
                        noteLocalTime = t - accum;
                        break;
                    }
                    accum += times[n];
                }

                float env = Mathf.Exp(-noteLocalTime * (step == 3 ? 1.5f : 4f));
                float freq = notes[step];
                // Rich trumpet/brass-like harmonic blend
                float brass = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.5f
                            + Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.3f
                            + Mathf.Sin(2f * Mathf.PI * freq * 3f * t) * 0.15f;

                samples[i] = brass * env * 0.6f;
            }
            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateJump(string path)
        {
            int sampleRate = 44100;
            float duration = 0.2f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = Mathf.Lerp(160f, 440f, t / duration);
                float env = 1.0f - (t / duration);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.45f;
            }
            WriteWavFile(path, samples, sampleRate);
        }

        private static void GenerateFootstep(string path)
        {
            int sampleRate = 44100;
            float duration = 0.09f;
            int totalSamples = (int)(sampleRate * duration);
            float[] samples = new float[totalSamples];
            System.Random rand = new System.Random(99);

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Exp(-t * 40f);
                float noise = (float)(rand.NextDouble() * 2.0 - 1.0);
                float thump = Mathf.Sin(2f * Mathf.PI * 110f * t);
                samples[i] = (thump * 0.6f + noise * 0.4f) * env * 0.35f;
            }
            WriteWavFile(path, samples, sampleRate);
        }
    }
}
