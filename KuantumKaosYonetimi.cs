using System;
using System.Collections.Generic;

// hata sınıfı
class KuantumCokusuException : Exception {
    public KuantumCokusuException(string s) : base("PATLADI: " + s) { }
}

interface IKritik { void AcilDurumSogutmasi(); }

abstract class KuantumNesnesi {
    public string ID { get; set; }
    private double _s; // stabilite
    public int TehlikeSeviyesi { get; set; }

    public double Stabilite {
        get { return _s; }
        set {
            if (value <= 0) { _s = 0; throw new KuantumCokusuException(ID); }
            if (value > 100) _s = 100;
            else _s = value;
        }
    }
    public KuantumNesnesi(string id, double s, int t) {
        ID = id; _s = s; TehlikeSeviyesi = t;
    }
    public abstract void AnalizEt();
    public string DurumBilgisi() { return ID + " " + Stabilite + " " + TehlikeSeviyesi; }
}

class VeriPaketi : KuantumNesnesi {
    public VeriPaketi(string id) : base(id, 100, 1) { }
    public override void AnalizEt() {
        Stabilite -= 5;
        Console.WriteLine("veri okundu");
    }
}

class KaranlikMadde : KuantumNesnesi, IKritik {
    public KaranlikMadde(string id) : base(id, 100, 5) { }
    public override void AnalizEt() { Stabilite -= 15; }
    public void AcilDurumSogutmasi() {
        Stabilite += 50; Console.WriteLine("sogudu");
    }
}

class AntiMadde : KuantumNesnesi, IKritik {
    public AntiMadde(string id) : base(id, 100, 10) { }
    public override void AnalizEt() {
        Stabilite -= 25;
        Console.WriteLine("Evren titriyor dikkat...");
    }
    public void AcilDurumSogutmasi() { Stabilite += 50; Console.WriteLine("sogudu"); }
}

class Program {
    static void Main(string[] args) {
        List<KuantumNesnesi> liste = new List<KuantumNesnesi>();
        Random r = new Random();
        Console.WriteLine("Basladi...");

        while (true) {
            try {
                Console.WriteLine("\n1-Ekle 2-Listele 3-Analiz 4-Sogut 5-Cikis");
                string sec = Console.ReadLine();

                if (sec == "1") {
                    int z = r.Next(1, 4);
                    string ad = "ID-" + r.Next(100, 999);
                    if (z == 1) liste.Add(new VeriPaketi(ad));
                    if (z == 2) liste.Add(new KaranlikMadde(ad));
                    if (z == 3) liste.Add(new AntiMadde(ad));
                    Console.WriteLine("eklendi " + ad);
                }
                else if (sec == "2") {
                    foreach (var k in liste) Console.WriteLine(k.DurumBilgisi());
                }
                else if (sec == "3") {
                    Console.Write("id ver: ");
                    string i = Console.ReadLine();
                    bool buldu = false;
                    foreach(var k in liste){
                        if(k.ID == i){ k.AnalizEt(); Console.WriteLine("kalan: "+k.Stabilite); buldu=true;}
                    }
                    if(!buldu) Console.WriteLine("yok boyle bisey");
                }
                else if (sec == "4") {
                    Console.Write("id ver: ");
                    string i = Console.ReadLine();
                    var nesne = liste.Find(x => x.ID == i);
                    if(nesne != null){
                        if(nesne is IKritik) ((IKritik)nesne).AcilDurumSogutmasi();
                        else Console.WriteLine("bu sogumaz ki");
                    }
                }
                else if (sec == "5") break;
            }
            catch (KuantumCokusuException ke) {
                Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR..."); 
                break;
            }
        }
    }
}