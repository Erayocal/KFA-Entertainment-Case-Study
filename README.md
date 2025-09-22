## 1. Genel Bilgi

Bu proje, 3D bir ortamda 2D sprite görselleri kullanılarak geliştirilmiş bir Tower Defense oyunudur. Temel oynanış ve performans odaklı özellikler aşağıda listelenmiştir.

## 2. Kullanılan Teknoloji

*   **Oyun Motoru:** Unity
*   **Unity Versiyonu:** 6000.0.24f1

## 3. Özellikler

Projede uygulanan ana özellikler:

*   **Karakter Kontrolü:** W+A+S+D tuşları ile 3D alanda karakter hareketi.
*   **Saldırı Mekanikleri:**
    *   Belirli menzile giren düşmanlara otomatik menzilli saldırı.
    *   "T" tuşu ile manuel saldırı tetikleme.
*   **Silah Sistemi:** "R" tuşu ile geçiş yapılabilen iki farklı silah:
    *   **Büyü Atışı:** Belirli aralıklarla sürekli büyü mermisi fırlatır.
    *   **Alan Büyüsü (AoE):** Belirtilen alandaki tüm düşmanlara hasar verir.
*   **Performans Optimizasyonu:**
    *   **Object Pooling:** Düşmanlar ve mermiler için Object Pooling kullanılmıştır. Bu sayede nesne oluşturma/yok etme maliyetleri minimize edilmiş, bellek tahsisi ve çöp toplama yükü azaltılarak oyun performansı optimize edilmiştir.
*   **Esnek Düşman Dalga (Wave) Sistemi:**
    *   Düşman türü, sayısı, doğma hızı ve düşman hızı gibi parametreleri kolayca ayarlanabilir.
    *   Yeni düşman prefab'leri eklenerek dalga çeşitliliği rahatlıkla artırılabilir.
*   **Oyuncu Direnci:**
    *   Düşman teması sonrası oyuncu, belirli bir süre (I-Frame) hasar almaz.
*   **Animasyonlar:**
    *   Oyuncu hareket ve saldırı animasyonları.
    *   Düşman hasar alma animasyonları.
    *   Karakter I-Frame animasyonu.
*   **Düşman Yol Takibi:**
    *   Kolayca ayarlanabilir yol noktaları üzerinden düşman hareket sistemi.
*   **Mermi Görseli:**
    *   Player tarafından atılan 2D sprite mermiler, her zaman kameraya bakacak şekilde tasarlanmıştır.
*   **Dalga Yapısı:**
    *   3. dalgada bir boss düşman spawn olur.
*   **Ayarlanabilir Düşman Parametreleri:**
    *   Düşmanların can ve hız değerleri kolayca düzenlenebilir.
*   **Dalga Zamanlaması:**
    *   Dalgalar zaman tabanlı olarak otomatik gelir; zaman aralıkları ayarlanabilir.
    *   "Space" tuşu ile bir sonraki dalgayı manuel başlatma imkanı.
*   **Görsel Materyaller:**
    *   Animasyonlu Tile Palette kullanımı.
## 4. Varsayımlar ve Notlar
*   **Genişletilebilirlik:** Sistemler (dalga, düşman, silah) ileriki geliştirmelere uygun, genişletilebilir bir yapıda tasarlanmıştır.

---