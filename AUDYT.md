# Audyt PowerOw

## Wydanie 1.11 (v1.0.11)

Na Windows 11 z uruchomionym NVDA usunięto próbny wpis `Run` poza PowerOw. Wpis zniknął z otwartego okna bez naciskania F5. Zachowano filtr, zaznaczenie i fokus na pozostałym wpisie. Przy wstrzymanej ochronie dodano i usunięto zadanie Harmonogramu. Obie zmiany pojawiły się automatycznie. Osobna próba potwierdziła ponowne pokazanie istniejącego okna skrótem Ctrl+Shift+F9.

Testy automatyczne obejmują zachowanie ostatnio odczytanych wpisów przy niepełnym odczycie źródła i usunięcie ich po pomyślnym odczycie potwierdzającym zmianę.

## Wydanie 1.10 (v1.0.10)

W odłączonej od sieci VM z Windows 11 uruchomiono instalator 1.10 o zweryfikowanej sumie SHA-256 przez mechanizm aktualizacji z publicznej wersji 1.09. Po zaakceptowaniu monitu UAC instalator zakończył pracę kodem 0. Suma zainstalowanej biblioteki odpowiadała dokładnie paczce 1.10. Usługa ochrony i Defender działały po instalacji.

NVDA odczytał nazwę, rolę i stan domyślnie odznaczonego pola skrótu. Po włączeniu **Ctrl+Shift+F9** ukrywał okno w zasobniku, pokazywał je z Eksploratora i przywracał z minimalizacji. Próba potwierdziła zapis opcji po ponownym uruchomieniu PowerOw i zwolnienie kombinacji po odznaczeniu. Gdy kombinację rezerwował drugi proces, NVDA odczytał komunikat, a ustawienie pozostało odznaczone. [Rejestracja skrótu w Windows](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-registerhotkey)

Testy z czystej kopii kodu zaliczyły 4117 kontroli, w tym 227 kluczy w ośmiu językach oraz 24 kombinacje języka i motywu.

## Wydanie 1.09 (v1.0.9)

Na Windows 11 x64 z aktywnym Defenderem zweryfikowano instalator z końcowego wydania i uruchomiono go ścieżką aktualizacji z roboczej kompilacji 1.08. Zaakceptowano rzeczywisty monit administratora. Instalacja zakończyła się kodem 0, a suma zainstalowanej biblioteki odpowiadała dokładnie kompilacji wydania. Usługa ochrony działała po instalacji.

NVDA odczytał nazwę, rolę i oba stany pola **Potwierdzaj zmiany w autostarcie**. Przy domyślnej opcji odmówiono wyłączenia próbnego wpisu rejestru. Po odznaczeniu opcji wpis wyłączono i przywrócono z klawiatury bez dodatkowego pytania. Zapis ustawienia sprawdzono w preferencjach konta oraz w następnym otwarciu okna.

