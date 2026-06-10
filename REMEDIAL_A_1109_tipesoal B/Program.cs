using System;
using System.Collections.Generic;

abstract class PesananKopi
{
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

    public PesananKopi(string namaPelanggan, string nomorAntrian, string menuKopi)
    {
        this.namaPelanggan = namaPelanggan;
        this.nomorAntrian = nomorAntrian;
        this.menuKopi = menuKopi;
    }

    public string NamaPelanggan { get => namaPelanggan; set => namaPelanggan = value; }
    public string NomorAntrian { get => nomorAntrian; set => nomorAntrian = value; }
    public string MenuKopi { get => menuKopi; set => menuKopi = value; }

    public abstract double HitungTotalBayar();

    // Metode umum:
    public void TampilInfo()
    {
        Console.WriteLine($"Nama: {namaPelanggan} | No: {nomorAntrian} | Menu: {menuKopi}");
        Console.WriteLine($"Total: Rp {(long)HitungTotalBayar()}");
    }
}

// INHERITANCE
class PesananDineIn : PesananKopi
{
    private int jumlahCup;
    private double hargaPerCup;

    public PesananDineIn(string namaPelanggan, string nomorAntrian,
                         string menuKopi, int jumlahCup, double hargaPerCup)
        : base(namaPelanggan, nomorAntrian, menuKopi)
    {
        this.jumlahCup = jumlahCup;
        this.hargaPerCup = hargaPerCup;
    }

    // POLYMORPHISM
    public override double HitungTotalBayar()
    {
        return jumlahCup * hargaPerCup;
    }
}

class PesananTakeAway : PesananKopi
{
    private int jumlahCup;
    private double hargaPerCup;
    private double biayaKemasan;

    public int JumlahCup => jumlahCup;
    public double BiayaKemasan => biayaKemasan;

    public PesananTakeAway(string namaPelanggan, string nomorAntrian,
                           string menuKopi, int jumlahCup,
                           double hargaPerCup, double biayaKemasan)
        : base(namaPelanggan, nomorAntrian, menuKopi)
    {
        this.jumlahCup = jumlahCup;
        this.hargaPerCup = hargaPerCup;
        this.biayaKemasan = biayaKemasan;
    }

    // POLYMORPHISM
    public override double HitungTotalBayar()
    {
        return (jumlahCup * hargaPerCup) + biayaKemasan;
    }
}

// RiwayatTransaksi
class RiwayatTransaksi
{
    private string jenisPesanan;
    private int jumlahCup;
    private DateTime tanggalBeli;

    public RiwayatTransaksi(string jenisPesanan, int jumlahCup, DateTime tanggalBeli)
    {
        this.jenisPesanan = jenisPesanan;
        this.jumlahCup = jumlahCup;
        this.tanggalBeli = tanggalBeli;
    }

    public void CetakRiwayat(int nomor)
    {
        Console.WriteLine($"{nomor}. {jenisPesanan} | {jumlahCup} cup | {tanggalBeli:dd-MM-yyyy}");
    }
}

// Composition
class KasirOOPCoffee
{
    private PesananKopi pesanan;
    private List<RiwayatTransaksi> riwayat = new List<RiwayatTransaksi>();

    public KasirOOPCoffee(PesananKopi pesanan)
    {
        this.pesanan = pesanan;
    }

    public void TambahTransaksi(string jenisPesanan, int jumlahCup, DateTime tanggal)
    {
        riwayat.Add(new RiwayatTransaksi(jenisPesanan, jumlahCup, tanggal));
    }

    public void CetakRiwayat()
    {
        pesanan.TampilInfo();
        for (int i = 0; i < riwayat.Count; i++)
        {
            riwayat[i].CetakRiwayat(i + 1);
        }
    }
}

// MAIN
class OOPCoffee
{
    static void Main(string[] args)
    {
        // Take Away
        PesananTakeAway pesanan1 = new PesananTakeAway(
            "Rapli", "A01", "Taro Milk",
            2,       // jumlahCup
            25000,   // hargaPerCup
            3000     // biayaKemasan
        );

        KasirOOPCoffee kasir1 = new KasirOOPCoffee(pesanan1);
        kasir1.TambahTransaksi("Take Away", 2, new DateTime(2025, 10, 11));
        kasir1.CetakRiwayat();

        Console.WriteLine();

        // Dine In
        PesananDineIn pesanan2 = new PesananDineIn(
            "Wawa", "B02", "Matcha Latte",
            3,      // jumlahCup
            20000   // hargaPerCup
        );

        KasirOOPCoffee kasir2 = new KasirOOPCoffee(pesanan2);
        kasir2.TambahTransaksi("Dine In", 3, DateTime.Today);
        kasir2.CetakRiwayat();

        Console.ReadKey(); //
    }
}