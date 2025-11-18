using System;
using MySql.Data.MySqlClient;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        bool exit = false;
        do
        {
            Console.WriteLine("====================================");
            Console.WriteLine("| No |   SISTEM PARKIR KENDARAAN   |");
            Console.WriteLine("====================================");
            Console.WriteLine("| 1  | Lihat Daftar Kendaraan      |");
            Console.WriteLine("| 2  | Kendaraan Masuk             |");
            Console.WriteLine("| 3  | Kendaraan Keluar            |");
            Console.WriteLine("| 4  | Tambah Data Kendaraan       |");
            Console.WriteLine("| 5  | Edit Data Kendaraan         |");
            Console.WriteLine("| 6  | Hapus Data Kendaraan        |");
            Console.WriteLine("| 7  | Laporan Parkir              |");
            Console.WriteLine("| 8  | Filter Data Kendaraan       |");
            Console.WriteLine("| 0  | Keluar                      |");
            Console.WriteLine("====================================");
            Console.Write("Masukkan Pilihan Anda: ");

            if (int.TryParse(Console.ReadLine(), out int pilihan))
            {
                switch (pilihan)
                {
                    case 1:
                        LihatDaftarKendaraan();
                        break;
                    case 2:
                        KendaraanMasuk();
                        break;
                    case 3:
                        KendaraanKeluar();
                        break;
                    case 4:
                        TambahKendaraan();
                        break;
                    case 5:
                        EditDataKendaraan();
                        break;
                    case 6:
                        HapusDataKendaraan();
                        break;
                    case 7:
                        LaporanParkir();
                        break;
                    case 8:
                        FilterDataKendaraan();
                        break;
                    case 0:
                        Console.WriteLine("Terima kasih telah menggunakan sistem parkir!");
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak valid!");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nTekan Enter untuk kembali ke menu utama...");
                    Console.ReadLine();
                }
            }
            else
            {
                Console.WriteLine("Input tidak valid, harap masukkan angka!");
            }
        } while (!exit);
    }

    static string connectionString = "Server=localhost;Database=db_parkir;Uid=root;Pwd=;";

    // === HEADER TABEL ===
    static void HeaderKendaraan()
    {
        Console.WriteLine("==================================================================================================");
        Console.WriteLine("| ID | Plat Nomor   | Jenis     | Status    |");
        Console.WriteLine("==================================================================================================");
    }

    static void HeaderLaporan()
    {
        Console.WriteLine("=================================================================================================================");
        Console.WriteLine("| ID | Plat Nomor   | Waktu Masuk           | Waktu Keluar          | Durasi (Jam) | Biaya Parkir |");
        Console.WriteLine("=================================================================================================================");
    }


    static void LihatDaftarKendaraan()
    {
        HeaderKendaraan();
        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM kendaraan";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                {
                    Console.WriteLine("Tidak ada kendaraan yang terdaftar.");
                }
                else
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"| {reader["id_kendaraan"],-2} | {reader["plat_nomor"],-12} | {reader["jenis"],-9} | {reader["status"],-9} |");
                    }
                }
                Console.WriteLine("==================================================================================================");
                reader.Close();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex.Message);
        }
    }


    static void KendaraanMasuk()
    {
        Console.WriteLine("=== Kendaraan Masuk ===");

        Console.Write("Masukkan Plat Nomor: ");
        string plat = Console.ReadLine();

        Console.Write("Masukkan Jenis Kendaraan (Mobil/Motor): ");
        string jenis = Console.ReadLine();

        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // Cek apakah kendaraan sudah terdaftar
                string check = "SELECT id_kendaraan FROM kendaraan WHERE plat_nomor = @plat";
                MySqlCommand cmdCheck = new MySqlCommand(check, conn);
                cmdCheck.Parameters.AddWithValue("@plat", plat);
                object result = cmdCheck.ExecuteScalar();

                int idKendaraan;
                if (result == null)
                {
                    string insert = "INSERT INTO kendaraan (plat_nomor, jenis, status) VALUES (@plat, @jenis, 'Masuk')";
                    MySqlCommand cmdInsert = new MySqlCommand(insert, conn);
                    cmdInsert.Parameters.AddWithValue("@plat", plat);
                    cmdInsert.Parameters.AddWithValue("@jenis", jenis);
                    cmdInsert.ExecuteNonQuery();

                    idKendaraan = (int)cmdInsert.LastInsertedId;
                }
                else
                {
                    idKendaraan = Convert.ToInt32(result);
                    string update = "UPDATE kendaraan SET status='Masuk' WHERE id_kendaraan=@id";
                    MySqlCommand cmdUpdate = new MySqlCommand(update, conn);
                    cmdUpdate.Parameters.AddWithValue("@id", idKendaraan);
                    cmdUpdate.ExecuteNonQuery();
                }

                string insertParkir = "INSERT INTO parkir (id_kendaraan, waktu_masuk) VALUES (@id, NOW())";
                MySqlCommand cmdParkir = new MySqlCommand(insertParkir, conn);
                cmdParkir.Parameters.AddWithValue("@id", idKendaraan);
                cmdParkir.ExecuteNonQuery();

                Console.WriteLine("Kendaraan berhasil dicatat masuk.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex.Message);
        }
    }


    static void KendaraanKeluar()
    {
        Console.WriteLine("=== Kendaraan Keluar ===");
        Console.Write("Masukkan Plat Nomor Kendaraan: ");
        string plat = Console.ReadLine();

        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT p.id_parkir, p.waktu_masuk, k.id_kendaraan 
                                FROM parkir p 
                                JOIN kendaraan k ON p.id_kendaraan = k.id_kendaraan 
                                WHERE k.plat_nomor = @plat AND p.waktu_keluar IS NULL";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@plat", plat);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int idParkir = Convert.ToInt32(reader["id_parkir"]);
                    int idKendaraan = Convert.ToInt32(reader["id_kendaraan"]);
                    DateTime waktuMasuk = Convert.ToDateTime(reader["waktu_masuk"]);
                    reader.Close();

                    DateTime waktuKeluar = DateTime.Now;
                    TimeSpan durasi = waktuKeluar - waktuMasuk;
                    double jam = Math.Ceiling(durasi.TotalHours);
                    double biaya = jam * 3000; // 3000 per jam

                    string updateParkir = "UPDATE parkir SET waktu_keluar = @keluar, biaya = @biaya WHERE id_parkir = @id";
                    MySqlCommand cmdUpdate = new MySqlCommand(updateParkir, conn);
                    cmdUpdate.Parameters.AddWithValue("@keluar", waktuKeluar);
                    cmdUpdate.Parameters.AddWithValue("@biaya", biaya);
                    cmdUpdate.Parameters.AddWithValue("@id", idParkir);
                    cmdUpdate.ExecuteNonQuery();

                    string updateStatus = "UPDATE kendaraan SET status='Keluar' WHERE id_kendaraan=@id";
                    MySqlCommand cmdStatus = new MySqlCommand(updateStatus, conn);
                    cmdStatus.Parameters.AddWithValue("@id", idKendaraan);
                    cmdStatus.ExecuteNonQuery();

                    Console.WriteLine($"Durasi Parkir: {jam} jam");
                    Console.WriteLine($"Total Biaya: Rp {biaya:N0}");
                    Console.WriteLine("Kendaraan berhasil keluar.");
                }
                else
                {
                    Console.WriteLine("Kendaraan tidak ditemukan atau sudah keluar.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex.Message);
        }
    }


    static void TambahKendaraan()
    {
        Console.WriteLine("=== Tambah Data Kendaraan ===");
        Console.Write("Plat Nomor: ");
        string plat = Console.ReadLine();

        Console.Write("Jenis Kendaraan: ");
        string jenis = Console.ReadLine();

        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO kendaraan (plat_nomor, jenis, status) VALUES (@plat, @jenis, 'Keluar')";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@plat", plat);
                cmd.Parameters.AddWithValue("@jenis", jenis);
                cmd.ExecuteNonQuery();

                Console.WriteLine("Data kendaraan berhasil ditambahkan.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex.Message);
        }
    }


    static void EditDataKendaraan()
    {
        Console.WriteLine("=== Edit Data Kendaraan ===");
        LihatDaftarKendaraan();
        Console.Write("Masukkan ID Kendaraan: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Masukkan Jenis Baru: ");
        string jenis = Console.ReadLine();

        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE kendaraan SET jenis=@jenis WHERE id_kendaraan=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@jenis", jenis);
                cmd.Parameters.AddWithValue("@id", id);
                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                    Console.WriteLine("Data kendaraan berhasil diperbarui.");
                else
                    Console.WriteLine("Data tidak ditemukan.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex.Message);
        }
    }


    static void HapusDataKendaraan()
    {
        Console.WriteLine("=== Hapus Data Kendaraan ===");
        LihatDaftarKendaraan();
        Console.Write("Masukkan ID Kendaraan: ");
        int id = int.Parse(Console.ReadLine());

        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM kendaraan WHERE id_kendaraan=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                Console.WriteLine("Data kendaraan berhasil dihapus.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex.Message);
        }
    }


    static void LaporanParkir()
    {
        Console.WriteLine("=== Laporan Parkir ===");
        HeaderLaporan();

        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT p.id_parkir, k.plat_nomor, p.waktu_masuk, p.waktu_keluar, p.biaya
                                FROM parkir p JOIN kendaraan k ON p.id_kendaraan = k.id_kendaraan";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    DateTime masuk = Convert.ToDateTime(reader["waktu_masuk"]);
                    DateTime? keluar = reader["waktu_keluar"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(reader["waktu_keluar"]);
                    double jam = keluar.HasValue ? Math.Ceiling((keluar.Value - masuk).TotalHours) : 0;

                    Console.WriteLine($"| {reader["id_parkir"],-2} | {reader["plat_nomor"],-12} | {masuk,-20} | {keluar,-20} | {jam,-11} | Rp {reader["biaya"],-10} |");
                }

                Console.WriteLine("=================================================================================================================\n");
                reader.Close();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex.Message);
        }
    }


    static void FilterDataKendaraan()
    {
        Console.WriteLine("=== Filter Data Kendaraan ===");
        Console.WriteLine("1. Berdasarkan Jenis");
        Console.WriteLine("2. Berdasarkan Status");
        Console.Write("Pilih: ");

        if (int.TryParse(Console.ReadLine(), out int pilihan))
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "";
                    MySqlCommand cmd = null;

                    switch (pilihan)
                    {
                        case 1:
                            Console.Write("Masukkan Jenis Kendaraan (Mobil/Motor): ");
                            string jenis = Console.ReadLine();
                            query = "SELECT * FROM kendaraan WHERE jenis LIKE @jenis";
                            cmd = new MySqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@jenis", "%" + jenis + "%");
                            break;
                        case 2:
                            Console.Write("Masukkan Status (Masuk/Keluar): ");
                            string status = Console.ReadLine();
                            query = "SELECT * FROM kendaraan WHERE status = @status";
                            cmd = new MySqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@status", status);
                            break;
                        default:
                            Console.WriteLine("Pilihan tidak valid.");
                            return;
                    }

                    HeaderKendaraan();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Console.WriteLine($"| {reader["id_kendaraan"],-2} | {reader["plat_nomor"],-12} | {reader["jenis"],-9} | {reader["status"],-9} |");
                    }

                    Console.WriteLine("==================================================================================================");
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Terjadi kesalahan: " + ex.Message);
            }
        }
    }
}
