import random
from abc import ABC, abstractmethod

class KuantumCokusuException(Exception): pass
class IKritik(ABC):
    @abstractmethod
    def acilDurumSogutmasi(self): pass

class KuantumNesnesi(ABC):
    def __init__(self, id, st, tehlike):
        self.ID = id; self._st = st; self.Tehlike = tehlike
    @property
    def Stabilite(self): return self._st
    @Stabilite.setter
    def Stabilite(self, v):
        if v<=0: 
            self._st=0; raise KuantumCokusuException(self.ID)
        if v>100: self._st=100
        else: self._st=v
    @abstractmethod
    def AnalizEt(self): pass
    def Durum(self): return str(self.ID)+" "+str(self.Stabilite)

class VeriPaketi(KuantumNesnesi):
    def __init__(self, i): super().__init__(i, 100, 1)
    def AnalizEt(self):
        self.Stabilite -= 5; print("okundu")

class KaranlikMadde(KuantumNesnesi, IKritik):
    def __init__(self, i): super().__init__(i, 100, 5)
    def AnalizEt(self): self.Stabilite -= 15
    def acilDurumSogutmasi(self):
        self.Stabilite+=50; print("sogudu")

class AntiMadde(KuantumNesnesi, IKritik):
    def __init__(self, i): super().__init__(i, 100, 10)
    def AnalizEt(self):
        self.Stabilite -= 25; print("evren titriyor")
    def acilDurumSogutmasi(self):
        self.Stabilite+=50; print("sogudu")

def main():
    liste = []
    print("basladi")
    while True:
        try:
            print("1-ekle 2-liste 3-analiz 4-sogut 5-cik")
            x = input("sec: ")
            if x=="1":
                r = random.randint(1,3)
                nm = "Nesne"+str(random.randint(10,99))
                if r==1: o=VeriPaketi(nm)
                elif r==2: o=KaranlikMadde(nm)
                else: o=AntiMadde(nm)
                liste.append(o)
                print("eklendi")
            elif x=="2":
                for i in liste: print(i.Durum())
            elif x=="3":
                ii = input("id: ")
                for k in liste:
                    if k.ID == ii: k.AnalizEt(); print(k.Stabilite)
            elif x=="4":
                ii = input("id: ")
                for k in liste:
                    if k.ID == ii:
                        if isinstance(k, IKritik): k.acilDurumSogutmasi()
                        else: print("sogumaz bu")
            elif x=="5": break
        except KuantumCokusuException:
            print("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR..."); break
        except: pass

main()