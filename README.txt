# Alfa2 Farm Assistant — Windows 10

Bu proje bağımsız bir Windows masaüstü test/planlama aracıdır. Alfa2'ye bağlanmaz; oyunu okumaz, fare/klavye girdisi göndermez ve otomatik saldırı yapmaz.

## Python olmadan EXE oluşturma

1. GitHub'da ücretsiz bir hesap açın ve yeni, public veya private bir repository oluşturun.
2. Bu ZIP içindeki dosyaları bilgisayarınızda çıkarın.
3. Dosyaları repository'ye yükleyin; `.github/workflows/build.yml` dosya yolu korunmalı.
4. GitHub'da **Actions** sekmesini açın.
5. **Build Windows EXE** iş akışını seçip **Run workflow** düğmesine basın.
6. İşlem tamamlanınca çalışmanın altındaki **Artifacts** bölümünden `Alfa2FarmAssistant-Windows10` dosyasını indirin.
7. ZIP'i çıkarıp `Alfa2FarmAssistant.exe` dosyasını çalıştırın.

Derleme GitHub'ın Windows sunucusunda yapılır; bilgisayarınıza Python veya .NET kurmanız gerekmez. İlk çalıştırmada Windows SmartScreen uyarısı çıkabilir; yalnızca kaynağına güvendiğiniz dosyaları çalıştırın.
