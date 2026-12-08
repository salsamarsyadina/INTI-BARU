namespace Inti.Constants;

public static class Peran
{
    public const string Admin = "Admin";
    public const string Pengguna = "Pengguna";
    public const string Pengawas = "Pengawas";

    public static readonly string[] All = [Admin, Pengguna, Pengawas];
}

public static class StatusPengajuan
{
    public const string Diajukan = "Diajukan";
    public const string Diserahkan = "Diserahkan";
    public const string Ditolak = "Ditolak";

    public static readonly string[] All = [Diajukan, Diserahkan, Ditolak];
}

public static class JenisSumber
{
    public const string Kontrak = "Kontrak";
    public const string PembelianAset = "Pembelian Aset";

    public static readonly string[] All = [Kontrak, PembelianAset];
}

public static class SatuanBarang
{
    public const string Unit = "Unit";
    public const string Meter = "Meter";
    public const string Pcs = "Pcs";
    public const string Roll = "Roll";
    public const string Set = "Set";

    public static readonly string[] All = [Unit, Meter, Pcs, Roll, Set];
}

public static class JenisTransaksi
{
    public const string Masuk = "Masuk";
    public const string Keluar = "Keluar";
}

public static class AppConfig
{
    public const string AppName = "INTI";
    public const string AppFullName = "Inventaris Aset Teknologi Informasi";
    public const string UnitName = "Bagian Teknologi Informasi, PT Pertamina Patra Niaga Refinery Unit III Plaju";
    public const string TimeZoneId = "SE Asia Standard Time"; // WIB (UTC+7)
}

