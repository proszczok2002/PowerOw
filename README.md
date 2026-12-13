# PowerOw

## Polski

PowerOw to menedżer autostartu Windows z obsługą klawiatury i czytników ekranu. Instalator i aplikacja mają polski, angielski, niemiecki, rosyjski, chorwacki, francuski, hiszpański i chiński uproszczony. W ustawieniach aplikacji są jasny, granatowy i systemowy motyw. Przy włączonym motywie kontrastowym aplikacja korzysta z kolorów Windows.

### Instalacja

1. Pobierz `PowerOw-Setup.exe` dla Windows 10 22H2 lub Windows 11 x64 i porównaj SHA-256 z `SHA256SUMS.txt` z tego samego wydania. Uruchom instalator i potwierdź monit administratora. Dla niepodpisanej kompilacji Windows wyświetla nazwę **Nieznany wydawca**. [Pobierz najnowsze wydanie](https://github.com/proszczok2002/PowerOw/releases/latest)
2. Wybierz język, przejdź z powitania dalej i zapoznaj się z warunkami dołączonych składników Windows SDK. Po ich zaakceptowaniu wybierz folder instalacji. Domyślnie jest to `%ProgramFiles%\PowerOw`. Inny folder na lokalnym dysku musi być pusty, nowy albo zawierać istniejącą instalację PowerOw. Jego ścieżka musi być chroniona przed zmianą przez zwykłe konta.
3. Przy pierwszej instalacji na ekranie dodatkowych zadań Spacją przełącz skrót na pulpicie, start PowerOw po zalogowaniu i ochronę wpisów. To trzy niezależne wybory. Użyj **Dalej**, a następnie **Instaluj**. Na końcu możesz od razu uruchomić PowerOw lub otworzyć go później z menu Start.

Jeżeli kreator zatrzyma się podczas sprawdzania folderu, przeczytaj komunikat na stronie przygotowania. Odmowa związana z katalogiem, błąd jego odczytu i błąd uruchomienia sprawdzania mają osobne komunikaty. Dziennik instalacji znajdziesz po wpisaniu `%TEMP%` w oknie **Windows+R**. Wyszukaj najnowszy plik zaczynający się od `Setup Log`. Przy zgłoszeniu podaj tekst komunikatu i kod błędu, jeżeli jest widoczny. [Zgłoś problem z instalacją](https://github.com/proszczok2002/PowerOw/issues)

Uruchomienie ze skrótu Start lub pulpitu wywołuje systemowy monit UAC. PowerOw pokazuje wpisy konta i komputera w tym samym oknie administratora. Zadanie systemowe `\PowerOw` uruchamia go przy logowaniu członka grupy Administratorzy z najwyższymi uprawnieniami, bez kolejnego monitu. Oddzielna usługa pilnuje wpisów systemowych również przy zamkniętym oknie. [Kontekst zadań Harmonogramu](https://learn.microsoft.com/windows/win32/taskschd/security-contexts-for-running-tasks)

W **Ustawieniach PowerOw** wybierz **Uruchamiaj PowerOw przy logowaniu do Windows** i **Pilnuj wpisów autostartu** niezależnie od siebie. Pierwsze pole zmienia stan zadania Harmonogramu. Drugie wstrzymuje lub wznawia reguły bieżącego konta i komputera. Po ponownym włączeniu ochrony reguły zapisane wcześniej znów działają. Skrót do ustawień to **Ctrl+,**.

Opcja **Potwierdzaj zmiany w autostarcie** jest domyślnie zaznaczona. Odznacz ją, aby pominąć dotychczasowe pytania przy zmianach wpisów. Trwałe usunięcie kopii nadal wymaga potwierdzenia.

### Aktualizacje

Wybierz **Sprawdź aktualizacje** w zasobniku albo poczekaj na sprawdzenie w tle przy włączonej ochronie. [Najnowsze wydanie](https://github.com/proszczok2002/PowerOw/releases/latest)

Przy włączonej ochronie PowerOw sprawdza najnowsze stabilne wydanie z GitHuba także w zasobniku i pokazuje okno **Tak / Nie**. Jeśli Windows pozostawi fokus w bieżącej aplikacji, do pytania o aktualizację przejdziesz przez **Alt+Tab**. Przy wstrzymanej ochronie sprawdzenie następuje po otwarciu głównego okna. W ustawieniach możesz wyłączyć automatyczne sprawdzanie, zmienić częstotliwość sprawdzania w tle (domyślnie 15 minut) lub wybrać **Sprawdź aktualizacje teraz**.

Po wybraniu **Tak** otworzy się okno postępu. Tab prowadzi przez stan pobierania, pasek postępu i przycisk **Anuluj**. PowerOw weryfikuje rozmiar i SHA-256 instalatora przed monitem UAC. Po zaakceptowaniu UAC zobaczysz kompaktowy pasek i procent instalacji. Po zakończeniu fokus trafia do pola **Opis zmian** tylko do odczytu. Naciśnij Tab, aby przejść do **Zamknij**, **Skopiuj do schowka** lub **Otwórz PowerOw**. **Zamknij** pozostawia program w zasobniku. Jeśli potrzebna jest akceptacja nowych warunków składników SDK, uruchom pełny kreator z najnowszego wydania.

O tym, czy po wybraniu **Tak** pojawi się systemowy monit, decyduje ustawienie UAC w Windows. Przy **Nigdy nie powiadamiaj** Windows może podnieść uprawnienia instalatora bez dodatkowego monitu. Gdy tryb zatwierdzania przez administratora jest całkowicie wyłączony (`EnableLUA=0`), PowerOw 1.08 i nowsze mogą uruchomić instalator z uprawnieniami posiadanymi przez to samo konto w bieżącej sesji pulpitu. Jeśli starszy PowerOw nie może uruchomić aktualizacji, uruchom pełny instalator 1.08 ręcznie. [Ustawienia UAC w Windows](https://learn.microsoft.com/en-us/windows/security/application-security/application-control/user-account-control/settings-and-configuration?tabs=reg)

PowerOw odczytuje wersję, opis i sumę instalatora z publicznego pliku dołączonego do najnowszego wydania. Sprawdza go według ustawionego harmonogramu także podczas limitu zapasowego API GitHuba. Jeśli starszy PowerOw zgłasza błąd sprawdzania, pobierz aktualny instalator bezpośrednio z Releases. Ręczna aktualizacja zachowuje bieżące ustawienia autostartu i ochrony. Zmienisz je w **Ustawieniach PowerOw**. [Pobierz instalator](https://github.com/proszczok2002/PowerOw/releases/latest/download/PowerOw-Setup.exe)

### Zarządzanie autostartem

Domyślny widok **Programy startujące z Windows** obejmuje wpisy logowania, aplikacje pakietowe i zadania programów z wyzwalaczem startu lub logowania. Filtr **Źródło autostartu** daje też dostęp do pozostałych zadań i usług programów.

- Strzałkami wybierz wpis na liście. W wierszu czytnik otrzymuje nazwę, stan, typ i zakres wpisu. Naciśnij **Enter** lub **F6**, aby przejść do pola ze szczegółami. **Ctrl+F** przenosi do wyszukiwania, a **F5** odświeża listę.
- Przy stanie **Wyłączony w Windows** użyj **Ctrl+E** albo **Włącz ponownie** z menu wpisu. Dla klasycznych wpisów `Run`, folderów Autostart i obsługiwanych pakietów polecenie **Wyłącz w Windows** zmienia ten sam stan co przełącznik Windows. Wpis lub skrót pozostaje na liście. PowerOw sprawdza widoczną listę co około 20 sekund, również przy wstrzymanej ochronie. Jeśli inny program usunie wpis autostartu, zniknie on z listy bez naciskania **F5**.
- **Ctrl+D** wyłącza wpis z kopią do przywrócenia, a **Delete** usuwa obsługiwany wpis z autostartu i też zachowuje kopię. **Ctrl+E** przywraca taką kopię. Zaznaczaj wiele pozycji klawiszem Shift ze strzałkami. **Ctrl+A** na liście zaznacza wyniki bieżącego filtra.
- **Ctrl+G** wyłącza i pilnuje wpisu. **Ctrl+Shift+G** usuwa go i pilnuje. Reguła sprawdza nazwę w tej samej lokalizacji mniej więcej co pięć sekund. Obejmuje też powrót wpisu ze zmienionym poleceniem. W menu kontekstowym wybierz **Przestań pilnować wpisu**, aby zdjąć regułę. Przywrócenie kopii również wyłącza regułę.
- Otwórz menu wpisu klawiszem menu kontekstowego lub **Shift+F10**. Znajdziesz tam opóźnienie startu, szczegóły pliku i podpisu, kopiowanie szczegółów i przejście do lokalizacji. **Ctrl+H** otwiera dziennik, w którym są m.in. działania ochrony i błędy operacji.
- W kolumnie tekstowej wiersza **To konto** oznacza wpis bieżącego pulpitu, a **Ten komputer** wpis systemowy. Dziennik łączy działania bieżącego konta i komputera. Stan usługi jest widoczny pod listą.

### Źródła

| Źródło | Obsługa w PowerOw |
| --- | --- |
| Rejestr `Run`, `RunOnce` i `Policies\Explorer\Run` bieżącego konta oraz komputera | Wyłączanie, usuwanie, przywracanie i ochrona edytowalnych wpisów. `Run` ma również przełącznik zgodny z Windows. `Run` i `RunOnce` komputera są odczytywane w obu widokach rejestru. Wpisy z klucza zasad są dostępne do wglądu. |
| Autostart konta i wspólny folder Autostart | Włączanie i wyłączanie w Windows oraz operacje z kopią i ochroną dla zwykłych plików i skrótów. Kopia zachowuje zawartość pliku. |
| Harmonogram zadań | Przegląd wyzwalaczy i akcji, wyłączanie i ponowne włączanie zadań spoza chronionych lokalizacji. Usuwanie z kopią XML i uprawnień dla obsługiwanych typów logowania. |
| Usługi | Wyłączanie i przywracanie trybu startu usług programów, również z opóźnionym startem. Dla usługi wyłączonej poza PowerOw polecenie **Włącz ponownie** pyta o ustawienie trybu automatycznego. Zmiana dotyczy konfiguracji startu usługi. |
| Aplikacje MSIX/UWP z deklaracją `StartupTask` | Stan, włączanie i wyłączanie zarejestrowanych zadań autostartu, na których zmianę pozwala Windows. Ustawienia autostartu Windows otworzysz też z menu wpisu. |

**Opóźnij uruchomienie** używa Harmonogramu zadań dla dostępnych lokalnych programów EXE z klucza `Run` bieżącego konta. Wybierz od 5 do 600 sekund. **Przywróć lub włącz** usuwa opóźnienie i odtwarza pierwotną wartość. [Zadania logowania Microsoftu](https://learn.microsoft.com/windows/win32/taskschd/logontrigger)

Ochrona dotyczy zapisanej rejestracji autostartu. Może upłynąć kilka sekund między dodaniem przez inny program a jej usunięciem. Nowa nazwa lub lokalizacja to osobny wpis. Wpisy narzucone zasadą i chronione składniki Windows podlegają ustawieniom administratora. [Autostart w Windows](https://support.microsoft.com/en-us/windows/experience/startup-boot/configure-startup-applications-in-windows) [Run i RunOnce](https://learn.microsoft.com/windows/win32/setupapi/run-and-runonce-registry-keys) [Stany zadań autostartu pakietów](https://learn.microsoft.com/uwp/api/windows.applicationmodel.startuptaskstate)

### Powiadomienia o nowych wpisach

Zaznacz **Pilnuj wpisów autostartu** i zostaw PowerOw uruchomiony. Gdy pojawi się nowy wpis, program wysyła powiadomienie Windows także przy zamkniętym głównym oknie. Sprawdza rejestr, oba foldery Startup, zadania z wyzwalaczem startu lub logowania, automatycznie uruchamiane usługi aplikacji oraz nowe deklaracje `StartupTask` pakietów MSIX/UWP. Sprawdzenie odbywa się mniej więcej co 20 sekund. Przy uruchomieniu PowerOw i wznowieniu ochrony bieżące wpisy są stanem początkowym.

NVDA może odczytać powiadomienie bez przenoszenia fokusu z bieżącej aplikacji. Gdy Windows wyciszy lub ukryje baner, w głównym oknie naciśnij **Ctrl+H**, aby odczytać nazwę i lokalizację wykrytego wpisu. [Powiadomienia Windows](https://learn.microsoft.com/windows/win32/shell/notification-area)

### Zasobnik

Naciśnij **Windows+B**. Strzałkami znajdź ikonę **PowerOw** lub otwórz **Pokaż ukryte ikony**. Nazwa ikony podaje liczbę i nazwy aktywnych funkcji. **Enter** otwiera okno. Klawisz menu kontekstowego lub **Shift+F10** otwiera menu, z którego możesz wejść bezpośrednio do **Ustawień**, sprawdzić aktualizacje lub wybrać **Funkcje w tle**, aby przeczytać stan ochrony i sprawdzania aktualizacji. **Alt+F4** chowa główne okno do zasobnika. Wybranie **Zakończ PowerOw** zatrzymuje ochronę konta do kolejnego uruchomienia. Systemowa usługa ma własny stan ochrony. [Powiadomienia i zasobnik Windows](https://learn.microsoft.com/windows/win32/shell/notification-area)

W **Ustawieniach** możesz włączyć **Pokazuj lub ukrywaj okno PowerOw skrótem Ctrl+Shift+F9**. Skrót działa także z innych aplikacji, gdy PowerOw pracuje w zasobniku.

### Dezinstalacja

Wybierz **PowerOw** w **Ustawienia → Aplikacje → Zainstalowane aplikacje** i uruchom dezinstalację. Dezinstalator zatrzymuje proces i usługę, usuwa zadanie uruchamiania PowerOw, skróty oraz cały wybrany folder instalacji wraz z plikami dodanymi do niego. Tam znajdują się również kopie wpisów systemowych. Jeżeli potrzebujesz z nich cofnąć zmianę, użyj **Przywróć lub włącz** przed odinstalowaniem.

Jeśli wcześniejsza kompilacja PowerOw przerywa dezinstalację, instalacja aktualnej kompilacji w tym samym folderze podmienia również dezinstalator.

Kopie wpisów konta i ustawienia są w `%LocalAppData%\PowerOw`, dzięki czemu można użyć ich ponownie po reinstalacji. Utworzone opóźnienia są zadaniami Windows. Polecenie **Przywróć lub włącz** usuwa wybrane opóźnienie.

### Wsparcie i kontakt

Przycisk **Wsparcie i kontakt** w głównym oknie oraz polecenie w menu **Pomoc** prowadzą do strony autora, zgłoszeń, repozytorium i dobrowolnego wsparcia. [Zgłoś problem](https://github.com/proszczok2002/PowerOw/issues) [Strona autora](https://proszczok.pl/) [PayPal](https://paypal.me/proszczok) [Revolut](https://revolut.me/r_rosiejka)

### Budowanie i licencje

Na Windows zainstaluj .NET SDK 10 oraz Inno Setup 6.7.2. W razie innej lokalizacji kompilatora podaj jego ścieżkę parametrem `-Iscc`. [Pobierz .NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) [Pobierz Inno Setup 6.7.2](https://github.com/jrsoftware/issrc/releases/tag/is-6_7_2)

```powershell
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\tools\Build.ps1 -Iscc "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
dotnet run --project tests/PowerOw.Checks.csproj -c Release
```

Kompilacja zapisuje instalator, jego SHA-256 i `PowerOw-update.json` w `dist`. Dołącz wszystkie trzy pliki przed opublikowaniem stabilnego wydania. Przed kompilacją zaktualizuj osiem sekcji opisu zmian. Ten sam tekst trafia do aplikacji, pliku aktualizatora i opisu wydania na GitHubie. Testy struktury interfejsu i aktualizatora działają bez instalowania programu. Kod PowerOw jest dostępny na licencji MIT. [Opis zmian](assets/ReleaseNotes.md) [Audyt](AUDYT.md) [Licencja MIT](LICENSE) [Licencje zależności](THIRD-PARTY-NOTICES.md)

## English

Run **PowerOw-Setup.exe** and approve the administrator prompt. Choose a language, installation folder and which options to enable for the desktop shortcut, logon startup and protection. The default folder is `%ProgramFiles%\PowerOw`. Start and desktop shortcuts request elevation. An enabled scheduled task starts the elevated notification area app at an administrator’s sign-in.

Review and accept the Windows SDK component terms on first installation. Compare the downloaded installer’s SHA-256 against the checksum from the same release. [Latest release](https://github.com/proszczok2002/PowerOw/releases/latest)

Use **Ctrl+F** to search, **F5** to refresh, and **F6** to read details. **Ctrl+D** disables, **Delete** removes, **Ctrl+E** restores or enables, **Ctrl+G** disables and protects, and **Ctrl+Shift+G** removes and protects. **Ctrl+H** opens the activity log. **Ctrl+,** opens settings, where you can control logon startup and protection independently.

Select an item marked **Disabled in Windows** and press **Ctrl+E** or choose **Enable again**. **Disable in Windows** changes the Windows switch for `Run` entries, Startup folders and supported MSIX/UWP tasks. PowerOw checks the visible list about every 20 seconds, even when protection is paused. If another program removes a startup entry, it disappears from the list without pressing **F5**. If you enable a service disabled outside PowerOw, confirm whether it should start automatically. Windows policies still apply.

Open the notification area with **Windows+B** and find PowerOw or the hidden icons. Press **Enter** to open the main window or **Shift+F10** for commands such as **Settings…** and **Check for updates**. Uninstall through Windows Settings. This removes the installation directory, its system backups, the service, the PowerOw logon task and shortcuts. Use Restore before uninstalling if you need the system backups.

The tray icon gives the number and names of active background functions. Its **Background functions** command shows protection and update check status. In Settings, you can clear **Confirm changes to startup entries**, which is selected by default.

To show or hide the window from another application, enable **Show or hide PowerOw with Ctrl+Shift+F9** in Settings.

With protection enabled, PowerOw checks for stable releases in the background every 15 minutes by default and asks before updating. With protection paused, it checks when you open the main window. Change the interval, disable automatic checks or use **Check for updates now** in Settings. Select **Yes**, follow the download progress and approve Windows UAC. One window shows preparation and installation, followed by release notes you can read, copy or close. PowerOw reads the latest version from a GitHub release file even when the REST API quota is exhausted. The full installer preserves the current logon startup and protection settings on upgrade.

While protection is on, PowerOw notifies you of new Registry and Startup folder entries, boot and logon tasks, automatic application services, and newly registered MSIX/UWP startup declarations. It works from the notification area. Use **Ctrl+H** in the main window to read each entry’s name and location.

Use **Support and contact** for the issue tracker, the author’s site and optional donations. Build on Windows using .NET SDK 10 and Inno Setup 6.7.2. [Report a problem](https://github.com/proszczok2002/PowerOw/issues) [Author’s site](https://proszczok.pl/) [MIT license](LICENSE) [Third-party notices](THIRD-PARTY-NOTICES.md)

Windows UAC settings determine whether an additional prompt appears. When Admin Approval Mode is fully disabled (`EnableLUA=0`), PowerOw 1.08 or later can update from the desktop session of the same administrator account. If an earlier version cannot start the update, run the full 1.08 installer manually.

## Deutsch

PowerOw verwaltet den Windows-Autostart und kann Einträge deaktivieren, entfernen, wiederherstellen und vor einer erneuten Registrierung schützen. Laden Sie `PowerOw-Setup.exe` herunter, vergleichen Sie die SHA-256-Prüfsumme und bestätigen Sie die Administratorabfrage. Wählen Sie Sprache und Zielordner, akzeptieren Sie die Bedingungen für die Windows-SDK-Komponenten und wählen Sie die Optionen für Desktopverknüpfung, Anmeldestart und Schutz. [Neueste Version](https://github.com/proszczok2002/PowerOw/releases/latest)

Mit aktivem Schutz prüft PowerOw standardmäßig alle 15 Minuten im Hintergrund auf Updates. Bei pausiertem Schutz erfolgt die Prüfung beim Öffnen des Hauptfensters. In den Einstellungen können Sie das Intervall ändern, die Automatik abschalten oder **Jetzt nach Updates suchen** wählen. Nach **Ja** zeigt PowerOw den Downloadfortschritt an. Bestätigen Sie die Windows-Abfrage für Administratorrechte, um die Installation zu starten.

Mit **Strg+F** suchen Sie, mit **F6** lesen Sie Details und mit **Windows+B** erreichen Sie den Infobereich. Öffnen Sie am PowerOw-Symbol mit **Umschalt+F10** das Menü mit **Einstellungen…** und **Nach Updates suchen**. Über **Unterstützung und Kontakt** erreichen Sie die Projektseite, Fehlermeldungen und freiwillige Spenden. Deinstallieren Sie PowerOw über **Einstellungen → Apps**. [Problem melden](https://github.com/proszczok2002/PowerOw/issues) [MIT-Lizenz](LICENSE)

Das Symbol im Infobereich nennt Anzahl und Namen der aktiven Hintergrundfunktionen. Unter **Hintergrundfunktionen** finden Sie den Status des Schutzes und der Updatesuche. In den Einstellungen können Sie die standardmäßig aktive Option **Änderungen an Autostarteinträgen bestätigen** deaktivieren.

Mit der Option **PowerOw mit Strg+Umschalt+F9 ein- oder ausblenden** können Sie das Fenster auch aus anderen Anwendungen ein- oder ausblenden.

Bei aktivem Schutz meldet PowerOw neue Autostarteinträge auch aus dem Infobereich. Mit **Strg+H** öffnen Sie das Aktivitätsprotokoll mit Namen und Speicherort der erkannten Einträge.

Wählen Sie einen Eintrag mit dem Status **In Windows deaktiviert** und drücken Sie **Strg+E** oder wählen Sie **Wieder aktivieren**. **In Windows deaktivieren** ändert den Windows-Schalter für `Run`-Einträge, Autostartordner und unterstützte MSIX/UWP-Aufgaben. PowerOw prüft die sichtbare Liste etwa alle 20 Sekunden, auch bei pausiertem Schutz. Entfernt ein anderes Programm einen Autostarteintrag, verschwindet er ohne **F5** aus der Liste. Bei zuvor außerhalb von PowerOw deaktivierten Diensten bestätigen Sie den automatischen Start. Windows-Richtlinien gelten weiterhin.

Ein kompaktes Fenster zeigt die Vorbereitung und den Installationsfortschritt. Danach können Sie die Änderungen lesen oder kopieren, PowerOw öffnen oder den Hinweis schließen. PowerOw liest die Version auch bei ausgeschöpftem REST-API-Kontingent aus einer Datei der neuesten GitHub-Veröffentlichung. Bei einem manuellen Update bleiben die aktuellen Einstellungen für den Start bei der Anmeldung und den Schutz erhalten.

Die UAC-Einstellungen von Windows bestimmen, ob eine zusätzliche Abfrage erscheint. Ist der Administratorbestätigungsmodus vollständig deaktiviert (`EnableLUA=0`), kann PowerOw ab 1.08 das Update in der Desktopsitzung desselben Administratorkontos starten. Falls eine ältere Version das Update nicht starten kann, führen Sie das vollständige Setup für 1.08 manuell aus.

## Русский

PowerOw управляет автозагрузкой Windows. Записи можно отключать, удалять, восстанавливать и защищать от повторного добавления. Скачайте `PowerOw-Setup.exe`, сравните контрольную сумму SHA-256 и подтвердите запрос прав администратора. Выберите язык, папку установки и параметры ярлыка, запуска при входе и защиты. Ознакомьтесь с условиями использования компонентов Windows SDK и примите их. [Последний выпуск](https://github.com/proszczok2002/PowerOw/releases/latest)

При включённой защите PowerOw по умолчанию проверяет обновления в фоне каждые 15 минут. При приостановленной защите проверка выполняется при открытии главного окна. В настройках можно изменить интервал, отключить автоматическую проверку или проверить обновления вручную. После ответа **Да** PowerOw показывает ход загрузки. Для начала установки подтвердите запрос Windows на права администратора.

**Ctrl+F** открывает поиск, **F6** переводит к подробностям, **Windows+B** — в область уведомлений. Выберите значок PowerOw и нажмите **Shift+F10**, чтобы открыть меню с пунктами **Настройки…** и **Проверить обновления**. В разделе **Поддержка и контакты** есть ссылки на проект, сообщения о проблемах и добровольную поддержку. Удаление доступно в параметрах Windows в разделе приложений. [Сообщить о проблеме](https://github.com/proszczok2002/PowerOw/issues) [Лицензия MIT](LICENSE)

Значок PowerOw показывает количество и названия активных фоновых функций. Пункт **Фоновые функции** показывает состояние защиты и проверки обновлений. В настройках можно снять установленный по умолчанию флажок **Запрашивать подтверждение изменений автозапуска**.

Включите **Показывать и скрывать окно PowerOw по Ctrl+Shift+F9** в настройках, чтобы пользоваться сочетанием из других приложений.

При включённой защите PowerOw сообщает о новых записях автозагрузки и при работе в области уведомлений. **Ctrl+H** открывает журнал с названиями и расположением обнаруженных записей.

Выберите запись со статусом **Отключено в Windows** и нажмите **Ctrl+E** или выберите **Включить снова**. Команда **Отключить в Windows** меняет системный переключатель для записей `Run`, папок автозагрузки и поддерживаемых задач MSIX/UWP. PowerOw проверяет открытый список примерно каждые 20 секунд, даже если защита приостановлена. Если другая программа удалит запись автозагрузки, она исчезнет из списка без нажатия **F5**. Для служб, отключённых вне PowerOw, подтвердите автоматический запуск. Политики Windows продолжают действовать.

Одно компактное окно показывает подготовку и ход установки. Затем можно прочитать или скопировать список изменений, открыть PowerOw или закрыть список. PowerOw получает версию из файла последнего выпуска GitHub даже при исчерпании лимита REST API. При обновлении через полный установщик сохраняются текущие параметры запуска при входе и защиты.

Дополнительный запрос зависит от настроек UAC в Windows. Если режим одобрения администратором полностью отключён (`EnableLUA=0`), PowerOw версии 1.08 и новее может запустить обновление в сеансе рабочего стола той же учётной записи администратора. Если предыдущая версия не запускает обновление, запустите полный установщик 1.08 вручную.

## Hrvatski

PowerOw upravlja automatskim pokretanjem u sustavu Windows. Unose možete onemogućiti, ukloniti, vratiti i zaštititi od ponovnog dodavanja. Preuzmite `PowerOw-Setup.exe`, provjerite SHA-256 i potvrdite administratorski upit. Odaberite jezik i odredišnu mapu, prihvatite uvjete za komponente Windows SDK-a te odaberite prečac, pokretanje pri prijavi i zaštitu. [Najnovije izdanje](https://github.com/proszczok2002/PowerOw/releases/latest)

Kad je zaštita uključena, PowerOw zadano provjerava ažuriranja u pozadini svakih 15 minuta. Kad je zaštita pauzirana, provjerava ih pri otvaranju glavnog prozora. U postavkama možete promijeniti interval, isključiti automatsku provjeru ili odmah provjeriti ažuriranja. Odaberite **Da** za preuzimanje i potvrdite Windowsov upit za početak instalacije.

**Ctrl+F** otvara pretraživanje, **F6** pojedinosti, a **Windows+B** područje obavijesti. Odaberite ikonu PowerOw i pritisnite **Shift+F10** za izbornik s naredbama **Postavke…** i **Provjeri ažuriranja**. **Podrška i kontakt** sadrži poveznice na projekt, prijavu problema i dobrovoljnu podršku. Program možete deinstalirati u postavkama sustava Windows. [Prijavi problem](https://github.com/proszczok2002/PowerOw/issues) [Licenca MIT](LICENSE)

Ikona u području obavijesti prikazuje broj i nazive aktivnih pozadinskih funkcija. Stavka **Pozadinske funkcije** prikazuje stanje zaštite i provjere ažuriranja. U postavkama možete poništiti zadano uključenu opciju **Potvrđuj promjene unosa za automatsko pokretanje**.

U postavkama uključite **Prikaži ili sakrij prozor PowerOw prečacem Ctrl+Shift+F9** da biste koristili prečac iz drugih programa.

Dok je zaštita uključena, PowerOw prikazuje obavijesti o novim unosima automatskog pokretanja i kada radi u području obavijesti. Pritisnite **Ctrl+H** za nazive i lokacije otkrivenih unosa u dnevniku aktivnosti.

Odaberite unos sa stanjem **Onemogućeno u Windowsu** i pritisnite **Ctrl+E** ili odaberite **Ponovo omogući**. Naredba **Onemogući u Windowsu** mijenja postavku sustava Windows za unose `Run`, mape za pokretanje i podržane zadatke MSIX/UWP. PowerOw provjerava otvoreni popis otprilike svakih 20 sekundi, čak i kad je zaštita pauzirana. Ako drugi program ukloni stavku automatskog pokretanja, ona će nestati s popisa bez pritiska na **F5**. Za usluge onemogućene izvan PowerOwa potvrdite automatsko pokretanje. Pravila sustava Windows i dalje vrijede.

Isti sažeti prozor prikazuje pripremu i napredak instalacije. Zatim možete pročitati ili kopirati opis promjena, otvoriti PowerOw ili zatvoriti opis. PowerOw čita verziju iz datoteke najnovijeg izdanja na GitHubu i kad je kvota REST API-ja iscrpljena. Ručno ažuriranje zadržava trenutačne postavke pokretanja pri prijavi i zaštite.

Postavke UAC-a u sustavu Windows određuju prikazuje li se dodatni upit. Ako je način administratorskog odobrenja potpuno isključen (`EnableLUA=0`), PowerOw 1.08 i novije verzije mogu pokrenuti ažuriranje u sesiji radne površine istog administratorskog računa. Ako starija verzija ne može pokrenuti ažuriranje, ručno pokrenite puni instalacijski program za 1.08.

## Français

PowerOw gère les entrées de démarrage de Windows. Vous pouvez les désactiver, les supprimer, les restaurer et empêcher leur réapparition. Téléchargez `PowerOw-Setup.exe`, vérifiez son empreinte SHA-256 et acceptez la demande d’autorisation. Choisissez la langue et le dossier, acceptez les conditions des composants du SDK Windows, puis sélectionnez le raccourci, le lancement à l’ouverture de session et la protection. [Dernière version](https://github.com/proszczok2002/PowerOw/releases/latest)

Lorsque la protection est active, PowerOw recherche les mises à jour en arrière-plan toutes les 15 minutes par défaut. En pause, la recherche a lieu à l’ouverture de la fenêtre principale. Modifiez l’intervalle, désactivez la recherche automatique ou lancez une recherche immédiate dans les paramètres. Choisissez **Oui**, suivez la progression du téléchargement, puis acceptez la demande d’administration de Windows pour lancer l’installation.

**Ctrl+F** lance la recherche, **F6** ouvre les détails et **Windows+B** donne accès à la zone de notification. Sur l’icône de PowerOw, appuyez sur **Maj+F10** pour ouvrir le menu avec **Paramètres…** et **Rechercher les mises à jour**. **Soutien et contact** donne accès au projet, aux signalements et aux dons volontaires. La désinstallation se fait dans les paramètres de Windows. [Signaler un problème](https://github.com/proszczok2002/PowerOw/issues) [Licence MIT](LICENSE)

L’icône dans la zone de notification indique le nombre et le nom des fonctions actives en arrière-plan. Le menu **Fonctions en arrière-plan** indique l’état de la protection et de la recherche de mises à jour. Vous pouvez décocher **Confirmer les modifications des entrées de démarrage** dans les paramètres. Cette option est cochée par défaut.

Dans les paramètres, cochez **Afficher ou masquer PowerOw avec Ctrl+Maj+F9** pour utiliser le raccourci depuis d’autres applications.

Lorsque la protection est active, PowerOw signale les nouvelles entrées de démarrage même lorsqu’il reste dans la zone de notification. **Ctrl+H** ouvre le journal d’activité avec le nom et l’emplacement des entrées détectées.

Sélectionnez une entrée à l’état **Désactivée dans Windows** et appuyez sur **Ctrl+E** ou choisissez **Réactiver**. **Désactiver dans Windows** modifie le réglage de Windows pour les entrées `Run`, les dossiers de démarrage et les tâches MSIX/UWP prises en charge. PowerOw vérifie la liste affichée environ toutes les 20 secondes, même lorsque la protection est en pause. Si un autre programme supprime une entrée de démarrage, elle disparaît de la liste sans appuyer sur **F5**. Pour les services désactivés en dehors de PowerOw, confirmez le démarrage automatique. Les stratégies Windows restent applicables.

Une fenêtre compacte affiche la préparation et la progression de l’installation. Vous pouvez ensuite lire ou copier les notes, ouvrir PowerOw ou fermer les notes. PowerOw lit la version dans un fichier de la dernière publication GitHub, même après épuisement du quota de l’API REST. La mise à jour avec l’installateur complet conserve les réglages actuels de lancement à l’ouverture de session et de protection.

Les paramètres UAC de Windows déterminent si une invite supplémentaire s’affiche. Lorsque le mode d’approbation administrateur est entièrement désactivé (`EnableLUA=0`), PowerOw 1.08 ou ultérieur peut lancer la mise à jour dans la session de bureau du même compte administrateur. Si une version antérieure ne peut pas lancer la mise à jour, exécutez manuellement le programme d’installation complet de la version 1.08.

## Español

PowerOw gestiona las entradas de inicio de Windows. Permite desactivarlas, eliminarlas, restaurarlas y protegerlas para que no vuelvan a aparecer. Descarga `PowerOw-Setup.exe`, comprueba el SHA-256 y acepta el aviso de administrador. Elige el idioma y la carpeta, acepta las condiciones de los componentes del SDK de Windows y selecciona el acceso directo, el inicio de sesión y la protección. [Última versión](https://github.com/proszczok2002/PowerOw/releases/latest)

Con la protección activa, PowerOw busca actualizaciones en segundo plano cada 15 minutos de forma predeterminada. Con la protección en pausa, busca al abrir la ventana principal. En la configuración puedes cambiar el intervalo, desactivar la búsqueda automática o buscar ahora. Elige **Sí**, revisa el progreso de descarga y confirma la solicitud de administrador de Windows para instalar.

**Ctrl+F** abre la búsqueda, **F6** los detalles y **Windows+B** el área de notificación. Selecciona el icono de PowerOw y pulsa **Mayús+F10** para abrir el menú con **Configuración…** y **Buscar actualizaciones**. **Apoyo y contacto** enlaza con el proyecto, los informes de problemas y las donaciones voluntarias. Desinstala el programa desde la configuración de Windows. [Informar de un problema](https://github.com/proszczok2002/PowerOw/issues) [Licencia MIT](LICENSE)

El icono del área de notificación muestra el número y los nombres de las funciones activas en segundo plano. La opción **Funciones en segundo plano** muestra el estado de la protección y la búsqueda de actualizaciones. Puedes desmarcar **Confirmar los cambios en las entradas de inicio** en la configuración. Esta opción viene marcada de forma predeterminada.

En la configuración, activa **Mostrar u ocultar PowerOw con Ctrl+Mayús+F9** para usar el atajo desde otras aplicaciones.

Con la protección activa, PowerOw avisa de las nuevas entradas de inicio incluso desde el área de notificación. Pulsa **Ctrl+H** para ver el nombre y la ubicación de cada entrada detectada en el registro de actividad.

Selecciona una entrada con estado **Desactivada en Windows** y pulsa **Ctrl+E** o elige **Volver a activar**. **Desactivar en Windows** cambia el ajuste de Windows para las entradas `Run`, las carpetas de inicio y las tareas MSIX/UWP compatibles. PowerOw comprueba la lista visible aproximadamente cada 20 segundos, incluso con la protección en pausa. Si otro programa elimina una entrada de inicio, desaparece de la lista sin pulsar **F5**. Para los servicios desactivados fuera de PowerOw, confirma el inicio automático. Las directivas de Windows siguen vigentes.

Una ventana compacta muestra la preparación y el avance de la instalación. Después, puedes leer o copiar las notas, abrir PowerOw o cerrar las notas. PowerOw lee la versión de un archivo de la última publicación de GitHub incluso con la cuota de la API REST agotada. La actualización con el instalador completo conserva los ajustes de inicio de sesión y de protección.

La configuración de UAC de Windows determina si aparece una confirmación adicional. Cuando el modo de aprobación de administrador está totalmente desactivado (`EnableLUA=0`), PowerOw 1.08 o posterior puede iniciar la actualización en la sesión de escritorio de la misma cuenta de administrador. Si una versión anterior no puede iniciar la actualización, ejecuta manualmente el instalador completo de la versión 1.08.

## 简体中文

同一个简洁窗口会显示准备和安装进度。安装结束后，你可以阅读或复制版本说明、打开 PowerOw，或关闭说明。即使 GitHub REST API 的请求额度用尽，PowerOw 仍可从最新版本附带的文件中读取版本信息。使用完整安装程序更新时，会保留当前的登录启动和保护设置。

启用保护后，即使 PowerOw 在通知区域后台运行，也会报告新添加的启动项。按 **Ctrl+H** 可在活动日志中查看检测到的启动项名称及其位置。

选中标为 **已在 Windows 中禁用** 的启动项，按 **Ctrl+E**，或选择 **重新启用**。**在 Windows 中禁用** 会更改 `Run` 注册表项、启动文件夹和受支持的 MSIX/UWP 任务在 Windows 中的开关。即使暂停保护，PowerOw 也会大约每 20 秒检查一次当前显示的列表。如果其他程序删除了某个启动项，该项会自动从列表消失，无需按 **F5**。对于在 PowerOw 之外禁用的服务，请确认是否设置为自动启动。Windows 策略仍然有效。

PowerOw 用于管理 Windows 启动项。您可以禁用、删除和恢复启动项，也可以启用保护以阻止它们重新出现。下载 `PowerOw-Setup.exe` 后，请核对 SHA-256 校验值并确认管理员权限。选择语言和安装目录，接受 Windows SDK 组件条款，然后选择桌面快捷方式、登录时启动和启动项保护。 [最新版本](https://github.com/proszczok2002/PowerOw/releases/latest)

保护已启用时，PowerOw 默认每隔 15 分钟在后台检查更新。暂停保护后，打开主窗口时才会检查。您可以在设置中更改间隔、关闭自动检查或立即手动检查。选择**是**后，您可以查看下载进度。下载验证成功后，请在 Windows 对话框中确认管理员权限以开始安装。

Windows 的 UAC 设置决定是否显示额外的确认提示。当管理员批准模式完全关闭时（`EnableLUA=0`），PowerOw 1.08 及更高版本可在同一管理员账户的桌面会话中启动更新。如果旧版本无法启动更新，请手动运行 1.08 的完整安装程序。

按 **Ctrl+F** 搜索，按 **F6** 查看详细信息，按 **Windows+B** 前往通知区域。选中 PowerOw 图标后按 **Shift+F10**，即可打开包含**设置…**和**检查更新**的菜单。**支持与联系**提供项目、问题反馈及自愿捐助的链接。可从 Windows 设置卸载程序。 [报告问题](https://github.com/proszczok2002/PowerOw/issues) [MIT 许可证](LICENSE)

通知区域中的 PowerOw 图标会显示正在运行的后台功能数量和名称。在菜单中选择 **后台功能**，可查看启动保护和更新检查状态。可在设置中取消勾选默认选中的 **更改启动项前要求确认**。

在设置中勾选 **按 Ctrl+Shift+F9 显示或隐藏 PowerOw 窗口**，即可从其他应用中使用该快捷键。
