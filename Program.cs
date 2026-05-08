using System;
using System.Diagnostics.Contracts;

class Orang
{
    public string nama;
    public int umur;

    public Orang (string nama, int umur)
    {
        this.nama = nama;
        this.umur = umur;
    }

    public virtual void Aktivitas()
    {
        Console.WriteLine($"Orang ({this.nama}) tidak bisa apa apa");
    }

    public void InfoOrang()
    {
        Console.WriteLine("Nama : " +  nama);
        Console.WriteLine("Umur : " +  umur);
    }
}

class Siswa : Orang
{
    public string kelas;

    public Siswa(string nama, int umur, string kelas) : base(nama, umur)
    {
        this.kelas = kelas;
    }

    public void Belajar()
    {
        Console.WriteLine("Siswa sedang belajar");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"Siswa ({this.nama}) bisa belajar");
    }
}

class Guru : Orang
{
    public string mataPelajaran;

    public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
    {
        this.mataPelajaran = mataPelajaran;
    }

    public void Mengajar()
    {
        Console.WriteLine("Guru sedang mengajar");
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"Guru ({this.nama}) bisa mengajar");
    }
}

class SiswaSD : Siswa
{
    public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas)
    {

    }
    public void Main()
    {
        Console.WriteLine("Siswa sedang bermain");
    }
    public override void Aktivitas()
    {
        Console.WriteLine($"Siswa SD ({this.nama}) bisa belajar dan main");
    }
}

class SiswaSMA : Siswa
{
    public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas)
    {

    }
    public void UjianNasional()
    {
        Console.WriteLine("Siswa sedang melaksanakan ujian nasional");
    }
    public override void Aktivitas()
    {
        Console.WriteLine($"Siswa SMA ({this.nama}) bisa belajar dan ujian nasional");
    }
}

class GuruMatematika : Guru
{
    public GuruMatematika(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
    {

    }

    public void MengajarHitung()
    {
        Console.WriteLine("Guru sedang mengajar menghitung");
    }
    public override void Aktivitas()
    {
        Console.WriteLine($"Guru matematika ({this.nama}) bisa Mengajar Matematika");
    }
}

class GuruBahasa : Guru
{
    public GuruBahasa(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
    {

    }

    public void MengajarBahasa()
    {
        Console.WriteLine("Guru sedang mengajar bahasa");
    }
    public override void Aktivitas()
    {
        Console.WriteLine($"Guru bahasa ({this.nama}) bisa mengajar bahasa");
    }
}

class Sekolah
{
    public List<Orang> list = new List<Orang>();

    public void TambahOrang(Orang orangg)
    {
        list.Add(orangg);
    }

    public void DaftarOrang()
    {
        Console.WriteLine("Daftar orang: ");
        foreach (Orang isi in list) 
        {
            Console.WriteLine(isi.nama);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Sekolah sekolah1 = new Sekolah();
        Orang orang1 = new Orang("Herman", 20);
        Orang orang2 = new Orang("Supri", 21);
        Siswa siswa1 = new Siswa("Dyo", 100,"XII B");
        Guru guru1 = new Guru("Toni", 40, "IPA");
        SiswaSD siswa2 = new SiswaSD("Budi", 10, "4A");
        SiswaSMA siswa3 = new SiswaSMA("Daffa", 17, "XII A");
        GuruBahasa guru2 = new GuruBahasa("Gagas", 80, "Bahasa");
        GuruMatematika guru3 = new GuruMatematika("Agung", 40, "Matematika");
        sekolah1.TambahOrang(orang1);
        sekolah1.TambahOrang(orang2);
        sekolah1.TambahOrang(siswa1);
        sekolah1.TambahOrang(guru1);
        sekolah1.TambahOrang(siswa2);
        sekolah1.TambahOrang(siswa3);
        sekolah1.TambahOrang(guru2);
        sekolah1.TambahOrang(guru3);
        sekolah1.DaftarOrang();

        //Polymorphism
        Console.WriteLine("\nContoh Polymorphism");
        orang1.Aktivitas();
        siswa1.Aktivitas();
        guru1.Aktivitas();
        guru2.Aktivitas();

        Console.WriteLine("");
        siswa3.UjianNasional();
        guru3.MengajarHitung();
        Console.WriteLine("Nama : " + guru3.nama + "\nUmur : " + guru3.umur + "\nMata Pelajaran : " + guru3.mataPelajaran);
        Orang orang3 = new SiswaSD("Sam", 10, "4A");
        orang3.Aktivitas();

    }
}