Po przełączeniu ochrony i automatycznego sprawdzania aktualizacji NVDA odczytał na ikonie 2, 1 i 0 aktywnych funkcji. Polecenie **Funkcje w tle** otworzyło szczegóły w polu tylko do odczytu. Eksplorator użył stałej nazwy ikony i aktualnego opisu. Windows 11 w mowie powtórzył nazwę PowerOw, a licznik i lista odpowiadały bieżącemu stanowi. [Struktura opisu ikony Windows](https://learn.microsoft.com/en-us/windows/win32/api/shellapi/ns-shellapi-notifyicondataw)

Tuż po publikacji 1.08 zwykłe żądanie o manifest najnowszego wydania dostało z pamięci podręcznej przekierowanie do 1.07. Stary aktualizator potraktował ten manifest jako potwierdzenie bieżącej wersji. To samo żądanie po dodaniu `Cache-Control: no-cache` i `Pragma: no-cache` wskazało 1.08. Późniejsze zwykłe żądanie także zwróciło 1.08. [Adres najnowszego pliku w GitHub Releases](https://docs.github.com/en/repositories/releasing-projects-on-github/linking-to-releases) [Rewalidacja cache w HTTP](https://www.rfc-editor.org/rfc/rfc9111.html#section-5.2.1.4)

1.09 żąda rewalidacji pierwszego, zmiennego adresu manifestu. Pobieranie plików oznaczonych numerem wydania korzysta ze zwykłego cache, a zapasowe API zachowuje dotychczasowe limity. Test odtwarza stare przekierowanie i potwierdza wykrycie nowej wersji bez wywołania API. Pełny przebieg zaliczył 4081 kontroli, w tym 225 kluczy w ośmiu językach i 24 kombinacje języka i motywu.

## Wydanie 1.08 (v1.0.8)

Na Windows 11 x64 z aktywnym Defenderem wykonano próbę po restarcie i rzeczywistym wyłączeniu trybu zatwierdzania przez administratora (`EnableLUA=0`). Explorer i proces testowy miały pełne, nierozdzielone tokeny tego samego konta i sesji. Zainstalowana 1.07 odmówiła uruchomienia instalatora 1.08. Ten sam instalator przeszedł przez kod aktualizatora 1.08 i zakończył się kodem 0 bez dodatkowego monitu Windows. [Ustawienia UAC w Windows](https://learn.microsoft.com/en-us/windows/security/application-security/application-control/user-account-control/settings-and-configuration?tabs=reg)

NVDA na tej maszynie odczytał przygotowanie, pasek instalacji i pole **Opis zmian**. Klawiaturą sprawdzono nawigację w polu tylko do odczytu, kopiowanie całego opisu, zamknięcie okna i otwarcie zaktualizowanego PowerOw.

Przy ustawieniu **Nigdy nie powiadamiaj** Explorer nadal miał ograniczony token, a instalator zakończył pracę kodem 0. Po przywróceniu domyślnego UAC Windows wyświetlił rzeczywisty monit dla instalatora. Po potwierdzeniu instalator też zakończył pracę kodem 0. We wszystkich trzech próbach wykorzystano identyczną paczkę z końcowego wydania.

Kontrole automatyczne objęły odrzucenie manifestu z pustym elementem listy plików oraz przejście rzeczywistej obsługi ręcznego sprawdzania po otrzymaniu nieprawidłowych metadanych. Sprawdzono pobieranie z weryfikacją SHA-256, 217 kluczy w ośmiu językach i 24 kombinacje języka i motywu. Pełny przebieg zaliczył 3897 kontroli.

## Wydanie 1.07 (v1.0.7)

Na testowym Windows 11 ustawiono suwak UAC na **Nigdy nie powiadamiaj**. Rejestr wskazywał `EnableLUA=1` i `ConsentPromptBehaviorAdmin=0`. Zwykła sesja z gotowym Eksploratorem zakończyła aktualizację już w 1.06. Windows zgodnie z ustawieniem podniósł uprawnienia bez dodatkowego monitu. [Jak działa UAC](https://learn.microsoft.com/en-us/windows/win32/secauthz/user-account-control)

W prywatnym procesie testowym wywołano produkcyjny kod aktualizacji. 1.06 odmówiła przy zapisanym podniesionym tokenie i przy braku zapisanego tokenu. Gdy stan początkowy zawierał ograniczony token powiązany z tokenem administratora, Windows zwrócił kod 1346. 1.07 we wszystkich trzech próbach pobrała ograniczony token z działającego Eksploratora, a uruchomiony instalator zakończył pracę kodem 0. Token, konto i sesja rzeczywistego Eksploratora pozostały oryginalne. Każda próba sprawdzała sumę instalatora i użytej biblioteki PowerOw. [Dokumentacja duplikowania tokenów](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/ntifs/nf-ntifs-zwduplicatetoken)

Po przywróceniu domyślnego UAC powtórzono próbę z zapisanym podniesionym tokenem. Windows pokazał rzeczywisty monit dla końcowego instalatora 1.07. Po potwierdzeniu instalator zakończył pracę kodem 0. NVDA odczytał przygotowanie, pasek postępu i opis zmian. Klawiaturą sprawdzono skopiowanie opisu, zamknięcie okna oraz otwarcie PowerOw.

Przebieg automatyczny objął 217 kluczy w ośmiu językach oraz 24 kombinacje języka i motywu. Zaliczył 3895 kontroli.

## Wydanie 1.06 (v1.0.6)

Instalator rozróżnia odmowę uprawnień, niedozwoloną ścieżkę, zajęty katalog, błąd odczytu i błąd uruchomienia sprawdzania. Przy awarii uruchomienia zapisuje oryginalny kod Windows i opis systemowy. Gdy sprawdzanie wykaże problem z katalogiem, log podaje jego element i powód odmowy. [Dokumentacja Inno Setup Exec](https://jrsoftware.org/inno-setup/documentation/topic_isxfunc_exec.htm)

Kreator odmówił instalacji w ścieżce z nadrzędnym katalogiem zapisywalnym przez zwykłe konta, w podkatalogu Windows, w ścieżce przecinającej plik oraz w zajętym katalogu. Zawartość i uprawnienia zajętego folderu zostały zachowane. Osobny instalator testowy z nieuruchamialnym pomocnikiem wyświetlił rzeczywisty kod 216 i zapisał jego opis systemowy. Po odmowach nie powstała rejestracja PowerOw. Plik testowy jest poza wydaniem.

Na Windows 11 x64 z aktywnym Defenderem wykonano próby pełnego kreatora i cichej aktualizacji. Przy ręcznej naprawie z istniejącym skrótem NVDA odczytał wybór skrótu. Po zakończeniu skrót pozostał na pulpicie. Autostart wcześniej wyłączony w ustawieniach PowerOw pozostał wyłączony, a ochrona pozostała wstrzymana. W cichym trybie NVDA odczytał przygotowanie, postęp oraz opis zmian. Sprawdzono zamknięcie dialogu, kopiowanie całego opisu i otwarcie programu.

Próbę czystej instalacji powtórzono na końcowym instalatorze. Domyślne opcje zapisały włączony autostart, aktywną ochronę i oba skróty. Test logowania na wcześniejszej kompilacji tej poprawki potwierdził uruchomienie PowerOw z podniesionym tokenem, bez monitu UAC. NVDA odczytał ikonę i menu zasobnika przed otwarciem głównego okna.

W osobnej próbie proces testowy przytrzymał otwarty plik licencji w katalogu programu. Instalator wyświetlił komunikat o potrzebie restartu. Dziennik potwierdził odłożenie podmiany, pominięcie konfiguracji usługi i brak uruchomienia programu w sesji użytkownika. Po restarcie sprawdzono sumę podmienionego pliku i działającą usługę. PowerOw pozostał wyłączony przy logowaniu zgodnie z ustawieniem próby. Kolejność zdarzeń sprawdzono w implementacji użytej wersji Inno Setup. [Kod źródłowy Inno Setup 6.7.2](https://github.com/jrsoftware/issrc/blob/is-6_7_2/Projects/Src/Setup.Install.HelperFunc.pas#L481-L505)

Dezinstalator usunął folder wraz z dodanymi plikami, skróty, rejestrację, zadanie i usługę. Cel złącza wskazującego poza katalog programu został zachowany. NVDA odczytał pytanie o usunięcie całego folderu oraz zakończenie dezinstalacji.

Testy automatyczne objęły 216 kluczy w ośmiu językach, 24 kombinacje języka i motywu oraz symulację przywrócenia publicznego pliku wydania przed upływem limitu GitHub REST API. Ponowienie pobrania pliku nie wysyłało dodatkowych zapytań do objętego limitem API. Pełny przebieg zaliczył 3878 kontroli. [Limity GitHub REST API](https://docs.github.com/en/rest/using-the-rest-api/rate-limits-for-the-rest-api)

Po publikacji zainstalowana 1.05 wykryła 1.06 i pobrała paczkę z publicznego wydania. Suma pobranego pliku zgadzała się z wydaniem przed akceptacją UAC. Po aktualizacji sprawdzono uruchomiony build, działającą usługę, włączoną ochronę, włączone zadanie z najwyższymi uprawnieniami i zachowane ustawienia języka oraz interwału 30 minut. W publicznej próbie przechwycenie mowy i fokus nie zaliczyły pełnego scenariusza z NVDA. Przy próbie z tym samym pakietem uruchomionym z Eksploratora zaliczono odczyt przygotowania, postępu i opisu zmian oraz trzy czynności w oknie końcowym. [Wydanie 1.06](https://github.com/proszczok2002/PowerOw/releases/tag/v1.0.6)

## Wydanie 1.05 (v1.0.5)

Na Windows 11 26H2 x64 otwarto pełny kreator w Eksploratorze po usunięciu folderu poprzedniej instalacji, zadania i usługi. Zostawiono zaznaczoną opcję autostartu i wyłączono otwarcie aplikacji na końcu. Przed wyłączeniem VM zadanie było włączone i jeszcze się nie wykonało. Po uruchomieniu Harmonogram odnotował wyzwalacz logowania. PowerOw pojawił się z podniesionym tokenem bez monitu UAC. Polski NVDA 2026.3.1 odczytał ikonę i nazwę menu zasobnika, zanim otwarto główne okno. Zmiana ustawienia PowerOw na wyłączone i ponownie na włączone zmieniła stan rzeczywistego zadania. [Zadania logowania Microsoftu](https://learn.microsoft.com/en-us/windows/win32/taskschd/logontrigger)

Po UAC pierwszy widoczny ekran instalatora aktualizacji pokazuje przygotowanie w oknie **Postęp aktualizacji**. Pasek i procent instalacji wyświetlają się w tym samym widoku. W rejestrze instalacji potwierdzono uruchomienie opisu zmian, zapis stanu i zakończenie procesu instalatora. Próby wykonano z aktywną ochroną w czasie rzeczywistym. Po aktualizacji definicji Defendera ponowiono próbę startu pakietu. [Parametry instalacji Inno Setup](https://jrsoftware.org/inno-setup/documentation/topic_setupcmdline.htm) [Definicje programu Microsoft Defender](https://www.microsoft.com/en-us/wdsi/defenderupdates)

Aktualizator zaczyna od `PowerOw-update.json` w najnowszym wydaniu. Test sprawdza rzeczywisty format odnośnika do pliku Releases, przekierowania i odrzucenie obcego repozytorium. W przypadku braku pliku sprawdzanie korzysta z GitHub REST API i respektuje limity. Pobieranie nadal weryfikuje rozmiar i SHA-256. Czysta kompilacja przeszła 3756 kontroli, w tym strukturę interfejsu w ośmiu językach i 24 kombinacjach języka i motywu. [Łącza do plików wydań GitHuba](https://docs.github.com/en/enterprise-cloud@latest/repositories/releasing-projects-on-github/linking-to-releases)

Po publikacji porównano SHA-256 trzech plików pobranych z Releases. Na VM czasowo odłączono wyłącznie adres `api.github.com` i sprawdzono wydanie z menu zasobnika. NVDA odczytał **Masz najnowszą dostępną wersję PowerOw**. Publiczny manifest i instalator osiągalne przez Releases miały sumy zgodne z wydaniem. Po próbie przywrócono ustawienia połączenia na VM.

Automatyczna próba ze starszej 1.04 trafiła na `403` przy zerowej puli publicznego GitHub REST API. Ręczne przejście pełnym kreatorem zainstalowało 1.05. Kreator stosuje zaznaczenia z własnej strony opcji, która może przywołać poprzedni wybór instalatora. W próbie z zaznaczoną klawiaturą opcją autostartu i ochrony potwierdzono włączone zadanie i aktywną ochronę. [Pobierz PowerOw 1.05](https://github.com/proszczok2002/PowerOw/releases/download/v1.0.5/PowerOw-Setup.exe) [Limity GitHub REST API](https://docs.github.com/en/rest/using-the-rest-api/rate-limits-for-the-rest-api)

## Wydanie 1.04 (v1.0.4)

Publiczna wersja 1.03 wykryła 1.04 w zasobniku po odnowieniu puli GitHub REST API. NVDA odczytał ofertę poleceniem **NVDA+B**, postęp pobierania i instalacji oraz opis zmian po potwierdzeniu UAC. Sprawdzono wszystkie trzy przyciski w opisie. Suma pobranego instalatora zgadzała się z wydaniem na GitHubie. Ochrona, autostart z najwyższymi uprawnieniami i interwał 30 minut pozostały aktywne. W tym wydaniu przed paskiem pojawiała się standardowa strona przygotowania Inno. [Wydanie 1.04](https://github.com/proszczok2002/PowerOw/releases/tag/v1.0.4)

W osobnej próbie czysty instalator 1.04 zarejestrował zadanie przy zaznaczonej opcji autostartu. Po zakończeniu kreatora bez ręcznego otwierania aplikacji zamknięto i uruchomiono maszynę. Harmonogram odnotował uruchomienie przez wyzwalacz logowania. Proces PowerOw działał w sesji użytkownika z podniesionym tokenem i bez monitu UAC.

Na Windows 11 26H2 x64 z NVDA 2026.3.1 zainstalowano pakiet 1.04 na miejscu publicznej 1.03 z tymi samymi argumentami, których używa aktualizator 1.03. Okno **Postęp aktualizacji** pokazało tekstowy stan i pasek instalacji. Kontrolki kreatora były poza tym widokiem. NVDA odczytał stan i sygnalizował wzrost postępu. [Zdarzenia instalatora](https://jrsoftware.org/inno-setup/documentation/topic_scriptevents.htm)

Po instalacji fokus trafił do pola **Opis zmian**. Próba wpisania znaku potwierdziła tryb tylko do odczytu. Przycisk **Skopiuj do schowka** zapisał cały widoczny opis, a NVDA odczytał potwierdzenie. **Zamknij** zostawił program w zasobniku. Po ponownym otwarciu opisu przycisk **Otwórz PowerOw** przeniósł fokus do głównego okna w tym samym procesie.

Przed próbą świeżej instalacji usunięto z maszyny testowej poprzedni folder instalacji, usługę, zadanie i rejestrację. Pełny kreator udostępnił powitanie, warunki, wybór folderu i opcje instalacji. Zweryfikowano `C:\Program Files\PowerOw`, oba skróty, zadanie logowania i włączoną ochronę.

Czysta kompilacja przeszła 3733 kontrole. Testy obejmują osiem języków i 24 kombinacje struktury języka oraz motywu, osadzony opis zmian, SHA-256 i odpowiedzi API 403, 429 oraz 304. Próby z czytnikiem przeprowadzono w polskim interfejsie. Do odtworzenia na VM służą `GuestUiAudit.ps1 -Stage UpdateUiLocal -ExpectedUpdateVersion v1.0.4` dla pakietu `PowerOw-UpdateCandidate.exe` oraz `-Stage Setup -UseDefault -LeaveInstallerDefaults` dla `PowerOw-Setup.exe`.

## Wydanie 1.03 (v1.0.3)

Próby wykonano na Windows 11 26H2 x64, kompilacja `26300.9457`, z polskim NVDA 2026.3.1 i włączoną ochroną w czasie rzeczywistym programu Microsoft Defender. Przełączniki w ustawieniach Windows sprawdzono po ponownym otwarciu strony **Aplikacje → Autostart**. [Autostart w Windows](https://support.microsoft.com/en-us/windows/experience/startup-boot/configure-startup-applications-in-windows)

| Źródło | Sprawdzona operacja |
| --- | --- |
| `Run` konta, `Run` komputera i `Run` komputera w widoku 32-bitowym | Wyłączenie w ustawieniach Windows, odczyt stanu w PowerOw, włączenie klawiaturą z PowerOw i wyłączenie przez **Wyłącz w Windows**. Ponowne otwarcie ustawień potwierdziło oba stany. Oryginalne polecenia zachowały treść. |
| Skróty w `Startup` konta i wspólnym `Startup` | Ta sama próba dla obu folderów. Sumy SHA-256 plików skrótów pozostały zgodne z sumami sprzed przełączenia. |
| Zadania autostartu pakietów MSIX Desktop i UWP | Pierwsze włączenie świeżo zainstalowanych zadań przed otwarciem strony autostartu. Następnie wyłączenie w Windows oraz włączenie i wyłączenie w PowerOw. System potwierdził wszystkie przełączenia. W osobnej próbie zasada komputera zablokowała włączenie UWP. |
| Harmonogram zadań | `Ctrl+E` włączył wcześniej wyłączone zadanie logowania. Potwierdzono stan w Harmonogramie. |
| Usługa programu | NVDA odczytał pytanie o tryb automatyczny. Domyślne **Nie** pozostawiło usługę wyłączoną. Po **Tak** Windows zgłosił tryb `Automatic`. |

NVDA odczytał stan wpisu po przejściu na wiersz oraz polecenia **Włącz ponownie** i **Wyłącz w Windows** w menu z **Shift+F10**. W systemowym `StartupApproved` zaobserwowano 12-bajtowe rekordy z parami `00/01`. Testy automatyczne obejmują również `02/03`, `06/07`, nieznane rekordy, strukturę interfejsu dla 24 kombinacji języka i motywu i 202 komunikaty w ośmiu językach. Czysta kompilacja przeszła 3613 kontroli. [Stany zadań pakietowych](https://learn.microsoft.com/uwp/api/windows.applicationmodel.startuptaskstate) [Rejestr ustawień autostartu pakietu Teams](https://learn.microsoft.com/en-us/microsoftteams/teams-client-vdi-requirements-deploy#teams-autostart) [Konfiguracja usług Windows](https://learn.microsoft.com/windows/win32/api/winsvc/nf-winsvc-changeserviceconfigw)

Po zalogowaniu z wyłączonym autostartem żaden z pięciu klasycznych programów próbnych się nie uruchomił. Następnie włączono autostart w PowerOw i wykonano zimny start maszyny. Każdy z pięciu programów zapisał znacznik faktycznego uruchomienia. Dla pakietów MSIX i UWP sprawdzono przełączniki systemowe. Pierwszy restart Windows zatrzymał się na ekranie ponownego uruchamiania, więc do pierwszego pomiaru logowania uruchomiono ponownie gościa z poziomu VirtualBox.

### Powiadomienia i ochrona

Na instalatorze wydania powtórzono `StartupSources`, `VerifyStartupHistory` i `NotificationsPaused`. NVDA odczytał każdą z 20 nowych rejestracji w tle. Wszystkie wpisy trafiły do dostępnego dziennika pod **Ctrl+H**. Próba przełącznika ochrony potwierdziła ciszę dla wpisu dodanego w czasie wstrzymania i powiadomienie o wpisie dodanym po wznowieniu. W pierwszej próbie Windows pokazał wyskakujące powiadomienie OneDrive, a komunikat PowerOw został odczytany po upływie limitu czasu skryptu. Dziennik PowerOw i log NVDA potwierdziły ten odczyt. Próbę powtórzono z dłuższym limitem oczekiwania skryptu.

### Publiczna aktualizacja z 1.02

Publiczny endpoint `releases/latest` zwrócił `403 rate limit exceeded` z wyczerpaną pulą i czasem odnowienia. Po upływie terminu wersja 1.02 wykryła `v1.0.3` w zasobniku przez zwykłe publiczne połączenie. NVDA odczytał otwartą ofertę poleceniem **NVDA+B**, następnie odczytał postęp pobierania i instalacji. Monit UAC zatwierdzono klawiaturą. [Limity API GitHuba](https://docs.github.com/en/rest/using-the-rest-api/rate-limits-for-the-rest-api)

Instalator pobrany przez aktualizator i osobno pobrany publiczny plik miały SHA-256 `318530448944D1193418CAECB4E038CD1896BF787584E35DBAF9BBE453CE495F`. Z zasobnika otwarto uruchomiony po instalacji PowerOw 1.03. Plik DLL odpowiadał kompilacji tagu, zachowały się zapis ustawień, interwał 30 minut i uruchamianie z najwyższymi uprawnieniami. Usługa ochrony i Defender działały. [Wydanie 1.03](https://github.com/proszczok2002/PowerOw/releases/tag/v1.0.3)

### Powtórzenie prób na maszynie wirtualnej

W testowej maszynie z kontem `PowerOwAudit` użyj podpisanego pakietu `StartupProbe.msix` ze wzorca `tests/fixtures/StartupProbe.AppxManifest.xml` oraz jego publicznego certyfikatu `StartupProbe.cer`. Umieść je w katalogu prób obok `GuestUiAudit.ps1` i `GuestStartupManagement.ps1`. Uruchom skrypt z podniesionymi uprawnieniami na interaktywnym pulpicie.

1. Użyj `-Stage StartupManagement -ManagementPhase Switches`, by sprawdzić oba kierunki przełączania i pozostawić wpisy próbne wyłączone.
2. Uruchom Windows ponownie i poczekaj, aż zakończy się uruchamianie aplikacji po zalogowaniu. Użyj `-Stage StartupManagement -ManagementPhase EnableAfterRestart`, by sprawdzić brak uruchomienia pięciu programów próbnych i włączyć ich autostart.
3. Po kolejnym restarcie użyj `-Stage StartupManagement -ManagementPhase VerifyLogon`, by sprawdzić znaczniki startu i usunąć dane próbne. W razie przerwania użyj `-ManagementPhase Cleanup`.

## Wydanie 1.02 (v1.0.2)

Próbę wykonano na Windows 11 x64 z polskim NVDA 2026.3.1. W wydaniu 1.01 NVDA odczytał powiadomienie dla nowej wartości rejestru, a dodanie zadania z wyzwalaczem logowania nie wywołało powiadomienia. W 1.02 wykrywanie korzysta również ze źródeł zadań, usług aplikacji i pakietów. Opiera się na porównaniu kolejnych odczytów podczas włączonej ochrony. [Wyzwalacz logowania](https://learn.microsoft.com/windows/win32/taskschd/logontrigger) [Wyzwalacz startu komputera](https://learn.microsoft.com/windows/win32/taskschd/boottrigger) [Deklaracje aplikacji pakietowych](https://learn.microsoft.com/windows/apps/desktop/modernize/desktop-to-uwp-extensions)

| Źródło | Próby powiadomień w zasobniku |
| --- | --- |
| Rejestr | `Run`, `RunOnce` i `Policies\Explorer\Run` konta oraz zapis z obu widoków komputera. Łącznie dziewięć rejestracji. |
| Foldery Startup | Zwykły plik i skrót w folderze konta oraz we wspólnym folderze. |
| Harmonogram zadań | Zadanie logowania, zadanie startu oraz zadanie startu dodane w stanie wyłączonym. |
| Usługi aplikacji | Automatyczny start oraz automatyczny start z opóźnieniem. |
| MSIX/UWP | Zainstalowany pakiet testowy z deklaracją `desktop:StartupTask` oraz `uap5:StartupTask`. |

NVDA odczytał wszystkie 20 nowych nazw przy fokusie pozostawionym w Eksploratorze, a w dzienniku zapisał się jeden rekord z lokalizacją dla każdej rejestracji. Próby wykluczenia objęły zadanie okresowe, usługę uruchamianą ręcznie i usługę z plikiem w katalogu Windows. Windows współdzieli klucz zasad komputera między widokami rejestru, więc PowerOw odczytuje go raz. [Obszar powiadomień Windows](https://learn.microsoft.com/windows/win32/shell/notification-area) [Klucze współdzielone w WOW64](https://learn.microsoft.com/windows/win32/winprog64/shared-registry-keys)

Skrót **Ctrl+H** przeniósł fokus do pola **Dziennik działań** z wszystkimi 20 wynikami. Czysta kompilacja z tagu przeszła 3552 kontrole, w tym sprawdzenie 199 komunikatów w ośmiu językach oraz dostępnych nazw dla 24 kombinacji języka i motywu. Instalator zawiera osiem języków. Próby interakcji na żywo wykonano z polskim NVDA na Windows 11.

Po wstrzymaniu ochrony wpis próbny pozostał bez powiadomienia. Po wznowieniu PowerOw potraktował go jako część stanu początkowego. Dla następnego wpisu NVDA odczytał alert, a dziennik zapisał nazwę i lokalizację.

### Publiczna aktualizacja z 1.01

- Wersja 1.01 wykryła stabilny tag `v1.0.2` w tle. NVDA odczytał ofertę, domyślne **Nie** ją zamknęło, a ręczne sprawdzenie w ustawieniach pokazało ją ponownie. Następnie zaakceptowano aktualizację oraz UAC. W osobnej próbie zaakceptowano ofertę bezpośrednio z zasobnika i NVDA odczytał postęp pobierania oraz instalacji. Zapis mowy z pierwszej próby pominął osobną zapowiedź przed przejściem do UAC. [Wydanie 1.02](https://github.com/proszczok2002/PowerOw/releases/tag/v1.0.2)
- Plik pobrany przez aktualizator i plik pobrany niezależnie mają SHA-256 `3E0609799A6B5674362E67895EF894CC7119DDE83C5370E08F4EF769F979B122`. Instalacja przy włączonym Defenderze uruchomiła PowerOw v1.0.2. Pozostały zapisane autostart z najwyższymi uprawnieniami, ochrona i ustawiony interwał 30 minut.
- Klawisz menu na ikonie zasobnika przeniósł fokus na pierwsze polecenie, które NVDA odczytał przed użyciem strzałki. Z zasobnika otwarto ustawienia i sprawdzono wersję. Po instalacji wyłączono i ponownie włączono autostart oraz ochronę w interfejsie i sprawdzono stan zadania Harmonogramu oraz zapisu ochrony.

### Odtworzenie prób

Próby odtwarzają etapy `Notifications`, `StartupSources` i `NotificationsPaused` skryptu [GuestUiAudit.ps1](tests/GuestUiAudit.ps1). Etap `VerifyStartupHistory` z parametrem `-StartupProbeTag` przyjmuje identyfikator wpisany w protokole `StartupSources`. Umieść [GuestStartupSources.ps1](tests/GuestStartupSources.ps1) obok głównego skryptu. W odizolowanej VM umieść podpisany `StartupProbe.msix` i publiczny `StartupProbe.cer` w `C:\PowerOwAuditFinal`. Pakiet próbny można zbudować z [manifestu](tests/fixtures/StartupProbe.AppxManifest.xml), lokalnego testowego pliku `Probe.exe` i dwóch grafik PNG `Logo.png` oraz `SmallLogo.png`. Próba instaluje pakiet i certyfikat testowy w VM, a po zakończeniu je usuwa. [Budowa pakietu MSIX](https://learn.microsoft.com/windows/msix/package/create-app-package-with-makeappx-tool) [Podpisywanie pakietu](https://learn.microsoft.com/windows/msix/package/sign-app-package-using-signtool)

Do próby publicznej aktualizacji użyj `UpdateFromTray` oraz parametru `-ExpectedUpdateVersion v1.0.2` po wystąpieniu oferty w zasobniku v1.0.1. W trakcie próby potwierdź monit UAC w systemie gościa.

## Wydanie 1.01 (v1.0.1)

- Publiczne wydanie jest oznaczone jako stabilne. Aktualizator v1.0 odczytuje tag `v1.0.1`, a interfejs używa go w tytule. SHA-256 instalatora pobranego niezależnie z GitHuba i pliku pobranego wewnątrz aktualizatora były zgodne z metadanymi wydania i plikiem `SHA256SUMS.txt`. [Wydanie 1.01](https://github.com/proszczok2002/PowerOw/releases/tag/v1.0.1)
- W Windows 11 z polskim NVDA 2026.3.1 publiczna wersja 1.0 z włączoną ochroną pokazała ofertę w tle. Użyto Alt+Tab, aby przejść do pytania, i wybrano domyślne **Nie**. Następnie z ustawień wybrano **Sprawdź aktualizacje teraz** i potwierdzono pobieranie. NVDA odczytał postęp pobierania, informację o zweryfikowaniu pliku oraz postęp instalacji. Monit UAC potwierdzono klawiaturą.
- Instalacja zakończyła się przy włączonym Defenderze, a program sam otworzył okno **PowerOw v1.0.1**. Plik aplikacji odpowiadał kompilacji wydania. Zachowały się zadanie z najwyższymi uprawnieniami, stan ochrony i ustawienia użytkownika, w tym interwał 30 minut.
- Zasobnik przekazuje fokus do menu po otwarciu. NVDA odczytał **Menu PowerOw w zasobniku** i **Otwórz PowerOw** przed użyciem strzałki. Wybranie **Ustawienia…** przeniosło fokus na język interfejsu. Wybranie **Sprawdź aktualizacje** odczytało komunikat o aktualnej wersji. Oba polecenia zadziałały przy schowanym głównym oknie.
- Po aktualizacji wyłączono i ponownie włączono autostart i ochronę w ustawieniach. Zweryfikowano rzeczywistą zmianę stanu zadania Harmonogramu i zapisu ochrony, a następnie powrót do pierwotnej konfiguracji.
- Aplikacja przeszła 3510 kontroli, w tym sprawdzenie 197 kluczy w ośmiu językach, dostępnych nazw elementów w 24 zestawieniach języka i motywu oraz walidacji odpowiedzi aktualizatora. Instalator zbudowano z ośmioma językami. Każda wersja językowa README i opisu wydania zawiera nowe polecenia zasobnika.

## Zakres źródeł Windows

Dokumentacja Autorun Organizer opisuje włączanie, wyłączanie, usuwanie i pilnowanie wyłączonych wpisów. Dokumentacja Sysinternals pokazuje także źródła diagnostyczne Windows i sposób filtrowania ich według producenta. Domyślny widok PowerOw obejmuje aplikacje rejestrowane do logowania lub startu komputera. Osobne filtry obejmują zadania i usługi programów. [Autorun Organizer](https://www.chemtable.com/autorun-organizer.htm) [Sysinternals Autoruns](https://learn.microsoft.com/sysinternals/downloads/autoruns)

| Obszar | Ustalenie i implementacja |
| --- | --- |
| Logowanie i widoki rejestru | `Run` jest wykonywany po logowaniu, a `RunOnce` działa jednorazowo. PowerOw czyta także maszynowy widok 32-bitowy. Kopia zachowuje typ i tekst wartości wraz z dosłownymi zmiennymi środowiskowymi. [Run i RunOnce](https://learn.microsoft.com/windows/win32/setupapi/run-and-runonce-registry-keys) [Widoki WOW64](https://learn.microsoft.com/windows/win32/winprog64/registry-redirector) |
| Zasady systemowe i katalogi | Widoczne są pozycje z `Policies\Explorer\Run`. Foldery startowe są odczytywane dla bieżącego konta i wszystkich użytkowników. Skróty oglądane są bez wykonywania. Jeżeli odtworzenie koliduje z aktualnym wpisem, PowerOw zachowuje kopię i zgłasza konflikt. [Konfiguracja autostartu w Windows](https://support.microsoft.com/windows/configure-startup-applications-in-windows-115a420a-0bff-4a6f-90e0-1934c844e473) |
| Harmonogram | Odczyt z COM obejmuje zadania ukryte dostępne dla konta administratora. Zadania mają stan, wyzwalacze i akcje. Dla typów możliwych do odtworzenia bez hasła w kopii jest XML i deskryptor uprawnień. Przy ponownej rejestracji program wyłącza wyzwalacz rejestracji zadania. [Interfejs Harmonogramu](https://learn.microsoft.com/windows/win32/taskschd/task-scheduler-interfaces) [Rejestracja i typy logowania](https://learn.microsoft.com/windows/win32/taskschd/taskfolder-registertaskdefinition) |
| Usługi programów | Osobny filtr pokazuje obsługiwane usługi programów. Wyłączanie przez SCM i przywracanie odtwarzają tryb uruchamiania, w tym flagę opóźnienia. [ChangeServiceConfig](https://learn.microsoft.com/windows/win32/api/winsvc/nf-winsvc-changeserviceconfigw) [Tryb opóźniony](https://learn.microsoft.com/windows/win32/api/winsvc/nf-winsvc-changeserviceconfig2w) |
| MSIX/UWP | Lista pakietów pochodzi z PackageManager. Z manifestów odczytywane są deklaracje `windows.startupTask`. Do przełączania tych wpisów jest dostęp z PowerOw do ustawień Windows. Publiczne API StartupTask zwraca stan z kontekstu pakietu aplikacji. [PackageManager](https://learn.microsoft.com/uwp/api/windows.management.deployment.packagemanager) [StartupTask](https://learn.microsoft.com/uwp/api/windows.applicationmodel.startuptask) |
| Weryfikacja pliku | Odczyt właściwości, skrót SHA-256 i weryfikacja osadzonego podpisu Authenticode z lokalnych danych zaufania. Sprawdzenie dotyczy wskazanego lokalnego pliku. [WinVerifyTrust](https://learn.microsoft.com/windows/win32/api/wintrust/nf-wintrust-winverifytrust) |
| Ochrona | Działania **Wyłącz i pilnuj** oraz **Usuń i pilnuj** zapisują regułę dla konkretnej nazwy i lokalizacji. Kontrola cykliczna usuwa lub wyłącza ponowną rejestrację. Osobno można wstrzymać ochronę albo zdjąć regułę z pojedynczego wpisu. [Tryby ochrony w Autorun Organizer](https://www.chemtable.com/version-history.htm?prod_id=AutorunOrganizer) |

## Decyzje dotyczące uprawnień

Manifest aplikacji wymaga administratora, więc ręczny start jest objęty zwykłym UAC. Przy logowaniu zadanie Harmonogramu uruchamia interfejs z najwyższymi uprawnieniami członka grupy Administratorzy. Operacje dotyczące konta używają tokenu pulpitu. Usługa systemowa czyta reguły systemowe z katalogu zapisywalnego przez administratorów i SYSTEM. [Kontekst bezpieczeństwa Harmonogramu](https://learn.microsoft.com/windows/win32/taskschd/security-contexts-for-running-tasks)

Wybrana lokalizacja instalacji musi umożliwiać ochronę plików uruchamianych z podniesionymi uprawnieniami. Kontrola instalatora sprawdza ścieżkę, ACL, właścicieli katalogów i znacznik istniejącej instalacji. Dezinstalator usuwa skróty, zadanie, usługę i własny folder. Połączenia katalogów napotkane wewnątrz tego folderu odłącza bez usuwania ich celów. Pozostałości zablokowane przez Windows może skierować do usunięcia przy restarcie. [Punkty ponownej analizy w Windows](https://learn.microsoft.com/windows/win32/fileio/reparse-point-operations) [Usuwanie przy restarcie](https://learn.microsoft.com/windows/win32/api/winbase/nf-winbase-movefileexw)

## Dostępność

W wierszu standardowej listy znajdują się nazwa, stan, typ i zakres. Szczegóły są w polu tylko do odczytu. Akcje są dostępne z przycisków, standardowego menu i skrótów. Menu wpisu i zasobnika przygotowuje dostawców dostępności przed otwarciem i wybiera pierwszą dostępną pozycję po otwarciu. Taka ścieżka odpowiada zgłoszeniu ciszy po otwarciu menu kontekstowego w WinForms. [WinForms #15178](https://github.com/dotnet/winforms/issues/15178) [WinForms #15176](https://github.com/dotnet/winforms/issues/15176) [Powiadomienia Shell](https://learn.microsoft.com/windows/win32/shell/notification-area)

Główna lista grupuje aplikacje, ich zadania logowania i startu oraz deklaracje pakietowe. Podczas wyszukiwania komunikat o stanie ochrony nie przejmuje odczytu listy. Systemowe usługi, sterowniki i źródła przeznaczone do diagnostyki Windows są poza widokiem pracy.

## Wyniki prób autostartu i dezinstalacji

Próby interakcji wykonano w VirtualBox z Windows 11 x64 i polskim NVDA 2026.3.1. Testy autostartu i dezinstalacji powtórzono w różnych konfiguracjach tego środowiska.

- Klawiaturą obsłużono wybór języka, powitanie, wybór folderu, trzy pola dodatkowych zadań i zakończenie. Zadziałały naprawa wcześniejszej instalacji w `C:\Program Files\PowerOw` i świeża instalacja w wybranym `C:\Program Files\PowerOw QA`. Sprawdzono rzeczywisty stan skrótu, zadania Harmonogramu i ochrony po obu ustawieniach.
- Otwarcie skrótu z pulpitu i z menu Start wyświetliło zwykły monit UAC. Po ponownym uruchomieniu komputera włączony autostart uruchomił proces w sesji użytkownika z podniesionym tokenem i bez monitu. Po ponownym uruchomieniu z wyłączonym autostartem proces w sesji użytkownika nie pojawił się.
- Wchodząc do ustawień klawiaturą, włączono samą ochronę przy wyłączonym zadaniu. Wpis przywrócony przez próbę został usunięty. Po wyłączeniu ochrony wpis pozostał w rejestrze. Włączenie samego autostartu zmieniło stan zadania i utrzymało wstrzymaną ochronę.
- NVDA odczytał **Wyłącz** bezpośrednio po Shift+F10 na wierszu i **Otwórz PowerOw** bezpośrednio po klawiszu menu na ikonie w zasobniku. Sprawdzono też wejście do szczegółów, wyłączenie z ochroną, wykrycie powrotu wpisu w dzienniku i przywrócenie. Escape opuścił menu zasobnika, a Enter ponownie otworzył aplikację.
- Dezinstalacja z ustawień Windows zatrzymała PowerOw, usunęła katalog docelowy wraz z dodanymi plikami w podkatalogach, zadanie, usługę, rejestrację i skróty. Plik poza katalogiem wskazany przez dowiązanie katalogowe pozostał dostępny z pierwotną zawartością. Próba powiodła się również w wybranym folderze po wcześniejszym skasowaniu zadania logowania. NVDA odczytał ostrzeżenie o usunięciu całego folderu i komunikat o powodzeniu.
- Przeszły rzeczywiste operacje na wpisach próbnych konta, rejestrze 32-bitowym komputera, folderach autostartu, zadaniach i usłudze z opóźnionym startem.

W próbach z uruchomieniem instalatora lub dezinstalatora przez skrypt testowy Microsoft Defender przerwał działanie procesu tymczasowego Inno Setup i zgłosił `Behavior:Win32/SuspClickFix.G2`. Standardowe uruchomienie instalatora z Eksploratora i dezinstalacja z ustawień Windows zakończyły się pomyślnie przy włączonej ochronie w czasie rzeczywistym i sygnaturach 1.463.478.0. Weryfikacja na żywo dotyczy tej konfiguracji Windows 11 i polskiej mowy NVDA. [Opis zgłaszania błędnych detekcji do Microsoftu](https://learn.microsoft.com/defender-endpoint/defender-endpoint-false-positives-negatives)

## Aktualizacje, kontakt i języki

- Sprawdzono 196 kluczy i zmienne formatu w ośmiu językach. Aplikacja przeszła 3 493 kontrole, w tym 24 kombinacje języka i motywu oraz testy aktualizatora. Kompilator instalatora przetworzył osiem katalogów, osiem wstępów do warunków Windows SDK i lokalizowane komunikaty postępu. README i opis wydania mają polski na początku, a dalej siedem innych wersji językowych.
- W Windows 11 z NVDA 2026.3.1 sprawdzono wybór języka, odczyt strony warunków SDK, jej akceptację i wybory dotyczące skrótu, logowania i ochrony. W aplikacji NVDA odczytał wszystkie przyciski dialogu **Wsparcie i kontakt**. Escape przywrócił fokus na przycisku otwierającym.
- Gdy ochrona była wstrzymana, PowerOw w zasobniku nie pobrał informacji o wydaniu. Powiadomienie pojawiło się po otwarciu okna. Domyślny przycisk **Nie** zakończył pytanie bez przygotowania instalatora. Przy włączonej ochronie pytanie pojawiło się w tle. Gdy Windows zachował fokus w Eksploratorze, Alt+Tab przeniósł do pytania. W ustawieniach NVDA odczytał 15 minut i wybór 30 minut.
- Użyto lokalnej odpowiedzi zastępczej GitHuba oraz rzeczywistego instalatora testowego v1.0.1. NVDA odczytał postęp pobierania i instalacji. Odmowa UAC pozostawiła dotychczasową wersję. Akceptacja UAC pozwoliła zainstalować v1.0.1 i ponownie otworzyć PowerOw z zachowanym autostartem, ochroną i interwałem 30 minut. Monit UAC obsłużono klawiaturą.
- W testach sprawdzono również odrzucenie złej sumy SHA-256 i przekierowania poza dopuszczone adresy. Aktualizator produkcyjny korzysta z najnowszego stabilnego wydania własnego repozytorium. [API GitHub Releases](https://docs.github.com/en/rest/releases/releases#get-the-latest-release)
- Po usunięciu wersji testowej zainstalowano finalny pakiet v1.0 przy aktywnym Defenderze. Sprawdzono tytuł okna i zgodność zbudowanego pliku aplikacji. SHA-256 finalnego instalatora to `3E32F89F5A637AF253C027D2DC8BE9686AEABFBB61E5E952206C7347B3CF7464`.

## Uruchamianie prób

Test `tests/PowerOw.Checks.csproj` sprawdza klucze i zmienne tłumaczeń, 24 połączenia języka i motywu i rzeczywisty odczyt źródeł. Opcja `--guest` wykonuje również rzeczywiste operacje na wpisach próbnych w odizolowanym Windows. Zwykły token wybiera próby konta, a podniesiony token wybiera próby komputera.

Skrypt [GuestUiAudit.ps1](tests/GuestUiAudit.ps1) obsługuje kroki klawiaturą, sprawdza fokus przez UI Automation i zapisuje mowę NVDA. Do próby dezinstalacji służą etapy `PrepareUninstall` i `VerifyUninstall`. Między nimi uruchamia się dezinstalator z listy **Zainstalowane aplikacje**. Etap `ObserveUninstall` może równolegle zapisać odczyt ostrzeżenia i komunikatu końcowego przez NVDA.

Próbę przejścia z publicznej wersji 1.0 do 1.01 odtwarza etap `UpdateRetry`. Użyj `-ExistingUpdateOffer`, gdy oferta po sprawdzeniu w tle jest już widoczna. Monit UAC potwierdź na pulpicie maszyny testowej. Potem `VerifyUpdate` sprawdza ponowne otwarcie okna i zachowanie konfiguracji. Etap `Tray` oczekuje zainstalowanego najnowszego stabilnego wydania i sprawdza oba nowe polecenia zasobnika.

Po ponownym uruchomieniu maszyny skrypt [GuestBoot.ps1](tests/GuestBoot.ps1) sprawdza, czy proces PowerOw pojawił się zgodnie z ustawieniem autostartu, czy jego token ma podniesione uprawnienia oraz czy jest widoczny monit UAC.
