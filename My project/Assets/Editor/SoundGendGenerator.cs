using UnityEngine;
using UnityEditor;
using System.IO;

public class SoundGenerator : EditorWindow
{
    [MenuItem("Tools/4つのSEを自動生成する")]
    static void GenerateAllSE()
    {
        string folderPath = "Assets/Audio";
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        // 1. プレイヤーの銃声（キレのある乾いた銃声）
        SaveWav(folderPath + "/PlayerShoot.wav", CreateGunshot(0.18f, 180f, 0.9f, 15f));
        // 2. 敵の銃声（少し低めでこもった銃声）
        SaveWav(folderPath + "/EnemyShoot.wav", CreateGunshot(0.22f, 120f, 0.7f, 12f));
        // 3. 被弾・ヒット音（短い「パシッ」「ドスッ」という衝撃音）
        SaveWav(folderPath + "/HitSound.wav", CreateHitSound(0.12f));
        // 4. ボタンクリック音（スッキリした「ピッ」というUI音）
        SaveWav(folderPath + "/ButtonClick.wav", CreateClickSound(0.08f));

        AssetDatabase.Refresh();
        Debug.Log("Assets/Audio フォルダに4つのSEを生成しました！");
    }

    static float[] CreateGunshot(float duration, float startFreq, float noiseAmount, float decay)
    {
        int sampleRate = 44100;
        int length = (int)(sampleRate * duration);
        float[] samples = new float[length];
        float phase = 0f;

        for (int i = 0; i < length; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-decay * t); // 急速に減衰
            float freq = Mathf.Lerp(startFreq, 40f, t / duration); // 低音に落ちる
            phase += 2f * Mathf.PI * freq / sampleRate;

            float tone = Mathf.Sin(phase) * (1f - noiseAmount * 0.5f);
            float noise = (Random.value * 2f - 1f) * noiseAmount;
            samples[i] = Mathf.Clamp((tone + noise) * env, -1f, 1f);
        }
        return samples;
    }

    static float[] CreateHitSound(float duration)
    {
        int sampleRate = 44100;
        int length = (int)(sampleRate * duration);
        float[] samples = new float[length];
        float phase = 0f;

        for (int i = 0; i < length; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-25f * t);
            float freq = Mathf.Lerp(300f, 60f, t / duration);
            phase += 2f * Mathf.PI * freq / sampleRate;

            float tone = Mathf.Sin(phase) * 0.7f;
            float noise = (Random.value * 2f - 1f) * 0.3f;
            samples[i] = Mathf.Clamp((tone + noise) * env, -1f, 1f);
        }
        return samples;
    }

    static float[] CreateClickSound(float duration)
    {
        int sampleRate = 44100;
        int length = (int)(sampleRate * duration);
        float[] samples = new float[length];
        float phase = 0f;

        for (int i = 0; i < length; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-40f * t);
            float freq = Mathf.Lerp(1000f, 600f, t / duration);
            phase += 2f * Mathf.PI * freq / sampleRate;

            samples[i] = Mathf.Sin(phase) * env * 0.6f;
        }
        return samples;
    }

    static void SaveWav(string path, float[] samples)
    {
        int sampleRate = 44100;
        using (FileStream fs = new FileStream(path, FileMode.Create))
        using (BinaryWriter bw = new BinaryWriter(fs))
        {
            int byteLength = samples.Length * 2;
            bw.Write(new char[] { 'R', 'I', 'F', 'F' });
            bw.Write(36 + byteLength);
            bw.Write(new char[] { 'W', 'A', 'V', 'E' });
            bw.Write(new char[] { 'f', 'm', 't', ' ' });
            bw.Write(16);
            bw.Write((short)1); // PCM
            bw.Write((short)1); // モノラル
            bw.Write(sampleRate);
            bw.Write(sampleRate * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(new char[] { 'd', 'a', 't', 'a' });
            bw.Write(byteLength);

            foreach (float s in samples)
            {
                bw.Write((short)(Mathf.Clamp(s, -1f, 1f) * short.MaxValue));
            }
        }
    }
}