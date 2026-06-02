List<stand> datastand = new List<stand>()
{
    new StandOutdoor("Outdoor-1", 400000),
    new StandOutdoor("Outdoor-2", 500000),
    new StandIndoor("Indoor-1", 700000),
    new StandIndoor("Indoor-2", 800000),
    new StandPremium("Premium-1", 1800000),
    new StandPremium("Premium-2", 2000000)
    };

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Moklet Expo Management Center ===");
    Console.WriteLine("Daftar Stand Tersedia");
    foreach (var stand in datastand)
    {
        stand.TampilInfo();
    }
    Console.WriteLine("1.Sewa Stand\n2.Akhiri Sewa Stand\n3.keluar");
    Console.Write("Pilihan: ");
    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("Nama Stand Yang Disewa: ");
        string stand_sewa = Console.ReadLine();

        var cariStand = datastand.FirstOrDefault(ck => string.Equals(stand_sewa, ck.namaStand, StringComparison.OrdinalIgnoreCase));

        if (cariStand == null)
        {
            Console.WriteLine($"Stand Tidak Ditemukan");
        }
        else if (!cariStand.IsAvailable)
        {
            Console.WriteLine($"\n Stand dengan nama '{stand_sewa}' tidak tersedia");
        }
        else if (cariStand.IsAvailable)
        {
            Console.WriteLine($"Stand Ditemukan: {cariStand.namaStand} | Rp {cariStand.hargaSewaPerHari} / hari");

            Console.Write("Input Jumlah Hari: ");
            int hari = int.Parse(Console.ReadLine());

            double totalsewa = cariStand.HitungTotal(hari);

            Console.Write($"Total Pembayaran Sewa: Rp {totalsewa}");

            cariStand.UbahStatus();
        }
        else
        {
            Console.WriteLine($"\n Stand dengan nama '{stand_sewa}' tersedia");
        }
    }

    else if (pilihan == "2")
    {
        Console.Write("Nama Stand Yang akan diakhiri: ");
        string stand_akhir = Console.ReadLine();

        var cariStand = datastand.FirstOrDefault(ck => string.Equals(stand_akhir, ck.namaStand, StringComparison.OrdinalIgnoreCase));

        if (cariStand == null)
        {
            Console.WriteLine($"Stand tidak ditemukan");
        }
        else if (cariStand.IsAvailable)
        {
            Console.WriteLine("Stand Masih Belum Disewa");
        }
        else if (!cariStand.IsAvailable)
        {
            cariStand.UbahStatus();
            Console.WriteLine($"Sewa Stand '{cariStand.namaStand}' Berhasil Diakhiri");
        }
    }
    else if (pilihan == "3")
    {
        Console.WriteLine("Terima Kasih...");
        break;
    }
    else
    {
        Console.WriteLine("\nPilihan Invalid");
    }
    Console.WriteLine("\nTekan Enter untuk mengulang");
    Console.ReadLine();
}
class stand
{
    protected string _namaStand;
    protected double _hargaSewaPerHari;
    protected bool _IsAvailable;

    public stand(string namaStand, double hargaSewaPerHari)
    {
        _namaStand = namaStand;
        _hargaSewaPerHari = hargaSewaPerHari;
        _IsAvailable = true;
    }

    public string namaStand
    {
        get { return _namaStand; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Nama stand tidak boleh kosong.");
            }
            else
            {
                _namaStand = value;
            }
        }
    }

    public double hargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Harga sewa per hari tidak boleh negatif.");
            }
            else
            {
                _hargaSewaPerHari = value;
            }
        }
    }

    public bool IsAvailable
    {
        get { return _IsAvailable; }
    }

    public void TampilInfo()
    {
        string status = _IsAvailable ? "tersedia" : "tidak tersedia";
        Console.WriteLine($"{_namaStand} \t | Rp {_hargaSewaPerHari} / hari \t| {status} ");
    }

    public void UbahStatus()
    {
        _IsAvailable = !_IsAvailable;
    }

    public virtual double HitungTotal(int jumlahHari)
    {
        return hargaSewaPerHari * jumlahHari;
    }

}

class StandOutdoor : stand
{
    protected double _biayaTenda;

    public StandOutdoor(string namaStand, double hargaSewaPerHari) : base(namaStand, hargaSewaPerHari)
    {
        _biayaTenda = 75000;
    }
    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + (_biayaTenda * jumlahHari);
    }
}

class StandIndoor : stand
{
    protected double _biayaListrik;

    public StandIndoor(string namaStand, double hargaSewaPerHari) : base(namaStand, hargaSewaPerHari)
    {
        _biayaListrik = 100000;
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + (_biayaListrik * jumlahHari);
    }
}

class StandPremium : stand
{
    protected double _biayaKeamanan;

    public StandPremium(string namaStand, double hargaSewaPerHari) : base(namaStand, hargaSewaPerHari)
    {
        _biayaKeamanan = 300000;
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + (_biayaKeamanan * jumlahHari);
    }
}