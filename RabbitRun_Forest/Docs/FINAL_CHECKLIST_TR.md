# Final teslim kontrolü
Son tarih: 25 Aralık 2026, 23:59 CET.

1. Unity Hub: proje kökünü aç. Console kırmızı hata olmamalı. Course Project > Generate Nature Adventure.
2. Blender 4.x: Scripting > Open, Blender/CreateBridge.py seç, Run Script. Bu işlem açık Blender sahnesini temizler; yeni boş dosyada çalıştır. Oluşan ForestBridge.blend dosyasını aç, modeli kendin düzenle ve UV/normal kontrolü yap. OBJ export et; Unity'de yeniden import et. Bu adım henüz yapılmadı.
3. Skybox: altı yüzlü veya panoramik lisanslı skybox ekle ve kaynak belirt.
4. Window > Rendering > Lighting: light probes ve reflection probe bake et. Occlusion Culling penceresinde bake et.
5. Play: start, tüm parkur, kısa zıplama, checkpoint, havuç, engel, finish, restart ve F1'i kontrol et. Bütün atlamalar yürüyüş/koşu ile mümkün mü ölç.
6. GitHub Desktop: repository adı cg-unity-<soyad>. Git LFS kur (git lfs install). Visible Meta Files ve Force Text kontrol et. Assets, Packages, ProjectSettings, Blender, Docs, README, .meta ve git ayarlarını commit et. Library/Temp yükleme. En az 20 gerçek anlamlı commit isteniyor; geçmişe dönük tarih uydurma.
7. File > Build Profiles: Windows ve Web modülleri kurulu olmalı. Sahneyi ekle. Windows build'i zip yap, GitHub Release v1.0 oluştur ve zip'i ekle.
8. Web build: Gzip + Decompression Fallback veya Disabled. Çıktı docs/ (küçük harf) veya gh-pages dalına. GitHub Pages source seç. Gizli sekmede aç; ~1 dakika yükleme ve >=30 FPS hedefini ölç. Docs/ sunum klasörü ile docs/ çakışmasını önlemek için gh-pages dalı kullan.
9. Gerçek 3 screenshot + 1 GIF, 2–3 dakika demo videosu, linkler, öğrenci ID ve katkılar README'ye.
10. Repo ve canlı linki ders sayfasına teslim et. Sunum 10 dakika + 5 dakika soru-cevap.

Bu pakette Unity çalıştırılmadı, .blend henüz üretilmedi, build ve public link yok. Bunlar tamamlanmadan final teslimi olarak işaretleme.
