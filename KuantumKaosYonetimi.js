const readline = require('readline');
const rl = readline.createInterface({input: process.stdin, output: process.stdout});
const sor = (q) => new Promise((r) => rl.question(q, r));

class KuantumCokusuException extends Error {
    constructor(id) { super("PATLADI "+id); this.name="KuantumCokusuException"; }
}

class KuantumNesnesi {
    constructor(id, s, t) {
        if(this.constructor==KuantumNesnesi) throw new Error("soyut bu");
        this.id=id; this._s=s; this.tehlike=t;
    }
    get stabilite(){ return this._s; }
    set stabilite(v){
        if(v<=0){ this._s=0; throw new KuantumCokusuException(this.id); }
        if(v>100) this._s=100; else this._s=v;
    }
    analizEt(){ throw new Error("implement et"); }
    bilgi(){ return this.id+" "+this.stabilite; }
}

class VeriPaketi extends KuantumNesnesi {
    constructor(i){ super(i,100,1); }
    analizEt(){ this.stabilite-=5; console.log("okundu"); }
}
class KaranlikMadde extends KuantumNesnesi {
    constructor(i){ super(i,100,5); }
    analizEt(){ this.stabilite-=15; }
    acilDurumSogutmasi(){ this.stabilite+=50; console.log("sogudu"); }
}
class AntiMadde extends KuantumNesnesi {
    constructor(i){ super(i,100,10); }
    analizEt(){ this.stabilite-=25; console.log("titriyor"); }
    acilDurumSogutmasi(){ this.stabilite+=50; console.log("sogudu"); }
}

async function basla() {
    var liste = [];
    console.log("basladi");
    while(true){
        try{
            var sec = await sor("1-ekle 2-liste 3-analiz 4-sogut 5-cik: ");
            if(sec=="1"){
                var r = Math.floor(Math.random()*3);
                var ad = "n-"+Math.floor(Math.random()*100);
                var o;
                if(r==0) o=new VeriPaketi(ad);
                if(r==1) o=new KaranlikMadde(ad);
                if(r==2) o=new AntiMadde(ad);
                liste.push(o); console.log("eklendi");
            }
            if(sec=="2") liste.forEach(x=>console.log(x.bilgi()));
            if(sec=="3"){
                var i = await sor("id: ");
                var b = liste.find(x=>x.id==i);
                if(b) b.analizEt(); 
            }
            if(sec=="4"){
                var i = await sor("id: ");
                var b = liste.find(x=>x.id==i);
                if(b){
                    if(b.acilDurumSogutmasi) b.acilDurumSogutmasi();
                    else console.log("hata");
                }
            }
            if(sec=="5") process.exit(0);

        } catch(e) {
            if(e.name=="KuantumCokusuException"){
                console.log("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR..."); process.exit(1);
            }
        }
    }
}
basla();