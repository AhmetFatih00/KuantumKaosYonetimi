import java.util.*;

class KuantumCokusuException extends Exception {
    public KuantumCokusuException(String i) { super("PATLADI: " + i); }
}

interface IKritik { void acilDurumSogutmasi(); }

abstract class KuantumNesnesi {
    String id; double s; int tehlike;
    public KuantumNesnesi(String i, double st, int t) { id=i; s=st; tehlike=t; }
    
    public void setS(double val) throws KuantumCokusuException {
        if(val<=0) { s=0; throw new KuantumCokusuException(id); }
        if(val>100) s=100; else s=val;
    }
    public double getS(){return s;}
    public abstract void analizEt() throws KuantumCokusuException;
    public String durum() { return id+" "+s+" "+tehlike; }
}

class VeriPaketi extends KuantumNesnesi {
    public VeriPaketi(String i){ super(i,100,1); }
    public void analizEt() throws KuantumCokusuException { setS(getS()-5); System.out.println("okundu"); }
}

class KaranlikMadde extends KuantumNesnesi implements IKritik {
    public KaranlikMadde(String i){ super(i,100,5); }
    public void analizEt() throws KuantumCokusuException { setS(getS()-15); }
    public void acilDurumSogutmasi() { 
        try{ setS(getS()+50); System.out.println("sogudu"); } catch(Exception e){} 
    }
}

class AntiMadde extends KuantumNesnesi implements IKritik {
    public AntiMadde(String i){ super(i,100,10); }
    public void analizEt() throws KuantumCokusuException { setS(getS()-25); System.out.println("titriyor.."); }
    public void acilDurumSogutmasi() { 
        try{ setS(getS()+50); System.out.println("sogudu"); } catch(Exception e){} 
    }
}

public class Main {
    public static void main(String[] args) {
        ArrayList<KuantumNesnesi> l = new ArrayList<>();
        Scanner sc = new Scanner(System.in);
        Random r = new Random();
        System.out.println("basladi");

        while(true){
            try {
                System.out.println("1-Ekle 2-Listele 3-Analiz 4-Sogut 5-Cik");
                String c = sc.next();
                if(c.equals("1")) {
                    int tip = r.nextInt(3);
                    String ad = "N-"+r.nextInt(100);
                    if(tip==0) l.add(new VeriPaketi(ad));
                    if(tip==1) l.add(new KaranlikMadde(ad));
                    if(tip==2) l.add(new AntiMadde(ad));
                    System.out.println("eklendi");
                }
                else if(c.equals("2")){ for(KuantumNesnesi k : l) System.out.println(k.durum()); }
                else if(c.equals("3")){
                    System.out.print("id: "); String i = sc.next();
                    for(KuantumNesnesi k : l) if(k.id.equals(i)) k.analizEt();
                }
                else if(c.equals("4")){
                    System.out.print("id: "); String i = sc.next();
                    for(KuantumNesnesi k : l) {
                        if(k.id.equals(i)) {
                            if(k instanceof IKritik) ((IKritik)k).acilDurumSogutmasi();
                            else System.out.println("olmaz");
                        }
                    }
                }
                else if(c.equals("5")) break;
            } catch(KuantumCokusuException e) {
                System.out.println("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR..."); break;
            } catch(Exception e) {}
        }
    }
}