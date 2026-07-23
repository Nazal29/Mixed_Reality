using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class ARBridgeClient : MonoBehaviour
{
    [Header("Network Config")]
    public string host = "127.0.0.1";
    public int port = 5005;

    [Header("UI & Display")]
    public RawImage webcamDisplay;     // Fallback: Canvas RawImage
    public Renderer webcamRenderer;    // Preferred: World-space Quad Renderer
    public bool showWebcamBackground = false; // DEFAULT: False agar langsung dunia virtual penuh!

    [Header("Chroma Key (Green Screen)")]
    public bool enableChromaKey = false; // Matikan chroma key secara default karena kita pakai dunia virtual penuh
    public Color keyColor = new Color(0f, 1f, 0f, 1f); // default green screen
    [Range(0f, 1f)] public float similarity = 0.4f;
    [Range(0f, 1f)] public float smoothness = 0.08f;
    [Range(0f, 1f)] public float spillReduction = 0.2f;


    [Header("Hand Tracking Target")]
    public Transform bladeController; // Object that will follow the index finger tip

    private TcpClient client;
    private NetworkStream stream;
    private Thread receiveThread;
    private bool isRunning = false;

    // Buffers for thread-safe data sharing
    private byte[] latestJpegBytes;
    private bool newFrameAvailable = false;
    private object frameLock = new object();

    private Vector3[] latestLandmarks = new Vector3[21];
    private bool handDetected = false;
    private bool newTrackingAvailable = false;
    private object trackingLock = new object();

    private Texture2D webcamTexture;

    // === SMOOTHING ===
    [Header("Blade Smoothing")]
    [Range(0.01f, 0.2f)] public float smoothTime = 0.06f;   // Makin kecil = makin responsif
    [Range(0f, 0.05f)]   public float deadZone   = 0.015f;  // Abaikan jitter di bawah nilai ini

    private Vector3 smoothedPosition;       // Posisi yang sudah di-smooth
    private Vector3 smoothVelocity;         // Velocity untuk SmoothDamp
    private Vector3 rawTargetPosition;      // Target mentah dari sensor
    private bool    positionInitialized = false;

    void Start()
    {
        // Inisialisasi texture display
        webcamTexture = new Texture2D(2, 2);
        if (webcamDisplay != null)
        {
            webcamDisplay.texture = webcamTexture;
        }
        // Untuk mode world-space quad: buat material instance agar tidak shared
        if (webcamRenderer != null)
        {
            webcamRenderer.material = new Material(webcamRenderer.sharedMaterial != null
                ? webcamRenderer.sharedMaterial
                : new Material(Shader.Find("Unlit/Texture")));
        }

        // Mulai thread penerima TCP
        isRunning = true;
        receiveThread = new Thread(ReceiveData);
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    void Update()
    {
        // Update parameter shader Chroma Key
        if (webcamRenderer != null && webcamRenderer.material != null)
        {
            webcamRenderer.material.SetColor("_KeyColor", keyColor);
            webcamRenderer.material.SetFloat("_Similarity", enableChromaKey ? similarity : 0f);
            webcamRenderer.material.SetFloat("_Smoothness", smoothness);
            webcamRenderer.material.SetFloat("_Spill", spillReduction);
        }

        // Aktifkan/nonaktifkan background kamera secara dinamis
        if (webcamRenderer != null && webcamRenderer.gameObject.activeSelf != showWebcamBackground)
        {
            webcamRenderer.gameObject.SetActive(showWebcamBackground);
        }

        // 1. Update Video Background di Main Thread
        if (newFrameAvailable)

        {
            byte[] imageBytes;
            lock (frameLock)
            {
                imageBytes = latestJpegBytes;
                newFrameAvailable = false;
            }

            if (imageBytes != null && imageBytes.Length > 0)
            {
                webcamTexture.LoadImage(imageBytes);
                // Update ke Quad renderer (world-space background)
                if (webcamRenderer != null)
                    webcamRenderer.material.mainTexture = webcamTexture;
            }
        }

        // 2. Update Posisi Blade berdasarkan Hand Tracking di Main Thread
        if (newTrackingAvailable)
        {
            Vector3[] joints;
            bool isDetected;

            lock (trackingLock)
            {
                joints     = (Vector3[])latestLandmarks.Clone();
                isDetected = handDetected;
                newTrackingAvailable = false;
            }

            if (bladeController != null)
            {
                if (bladeController.gameObject.activeSelf != isDetected)
                {
                    bladeController.gameObject.SetActive(isDetected);
                    if (isDetected)
                    {
                        // Reset smooth state agar trail tidak lompat dari posisi lama
                        positionInitialized = false;
                        Blade bladeScript = bladeController.GetComponent<Blade>();
                        if (bladeScript != null) bladeScript.ClearAllTrails();
                    }
                }

                if (isDetected)
                {
                    // Ambil koordinat Index Finger Tip (Landmark 8)
                    Vector3 indexTip = joints[8];

                    // Balikkan Y (MediaPipe: Y=0 atas, Unity: Y=0 bawah)
                    float unityX = indexTip.x;
                    float unityY = 1.0f - indexTip.y;

                    // Konversi Normalized → World Space
                    Vector3 screenPos = new Vector3(unityX * Screen.width, unityY * Screen.height, 10f);
                    Vector3 worldPos  = Camera.main.ScreenToWorldPoint(screenPos);
                    worldPos.z = 0f;

                    rawTargetPosition = worldPos;

                    // Inisialisasi pertama kali tangan terdeteksi (teleport ke posisi)
                    if (!positionInitialized)
                    {
                        smoothedPosition    = rawTargetPosition;
                        smoothVelocity      = Vector3.zero;
                        positionInitialized = true;
                    }
                }
            }
        }

        // === SMOOTHING — selalu dijalankan tiap frame saat tangan terdeteksi ===
        if (bladeController != null && bladeController.gameObject.activeSelf && positionInitialized)
        {
            // Dead-zone: abaikan gerakan sangat kecil (noise sensor)
            float dist = Vector3.Distance(smoothedPosition, rawTargetPosition);
            if (dist > deadZone)
            {
                // SmoothDamp: mengikuti target dengan percepatan halus
                smoothedPosition = Vector3.SmoothDamp(
                    smoothedPosition,
                    rawTargetPosition,
                    ref smoothVelocity,
                    smoothTime,
                    Mathf.Infinity,
                    Time.deltaTime
                );
                bladeController.position = smoothedPosition;
            }
        }

    }   // END Update()

    private void ReceiveData()
    {
        while (isRunning)
        {
            try
            {
                Debug.Log($"Mencoba menghubungkan ke Python Server di {host}:{port}...");
                client = new TcpClient();
                client.Connect(host, port);
                stream = client.GetStream();
                Debug.Log("Terhubung ke Python Server!");

                byte[] headerBuffer = new byte[4];

                while (isRunning && client.Connected)
                {
                    // 1. Baca Header (Ukuran body paket, 4 bytes, Big Endian)
                    if (!ReadExactly(stream, headerBuffer, 4)) break;
                    int bodySize = ReadInt32BigEndian(headerBuffer, 0);

                    if (bodySize <= 0 || bodySize > 10 * 1024 * 1024) // Maksimal 10MB pencegahan korup data
                    {
                        Debug.LogError($"Ukuran body paket tidak valid: {bodySize}");
                        break;
                    }

                    // 2. Baca Body Paket
                    byte[] bodyBuffer = new byte[bodySize];
                    if (!ReadExactly(stream, bodyBuffer, bodySize)) break;

                    // 3. Parsing Data
                    // Format body:
                    // [Hand Detected (1 byte)]
                    // [Landmarks (252 bytes)]
                    // [JPEG Size (4 bytes, Big Endian)]
                    // [JPEG Bytes]

                    bool isDetected = bodyBuffer[0] == 1;
                    
                    // Decode Landmarks (21 joints * 3 float = 63 float = 252 bytes)
                    Vector3[] joints = new Vector3[21];
                    if (isDetected)
                    {
                        for (int i = 0; i < 21; i++)
                        {
                            int offset = 1 + (i * 12);
                            float x = BitConverter.ToSingle(bodyBuffer, offset);
                            float y = BitConverter.ToSingle(bodyBuffer, offset + 4);
                            float z = BitConverter.ToSingle(bodyBuffer, offset + 8);
                            joints[i] = new Vector3(x, y, z);
                        }
                    }

                    lock (trackingLock)
                    {
                        handDetected = isDetected;
                        if (isDetected)
                        {
                            latestLandmarks = joints;
                        }
                        newTrackingAvailable = true;
                    }

                    // Decode Gambar JPEG
                    int jpegSizeOffset = 1 + 252;
                    int jpegSize = ReadInt32BigEndian(bodyBuffer, jpegSizeOffset);

                    if (jpegSize > 0)
                    {
                        byte[] jpegBytes = new byte[jpegSize];
                        Array.Copy(bodyBuffer, jpegSizeOffset + 4, jpegBytes, 0, jpegSize);

                        lock (frameLock)
                        {
                            latestJpegBytes = jpegBytes;
                            newFrameAvailable = true;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                if (isRunning)
                {
                    Debug.LogWarning($"Koneksi TCP Error: {e.Message}. Mencoba lagi dalam 2 detik...");
                    Thread.Sleep(2000);
                }
            }
            finally
            {
                CloseConnection();
            }
        }
    }

    private bool ReadExactly(NetworkStream stream, byte[] buffer, int length)
    {
        int totalRead = 0;
        while (totalRead < length)
        {
            int read = stream.Read(buffer, totalRead, length - totalRead);
            if (read == 0) return false; // Stream ditutup
            totalRead += read;
        }
        return true;
    }

    private int ReadInt32BigEndian(byte[] buffer, int offset)
    {
        if (BitConverter.IsLittleEndian)
        {
            byte[] temp = new byte[4];
            temp[0] = buffer[offset + 3];
            temp[1] = buffer[offset + 2];
            temp[2] = buffer[offset + 1];
            temp[3] = buffer[offset];
            return BitConverter.ToInt32(temp, 0);
        }
        else
        {
            return BitConverter.ToInt32(buffer, offset);
        }
    }

    private void CloseConnection()
    {
        if (stream != null) { stream.Close(); stream = null; }
        if (client != null) { client.Close(); client = null; }
    }

    void OnDestroy()
    {
        isRunning = false;
        CloseConnection();
        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Join(500);
        }
    }
}
