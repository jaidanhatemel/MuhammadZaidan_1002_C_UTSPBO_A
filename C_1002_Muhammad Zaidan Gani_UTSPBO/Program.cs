using System;
using System.Collections.Generic;

namespace OOPRideApp
{
    public abstract class PesananTransportasi
    {
        private string namaPenumpang;
        private string idPesanan;
        private string lokasiTujuan;

        public string NamaPenumpang
        {
            get { return namaPenumpang; }
            set { namaPenumpang = value; }
        }

        public string IdPesanan
        {
            get { return idPesanan; }
            set { idPesanan = value; }
        }

        public string LokasiTujuan
        {
            get { return lokasiTujuan; }
            set { lokasiTujuan = value; }
        }

        public void TampilInfo()
        {
            Console.WriteLine($"Nama: {NamaPenumpang} | ID: {IdPesanan} | Tujuan: {LokasiTujuan}");
        }

        public abstract double HitungTarif(double jarakKm);
    }

    public class LayananMobil : PesananTransportasi
    {
        public double TarifPerKm { get; set; }
        public double BiayaTol { get; set; }

        public override double HitungTarif(double jarakKm)
        {
            return (jarakKm * TarifPerKm) + BiayaTol;
        }
    }

    public class RiwayatPerjalanan
    {
        public string JenisLayanan { get; set; }
        public double JarakKm { get; set; }
        public DateTime TanggalPesan { get; set; }

        public void CetakRiwayat(int nomor)
        {
            Console.WriteLine($"{nomor}. {JenisLayanan} | {JarakKm} km | {TanggalPesan:dd-MM-yyyy}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<RiwayatPerjalanan> daftarRiwayat = new List<RiwayatPerjalanan>();

            LayananMobil pesananMobil = new LayananMobil
            {
                NamaPenumpang = "Budi",
                IdPesanan = "TRX01",
                LokasiTujuan = "Stasiun",
                TarifPerKm = 6000,
                BiayaTol = 5000
            };

            pesananMobil.TampilInfo();
            double totalMobil = pesananMobil.HitungTarif(10);
            Console.WriteLine($"Total: Rp {totalMobil}");

            daftarRiwayat.Add(new RiwayatPerjalanan
            {
                JenisLayanan = "Mobil",
                JarakKm = 10,
                TanggalPesan = new DateTime(2025, 10, 10)
            });

            for (int i = 0; i < daftarRiwayat.Count; i++)
            {
                daftarRiwayat[i].CetakRiwayat(i + 1);
            }
        }
    }
}
