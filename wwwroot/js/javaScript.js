document.addEventListener('DOMContentLoaded', function () {
    // Kaydırma (Slider) kontrolleri için yardımcı fonksiyon
    function baglaKaydirma(trackId, ileriBtnId, geriBtnId, miktar) {
        const track = document.getElementById(trackId);
        const ileriBtn = document.getElementById(ileriBtnId);
        const geriBtn = document.getElementById(geriBtnId);

        if (track && ileriBtn) {
            ileriBtn.onclick = function () {
                track.scrollLeft += miktar;
            };
        }
        if (track && geriBtn) {
            geriBtn.onclick = function () {
                track.scrollLeft -= miktar;
            };
        }
    }

    // 1. Kategori kaydırma
    baglaKaydirma('kayma1', 'ileriBtn1', 'geriBtn1', 100);

    // 2. Popüler ürünler kaydırma
    baglaKaydirma('kayma2', 'ileriBtn2', 'geriBtn2', 1200);

    // 3. Popup içi ürünler kaydırma
    baglaKaydirma('kayma3', 'ileriBtn3', 'geriBtn3', 420);

    // Giriş yap popup kontrolleri
    const giris = document.getElementById("giris");
    const logInPopUp = document.getElementById("logInPopUp");
    if (giris && logInPopUp) {
        giris.addEventListener("mouseover", function () {
            logInPopUp.style.display = "flex";
        });
        giris.addEventListener("mouseout", function () {
            logInPopUp.style.display = "none";
        });
    }

    // Arama popup kontrolleri
    const arama = document.getElementById("arama");
    const searchPopUp = document.getElementById("searchPopUp");
    const sil = document.getElementById("sil");
    const svgImgColor = document.getElementById("svg-img-color");

    if (arama && searchPopUp) {
        arama.addEventListener("click", function (event) {
            searchPopUp.style.display = "flex";
            if (sil) sil.style.display = "none";
            if (svgImgColor) svgImgColor.style.display = "none";

            // Arama kutusuna tıklandığında popup içindeki input'a odaklan
            const popupInput = searchPopUp.querySelector("input");
            if (popupInput && event.target !== popupInput) {
                popupInput.focus();
            }
        });

        document.addEventListener('click', function (event) {
            // Eğer tıklanan yer arama alanının İÇİNDE DEĞİLSE popup'ı kapat:
            if (!arama.contains(event.target)) {
                searchPopUp.style.display = 'none';

                if (sil) sil.style.display = "Block";
                if (svgImgColor) svgImgColor.style.display = "Block";
            }
        });
    }

    // Kategori
    const kategori = document.getElementById("kategori");
    if (kategori) {
        kategori.addEventListener("mouseenter", function () {
            // Kategori hover işlemleri
        });
    }
});
