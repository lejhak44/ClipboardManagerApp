# Gabay sa paggamit ng Clipboard Manager

Itinatago ng Clipboard Manager ang mga login na tina-type mo araw-araw sa isang naka-encrypt na vault sa iyong PC,
at kino-copy ang alinman sa mga ito sa isang click o keyboard shortcut. Nasa loob din ng app ang gabay na ito:
pindutin ang `F1` sa kahit anong window.

<!-- topic: getting-started -->
## Pagsisimula

### Gumawa ng master PIN

Sa unang bukas mo ng app, hihingan ka nito ng **master PIN**. Ito ang nagpoprotekta sa lahat ng ise-save mo.

- Hindi bababa sa 4 na character. Puwede ang kahit anong character, at mas ligtas ang mas mahabang PIN o maikling parirala.
- I-type ito nang dalawang beses, saka i-click ang **Gumawa at Buksan**.
- **Huwag itong kalimutan.** Hindi na maibabalik ang nakalimutang PIN. Ang tanging paraan ay i-reset ang vault, na magbubura sa lahat ng preset mo.

Isang beses lang hinihingi ang PIN sa bawat bukas ng app. Pagkatapos noon, diretso na itong bubukas sa mga preset mo hanggang isara mo ang app.

### Punan ang unang preset

Ang **preset** ay naglalaman ng mga login ng isang account, halimbawa ang email at password ng account mo sa trabaho.
May dalawang sample na preset ang bagong vault: "Account sa trabaho" at "Personal na account".

1. Pumili ng preset sa listahan sa kaliwa.
2. I-click ang **I-edit** (o pindutin ang `Ctrl+E`), i-type ang email at password mo, saka i-click ang **I-save**.
3. I-click ang **Copy** sa tabi ng field, o pindutin ang `Ctrl+1` para sa unang field, `Ctrl+2` para sa pangalawa, at iba pa.
4. I-paste ito kung saan mo kailangan gamit ang `Ctrl+V`.

### Nasa system tray ang app

Kapag isinara o ini-minimize mo ang window, o pinindot ang `Esc`, nagtatago ito sa **system tray** (ang mga icon sa tabi
ng orasan), at patuloy na tumatakbo ang app. I-click ang icon sa tray para buksan ulit. I-right-click ito para sa mabilis
na settings, Tulong, at **Lumabas (isara nang tuluyan)**.

Kapag ginawa mo ang vault, ino-on din ng app ang **Buksan pag-start ng Windows**, kaya handa na ito sa tray pagka-sign in mo.
Puwede mo itong i-off sa Settings.

> **Tip:** Buksan ang gabay na ito kahit kailan gamit ang `F1`, ang **Tulong** na button sa main window, ang **Tulong** sa
> tray menu, o ang **Paano ito gumagana?** sa PIN screen. Hindi kailanman hihingi ng PIN ang Tulong.

<!-- topic: presets -->
## Pag-aayos ng mga preset

### Laman ng isang preset

- **Pangalan**, gaya ng "Account sa trabaho" o "Bangko".
- **Kulay**, para madaling makilala ang mga preset.
- **Grupo** (optional) na kinabibilangan nito.
- **Notes** (optional), halimbawa ang address ng website o isang paalala.
- **Mga field**: ang mga value na kino-copy mo. Bawat field ay may pangalan (gaya ng Email), value, at checkbox na **Nakatago**.

### Gumawa ng preset

I-click ang **Bagong Preset** o pindutin ang `Ctrl+N`. Nagsisimula ang bagong preset sa isang Email field at isang nakatagong
Password field. Magdagdag pa gamit ang **+ Email**, **+ Username**, **+ Password** o **+ Iba pang field**, at tanggalin ang
field gamit ang **✕**.

Nananatili ang mga field sa pagkakasunod-sunod ng pagdagdag mo. Ang unang siyam ay may shortcut na `Ctrl+1` hanggang `Ctrl+9`,
kaya ilagay sa una ang field na pinakamadalas mong i-copy.

