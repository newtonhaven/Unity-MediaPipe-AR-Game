using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class LatencyMeter : MonoBehaviour
{
    static readonly Dictionary<long, long> sent = new();   // frame timestamp -> send time
    static readonly List<double> samples = new();
    static readonly object gate = new();

    float fpsTimer; int fpsFrames; float fps;

    // 1) Call when a camera frame is sent to MediaPipe
    public static void MarkSent(long frameTimestamp)
    {
        lock (gate) sent[frameTimestamp] = Stopwatch.GetTimestamp();
    }

    // 2) Call on the MAIN thread when that frame's landmarks are applied to the game
    public static void MarkApplied(long frameTimestamp)
    {
        lock (gate)
        {
            if (!sent.TryGetValue(frameTimestamp, out long t0)) return;
            sent.Remove(frameTimestamp);
            double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
            samples.Add(ms);
            if (sent.Count > 300) sent.Clear();   // drop frames that never got a result
        }
    }

    void Update()
    {
        fpsFrames++; fpsTimer += Time.unscaledDeltaTime;
        if (fpsTimer >= 1f) { fps = fpsFrames / fpsTimer; fpsFrames = 0; fpsTimer = 0; }
    }

    void OnGUI()
    {
        string text;
        lock (gate)
        {
            if (samples.Count < 20) text = $"FPS {fps:F1} | target {Application.targetFrameRate} | collecting...";
            else
            {
                var s = samples.OrderBy(x => x).ToList();
                double median = s[s.Count / 2], p95 = s[(int)(s.Count * 0.95)];
                text = $"FPS {fps:F1} | target {Application.targetFrameRate}\n" +
                       $"Latency median {median:F1} ms | p95 {p95:F1} ms | n={s.Count}";
            }
        }
        GUI.skin.label.fontSize = 40;
        GUI.Label(new Rect(30, 30, 1600, 200), text);
    }
}