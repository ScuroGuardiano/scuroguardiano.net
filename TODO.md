## Wspólna biblioteka do renderowania zawartości markdown
Wyodrębnienie z modułu Blog zawartości post content i zrobienie class libkę z Markdown Content. Będzie to jednolity styl renderowania markdown.

## Assety w postach
Wykombinowanie w jaki sposób będę układane assety w postach. Najlepiej by było, gdyby każdy post miał swój własny folder,
w którym siedzi plik typu `post.md` i jego assety. Problem jaki się tu pojawia - post będzie widoczny dla file providera.

Można dać prefix `.`, typu `.post.md` aby nie był widoczny dla ChrootFileProvidera albo zaakceptować fakt, że ktoś będzie mógł
pobrać oryginalny plik markdown. Ewentualnie dać middleware, które zablokuje pobieranie zasobu, jeżeli się kończy na `.md.

## Kompresja assetów
Assety w formie surowych screenshotów mogą sięgać kilku MB, trzeba je skompresować przed dodaniem do posta.

Można do tego użyć `srcset` i `sizes` na danym img https://developer.mozilla.org/en-US/docs/Web/HTML/Guides/Responsive_images,
a do samej konwersji użyć SkiaSharp. Konwertujemy do webp, w np. formacie `oryginalny-plik.png` -> `oryginalny-plik-1000w.webp, oryginalny-plik-480w.webp`.

Po kliknięciu w obrazek powinniśmy wyświetlić pełną jego wersję. Można to zrobić w formie pop-upu, z fallbackiem do otwarcia pliku na nowej karcie, w przypadku
wyłączonego JS-a.