Kailangan ng pangalan ang bawat preset at ang bawat field. Sasabihin ng editor kung may kulang.

### I-edit o burahin ang preset

- **I-edit:** piliin ang preset at i-click ang **I-edit**, pindutin ang `Ctrl+E`, o i-double-click ito sa listahan.
- **Burahin:** piliin ang preset at i-click ang **Burahin**. Magtatanong muna ang app, dahil hindi na ito maibabalik.

Agad na nase-save sa vault ang bawat pagbabago. Walang hiwalay na pag-save.

### Igrupo ang mga preset

Pinagsasama ng mga grupo ang magkakaugnay na preset, halimbawa Trabaho, Personal at Bangko. Nasa side menu sa kaliwa
ang **Lahat ng preset** at ang mga grupo mo, kasama ang bilang ng preset sa bawat isa. I-click ang isa para makita
lang ang mga preset nito.

- **Gumawa ng grupo:** i-click ang **Bagong grupo** sa ibaba ng side menu at mag-type ng pangalan.
- **Ilagay ang preset sa grupo:** i-edit ang preset at piliin ito sa **Grupo**. Isang grupo lang bawat preset.
  Ang bagong preset ay mapupunta sa grupong nakapili.
- **Palitan ang pangalan o burahin ang grupo:** piliin ito at i-click ang lapis o ang basurahan sa ibaba ng side menu.
  Mananatili ang mga preset kapag binura ang grupo; wala na lang silang grupo.

Naka-save sa naka-encrypt na vault ang mga pangalan ng grupo, gaya ng mga preset mo.

### Maghanap ng preset

Nakaayos ayon sa pangalan ang listahan. Pindutin ang `Ctrl+F` at i-type ang bahagi ng pangalan o notes ng preset para
salain ang listahan. Sa nakapiling grupo lang naghahanap, kaya piliin ang **Lahat ng preset** para hanapin ang lahat.
Pindutin ang `Esc` para i-clear ang paghahanap. Bubukas ulit ang app sa huling grupo at preset na ginamit mo.

### Baguhin ang laki ng mga column at window

I-drag ang divider sa kanan ng side menu o ng listahan ng preset para palaparin o pakiputin ang column na iyon,
halimbawa para mabasa ang mahahabang pangalan ng preset. Gumagalaw rin gamit ang mga arrow key ang divider na may
keyboard focus.

Tinatandaan ng app ang lapad ng dalawang column at kung saan mo iniwan ang bawat window nito. Para sa main window,
Help at preset editor, tinatandaan din ang laki at kung naka-maximize ang mga ito. Sa maliit na window, mas makitid ang
pagpapakita ng mga column at babalik sa lapad na pinili mo kapag may espasyo na ulit.

<!-- topic: copying -->
## Pag-copy at mga keyboard shortcut

I-click ang **Copy** sa tabi ng field para ilagay ang value nito sa clipboard. May maikling mensahe sa ibaba ng window na
nagsasabi kung aling field ang na-copy. Hindi kino-copy ang field na walang laman. Sasabihin ng app na i-edit ang preset
para lagyan ito.

Tuldok ang ipinapakita sa mga value ng **nakatagong** field. I-click ang **👁** para makita ang isa. Itatago ulit ito
kapag pumili ka ng ibang preset.

### Mga keyboard shortcut

Gumagana ang mga ito sa main window:

| Pindutin | Ginagawa nito |
| --- | --- |
| `Ctrl+1` … `Ctrl+9` | I-copy ang field 1 hanggang 9 ng napiling preset (numero sa itaas o numeric keypad) |
| `Ctrl+Shift+C` | I-copy lahat ng napiling preset (hindi kasama ang mga nakatagong field) |
| `Ctrl+F` | Maghanap ng preset |
| `Esc` | I-clear ang paghahanap, o itago ang window sa tray |
| `Ctrl+N` | Bagong preset |
| `Ctrl+E` | I-edit ang napiling preset (gumagana rin ang double-click) |
| `Ctrl+Plus` | Palakihin ang text at mga control (gumagana rin ang `Ctrl` + mouse wheel) |
| `Ctrl+Minus` | Paliitin ang text at mga control |
| `Ctrl+0` | Ibalik sa normal na laki |
| `F1` | Buksan ang gabay na ito, sa paksang bagay sa window na kinaroroonan mo (gumagana sa lahat ng window) |

