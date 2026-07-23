import cv2
import mediapipe as mp
import socket
import struct
import time
import numpy as np
import sys

# Cek apakah dijalankan dalam mode debug visual
SHOW_DEBUG_WINDOW = "--debug" in sys.argv


# Konfigurasi Socket
HOST = '127.0.0.1'
PORT = 5005

# Inisialisasi MediaPipe Hands
mp_hands = mp.solutions.hands
hands = mp_hands.Hands(
    static_image_mode=False,
    max_num_hands=1,
    min_detection_confidence=0.5,
    min_tracking_confidence=0.5
)

def start_server():
    server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    server_socket.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    server_socket.bind((HOST, PORT))
    server_socket.listen(1)
    print(f"=== Server TCP berjalan di {HOST}:{PORT}. Menunggu koneksi dari Unity... ===")

    cap = cv2.VideoCapture(0)
    if not cap.isOpened():
        print("Error: Tidak dapat mengakses webcam!")
        return

    # Set resolusi webcam agar tidak terlalu berat
    cap.set(cv2.CAP_PROP_FRAME_WIDTH, 640)
    cap.set(cv2.CAP_PROP_FRAME_HEIGHT, 480)

    try:
        while True:
            client_socket, client_address = server_socket.accept()
            print(f"Koneksi terhubung dari: {client_address}")

            while cap.isOpened():
                success, image = cap.read()
                if not success:
                    print("Gagal membaca frame webcam.")
                    break

                # Flip horizontal agar seperti cermin
                image = cv2.flip(image, 1)

                # Konversi BGR ke RGB untuk MediaPipe
                image_rgb = cv2.cvtColor(image, cv2.COLOR_BGR2RGB)
                results = hands.process(image_rgb)

                # Siapkan data hand landmarks (21 joints, masing-masing X, Y, Z)
                hand_detected = 0
                landmarks_data = bytearray(21 * 3 * 4) # 21 joints * 3 float * 4 bytes = 252 bytes

                if results.multi_hand_landmarks:
                    hand_detected = 1
                    hand_landmarks = results.multi_hand_landmarks[0]
                    
                    # Isi data koordinat landmark
                    idx = 0
                    for lm in hand_landmarks.landmark:
                        # Kemas koordinat sebagai float (4 bytes)
                        # X: 0.0 - 1.0 (kiri ke kanan)
                        # Y: 0.0 - 1.0 (atas ke bawah)
                        # Z: kedalaman relatif
                        struct.pack_into('fff', landmarks_data, idx * 12, lm.x, lm.y, lm.z)
                        idx += 1

                # Kompres frame kamera menjadi JPEG dengan kualitas 50% untuk efisiensi
                # Perkecil ukuran gambar untuk menghemat bandwidth (misal: lebar 480px, tinggi proporsional)
                h, w, _ = image.shape
                target_w = 480
                target_h = int((target_w / w) * h)
                small_image = cv2.resize(image, (target_w, target_h))
                
                # Menggambar visualisasi jika dalam mode debug visual
                if SHOW_DEBUG_WINDOW:
                    debug_image = small_image.copy()
                    if results.multi_hand_landmarks:
                        mp.solutions.drawing_utils.draw_landmarks(
                            debug_image, 
                            results.multi_hand_landmarks[0], 
                            mp_hands.HAND_CONNECTIONS
                        )
                    cv2.imshow("ZenBlade AR Bridge (Press 'q' to quit)", debug_image)


                # Encode frame menjadi JPG
                _, jpeg_bytes = cv2.imencode('.jpg', small_image, [cv2.IMWRITE_JPEG_QUALITY, 50])
                jpeg_data = jpeg_bytes.tobytes()
                jpeg_len = len(jpeg_data)

                # Susun header paket
                # Format: 
                # - header_size (4 bytes) -> Total sisa bytes dalam paket ini
                # - hand_detected (1 byte) -> 1 jika terdeteksi, 0 jika tidak
                # - landmarks (252 bytes) -> Koordinat 21 landmarks
                # - jpeg_len (4 bytes) -> Panjang array byte gambar JPG
                # - jpeg_bytes -> Data gambar JPG
                data_body_len = 1 + 252 + 4 + jpeg_len
                header = struct.pack('!I', data_body_len)
                
                # Kirim data
                try:
                    # Kirim header
                    client_socket.sendall(header)
                    # Kirim body: hand_detected + landmarks + jpeg_len + jpeg_data
                    client_socket.sendall(struct.pack('!B', hand_detected))
                    client_socket.sendall(landmarks_data)
                    client_socket.sendall(struct.pack('!I', jpeg_len))
                    client_socket.sendall(jpeg_data)
                except (socket.error, ConnectionResetError) as e:
                    print("Unity terputus. Menunggu koneksi baru...")
                    client_socket.close()
                    break

                # Batasi loop ke ~30 FPS untuk menghemat CPU
                time.sleep(0.035)

                if SHOW_DEBUG_WINDOW:
                    if cv2.waitKey(1) & 0xFF == ord('q'):
                        print("Keluar dari program...")
                        raise KeyboardInterrupt


    except KeyboardInterrupt:
        print("\nMematikan server...")
    finally:
        cap.release()
        cv2.destroyAllWindows()
        server_socket.close()
        print("Server dihentikan.")

if __name__ == "__main__":
    start_server()