### I-copy lahat

Kino-copy ng **📋 I-copy lahat** (o `Ctrl+Shift+C`) ang buong napiling preset bilang text: ang pangalan nito sa unang
linya, tapos ang label ng bawat field at ang value nito sa kasunod na linya, na may blangkong linya sa pagitan. Malinis
itong mai-paste sa chat, email o text file. Kapag makitid ang window, **📋** na lang ang makikita sa button para may
sapat na puwang ang pangalan ng preset.

Kino-copy ng **📋** na button sa ilalim ng mga grupo ang bawat preset ng napiling grupo, o ng **Lahat ng preset**, ayon
sa pagkakasunod sa listahan, na may linya ng apat na gitling (----) sa pagitan ng mga preset. Hindi ito nalilimitahan ng
search box.

**Hindi kailanman** kasama ang mga nakatagong field at ang mga field na walang laman, kaya hindi mapupunta sa text ang
password, at puwede itong mapunta sa clipboard history ng Windows gaya ng iba mong kino-copy. Nilalaktawan ang preset na
puro nakatagong field ang laman. Sasabihin ng mensahe sa ibaba kapag may nakatagong field na hindi isinama.

<!-- topic: security -->
## Seguridad at privacy

### Paano pinoprotektahan ang data mo

- Naka-save ang mga preset mo sa isang naka-encrypt na file, ang `vault.dat`. Naka-encrypt ito gamit ang AES-256 at isang
  key na mula sa iyong master PIN, at naka-lock din sa iyong Windows account. Walang silbi ang kopya ng file sa ibang PC
  o Windows account.
- Hindi kailanman sine-save kahit saan ang PIN mismo.
- Kapag 5 beses na sunod-sunod na mali ang PIN, nala-lock ang PIN screen nang 30 segundo.
- Hindi kailanman kumokonekta sa internet ang app. Hindi umaalis sa PC mo ang data mo.

### Bakit hindi pumapasok sa clipboard history ang nakatagong field

Kayang itabi ng Windows ang listahan ng lahat ng kino-copy mo (`Win+V`) at i-sync ito sa iba mo pang device. Puwedeng makita
ang password sa listahang iyon ng sinumang gagamit ng PC mo pagkatapos. Kapag nag-copy ka ng **nakatagong** field, minamarkahan
ito ng app para laktawan ito ng clipboard history, cloud clipboard at mga clipboard tool. Markahan bilang **Nakatago** ang
bawat field ng password at PIN.

Gaya ng kahit anong kino-copy mo, nananatili sa clipboard ang value hanggang mag-copy ka ng iba.

### Kung nakalimutan mo ang PIN

**Hindi na maibabalik** ang nakalimutang PIN. Sadyang walang back door. Sa PIN screen, i-click ang
**Nakalimutan ang PIN? I-reset ang vault**. Buburahin nito ang lahat ng preset mo, at gagawa ka ng bagong PIN at magsisimula ulit.

### Mag-ingat

- Isang beses lang hinihingi ang PIN sa bawat bukas ng app. Kapag aalis ka sa PC, i-lock ang Windows gamit ang `Win+L`, o
  isara ang app mula sa tray menu para hingin ulit ang PIN.
- Palitan ang PIN mo kahit kailan sa **Settings → Palitan ang Master PIN**.
- Walang makakapagprotekta sa iyo laban sa malware na tumatakbo sa sarili mong account. Panatilihing updated ang Windows at
  ang antivirus mo.

<!-- topic: settings -->
## Settings

Buksan ang Settings gamit ang **⚙ Settings** na button sa main window. Agad na nase-save at nagagamit ang bawat pagbabago.

- **Tema:** Light, Dark, o Auto para sundin ang setting ng Windows. Ang ☀ / 🌙 na button sa main window ay lumilipat sa
  pagitan ng Light at Dark sa isang click.
- **Wika:** Awtomatiko (sumusunod sa display language ng Windows), English o Filipino. Agad itong nagagamit, kahit sa mga
  bukas na window. Ang Yes at No na button ng mga mensaheng nagtatanong ay gawa ng Windows, kaya nananatili ang mga ito
  sa wika ng Windows.
- **Laki ng text at display:** 90% hanggang 150%. Sa main window, gumagana rin ang `Ctrl+Plus`, `Ctrl+Minus` at `Ctrl+0`.
- **Laging nasa ibabaw ng ibang window:** para nakikita pa rin ang app habang nagla-login ka sa ibang lugar.
- **Buksan pag-start ng Windows:** tumatakbo nang nakatago sa tray ang app pagka-sign in mo.
- **Palitan ang Master PIN:** i-type ang kasalukuyang PIN nang isang beses at ang bagong PIN nang dalawang beses.

Nasa tray menu rin ang Tema, Laki ng display, Wika at Buksan pag-start ng Windows.

Naka-save ang settings mo sa `settings.json`, katabi ng vault. Hindi naka-encrypt ang file na iyon, pero hindi kailanman
nito nilalaman ang mga login mo, mga preference lang gaya ng tema, puwesto ng mga window at lapad ng mga column.

<!-- topic: troubleshooting -->
## Kapag may problema

### "Hindi mabuksan ang vault. Ginawa ba ito sa ibang Windows account o PC?"

Naka-lock ang vault sa Windows account na gumawa nito. Buksan ito sa account na iyon at sa PC na iyon. Hindi mabubuksan ang
vault na kinopya sa bagong PC o bagong account. Kung hindi na iyon posible, ang tanging paraan ay i-reset ang vault.

### "Sira o hindi kilala ang vault file."

Hindi valid na vault ang file na `vault.dat`. Kung may backup ka nito mula sa parehong PC at Windows account, isara ang app,
ibalik ang backup sa data folder, at buksan ulit ang app. Kung wala, i-reset ang vault at magsimula ulit. Makikita sa
Tulong kung nasaan ang data folder, sa ilalim ng **Tungkol sa app**.

### Nawala ang window

Nakatago ito sa system tray. I-click ang icon ng Clipboard Manager sa tabi ng orasan. Kung hindi mo ito makita, i-click ang
**^** na arrow para ipakita ang mga nakatagong icon. Kapag binuksan mo ulit ang app, lalabas din sa harap ang tumatakbong kopya.

### "Hindi ma-copy"

May ibang program na gumagamit ng clipboard. Maghintay sandali at i-copy ulit.

### Lumalabas ang password sa clipboard history

Ang mga **nakatagong** field lang ang hindi pumapasok sa clipboard history. I-edit ang preset at i-check ang **Nakatago**
para sa field na iyon. May ilang clipboard tool na hindi sumusunod sa markang "huwag i-record" ng Windows.

### Hindi gumagana ang window ng Tulong

Habang bukas ang Settings, ang editor ng preset o isang mensahe, hinaharangan ng Windows ang mga click sa iba pang window ng
app, kasama ang Tulong. Isara muna ang window na iyon, o pindutin ang `F1` sa loob nito para buksan ang Tulong sa ibabaw nito.

### "Windows protected your PC" pagbukas ng app

Hindi code-signed ang app, kaya nagbababala ang Microsoft Defender SmartScreen sa unang bukas.
I-click ang **More info**, saka ang **Run anyway**.

### Pag-uninstall

I-off ang **Buksan pag-start ng Windows**, piliin ang **Lumabas (isara nang tuluyan)** sa tray menu, at burahin ang `.exe`
file ng app. Para burahin din ang data mo, burahin ang data folder na nakalagay sa **Tungkol sa app** sa Tulong.

### Mag-report ng problema

I-report ang mga bug at ideya sa [issue tracker](https://github.com/lejhak44/ClipboardManagerApp/issues) ng proyekto.
Huwag kailanman isama ang mga login mo o ang vault file mo.
